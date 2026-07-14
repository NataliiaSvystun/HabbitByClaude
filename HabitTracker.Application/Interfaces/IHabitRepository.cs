using HabitTracker.Application.DTOs;
using HabitTracker.Domain.Entities;

namespace HabitTracker.Application.Interfaces;

public interface IHabitRepository
{
    Task<Habit?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Habit?> GetByIdWithCheckInsAsync(Guid id, CancellationToken ct = default);
    Task<(IReadOnlyList<Habit> Items, int TotalCount)> SearchAsync(Guid userId, HabitSearchFilter filter, CancellationToken ct = default);
    Task<IReadOnlyList<Habit>> GetActiveByUserAsync(Guid userId, CancellationToken ct = default);
    Task AddAsync(Habit habit, CancellationToken ct = default);
    void Remove(Habit habit);
    Task SaveChangesAsync(CancellationToken ct = default);
}
