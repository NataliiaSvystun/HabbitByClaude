using HabitTracker.Application.Exceptions;
using HabitTracker.Application.Interfaces;
using HabitTracker.Domain.Entities;
using HabitTracker.Domain.Enums;

namespace HabitTracker.Application.Services;

public class CheckInService(IHabitRepository habitRepository, ICheckInRepository checkInRepository) : ICheckInService
{
    public async Task CheckInAsync(Guid userId, Guid habitId, CancellationToken ct = default)
    {
        var habit = await GetOwnedHabitAsync(userId, habitId, ct);

        if (habit.Status != HabitStatus.Active)
        {
            throw new ValidationException("Check-ins are only allowed on active habits.");
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var existing = await checkInRepository.GetAsync(habitId, today, ct);
        if (existing is not null)
        {
            throw new ValidationException("Habit has already been checked in today.");
        }

        var checkIn = new CheckIn
        {
            Id = Guid.NewGuid(),
            HabitId = habitId,
            Date = today,
            CreatedAt = DateTime.UtcNow
        };

        await checkInRepository.AddAsync(checkIn, ct);
        await checkInRepository.SaveChangesAsync(ct);
    }

    public async Task RemoveCheckInAsync(Guid userId, Guid habitId, CancellationToken ct = default)
    {
        await GetOwnedHabitAsync(userId, habitId, ct);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var checkIn = await checkInRepository.GetAsync(habitId, today, ct)
            ?? throw new NotFoundException("No check-in for today.");

        checkInRepository.Remove(checkIn);
        await checkInRepository.SaveChangesAsync(ct);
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
}
