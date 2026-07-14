using FluentAssertions;
using HabitTracker.Application.DTOs;
using HabitTracker.Application.Exceptions;
using HabitTracker.Application.Interfaces;
using HabitTracker.Application.Services;
using HabitTracker.Domain.Entities;
using HabitTracker.Domain.Enums;
using Moq;

namespace HabitTracker.Tests.Unit.Services;

public class HabitServiceTests
{
    private readonly Mock<IHabitRepository> _habitRepository = new();
    private readonly HabitService _sut;

    public HabitServiceTests()
    {
        _sut = new HabitService(_habitRepository.Object, new StreakService());
    }

    private static Habit MakeHabit(Guid userId, HabitStatus status = HabitStatus.Active) => new()
    {
        Id = Guid.NewGuid(),
        UserId = userId,
        Name = "Meditate",
        Status = status,
        StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };

    [Fact]
    public async Task CreateAsync_BlankName_ThrowsValidationException()
    {
        var act = () => _sut.CreateAsync(Guid.NewGuid(), new CreateHabitDto("  ", null, DateOnly.FromDateTime(DateTime.UtcNow)));

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task CreateAsync_ValidInput_PersistsActiveHabit()
    {
        var userId = Guid.NewGuid();

        var result = await _sut.CreateAsync(userId, new CreateHabitDto("Exercise", "Daily run", DateOnly.FromDateTime(DateTime.UtcNow)));

        result.Name.Should().Be("Exercise");
        result.Status.Should().Be(HabitStatus.Active);
        _habitRepository.Verify(r => r.AddAsync(It.Is<Habit>(h => h.UserId == userId && h.Name == "Exercise"), It.IsAny<CancellationToken>()), Times.Once);
        _habitRepository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_HabitOwnedByAnotherUser_ThrowsForbiddenException()
    {
        var habit = MakeHabit(Guid.NewGuid());
        _habitRepository.Setup(r => r.GetByIdAsync(habit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(habit);

        var act = () => _sut.GetByIdAsync(Guid.NewGuid(), habit.Id);

        await act.Should().ThrowAsync<ForbiddenException>();
    }

    [Fact]
    public async Task GetByIdAsync_HabitDoesNotExist_ThrowsNotFoundException()
    {
        _habitRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Habit?)null);

        var act = () => _sut.GetByIdAsync(Guid.NewGuid(), Guid.NewGuid());

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task UpdateAsync_ArchivedHabit_ThrowsValidationException()
    {
        var userId = Guid.NewGuid();
        var habit = MakeHabit(userId, HabitStatus.Archived);
        _habitRepository.Setup(r => r.GetByIdAsync(habit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(habit);

        var act = () => _sut.UpdateAsync(userId, habit.Id, new UpdateHabitDto("New name", null));

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task UpdateAsync_ActiveHabit_UpdatesNameAndDescription()
    {
        var userId = Guid.NewGuid();
        var habit = MakeHabit(userId);
        _habitRepository.Setup(r => r.GetByIdAsync(habit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(habit);

        var result = await _sut.UpdateAsync(userId, habit.Id, new UpdateHabitDto("Updated", "New description"));

        result.Name.Should().Be("Updated");
        result.Description.Should().Be("New description");
    }

    [Theory]
    [InlineData(HabitStatus.Active, HabitStatus.Paused)]
    [InlineData(HabitStatus.Paused, HabitStatus.Active)]
    [InlineData(HabitStatus.Active, HabitStatus.Archived)]
    public async Task ChangeStatusAsync_ValidTransition_UpdatesStatus(HabitStatus from, HabitStatus to)
    {
        var userId = Guid.NewGuid();
        var habit = MakeHabit(userId, from);
        _habitRepository.Setup(r => r.GetByIdAsync(habit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(habit);

        var result = await _sut.ChangeStatusAsync(userId, habit.Id, to);

        result.Status.Should().Be(to);
        _habitRepository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_HabitOwnedByAnotherUser_ThrowsForbiddenException_AndDoesNotDelete()
    {
        var habit = MakeHabit(Guid.NewGuid());
        _habitRepository.Setup(r => r.GetByIdAsync(habit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(habit);

        var act = () => _sut.DeleteAsync(Guid.NewGuid(), habit.Id);

        await act.Should().ThrowAsync<ForbiddenException>();
        _habitRepository.Verify(r => r.Remove(It.IsAny<Habit>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_Owner_RemovesHabit()
    {
        var userId = Guid.NewGuid();
        var habit = MakeHabit(userId);
        _habitRepository.Setup(r => r.GetByIdAsync(habit.Id, It.IsAny<CancellationToken>())).ReturnsAsync(habit);

        await _sut.DeleteAsync(userId, habit.Id);

        _habitRepository.Verify(r => r.Remove(habit), Times.Once);
        _habitRepository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
