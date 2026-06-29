using LocalOnlyAgentFlow.Tasks.Data;
using LocalOnlyAgentFlow.Tasks.Models;
using LocalOnlyAgentFlow.LLM;
using LocalOnlyAgentFlow.Models;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using TaskStatus = LocalOnlyAgentFlow.Tasks.Models.TaskStatus;

namespace LocalOnlyAgentFlow.Tasks.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;
    private readonly IModelRouter _modelRouter;
    private readonly ILogger<TaskService> _logger;

    public TaskService(ITaskRepository repository, IModelRouter modelRouter, ILogger<TaskService> logger)
    {
        _repository = repository;
        _modelRouter = modelRouter;
        _logger = logger;
    }

    public async Task<TaskModel?> GetTaskByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<List<TaskModel>> GetAllTasksAsync(bool includeInactive = false)
    {
        return await _repository.GetAllAsync(includeInactive);
    }

    public async Task<List<TaskModel>> GetTasksByStatusAsync(TaskStatus status)
    {
        return await _repository.GetByStatusAsync(status);
    }

    public async Task<TaskModel> CreateTaskAsync(CreateTaskRequest request)
    {
        RecurrenceSchedule? recurrenceSchedule = null;
        if (request.Recurrence != null)
        {
            recurrenceSchedule = new RecurrenceSchedule
            {
                Type = request.Recurrence.Type,
                IntervalValue = request.Recurrence.IntervalValue,
                TimeOfDay = request.Recurrence.TimeOfDay,
                DayOfWeek = request.Recurrence.DayOfWeek,
                DayOfMonth = request.Recurrence.DayOfMonth,
                StartDate = request.Recurrence.StartDate,
                EndDate = request.Recurrence.EndDate,
                MaxOccurrences = request.Recurrence.MaxOccurrences,
                IsActive = true
            };
            recurrenceSchedule = await _repository.CreateRecurrenceScheduleAsync(recurrenceSchedule);
        }

        var task = new TaskModel
        {
            Name = request.Name,
            Description = request.Description,
            Type = request.Type,
            Status = request.ScheduledAt.HasValue || recurrenceSchedule != null
                ? TaskStatus.Scheduled
                : TaskStatus.Pending,
            RawData = request.RawData,
            ModelId = request.ModelId,
            TemplateId = request.TemplateId,
            ScheduledAt = request.ScheduledAt,
            RecurrenceScheduleId = recurrenceSchedule?.Id,
            IsActive = true
        };

        task.PreprocessedData = await PreprocessTaskDataAsync(task);

        return await _repository.CreateAsync(task);
    }

    public async Task<TaskModel> UpdateTaskAsync(int id, UpdateTaskRequest request)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task == null)
        {
            throw new InvalidOperationException($"Task with id {id} not found");
        }

        if (request.Name != null) task.Name = request.Name;
        if (request.Description != null) task.Description = request.Description;
        if (request.Status.HasValue) task.Status = request.Status.Value;
        if (request.RawData != null)
        {
            task.RawData = request.RawData;
            task.PreprocessedData = await PreprocessTaskDataAsync(task);
        }
        if (request.ModelId != null) task.ModelId = request.ModelId;
        if (request.ScheduledAt.HasValue) task.ScheduledAt = request.ScheduledAt;
        if (request.IsActive.HasValue) task.IsActive = request.IsActive.Value;

        return await _repository.UpdateAsync(task);
    }

    public async Task DeleteTaskAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }

    public async Task<TaskModel> ExecuteTaskAsync(int id)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task == null)
        {
            throw new InvalidOperationException($"Task with id {id} not found");
        }

        if (string.IsNullOrEmpty(task.ModelId))
        {
            throw new InvalidOperationException("Task must have a model assigned");
        }

        var execution = new TaskExecution
        {
            TaskId = task.Id,
            StartedAt = DateTime.UtcNow,
            Status = TaskStatus.Running,
            ModelId = task.ModelId,
            InputData = task.PreprocessedData ?? task.RawData
        };

        execution = await _repository.CreateExecutionAsync(execution);

        task.Status = TaskStatus.Running;
        task.LastExecutedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(task);

        try
        {
            var startTime = DateTime.UtcNow;
            ChatResponse? response = null;

            switch (task.Type)
            {
                case TaskType.LLMChat:
                    response = await ExecuteLLMChatTaskAsync(task);
                    break;
                case TaskType.LLMCompletion:
                    response = await ExecuteLLMCompletionTaskAsync(task);
                    break;
                default:
                    throw new NotImplementedException($"Task type {task.Type} is not implemented");
            }

            var duration = (DateTime.UtcNow - startTime).TotalMilliseconds;

            execution.CompletedAt = DateTime.UtcNow;
            execution.Status = TaskStatus.Completed;
            execution.Result = response?.Message?.Content;
            execution.OutputData = JsonSerializer.Serialize(response);
            execution.TokensGenerated = response?.TokensGenerated;
            execution.DurationMs = (long)duration;

            task.Status = TaskStatus.Completed;
            task.CompletedAt = DateTime.UtcNow;
            task.ExecutionCount++;
            task.LastError = null;

            if (task.RecurrenceScheduleId.HasValue)
            {
                var schedule = await _repository.GetRecurrenceScheduleByIdAsync(task.RecurrenceScheduleId.Value);
                if (schedule != null)
                {
                    schedule.OccurrenceCount++;
                    await _repository.UpdateRecurrenceScheduleAsync(schedule);

                    task.ScheduledAt = CalculateNextScheduledTime(schedule);
                    task.Status = TaskStatus.Scheduled;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing task {TaskId}", id);

            execution.CompletedAt = DateTime.UtcNow;
            execution.Status = TaskStatus.Failed;
            execution.Error = ex.Message;

            task.Status = TaskStatus.Failed;
            task.LastError = ex.Message;
        }

        await _repository.UpdateExecutionAsync(execution);
        await _repository.UpdateAsync(task);

        return task;
    }

    public async Task<TaskModel> ReplayTaskAsync(int id)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task == null)
        {
            throw new InvalidOperationException($"Task with id {id} not found");
        }

        task.Status = TaskStatus.Pending;
        task.CompletedAt = null;
        task.LastError = null;
        await _repository.UpdateAsync(task);

        return await ExecuteTaskAsync(id);
    }

    public async Task<TaskModel> CancelTaskAsync(int id)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task == null)
        {
            throw new InvalidOperationException($"Task with id {id} not found");
        }

        task.Status = TaskStatus.Cancelled;
        return await _repository.UpdateAsync(task);
    }

    public async Task<TaskModel> PauseTaskAsync(int id)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task == null)
        {
            throw new InvalidOperationException($"Task with id {id} not found");
        }

        task.Status = TaskStatus.Paused;
        return await _repository.UpdateAsync(task);
    }

    public async Task<TaskModel> ResumeTaskAsync(int id)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task == null)
        {
            throw new InvalidOperationException($"Task with id {id} not found");
        }

        task.Status = task.ScheduledAt.HasValue || task.RecurrenceScheduleId.HasValue
            ? TaskStatus.Scheduled
            : TaskStatus.Pending;
        return await _repository.UpdateAsync(task);
    }

    public async Task<List<TaskExecution>> GetTaskExecutionsAsync(int taskId, int limit = 10)
    {
        return await _repository.GetExecutionsForTaskAsync(taskId, limit);
    }

    public async Task<TaskTemplate?> GetTemplateByIdAsync(int id)
    {
        return await _repository.GetTemplateByIdAsync(id);
    }

    public async Task<List<TaskTemplate>> GetAllTemplatesAsync(bool includeInactive = false)
    {
        return await _repository.GetAllTemplatesAsync(includeInactive);
    }

    public async Task<TaskTemplate> CreateTemplateAsync(CreateTemplateRequest request)
    {
        var template = new TaskTemplate
        {
            Name = request.Name,
            Description = request.Description,
            Type = request.Type,
            TemplateContent = request.TemplateContent,
            IsStructured = request.IsStructured,
            Format = request.Format,
            DefaultModelId = request.DefaultModelId,
            IsActive = true
        };

        return await _repository.CreateTemplateAsync(template);
    }

    public async Task<TaskTemplate> UpdateTemplateAsync(int id, UpdateTemplateRequest request)
    {
        var template = await _repository.GetTemplateByIdAsync(id);
        if (template == null)
        {
            throw new InvalidOperationException($"Template with id {id} not found");
        }

        if (request.Name != null) template.Name = request.Name;
        if (request.Description != null) template.Description = request.Description;
        if (request.TemplateContent != null) template.TemplateContent = request.TemplateContent;
        if (request.DefaultModelId != null) template.DefaultModelId = request.DefaultModelId;
        if (request.IsActive.HasValue) template.IsActive = request.IsActive.Value;

        return await _repository.UpdateTemplateAsync(template);
    }

    public async Task DeleteTemplateAsync(int id)
    {
        await _repository.DeleteTemplateAsync(id);
    }

    private async Task<string> PreprocessTaskDataAsync(TaskModel task)
    {
        if (task.TemplateId.HasValue)
        {
            var template = await _repository.GetTemplateByIdAsync(task.TemplateId.Value);
            if (template != null)
            {
                return template.TemplateContent.Replace("{{input}}", task.RawData);
            }
        }

        return task.RawData;
    }

    private async Task<ChatResponse> ExecuteLLMChatTaskAsync(TaskModel task)
    {
        var inputData = task.PreprocessedData ?? task.RawData;

        var chatRequest = new ChatRequest
        {
            ModelId = task.ModelId!,
            Messages = new List<ChatMessage>
            {
                new ChatMessage { Role = "user", Content = inputData }
            },
            MaxTokens = 512,
            Temperature = 0.7f
        };

        return await _modelRouter.ChatAsync(task.ModelId!, chatRequest);
    }

    private async Task<ChatResponse> ExecuteLLMCompletionTaskAsync(TaskModel task)
    {
        return await ExecuteLLMChatTaskAsync(task);
    }

    private DateTime? CalculateNextScheduledTime(RecurrenceSchedule schedule)
    {
        if (!schedule.IsActive)
        {
            return null;
        }

        if (schedule.MaxOccurrences.HasValue && schedule.OccurrenceCount >= schedule.MaxOccurrences.Value)
        {
            return null;
        }

        var now = DateTime.UtcNow;
        var nextTime = now;

        switch (schedule.Type)
        {
            case RecurrenceType.Hourly:
                nextTime = now.AddHours(schedule.IntervalValue ?? 1);
                break;

            case RecurrenceType.Daily:
                nextTime = now.AddDays(schedule.IntervalValue ?? 1);
                if (schedule.TimeOfDay.HasValue)
                {
                    nextTime = nextTime.Date.Add(schedule.TimeOfDay.Value);
                }
                break;

            case RecurrenceType.Weekly:
                nextTime = now.AddDays(7 * (schedule.IntervalValue ?? 1));
                if (schedule.DayOfWeek.HasValue)
                {
                    while ((int)nextTime.DayOfWeek != schedule.DayOfWeek.Value)
                    {
                        nextTime = nextTime.AddDays(1);
                    }
                }
                if (schedule.TimeOfDay.HasValue)
                {
                    nextTime = nextTime.Date.Add(schedule.TimeOfDay.Value);
                }
                break;

            case RecurrenceType.Monthly:
                nextTime = now.AddMonths(schedule.IntervalValue ?? 1);
                if (schedule.DayOfMonth.HasValue)
                {
                    var targetDay = Math.Min(schedule.DayOfMonth.Value, DateTime.DaysInMonth(nextTime.Year, nextTime.Month));
                    nextTime = new DateTime(nextTime.Year, nextTime.Month, targetDay);
                }
                if (schedule.TimeOfDay.HasValue)
                {
                    nextTime = nextTime.Date.Add(schedule.TimeOfDay.Value);
                }
                break;
        }

        if (schedule.EndDate.HasValue && nextTime > schedule.EndDate.Value)
        {
            return null;
        }

        return nextTime;
    }
}
