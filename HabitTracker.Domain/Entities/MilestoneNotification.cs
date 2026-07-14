namespace HabitTracker.Domain.Entities;

public class MilestoneNotification
{
    public int Id { get; set; }
    public Guid HabitId { get; set; }
    public int MilestoneDays { get; set; }
    public DateTime SentAt { get; set; }

    public Habit Habit { get; set; } = null!;
}
