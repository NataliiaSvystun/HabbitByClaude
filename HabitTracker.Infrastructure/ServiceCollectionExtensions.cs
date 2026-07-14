using HabitTracker.Application.Interfaces;
using HabitTracker.Infrastructure.Authentication;
using HabitTracker.Infrastructure.Data;
using HabitTracker.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HabitTracker.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default") ?? "Data Source=habittracker.db";
        services.AddDbContext<HabitTrackerDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IHabitRepository, HabitRepository>();
        services.AddScoped<ICheckInRepository, CheckInRepository>();
        services.AddScoped<IMilestoneNotificationRepository, MilestoneNotificationRepository>();
        services.AddScoped<IExternalUserProvisioningService, ExternalUserProvisioningService>();

        return services;
    }
}
