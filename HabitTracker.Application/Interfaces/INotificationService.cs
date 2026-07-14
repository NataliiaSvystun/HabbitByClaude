namespace HabitTracker.Application.Interfaces;

public interface INotificationService
{
    Task EvaluateMilestonesAsync(Guid userId, CancellationToken ct = default);
}
