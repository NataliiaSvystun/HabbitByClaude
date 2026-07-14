using HabitTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HabitTracker.Infrastructure.Data.Configurations;

public class HabitConfiguration : IEntityTypeConfiguration<Habit>
{
    public void Configure(EntityTypeBuilder<Habit> builder)
    {
        builder.HasKey(h => h.Id);

        builder.Property(h => h.Name).IsRequired().HasMaxLength(200);
        builder.Property(h => h.Description).HasMaxLength(1000);
        builder.Property(h => h.Status).HasConversion<int>();

        builder.HasIndex(h => h.UserId);

        builder.HasMany(h => h.CheckIns)
            .WithOne(c => c.Habit)
            .HasForeignKey(c => c.HabitId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(h => h.MilestoneNotifications)
            .WithOne(m => m.Habit)
            .HasForeignKey(m => m.HabitId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
