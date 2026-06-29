using Microsoft.EntityFrameworkCore;
using LocalOnlyAgentFlow.Tasks.Models;

namespace LocalOnlyAgentFlow.Tasks.Data;

public class TaskDbContext : DbContext
{
    public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options)
    {
    }

    public DbSet<TaskModel> Tasks { get; set; }
    public DbSet<TaskTemplate> TaskTemplates { get; set; }
    public DbSet<TaskExecution> TaskExecutions { get; set; }
    public DbSet<RecurrenceSchedule> RecurrenceSchedules { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TaskModel>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.ScheduledAt);
            entity.HasIndex(e => e.CreatedAt);
            entity.HasIndex(e => e.IsActive);

            entity.HasOne(e => e.Template)
                .WithMany(t => t.Tasks)
                .HasForeignKey(e => e.TemplateId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.RecurrenceSchedule)
                .WithMany(r => r.Tasks)
                .HasForeignKey(e => e.RecurrenceScheduleId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(e => e.Executions)
                .WithOne(ex => ex.Task)
                .HasForeignKey(ex => ex.TaskId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TaskTemplate>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Type);
            entity.HasIndex(e => e.IsActive);
        });

        modelBuilder.Entity<TaskExecution>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.TaskId);
            entity.HasIndex(e => e.StartedAt);
            entity.HasIndex(e => e.Status);
        });

        modelBuilder.Entity<RecurrenceSchedule>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Type);
            entity.HasIndex(e => e.IsActive);
        });
    }
}
