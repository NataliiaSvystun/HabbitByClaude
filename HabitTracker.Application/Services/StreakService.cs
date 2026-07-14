using HabitTracker.Application.Interfaces;

namespace HabitTracker.Application.Services;

public class StreakService : IStreakService
{
    public int GetCurrentStreak(IEnumerable<DateOnly> checkInDates, DateOnly today)
    {
        var dates = new HashSet<DateOnly>(checkInDates);

        var streak = 0;
        var cursor = today;
        while (dates.Contains(cursor))
        {
            streak++;
            cursor = cursor.AddDays(-1);
        }

        return streak;
    }

    public int GetBestStreak(IEnumerable<DateOnly> checkInDates)
    {
        var orderedDates = checkInDates.Distinct().OrderBy(d => d).ToList();
        if (orderedDates.Count == 0)
        {
            return 0;
        }

        var best = 1;
        var current = 1;
        for (var i = 1; i < orderedDates.Count; i++)
        {
            if (orderedDates[i] == orderedDates[i - 1].AddDays(1))
            {
                current++;
            }
            else
            {
                current = 1;
            }

            best = Math.Max(best, current);
        }

        return best;
    }
}
