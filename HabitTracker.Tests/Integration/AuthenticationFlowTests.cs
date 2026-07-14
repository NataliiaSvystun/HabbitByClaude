using FluentAssertions;
using HabitTracker.Application.Interfaces;
using HabitTracker.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace HabitTracker.Tests.Integration;

public class AuthenticationFlowTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public AuthenticationFlowTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task UnauthenticatedRequest_ToDashboard_RedirectsToLogin()
    {
        var client = _factory.CreateClient(new() { AllowAutoRedirect = false });

        var response = await client.GetAsync("/Dashboard");

        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Redirect);
        response.Headers.Location!.ToString().Should().Contain("/Account/Login");
    }

    [Fact]
    public async Task AuthenticatedRequest_ToDashboard_ReturnsSuccess()
    {
        var user = await CreateLocalUserAsync();
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.UserIdHeader, user.Id.ToString());

        var response = await client.GetAsync("/Dashboard");

        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task LoginPage_IsAccessibleWithoutAuthentication()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/Account/Login");

        response.EnsureSuccessStatusCode();
    }

    private async Task<User> CreateLocalUserAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();

        var user = new User
        {
            Id = Guid.NewGuid(),
            Provider = "Google",
            ProviderUserId = Guid.NewGuid().ToString(),
            Email = "test@example.com",
            DisplayName = "Test User",
            CreatedAt = DateTime.UtcNow
        };

        await userRepository.AddAsync(user);
        await userRepository.SaveChangesAsync();

        return user;
    }
}
