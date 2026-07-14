namespace HabitTracker.Application.Interfaces;

public interface IStreakService
{
    int GetCurrentStreak(IEnumerable<DateOnly> checkInDates, DateOnly today);
    int GetBestStreak(IEnumerable<DateOnly> checkInDates);
}
