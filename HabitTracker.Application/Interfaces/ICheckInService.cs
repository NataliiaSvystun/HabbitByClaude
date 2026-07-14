namespace HabitTracker.Application.Interfaces;

public interface ICheckInService
{
    Task CheckInAsync(Guid userId, Guid habitId, CancellationToken ct = default);
    Task RemoveCheckInAsync(Guid userId, Guid habitId, CancellationToken ct = default);
}
