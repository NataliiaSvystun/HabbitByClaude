# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project status

This repository currently contains only the technical design document, [HabitTracker_TDD.md](HabitTracker_TDD.md). No solution/project files, source code, or tests have been created yet. There are no build, lint, or test commands to run until the .NET solution is scaffolded.

When scaffolding begins, follow the TDD's stated stack: ASP.NET Core Razor Pages on .NET 9, EF Core + SQLite, xUnit/FluentAssertions/Moq for tests. Once a `.sln` exists, update this file with the actual commands (`dotnet build`, `dotnet test`, `dotnet test --filter FullyQualifiedName~X` for a single test, `dotnet run --project HabitTracker.Web`, etc.) — do not invent them before the project exists.

## Architecture (per TDD)

Layered monolith with four projects, dependencies flowing downward:

- `HabitTracker.Web` — Razor Pages, SignalR Hubs, ViewModels, `Program.cs` (composition root)
- `HabitTracker.Application` — Services (`HabitService`, `CheckInService`, `StreakService`, `NotificationService`), DTOs, interfaces
- `HabitTracker.Domain` — Entities, Enums, business rules
- `HabitTracker.Infrastructure` — EF Core `Data`, `Repositories`, OAuth `Authentication`
- `HabitTracker.Tests` — unit, integration, and end-to-end tests

Data flow: Razor Pages UI → Application Services → EF Core → SQLite, with a separate SignalR path (`NotificationHub` at `/hubs/notifications`) pushing milestone events to the browser over WebSocket.

### Domain model

`User 1—* Habit`, `Habit 1—* CheckIn`, `Habit 1—* MilestoneNotification`. Deleting a `Habit` cascades to its `CheckIn` and `MilestoneNotification` records.

- `User`: keyed by `(Provider, ProviderUserId)` for OAuth identity lookup, not by email.
- `Habit`: has `Status` enum — `Active` (editable, check-ins allowed), `Paused` (editable, check-ins blocked), `Archived` (read-only, check-ins blocked).
- `CheckIn`: unique on `(HabitId, Date)` — one check-in per habit per day.
- `MilestoneNotification`: unique on `(HabitId, MilestoneDays)` — tracks which milestones (3/7/30 days) have already been sent, so `NotificationService` must check this table before dispatching to avoid duplicate SignalR pushes.

### Authorization

Every query in every service must filter by the authenticated `UserId` — there is no other tenant isolation layer. Direct URL manipulation must not be able to expose another user's habits or check-ins. This is a cross-cutting requirement, not something enforced once at a gateway.

### Check-in and streak rules

- Check-ins are only valid for `Date = Today`, only on `Active` habits, only one per day, and only for habits the requesting user owns.
- Current streak: consecutive check-in dates counted backward from today (breaks on first gap).
- Best streak: longest historical consecutive run, independent of current streak.
- These calculations live in `StreakService` and are the most test-sensitive logic in the app (see TDD §22 for the specific cases to cover: current streak, best streak, broken streak handling).

### SignalR milestone flow

On dashboard load, the server evaluates each habit's current streak and, for any milestone (3/7/30 days) reached but not yet present in `MilestoneNotification`, pushes a message over `NotificationHub` and persists the milestone record. The message contract is `{ habitId, habitName, milestone, message }`.

### Authentication

Google (`AddGoogle()`) and GitHub (`AddOAuth("GitHub")`) only — no account linking, no email/password. On callback, look up the local `User` by `(Provider, ProviderUserId)`; create one if absent, then issue a local auth cookie. Excluded from MVP scope: account linking, habit sharing, public profiles, mobile app, email/push notifications, habit reminders (see TDD §3 and §24 for full in/out-of-scope lists before adding features).
