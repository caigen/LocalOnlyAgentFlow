using System.ComponentModel.DataAnnotations;

namespace LocalOnlyAgentFlow.Tasks.Models;

public class TaskModel
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Required]
    public TaskType Type { get; set; }

    [Required]
    public TaskStatus Status { get; set; }

    public int? TemplateId { get; set; }
    public TaskTemplate? Template { get; set; }

    [Required]
    public string RawData { get; set; } = string.Empty;

    public string? PreprocessedData { get; set; }

    [MaxLength(100)]
    public string? ModelId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ScheduledAt { get; set; }

    public DateTime? LastExecutedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public int? RecurrenceScheduleId { get; set; }
    public RecurrenceSchedule? RecurrenceSchedule { get; set; }

    public string? LastError { get; set; }

    public int ExecutionCount { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<TaskExecution> Executions { get; set; } = new List<TaskExecution>();
}
