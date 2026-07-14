using HabitTracker.Domain.Enums;

namespace HabitTracker.Domain.Entities;

public class Habit
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly StartDate { get; set; }
    public HabitStatus Status { get; set; } = HabitStatus.Active;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User User { get; set; } = null!;
    public ICollection<CheckIn> CheckIns { get; set; } = new List<CheckIn>();
    public ICollection<MilestoneNotification> MilestoneNotifications { get; set; } = new List<MilestoneNotification>();
}
