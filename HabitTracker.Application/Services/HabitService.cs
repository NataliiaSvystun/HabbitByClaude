using HabitTracker.Application.DTOs;
using HabitTracker.Application.Exceptions;
using HabitTracker.Application.Interfaces;
using HabitTracker.Domain.Entities;
using HabitTracker.Domain.Enums;

namespace HabitTracker.Application.Services;

public class HabitService(IHabitRepository habitRepository, IStreakService streakService) : IHabitService
{
    public async Task<HabitDto> CreateAsync(Guid userId, CreateHabitDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new ValidationException("Habit name is required.");
        }

        var now = DateTime.UtcNow;
        var habit = new Habit
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = dto.Name.Trim(),
            Description = dto.Description,
            StartDate = dto.StartDate,
            Status = HabitStatus.Active,
            CreatedAt = now,
            UpdatedAt = now
        };

        await habitRepository.AddAsync(habit, ct);
        await habitRepository.SaveChangesAsync(ct);

        return ToDto(habit);
    }

    public async Task<HabitDto> UpdateAsync(Guid userId, Guid habitId, UpdateHabitDto dto, CancellationToken ct = default)
    {
        var habit = await GetOwnedHabitAsync(userId, habitId, ct);

        if (habit.Status == HabitStatus.Archived)
        {
            throw new ValidationException("Archived habits are read-only.");
        }

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new ValidationException("Habit name is required.");
        }

        habit.Name = dto.Name.Trim();
        habit.Description = dto.Description;
        habit.UpdatedAt = DateTime.UtcNow;

        await habitRepository.SaveChangesAsync(ct);

        return ToDto(habit);
    }

    public async Task DeleteAsync(Guid userId, Guid habitId, CancellationToken ct = default)
    {
        var habit = await GetOwnedHabitAsync(userId, habitId, ct);
        habitRepository.Remove(habit);
        await habitRepository.SaveChangesAsync(ct);
    }

    public async Task<HabitDto> ChangeStatusAsync(Guid userId, Guid habitId, HabitStatus status, CancellationToken ct = default)
    {
        var habit = await GetOwnedHabitAsync(userId, habitId, ct);
        habit.Status = status;
        habit.UpdatedAt = DateTime.UtcNow;

        await habitRepository.SaveChangesAsync(ct);

        return ToDto(habit);
    }

    public async Task<HabitDto> GetByIdAsync(Guid userId, Guid habitId, CancellationToken ct = default)
    {
        var habit = await GetOwnedHabitAsync(userId, habitId, ct);
        return ToDto(habit);
    }

    public async Task<HabitDetailsDto> GetDetailsAsync(Guid userId, Guid habitId, int? year = null, int? month = null, CancellationToken ct = default)
    {
        var habit = await habitRepository.GetByIdWithCheckInsAsync(habitId, ct)
            ?? throw new NotFoundException("Habit not found.");

        if (habit.UserId != userId)
        {
            throw new ForbiddenException("You do not have access to this habit.");
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var checkInDates = new HashSet<DateOnly>(habit.CheckIns.Select(c => c.Date));

        var weeklyStart = today.AddDays(-6);
        var weeklyDays = Enumerable.Range(0, 7)
            .Select(offset => weeklyStart.AddDays(offset))
            .Select(date => new CalendarDayDto(date, checkInDates.Contains(date)))
            .ToList();

        var targetYear = year ?? today.Year;
        var targetMonth = month ?? today.Month;
        var daysInMonth = DateTime.DaysInMonth(targetYear, targetMonth);
        var monthlyDays = Enumerable.Range(1, daysInMonth)
            .Select(day => new DateOnly(targetYear, targetMonth, day))
            .Select(date => new CalendarDayDto(date, checkInDates.Contains(date)))
            .ToList();

        return new HabitDetailsDto(ToDto(habit), weeklyDays, monthlyDays, targetYear, targetMonth);
    }

    public async Task<PagedResult<HabitDto>> SearchAsync(Guid userId, HabitSearchFilter filter, CancellationToken ct = default)
    {
        var (items, totalCount) = await habitRepository.SearchAsync(userId, filter, ct);
        var dtos = items.Select(ToDto).ToList();

        return new PagedResult<HabitDto>(dtos, totalCount, filter.Page, filter.PageSize);
    }

    public async Task<IReadOnlyList<HabitDto>> GetDashboardHabitsAsync(Guid userId, CancellationToken ct = default)
    {
        var habits = await habitRepository.GetActiveByUserAsync(userId, ct);
        return habits.Select(ToDto).ToList();
    }

    private async Task<Habit> GetOwnedHabitAsync(Guid userId, Guid habitId, CancellationToken ct)
    {
        var habit = await habitRepository.GetByIdAsync(habitId, ct)
            ?? throw new NotFoundException("Habit not found.");

        if (habit.UserId != userId)
        {
            throw new ForbiddenException("You do not have access to this habit.");
        }

        return habit;
    }

    private HabitDto ToDto(Habit habit)
    {
        var checkInDates = habit.CheckIns.Select(c => c.Date).ToList();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return new HabitDto(
            habit.Id,
            habit.Name,
            habit.Description,
            habit.StartDate,
            habit.Status,
            streakService.GetCurrentStreak(checkInDates, today),
            streakService.GetBestStreak(checkInDates),
            checkInDates.Count,
            checkInDates.Contains(today));
    }
}
