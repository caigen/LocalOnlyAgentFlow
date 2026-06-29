using LocalOnlyAgentFlow.Tasks.Models;
using TaskStatus = LocalOnlyAgentFlow.Tasks.Models.TaskStatus;

namespace LocalOnlyAgentFlow.Tasks.Data;

public interface ITaskRepository
{
    Task<TaskModel?> GetByIdAsync(int id);
    Task<List<TaskModel>> GetAllAsync(bool includeInactive = false);
    Task<List<TaskModel>> GetByStatusAsync(TaskStatus status);
    Task<List<TaskModel>> GetScheduledTasksAsync(DateTime? beforeTime = null);
    Task<List<TaskModel>> GetRecurringTasksAsync();
    Task<TaskModel> CreateAsync(TaskModel task);
    Task<TaskModel> UpdateAsync(TaskModel task);
    Task DeleteAsync(int id);

    Task<TaskTemplate?> GetTemplateByIdAsync(int id);
    Task<List<TaskTemplate>> GetAllTemplatesAsync(bool includeInactive = false);
    Task<TaskTemplate> CreateTemplateAsync(TaskTemplate template);
    Task<TaskTemplate> UpdateTemplateAsync(TaskTemplate template);
    Task DeleteTemplateAsync(int id);

    Task<TaskExecution> CreateExecutionAsync(TaskExecution execution);
    Task<TaskExecution> UpdateExecutionAsync(TaskExecution execution);
    Task<List<TaskExecution>> GetExecutionsForTaskAsync(int taskId, int limit = 10);

    Task<RecurrenceSchedule?> GetRecurrenceScheduleByIdAsync(int id);
    Task<RecurrenceSchedule> CreateRecurrenceScheduleAsync(RecurrenceSchedule schedule);
    Task<RecurrenceSchedule> UpdateRecurrenceScheduleAsync(RecurrenceSchedule schedule);
    Task DeleteRecurrenceScheduleAsync(int id);
}
