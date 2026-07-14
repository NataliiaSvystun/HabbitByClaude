namespace HabitTracker.Application.DTOs;

public record MilestoneMessageDto(Guid HabitId, string HabitName, int Milestone, string Message);
