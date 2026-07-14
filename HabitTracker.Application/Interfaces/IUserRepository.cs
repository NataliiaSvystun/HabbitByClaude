using HabitTracker.Domain.Entities;

namespace HabitTracker.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByProviderAsync(string provider, string providerUserId, CancellationToken ct = default);
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
