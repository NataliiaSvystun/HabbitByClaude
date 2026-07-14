using HabitTracker.Domain.Entities;

namespace HabitTracker.Application.Interfaces;

public interface IMilestoneNotificationRepository
{
    Task<bool> ExistsAsync(Guid habitId, int milestoneDays, CancellationToken ct = default);
    Task AddAsync(MilestoneNotification notification, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
