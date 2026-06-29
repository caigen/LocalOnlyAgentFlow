using System.ComponentModel.DataAnnotations;

namespace LocalOnlyAgentFlow.Tasks.Models;

public class TaskTemplate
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
    public string TemplateContent { get; set; } = string.Empty;

    public bool IsStructured { get; set; }

    [MaxLength(50)]
    public string? Format { get; set; }

    public string? DefaultModelId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<TaskModel> Tasks { get; set; } = new List<TaskModel>();
}
