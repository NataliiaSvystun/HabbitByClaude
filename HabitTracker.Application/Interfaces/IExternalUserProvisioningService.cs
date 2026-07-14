using HabitTracker.Domain.Entities;

namespace HabitTracker.Application.Interfaces;

public interface IExternalUserProvisioningService
{
    Task<User> GetOrCreateUserAsync(
        string provider,
        string providerUserId,
        string email,
        string displayName,
        string? avatarUrl,
        CancellationToken ct = default);
}
