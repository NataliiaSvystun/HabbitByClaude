using FluentAssertions;
using HabitTracker.Application.Exceptions;
using HabitTracker.Application.Interfaces;
using HabitTracker.Application.Services;
using HabitTracker.Domain.Entities;
using HabitTracker.Domain.Enums;
using Moq;

namespace HabitTracker.Tests.Unit.Services;

public class CheckInServiceTests
{
    private readonly Mock<IHabitRepository> _habitRepository = new();
    private readonly Mock<ICheckInRepository> _checkInRepository = new();
    private readonly CheckInService _sut;

    public CheckInServiceTests()
    {
        _sut = new CheckInService(_habitRepository.Object, _checkInRepository.Object);
    }

    private static Habit ActiveHabit(Guid userId) => new()
    {
        Id = Guid.NewGuid(),
        UserId = userId,
        Name = "Read",
        Status = HabitStatus.Active,
        StartDate = DateOnly.FromDateTime(DateTime.UtcNow)
    };

    [Fact]
    public async Task CheckInAsync_HabitNotFound_ThrowsNotFoundException()
    {
        var userId = Guid.NewGuid();
        _habitRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Habit?)null);

        var act = () => _sut.CheckInAsync(userId, Guid.NewGuid());

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CheckInAsync_HabitOwnedByAnotherUser_ThrowsForbiddenException()
    {
        var habit = ActiveHabit(Guid.NewGuid());
        _habitRepository.Setup(r => r.GetByIdAsync(habit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(habit);

        var act = () => _sut.CheckInAsync(Guid.NewGuid(), habit.Id);

        await act.Should().ThrowAsync<ForbiddenException>();
    }

    [Fact]
    public async Task CheckInAsync_HabitPaused_ThrowsValidationException()
    {
        var userId = Guid.NewGuid();
        var habit = ActiveHabit(userId);
        habit.Status = HabitStatus.Paused;
        _habitRepository.Setup(r => r.GetByIdAsync(habit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(habit);

        var act = () => _sut.CheckInAsync(userId, habit.Id);

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task CheckInAsync_AlreadyCheckedInToday_ThrowsValidationException()
    {
        var userId = Guid.NewGuid();
        var habit = ActiveHabit(userId);
        _habitRepository.Setup(r => r.GetByIdAsync(habit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(habit);
        _checkInRepository.Setup(r => r.GetAsync(habit.Id, It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CheckIn { Id = Guid.NewGuid(), HabitId = habit.Id, Date = DateOnly.FromDateTime(DateTime.UtcNow) });

        var act = () => _sut.CheckInAsync(userId, habit.Id);

        await act.Should().ThrowAsync<ValidationException>();
        _checkInRepository.Verify(r => r.AddAsync(It.IsAny<CheckIn>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CheckInAsync_ValidActiveHabitNotYetCheckedIn_AddsCheckInForToday()
    {
        var userId = Guid.NewGuid();
        var habit = ActiveHabit(userId);
        _habitRepository.Setup(r => r.GetByIdAsync(habit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(habit);
        _checkInRepository.Setup(r => r.GetAsync(habit.Id, It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CheckIn?)null);

        await _sut.CheckInAsync(userId, habit.Id);

        _checkInRepository.Verify(r => r.AddAsync(
            It.Is<CheckIn>(c => c.HabitId == habit.Id && c.Date == DateOnly.FromDateTime(DateTime.UtcNow)),
            It.IsAny<CancellationToken>()), Times.Once);
        _checkInRepository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RemoveCheckInAsync_NoCheckInForToday_ThrowsNotFoundException()
    {
        var userId = Guid.NewGuid();
        var habit = ActiveHabit(userId);
        _habitRepository.Setup(r => r.GetByIdAsync(habit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(habit);
        _checkInRepository.Setup(r => r.GetAsync(habit.Id, It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CheckIn?)null);

        var act = () => _sut.RemoveCheckInAsync(userId, habit.Id);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task RemoveCheckInAsync_CheckInExists_RemovesIt()
    {
        var userId = Guid.NewGuid();
        var habit = ActiveHabit(userId);
        var checkIn = new CheckIn { Id = Guid.NewGuid(), HabitId = habit.Id, Date = DateOnly.FromDateTime(DateTime.UtcNow) };
        _habitRepository.Setup(r => r.GetByIdAsync(habit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(habit);
        _checkInRepository.Setup(r => r.GetAsync(habit.Id, It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(checkIn);

        await _sut.RemoveCheckInAsync(userId, habit.Id);

        _checkInRepository.Verify(r => r.Remove(checkIn), Times.Once);
        _checkInRepository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
