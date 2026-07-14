using HabitTracker.Application.Interfaces;
using HabitTracker.Domain.Entities;
using HabitTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Infrastructure.Repositories;

public class MilestoneNotificationRepository(HabitTrackerDbContext context) : IMilestoneNotificationRepository
{
    public Task<bool> ExistsAsync(Guid habitId, int milestoneDays, CancellationToken ct = default) =>
        context.MilestoneNotifications.AnyAsync(m => m.HabitId == habitId && m.MilestoneDays == milestoneDays, ct);

    public async Task AddAsync(MilestoneNotification notification, CancellationToken ct = default) =>
        await context.MilestoneNotifications.AddAsync(notification, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}
