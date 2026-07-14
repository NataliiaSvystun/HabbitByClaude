using FluentAssertions;
using HabitTracker.Application.DTOs;
using HabitTracker.Application.Interfaces;
using HabitTracker.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace HabitTracker.Tests.Integration;

public class MilestoneNotificationIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public MilestoneNotificationIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task EvaluateMilestonesAsync_ThreeDayStreak_SendsMilestoneNotificationExactlyOnce()
    {
        using var scope = _factory.Services.CreateScope();
        var habitService = scope.ServiceProvider.GetRequiredService<IHabitService>();
        var checkInRepository = scope.ServiceProvider.GetRequiredService<ICheckInRepository>();
        var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
        var userId = await CreateUserAsync(scope);

        var habit = await habitService.CreateAsync(userId, new CreateHabitDto("Meditate", null, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-2)));

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        foreach (var offset in new[] { -2, -1, 0 })
        {
            await checkInRepository.AddAsync(new CheckIn { Id = Guid.NewGuid(), HabitId = habit.Id, Date = today.AddDays(offset), CreatedAt = DateTime.UtcNow });
        }
        await checkInRepository.SaveChangesAsync();

        _factory.Notifier.SentMessages.Clear();

        await notificationService.EvaluateMilestonesAsync(userId);
        await notificationService.EvaluateMilestonesAsync(userId);

        _factory.Notifier.SentMessages.Should().ContainSingle(m => m.UserId == userId && m.Message.Milestone == 3 && m.Message.HabitId == habit.Id);
    }

    [Fact]
    public async Task EvaluateMilestonesAsync_NoStreak_SendsNothing()
    {
        using var scope = _factory.Services.CreateScope();
        var habitService = scope.ServiceProvider.GetRequiredService<IHabitService>();
        var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
        var userId = await CreateUserAsync(scope);

        await habitService.CreateAsync(userId, new CreateHabitDto("Cold shower", null, DateOnly.FromDateTime(DateTime.UtcNow)));

        _factory.Notifier.SentMessages.Clear();

        await notificationService.EvaluateMilestonesAsync(userId);

        _factory.Notifier.SentMessages.Should().BeEmpty();
    }

    private static async Task<Guid> CreateUserAsync(IServiceScope scope)
    {
        var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var user = new User
        {
            Id = Guid.NewGuid(),
            Provider = "Google",
            ProviderUserId = Guid.NewGuid().ToString(),
            Email = $"{Guid.NewGuid()}@example.com",
            DisplayName = "Test User",
            CreatedAt = DateTime.UtcNow
        };

        await userRepository.AddAsync(user);
        await userRepository.SaveChangesAsync();

        return user.Id;
    }
}
