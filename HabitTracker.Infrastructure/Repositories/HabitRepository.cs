using HabitTracker.Application.DTOs;
using HabitTracker.Application.Interfaces;
using HabitTracker.Domain.Entities;
using HabitTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Infrastructure.Repositories;

public class HabitRepository(HabitTrackerDbContext context) : IHabitRepository
{
    public Task<Habit?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        context.Habits.Include(h => h.CheckIns).FirstOrDefaultAsync(h => h.Id == id, ct);

    public Task<Habit?> GetByIdWithCheckInsAsync(Guid id, CancellationToken ct = default) =>
        context.Habits.Include(h => h.CheckIns).FirstOrDefaultAsync(h => h.Id == id, ct);

    public async Task<(IReadOnlyList<Habit> Items, int TotalCount)> SearchAsync(Guid userId, HabitSearchFilter filter, CancellationToken ct = default)
    {
        var query = context.Habits.Include(h => h.CheckIns).Where(h => h.UserId == userId);

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var search = filter.SearchText.Trim();
            query = query.Where(h =>
                EF.Functions.Like(h.Name, $"%{search}%") ||
                (h.Description != null && EF.Functions.Like(h.Description, $"%{search}%")));
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(h => h.Status == filter.Status.Value);
        }

        if (filter.CompletedToday.HasValue)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            query = query.Where(h => h.CheckIns.Any(c => c.Date == today) == filter.CompletedToday.Value);
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(h => h.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<Habit>> GetActiveByUserAsync(Guid userId, CancellationToken ct = default) =>
        await context.Habits
            .Include(h => h.CheckIns)
            .Where(h => h.UserId == userId)
            .OrderBy(h => h.Name)
            .ToListAsync(ct);

    public async Task AddAsync(Habit habit, CancellationToken ct = default) =>
        await context.Habits.AddAsync(habit, ct);

    public void Remove(Habit habit) => context.Habits.Remove(habit);

    public Task SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}
