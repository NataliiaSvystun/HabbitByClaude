using HabitTracker.Application.DTOs;
using HabitTracker.Application.Interfaces;
using HabitTracker.Domain.Entities;
using HabitTracker.Domain.Enums;
using HabitTracker.Domain.Rules;

namespace HabitTracker.Application.Services;

public class NotificationService(
    IHabitRepository habitRepository,
    IMilestoneNotificationRepository milestoneRepository,
    IStreakService streakService,
    IRealtimeNotifier realtimeNotifier) : INotificationService
{
    public async Task EvaluateMilestonesAsync(Guid userId, CancellationToken ct = default)
    {
        var habits = await habitRepository.GetActiveByUserAsync(userId, ct);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        foreach (var habit in habits.Where(h => h.Status == HabitStatus.Active))
        {
            var currentStreak = streakService.GetCurrentStreak(habit.CheckIns.Select(c => c.Date), today);

            foreach (var milestone in Milestones.Days)
            {
                if (currentStreak < milestone)
                {
                    continue;
                }

                if (await milestoneRepository.ExistsAsync(habit.Id, milestone, ct))
                {
                    continue;
                }

                await milestoneRepository.AddAsync(new MilestoneNotification
                {
                    HabitId = habit.Id,
                    MilestoneDays = milestone,
                    SentAt = DateTime.UtcNow
                }, ct);
                await milestoneRepository.SaveChangesAsync(ct);

                var message = new MilestoneMessageDto(
                    habit.Id,
                    habit.Name,
                    milestone,
                    $"Congratulations! {milestone} day streak achieved.");

                await realtimeNotifier.SendMilestoneAsync(userId, message, ct);
            }
        }
    }
}
