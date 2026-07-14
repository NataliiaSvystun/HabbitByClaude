using FluentAssertions;
using HabitTracker.Application.DTOs;
using HabitTracker.Application.Exceptions;
using HabitTracker.Application.Interfaces;
using HabitTracker.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace HabitTracker.Tests.Integration;

public class CheckInWorkflowIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public CheckInWorkflowIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CheckIn_ThenDuplicateCheckIn_SecondAttemptFails()
    {
        using var scope = _factory.Services.CreateScope();
        var habitService = scope.ServiceProvider.GetRequiredService<IHabitService>();
        var checkInService = scope.ServiceProvider.GetRequiredService<ICheckInService>();
        var userId = await CreateUserAsync(scope);

        var habit = await habitService.CreateAsync(userId, new CreateHabitDto("Drink water", null, DateOnly.FromDateTime(DateTime.UtcNow)));

        await checkInService.CheckInAsync(userId, habit.Id);

        var act = () => checkInService.CheckInAsync(userId, habit.Id);
        await act.Should().ThrowAsync<ValidationException>();

        var updated = await habitService.GetByIdAsync(userId, habit.Id);
        updated.CompletedToday.Should().BeTrue();
        updated.CurrentStreak.Should().Be(1);
    }

    [Fact]
    public async Task CheckIn_ThenRemove_HabitNoLongerShowsCompletedToday()
    {
        using var scope = _factory.Services.CreateScope();
        var habitService = scope.ServiceProvider.GetRequiredService<IHabitService>();
        var checkInService = scope.ServiceProvider.GetRequiredService<ICheckInService>();
        var userId = await CreateUserAsync(scope);

        var habit = await habitService.CreateAsync(userId, new CreateHabitDto("Stretch", null, DateOnly.FromDateTime(DateTime.UtcNow)));

        await checkInService.CheckInAsync(userId, habit.Id);
        await checkInService.RemoveCheckInAsync(userId, habit.Id);

        var updated = await habitService.GetByIdAsync(userId, habit.Id);
        updated.CompletedToday.Should().BeFalse();
        updated.CurrentStreak.Should().Be(0);
    }

    private static async Task<Guid> CreateUserAsync(IServiceScope scope)
    {
        var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var user = new User
        {
            Id = Guid.NewGuid(),
            Provider = "GitHub",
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
