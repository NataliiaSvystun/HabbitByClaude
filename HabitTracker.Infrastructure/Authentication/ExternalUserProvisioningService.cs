using HabitTracker.Application.Interfaces;
using HabitTracker.Domain.Entities;

namespace HabitTracker.Infrastructure.Authentication;

public class ExternalUserProvisioningService(IUserRepository userRepository) : IExternalUserProvisioningService
{
    public async Task<User> GetOrCreateUserAsync(
        string provider,
        string providerUserId,
        string email,
        string displayName,
        string? avatarUrl,
        CancellationToken ct = default)
    {
        var user = await userRepository.GetByProviderAsync(provider, providerUserId, ct);
        if (user is not null)
        {
            return user;
        }

        user = new User
        {
            Id = Guid.NewGuid(),
            Provider = provider,
            ProviderUserId = providerUserId,
            Email = email,
            DisplayName = displayName,
            AvatarUrl = avatarUrl,
            CreatedAt = DateTime.UtcNow
        };

        await userRepository.AddAsync(user, ct);
        await userRepository.SaveChangesAsync(ct);

        return user;
    }
}
