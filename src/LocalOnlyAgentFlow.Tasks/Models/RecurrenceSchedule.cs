using System.ComponentModel.DataAnnotations;

namespace LocalOnlyAgentFlow.Tasks.Models;

public class RecurrenceSchedule
{
    [Key]
    public int Id { get; set; }

    [Required]
    public RecurrenceType Type { get; set; }

    public int? IntervalValue { get; set; }

    public TimeSpan? TimeOfDay { get; set; }

    public int? DayOfWeek { get; set; }

    public int? DayOfMonth { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public int? MaxOccurrences { get; set; }

    public int OccurrenceCount { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<TaskModel> Tasks { get; set; } = new List<TaskModel>();
}
