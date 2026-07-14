using HabitTracker.Domain.Entities;

namespace HabitTracker.Application.Interfaces;

public interface ICheckInRepository
{
    Task<CheckIn?> GetAsync(Guid habitId, DateOnly date, CancellationToken ct = default);
    Task<IReadOnlyList<CheckIn>> GetAllForHabitAsync(Guid habitId, CancellationToken ct = default);
    Task AddAsync(CheckIn checkIn, CancellationToken ct = default);
    void Remove(CheckIn checkIn);
    Task SaveChangesAsync(CancellationToken ct = default);
}
