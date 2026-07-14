using HabitTracker.Application.DTOs;

namespace HabitTracker.Application.Interfaces;

public interface IRealtimeNotifier
{
    Task SendMilestoneAsync(Guid userId, MilestoneMessageDto message, CancellationToken ct = default);
}
