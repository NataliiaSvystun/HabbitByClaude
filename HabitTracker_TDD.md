# Technical Design Document (TDD)

# Habit Tracker with Streaks

## 1. Document Information

- **Project:** Habit Tracker with Streaks
- **Application Type:** ASP.NET Core Razor Pages Web Application
- **Framework:** .NET 9 (or latest LTS supported version)
- **Database:** SQLite
- **Authentication:** Google OAuth/OpenID Connect + GitHub OAuth
- **Real-Time Communication:** ASP.NET Core SignalR (WebSocket transport)
- **Architecture:** Layered Monolith (Presentation, Application, Domain, Infrastructure)
- **Deployment Target:** Local execution

---

## 2. Purpose

The application enables users to build and maintain daily habits through simple habit tracking, streak monitoring, and calendar-based progress visualization.

The MVP supports:

- Multiple users
- Secure SSO authentication
- Habit management
- Daily check-ins
- Automatic streak calculations
- WebSocket milestone notifications
- Weekly and monthly progress review

---

# 3. Functional Scope

## Included

- Google Login
- GitHub Login
- User profile persistence
- Habit CRUD
- Habit status management
- Daily check-ins
- Streak tracking
- Search & filtering
- Weekly calendar view
- Monthly calendar view
- SignalR milestone notifications
- Automated tests

## Excluded

- Account linking
- Habit sharing
- Public profiles
- Mobile app
- Email notifications
- Push notifications
- Habit reminders

---

# 4. High-Level Architecture

```text
+-----------------------------+
| Razor Pages UI              |
+-------------+---------------+
              |
              v
+-----------------------------+
| Application Services        |
| - HabitService              |
| - CheckInService            |
| - StreakService             |
| - NotificationService       |
+-------------+---------------+
              |
              v
+-----------------------------+
| Entity Framework Core       |
| SQLite                      |
+-------------+---------------+
              |
              v
+-----------------------------+
| Database                    |
+-----------------------------+

          SignalR Hub
               ^
               |
     Browser WebSocket
```

---

# 5. Technology Stack

## Backend

- ASP.NET Core Razor Pages
- C#
- Entity Framework Core
- ASP.NET Identity
- SignalR

## Database

- SQLite

## Frontend

- Razor Pages
- Bootstrap 5
- JavaScript
- SignalR JavaScript Client

## Authentication

- Google OAuth/OpenID Connect
- GitHub OAuth

## Testing

- xUnit
- FluentAssertions
- Moq
- ASP.NET Core Test Host

---

# 6. Solution Structure

```text
HabitTracker
│
├── HabitTracker.Web
│   ├── Pages
│   ├── Hubs
│   ├── ViewModels
│   └── Program.cs
│
├── HabitTracker.Application
│   ├── Services
│   ├── DTOs
│   └── Interfaces
│
├── HabitTracker.Domain
│   ├── Entities
│   ├── Enums
│   └── Rules
│
├── HabitTracker.Infrastructure
│   ├── Data
│   ├── Repositories
│   └── Authentication
│
└── HabitTracker.Tests
```

---

# 7. Domain Model

## User

```text
User
----
Id (GUID)
Provider
ProviderUserId
Email
DisplayName
AvatarUrl
CreatedAt
```

## Habit

```text
Habit
-----
Id (GUID)
UserId
Name
Description
StartDate
Status
CreatedAt
UpdatedAt
```

## CheckIn

```text
CheckIn
-------
Id (GUID)
HabitId
Date
CreatedAt
```

## MilestoneNotification

```text
MilestoneNotification
---------------------
Id
HabitId
MilestoneDays
SentAt
```

Tracks already delivered milestones.

---

# 8. Entity Relationships

```text
User 1 ---- * Habit
Habit 1 ---- * CheckIn
Habit 1 ---- * MilestoneNotification
```

---

# 9. Database Design

## Users

| Column | Type |
|----------|----------|
| Id | TEXT |
| Provider | TEXT |
| ProviderUserId | TEXT |
| Email | TEXT |
| DisplayName | TEXT |
| AvatarUrl | TEXT |
| CreatedAt | TEXT |

Unique Constraint:

```text
(Provider, ProviderUserId)
```

## Habits

| Column | Type |
|----------|----------|
| Id | TEXT |
| UserId | TEXT |
| Name | TEXT |
| Description | TEXT |
| StartDate | TEXT |
| Status | INTEGER |
| CreatedAt | TEXT |
| UpdatedAt | TEXT |

## CheckIns

| Column | Type |
|----------|----------|
| Id | TEXT |
| HabitId | TEXT |
| Date | TEXT |
| CreatedAt | TEXT |

Unique Constraint:

```text
(HabitId, Date)
```

## MilestoneNotifications

| Column | Type |
|----------|----------|
| Id | INTEGER |
| HabitId | TEXT |
| MilestoneDays | INTEGER |
| SentAt | TEXT |

Unique Constraint:

```text
(HabitId, MilestoneDays)
```

---

# 10. Authentication Design

## Supported Providers

### Google

```csharp
AddGoogle()
```

### GitHub

```csharp
AddOAuth("GitHub")
```

## Login Flow

1. User selects provider.
2. Provider authenticates.
3. Callback received.
4. Local User record searched.
5. If not found:
   - Create User.
6. Create local auth cookie.
7. Redirect to dashboard.

## Logout Flow

1. Remove auth cookie.
2. Redirect to Login page.

---

# 11. Authorization Rules

Every query must filter by authenticated UserId.

Requirements:

- User only accesses own habits.
- User only accesses own check-ins.
- Direct URL manipulation must not expose other users' records.

---

# 12. Habit Management

## Statuses

```csharp
public enum HabitStatus
{
    Active = 1,
    Paused = 2,
    Archived = 3
}
```

## Rules

### Active

- Editable
- Check-ins allowed

### Paused

- Editable
- Check-ins blocked

### Archived

- Read only
- Check-ins blocked

### Delete Rule

Selected approach:

**Cascade Delete**

Deleting a habit also removes all associated check-ins and milestone notification records.

---

# 13. Check-In Design

## Create Check-In

Validation:

- Habit belongs to user
- Habit is Active
- Date = Today
- No existing check-in for today

## Remove Check-In

Validation:

- Date = Today
- User owns habit

---

# 14. Streak Calculation

## Current Streak

Count consecutive check-in dates backward starting from today.

Example:

```text
10 Jul ✓
09 Jul ✓
08 Jul ✓
07 Jul ✗

Current = 3
```

## Best Streak

Longest historical sequence.

Example:

```text
5 consecutive days
3 consecutive days
10 consecutive days

Best = 10
```

## Total Check-Ins

```text
COUNT(CheckIns)
```

---

# 15. Search & Filtering

## Search

Fields:

- Habit.Name
- Habit.Description

Implementation:

```sql
LIKE '%searchText%'
```

## Status Filter

- Active
- Paused
- Archived

## Completion Filter

- Completed Today
- Not Completed Today

---

# 16. Calendar View

## Weekly View

Display 7-day grid.

Show:

- Completed day
- Missed day

## Monthly View

Display month calendar.

Show:

- Check-in days
- Streak highlights

---

# 17. SignalR WebSocket Design

## Hub

```csharp
NotificationHub
```

Route:

```text
/hubs/notifications
```

## Milestones

```text
3 Days
7 Days
30 Days
```

## Connection Flow

1. User opens dashboard.
2. SignalR connection established.
3. Server loads user's habits.
4. Server evaluates current streaks.
5. If milestone reached and not previously sent:
   - Push notification.
   - Persist milestone record.

## Message Contract

```json
{
  "habitId": "guid",
  "habitName": "Exercise",
  "milestone": 7,
  "message": "Congratulations! 7 day streak achieved."
}
```

---

# 18. UI Pages

## Public

### Login

Buttons:

- Sign in with Google
- Sign in with GitHub

## Authenticated

### Dashboard

Displays:

- Active habits
- Current streaks
- Best streaks
- Today's status

### Habits List

Features:

- Search
- Filters
- Pagination

### Create Habit

### Edit Habit

### Habit Details

Displays:

- Statistics
- Calendar
- Check-in history

---

# 19. Service Layer

## HabitService

Responsibilities:

- CRUD
- Status changes
- Ownership validation

## CheckInService

Responsibilities:

- Add check-in
- Remove check-in
- Validation

## StreakService

Responsibilities:

- Current streak
- Best streak
- Total count

## NotificationService

Responsibilities:

- Milestone detection
- SignalR dispatch

---

# 20. Error Handling

Validation errors:

- Duplicate check-in
- Future date
- Archived habit
- Unauthorized access

HTTP responses:

```text
400 Bad Request
401 Unauthorized
403 Forbidden
404 Not Found
500 Internal Server Error
```

---

# 21. Non-Functional Requirements

## Performance

- Dashboard loads < 2 seconds
- Search results < 500 ms

## Security

- HTTPS enabled locally
- Anti-forgery protection
- Secure cookies
- Authorization on all pages

## Reliability

- DB transactions for write operations
- Graceful SignalR reconnection

---

# 22. Testing Strategy

## Unit Tests

### StreakService

Test:

- Current streak calculation
- Best streak calculation
- Broken streak handling

### CheckInService

Test:

- Duplicate prevention
- Today-only validation

### HabitService

Test:

- Ownership enforcement
- Status transitions

## Integration Tests

Test:

- Authentication flow
- Habit CRUD
- Check-in workflow
- SignalR milestone delivery

## End-to-End Tests

Scenarios:

1. Login with Google.
2. Create habit.
3. Check in today.
4. View streak.
5. Receive milestone notification.

---

# 23. MVP Acceptance Criteria

The MVP is complete when:

- Google authentication works
- GitHub authentication works
- Local user records are created automatically
- User data isolation is enforced
- Habits can be managed
- Daily check-ins work
- Streak calculations are correct
- Weekly/monthly tracking is visible
- Search and filters work
- SignalR milestone notifications work
- Automated tests pass
- Application runs locally using SQLite

---

# 24. Future Enhancements

- Account linking
- Habit categories
- Reminder notifications
- Mobile responsive enhancements
- Progressive Web App (PWA)
- Export statistics
- Achievement badges
- Multi-device synchronization
