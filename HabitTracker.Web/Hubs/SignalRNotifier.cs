using HabitTracker.Application.DTOs;
using HabitTracker.Application.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace HabitTracker.Web.Hubs;

public class SignalRNotifier(IHubContext<NotificationHub> hubContext) : IRealtimeNotifier
{
    public Task SendMilestoneAsync(Guid userId, MilestoneMessageDto message, CancellationToken ct = default) =>
        hubContext.Clients.Group(userId.ToString()).SendAsync("ReceiveMilestone", message, ct);
}
