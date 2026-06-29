using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using LocalOnlyAgentFlow.Tasks.Services;
using LocalOnlyAgentFlow.Tasks.Models;
using TaskStatus = LocalOnlyAgentFlow.Tasks.Models.TaskStatus;

namespace LocalOnlyAgentFlow.Tasks.Scheduling;

public class TaskSchedulerService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TaskSchedulerService> _logger;
    private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(1);

    public TaskSchedulerService(IServiceProvider serviceProvider, ILogger<TaskSchedulerService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Task Scheduler Service is starting");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessScheduledTasksAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing scheduled tasks");
            }

            await Task.Delay(_checkInterval, stoppingToken);
        }

        _logger.LogInformation("Task Scheduler Service is stopping");
    }

    private async Task ProcessScheduledTasksAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();

        var scheduledTasks = await taskService.GetTasksByStatusAsync(TaskStatus.Scheduled);

        var now = DateTime.UtcNow;
        var tasksToExecute = scheduledTasks
            .Where(t => t.ScheduledAt.HasValue && t.ScheduledAt.Value <= now)
            .ToList();

        _logger.LogInformation("Found {Count} tasks ready to execute", tasksToExecute.Count);

        foreach (var task in tasksToExecute)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                break;
            }

            try
            {
                _logger.LogInformation("Executing scheduled task {TaskId}: {TaskName}", task.Id, task.Name);
                await taskService.ExecuteTaskAsync(task.Id);
                _logger.LogInformation("Successfully executed task {TaskId}", task.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing task {TaskId}: {TaskName}", task.Id, task.Name);
            }
        }
    }
}
