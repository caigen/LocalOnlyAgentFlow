using System.ComponentModel.DataAnnotations;

namespace LocalOnlyAgentFlow.Tasks.Models;

public class TaskExecution
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int TaskId { get; set; }
    public TaskModel? Task { get; set; }

    [Required]
    public DateTime StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    [Required]
    public TaskStatus Status { get; set; }

    public string? Result { get; set; }

    public string? Error { get; set; }

    public int? TokensGenerated { get; set; }

    public long? DurationMs { get; set; }

    public string? ModelId { get; set; }

    public string? InputData { get; set; }

    public string? OutputData { get; set; }
}
