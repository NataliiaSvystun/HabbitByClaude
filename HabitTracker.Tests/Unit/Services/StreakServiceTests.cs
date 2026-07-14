using FluentAssertions;
using HabitTracker.Application.Services;

namespace HabitTracker.Tests.Unit.Services;

public class StreakServiceTests
{
    private readonly StreakService _sut = new();
    private static readonly DateOnly Today = new(2026, 7, 10);

    [Fact]
    public void GetCurrentStreak_ConsecutiveDaysEndingToday_ReturnsStreakLength()
    {
        var dates = new[]
        {
            Today,
            Today.AddDays(-1),
            Today.AddDays(-2)
        };

        _sut.GetCurrentStreak(dates, Today).Should().Be(3);
    }

    [Fact]
    public void GetCurrentStreak_GapBeforeToday_StopsAtGap()
    {
        var dates = new[]
        {
            Today,
            Today.AddDays(-1),
            Today.AddDays(-2),
            Today.AddDays(-4) // gap at -3
        };

        _sut.GetCurrentStreak(dates, Today).Should().Be(3);
    }

    [Fact]
    public void GetCurrentStreak_NoCheckInToday_ReturnsZero()
    {
        var dates = new[]
        {
            Today.AddDays(-1),
            Today.AddDays(-2)
        };

        _sut.GetCurrentStreak(dates, Today).Should().Be(0);
    }

    [Fact]
    public void GetCurrentStreak_NoCheckIns_ReturnsZero()
    {
        _sut.GetCurrentStreak([], Today).Should().Be(0);
    }

    [Fact]
    public void GetBestStreak_LongestHistoricalRun_ReturnsMax()
    {
        // 5 consecutive, 3 consecutive, 10 consecutive
        var dates = new List<DateOnly>();
        dates.AddRange(DateRange(new DateOnly(2026, 1, 1), 5));
        dates.AddRange(DateRange(new DateOnly(2026, 2, 1), 3));
        dates.AddRange(DateRange(new DateOnly(2026, 3, 1), 10));

        _sut.GetBestStreak(dates).Should().Be(10);
    }

    [Fact]
    public void GetBestStreak_BrokenStreak_IgnoresGaps()
    {
        var dates = new[]
        {
            new DateOnly(2026, 7, 1),
            new DateOnly(2026, 7, 2),
            new DateOnly(2026, 7, 4), // gap at 7/3
            new DateOnly(2026, 7, 5)
        };

        _sut.GetBestStreak(dates).Should().Be(2);
    }

    [Fact]
    public void GetBestStreak_NoCheckIns_ReturnsZero()
    {
        _sut.GetBestStreak([]).Should().Be(0);
    }

    [Fact]
    public void GetBestStreak_CurrentStreakIsAlsoTheBest_ReturnsCurrentLength()
    {
        var dates = DateRange(Today.AddDays(-4), 5).ToList();

        _sut.GetBestStreak(dates).Should().Be(5);
        _sut.GetCurrentStreak(dates, Today).Should().Be(5);
    }

    private static IEnumerable<DateOnly> DateRange(DateOnly start, int count) =>
        Enumerable.Range(0, count).Select(start.AddDays);
}
