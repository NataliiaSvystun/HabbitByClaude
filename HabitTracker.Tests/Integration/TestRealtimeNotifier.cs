using System.Collections.Concurrent;
using HabitTracker.Application.DTOs;
using HabitTracker.Application.Interfaces;

namespace HabitTracker.Tests.Integration;

public class TestRealtimeNotifier : IRealtimeNotifier
{
    public ConcurrentBag<(Guid UserId, MilestoneMessageDto Message)> SentMessages { get; } = [];

    public Task SendMilestoneAsync(Guid userId, MilestoneMessageDto message, CancellationToken ct = default)
    {
        SentMessages.Add((userId, message));
        return Task.CompletedTask;
    }
}
