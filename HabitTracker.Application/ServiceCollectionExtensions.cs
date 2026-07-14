using HabitTracker.Application.Interfaces;
using HabitTracker.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HabitTracker.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IStreakService, StreakService>();
        services.AddScoped<IHabitService, HabitService>();
        services.AddScoped<ICheckInService, CheckInService>();
        services.AddScoped<INotificationService, NotificationService>();

        return services;
    }
}
