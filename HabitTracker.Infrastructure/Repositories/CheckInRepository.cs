using HabitTracker.Application.Interfaces;
using HabitTracker.Domain.Entities;
using HabitTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Infrastructure.Repositories;

public class CheckInRepository(HabitTrackerDbContext context) : ICheckInRepository
{
    public Task<CheckIn?> GetAsync(Guid habitId, DateOnly date, CancellationToken ct = default) =>
        context.CheckIns.FirstOrDefaultAsync(c => c.HabitId == habitId && c.Date == date, ct);

    public async Task<IReadOnlyList<CheckIn>> GetAllForHabitAsync(Guid habitId, CancellationToken ct = default) =>
        await context.CheckIns.Where(c => c.HabitId == habitId).OrderBy(c => c.Date).ToListAsync(ct);

    public async Task AddAsync(CheckIn checkIn, CancellationToken ct = default) =>
        await context.CheckIns.AddAsync(checkIn, ct);

    public void Remove(CheckIn checkIn) => context.CheckIns.Remove(checkIn);

    public Task SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}
