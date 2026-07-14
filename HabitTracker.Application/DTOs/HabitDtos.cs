using HabitTracker.Domain.Enums;

namespace HabitTracker.Application.DTOs;

public record HabitDto(
    Guid Id,
    string Name,
    string? Description,
    DateOnly StartDate,
    HabitStatus Status,
    int CurrentStreak,
    int BestStreak,
    int TotalCheckIns,
    bool CompletedToday);

public record CreateHabitDto(string Name, string? Description, DateOnly StartDate);

public record UpdateHabitDto(string Name, string? Description);

public record HabitSearchFilter(
    string? SearchText,
    HabitStatus? Status,
    bool? CompletedToday,
    int Page = 1,
    int PageSize = 10);

public record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize);

public record CalendarDayDto(DateOnly Date, bool CheckedIn);

public record HabitDetailsDto(
    HabitDto Habit,
    IReadOnlyList<CalendarDayDto> WeeklyDays,
    IReadOnlyList<CalendarDayDto> MonthlyDays,
    int Year,
    int Month);
