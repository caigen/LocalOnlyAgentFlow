namespace LocalOnlyAgentFlow.Tasks.Models;

public enum TaskStatus
{
    Pending,
    Scheduled,
    Running,
    Completed,
    Failed,
    Cancelled,
    Paused
}

public enum TaskType
{
    LLMChat,
    LLMCompletion,
    Custom
}

public enum RecurrenceType
{
    None,
    Hourly,
    Daily,
    Weekly,
    Monthly
}
