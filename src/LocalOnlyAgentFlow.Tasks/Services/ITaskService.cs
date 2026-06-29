using LocalOnlyAgentFlow.Tasks.Models;
using TaskStatus = LocalOnlyAgentFlow.Tasks.Models.TaskStatus;

namespace LocalOnlyAgentFlow.Tasks.Services;

public interface ITaskService
{
    Task<TaskModel?> GetTaskByIdAsync(int id);
    Task<List<TaskModel>> GetAllTasksAsync(bool includeInactive = false);
    Task<List<TaskModel>> GetTasksByStatusAsync(TaskStatus status);
    Task<TaskModel> CreateTaskAsync(CreateTaskRequest request);
    Task<TaskModel> UpdateTaskAsync(int id, UpdateTaskRequest request);
    Task DeleteTaskAsync(int id);
    Task<TaskModel> ExecuteTaskAsync(int id);
    Task<TaskModel> ReplayTaskAsync(int id);
    Task<TaskModel> CancelTaskAsync(int id);
    Task<TaskModel> PauseTaskAsync(int id);
    Task<TaskModel> ResumeTaskAsync(int id);
    Task<List<TaskExecution>> GetTaskExecutionsAsync(int taskId, int limit = 10);

    Task<TaskTemplate?> GetTemplateByIdAsync(int id);
    Task<List<TaskTemplate>> GetAllTemplatesAsync(bool includeInactive = false);
    Task<TaskTemplate> CreateTemplateAsync(CreateTemplateRequest request);
    Task<TaskTemplate> UpdateTemplateAsync(int id, UpdateTemplateRequest request);
    Task DeleteTemplateAsync(int id);
}

public record CreateTaskRequest(
    string Name,
    string? Description,
    TaskType Type,
    string RawData,
    string? ModelId,
    int? TemplateId,
    DateTime? ScheduledAt,
    RecurrenceRequest? Recurrence
);

public record UpdateTaskRequest(
    string? Name,
    string? Description,
    TaskStatus? Status,
    string? RawData,
    string? ModelId,
    DateTime? ScheduledAt,
    bool? IsActive
);

public record RecurrenceRequest(
    RecurrenceType Type,
    int? IntervalValue,
    TimeSpan? TimeOfDay,
    int? DayOfWeek,
    int? DayOfMonth,
    DateTime? StartDate,
    DateTime? EndDate,
    int? MaxOccurrences
);

public record CreateTemplateRequest(
    string Name,
    string? Description,
    TaskType Type,
    string TemplateContent,
    bool IsStructured,
    string? Format,
    string? DefaultModelId
);

public record UpdateTemplateRequest(
    string? Name,
    string? Description,
    string? TemplateContent,
    string? DefaultModelId,
    bool? IsActive
);
