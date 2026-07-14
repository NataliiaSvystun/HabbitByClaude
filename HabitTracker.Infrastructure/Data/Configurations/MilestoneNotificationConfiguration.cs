using HabitTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HabitTracker.Infrastructure.Data.Configurations;

public class MilestoneNotificationConfiguration : IEntityTypeConfiguration<MilestoneNotification>
{
    public void Configure(EntityTypeBuilder<MilestoneNotification> builder)
    {
        builder.HasKey(m => m.Id);

        builder.HasIndex(m => new { m.HabitId, m.MilestoneDays }).IsUnique();
    }
}
