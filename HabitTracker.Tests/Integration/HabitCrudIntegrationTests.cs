using FluentAssertions;
using HabitTracker.Application.DTOs;
using HabitTracker.Application.Exceptions;
using HabitTracker.Application.Interfaces;
using HabitTracker.Domain.Entities;
using HabitTracker.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace HabitTracker.Tests.Integration;

public class HabitCrudIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public HabitCrudIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CreateUpdateDelete_FullLifecycle_WorksAgainstRealDatabase()
    {
        using var scope = _factory.Services.CreateScope();
        var habitService = scope.ServiceProvider.GetRequiredService<IHabitService>();
        var userId = await CreateUserAsync(scope);

        var created = await habitService.CreateAsync(userId, new CreateHabitDto("Read", "20 minutes daily", DateOnly.FromDateTime(DateTime.UtcNow)));
        created.Status.Should().Be(HabitStatus.Active);

        var updated = await habitService.UpdateAsync(userId, created.Id, new UpdateHabitDto("Read books", "30 minutes daily"));
        updated.Name.Should().Be("Read books");

        var paused = await habitService.ChangeStatusAsync(userId, created.Id, HabitStatus.Paused);
        paused.Status.Should().Be(HabitStatus.Paused);

        await habitService.DeleteAsync(userId, created.Id);

        var act = () => habitService.GetByIdAsync(userId, created.Id);
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetByIdAsync_AnotherUsersHabit_ThrowsForbidden_PreventingCrossUserAccess()
    {
        using var scope = _factory.Services.CreateScope();
        var habitService = scope.ServiceProvider.GetRequiredService<IHabitService>();
        var ownerId = await CreateUserAsync(scope);
        var intruderId = await CreateUserAsync(scope);

        var habit = await habitService.CreateAsync(ownerId, new CreateHabitDto("Journal", null, DateOnly.FromDateTime(DateTime.UtcNow)));

        var act = () => habitService.GetByIdAsync(intruderId, habit.Id);

        await act.Should().ThrowAsync<ForbiddenException>();
    }

    [Fact]
    public async Task SearchAsync_FiltersByStatusAndText()
    {
        using var scope = _factory.Services.CreateScope();
        var habitService = scope.ServiceProvider.GetRequiredService<IHabitService>();
        var userId = await CreateUserAsync(scope);

        var habit = await habitService.CreateAsync(userId, new CreateHabitDto("Morning yoga", "Stretch routine", DateOnly.FromDateTime(DateTime.UtcNow)));
        await habitService.CreateAsync(userId, new CreateHabitDto("Evening walk", null, DateOnly.FromDateTime(DateTime.UtcNow)));
        await habitService.ChangeStatusAsync(userId, habit.Id, HabitStatus.Archived);

        var archivedResults = await habitService.SearchAsync(userId, new HabitSearchFilter(null, HabitStatus.Archived, null));
        archivedResults.Items.Should().ContainSingle(h => h.Id == habit.Id);

        var textResults = await habitService.SearchAsync(userId, new HabitSearchFilter("yoga", null, null));
        textResults.Items.Should().ContainSingle(h => h.Name == "Morning yoga");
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
