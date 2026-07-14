using HabitTracker.Application.Interfaces;
using HabitTracker.Domain.Entities;
using HabitTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Infrastructure.Repositories;

public class UserRepository(HabitTrackerDbContext context) : IUserRepository
{
    public Task<User?> GetByProviderAsync(string provider, string providerUserId, CancellationToken ct = default) =>
        context.Users.FirstOrDefaultAsync(u => u.Provider == provider && u.ProviderUserId == providerUserId, ct);

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        context.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task AddAsync(User user, CancellationToken ct = default) =>
        await context.Users.AddAsync(user, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        context.SaveChangesAsync(ct);
}
