using Microsoft.EntityFrameworkCore;
using LocalOnlyAgentFlow.Tasks.Models;
using TaskStatus = LocalOnlyAgentFlow.Tasks.Models.TaskStatus;

namespace LocalOnlyAgentFlow.Tasks.Data;

public class TaskRepository : ITaskRepository
{
    private readonly TaskDbContext _context;

    public TaskRepository(TaskDbContext context)
    {
        _context = context;
    }

    public async Task<TaskModel?> GetByIdAsync(int id)
    {
        return await _context.Tasks
            .Include(t => t.Template)
            .Include(t => t.RecurrenceSchedule)
            .Include(t => t.Executions.OrderByDescending(e => e.StartedAt).Take(5))
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<List<TaskModel>> GetAllAsync(bool includeInactive = false)
    {
        var query = _context.Tasks
            .Include(t => t.Template)
            .Include(t => t.RecurrenceSchedule)
            .AsQueryable();

        if (!includeInactive)
        {
            query = query.Where(t => t.IsActive);
        }

        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }

    public async Task<List<TaskModel>> GetByStatusAsync(TaskStatus status)
    {
        return await _context.Tasks
            .Include(t => t.Template)
            .Include(t => t.RecurrenceSchedule)
            .Where(t => t.Status == status && t.IsActive)
            .OrderBy(t => t.ScheduledAt ?? t.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<TaskModel>> GetScheduledTasksAsync(DateTime? beforeTime = null)
    {
        var time = beforeTime ?? DateTime.UtcNow;
        return await _context.Tasks
            .Include(t => t.Template)
            .Include(t => t.RecurrenceSchedule)
            .Where(t => t.Status == TaskStatus.Scheduled
                && t.IsActive
                && t.ScheduledAt.HasValue
                && t.ScheduledAt.Value <= time)
            .OrderBy(t => t.ScheduledAt)
            .ToListAsync();
    }

    public async Task<List<TaskModel>> GetRecurringTasksAsync()
    {
        return await _context.Tasks
            .Include(t => t.Template)
            .Include(t => t.RecurrenceSchedule)
            .Where(t => t.RecurrenceScheduleId.HasValue
                && t.IsActive
                && t.RecurrenceSchedule!.IsActive)
            .ToListAsync();
    }

    public async Task<TaskModel> CreateAsync(TaskModel task)
    {
        task.CreatedAt = DateTime.UtcNow;
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<TaskModel> UpdateAsync(TaskModel task)
    {
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task DeleteAsync(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task != null)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<TaskTemplate?> GetTemplateByIdAsync(int id)
    {
        return await _context.TaskTemplates.FindAsync(id);
    }

    public async Task<List<TaskTemplate>> GetAllTemplatesAsync(bool includeInactive = false)
    {
        var query = _context.TaskTemplates.AsQueryable();

        if (!includeInactive)
        {
            query = query.Where(t => t.IsActive);
        }

        return await query.OrderBy(t => t.Name).ToListAsync();
    }

    public async Task<TaskTemplate> CreateTemplateAsync(TaskTemplate template)
    {
        template.CreatedAt = DateTime.UtcNow;
        _context.TaskTemplates.Add(template);
        await _context.SaveChangesAsync();
        return template;
    }

    public async Task<TaskTemplate> UpdateTemplateAsync(TaskTemplate template)
    {
        template.UpdatedAt = DateTime.UtcNow;
        _context.TaskTemplates.Update(template);
        await _context.SaveChangesAsync();
        return template;
    }

    public async Task DeleteTemplateAsync(int id)
    {
        var template = await _context.TaskTemplates.FindAsync(id);
        if (template != null)
        {
            _context.TaskTemplates.Remove(template);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<TaskExecution> CreateExecutionAsync(TaskExecution execution)
    {
        _context.TaskExecutions.Add(execution);
        await _context.SaveChangesAsync();
        return execution;
    }

    public async Task<TaskExecution> UpdateExecutionAsync(TaskExecution execution)
    {
        _context.TaskExecutions.Update(execution);
        await _context.SaveChangesAsync();
        return execution;
    }

    public async Task<List<TaskExecution>> GetExecutionsForTaskAsync(int taskId, int limit = 10)
    {
        return await _context.TaskExecutions
            .Where(e => e.TaskId == taskId)
            .OrderByDescending(e => e.StartedAt)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<RecurrenceSchedule?> GetRecurrenceScheduleByIdAsync(int id)
    {
        return await _context.RecurrenceSchedules.FindAsync(id);
    }

    public async Task<RecurrenceSchedule> CreateRecurrenceScheduleAsync(RecurrenceSchedule schedule)
    {
        _context.RecurrenceSchedules.Add(schedule);
        await _context.SaveChangesAsync();
        return schedule;
    }

    public async Task<RecurrenceSchedule> UpdateRecurrenceScheduleAsync(RecurrenceSchedule schedule)
    {
        _context.RecurrenceSchedules.Update(schedule);
        await _context.SaveChangesAsync();
        return schedule;
    }

    public async Task DeleteRecurrenceScheduleAsync(int id)
    {
        var schedule = await _context.RecurrenceSchedules.FindAsync(id);
        if (schedule != null)
        {
            _context.RecurrenceSchedules.Remove(schedule);
            await _context.SaveChangesAsync();
        }
    }
}
