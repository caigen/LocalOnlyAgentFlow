namespace LocalOnlyAgentFlow.Models;

/// <summary>
/// Represents the hardware capabilities of the current machine
/// </summary>
public class MachineCapability
{
    /// <summary>
    /// Total system RAM in GB
    /// </summary>
    public int TotalRamGB { get; set; }

    /// <summary>
    /// Available/free RAM in GB
    /// </summary>
    public int AvailableRamGB { get; set; }

    /// <summary>
    /// CPU name/model
    /// </summary>
    public string CpuName { get; set; } = string.Empty;

    /// <summary>
    /// Number of CPU cores
    /// </summary>
    public int CpuCores { get; set; }

    /// <summary>
    /// Number of logical processors (threads)
    /// </summary>
    public int LogicalProcessors { get; set; }

    /// <summary>
    /// Whether a GPU is available
    /// </summary>
    public bool HasGpu { get; set; }

    /// <summary>
    /// GPU name/model (if available)
    /// </summary>
    public string? GpuName { get; set; }

    /// <summary>
    /// GPU VRAM in GB (if available)
    /// </summary>
    public int? GpuVramGB { get; set; }

    /// <summary>
    /// Operating system information
    /// </summary>
    public string OperatingSystem { get; set; } = string.Empty;

    /// <summary>
    /// Platform (Windows, Linux, macOS)
    /// </summary>
    public string Platform { get; set; } = string.Empty;
}

/// <summary>
/// Model compatibility information
/// </summary>
public class ModelCompatibility
{
    /// <summary>
    /// Model ID
    /// </summary>
    public string ModelId { get; set; } = string.Empty;

    /// <summary>
    /// Model name
    /// </summary>
    public string ModelName { get; set; } = string.Empty;

    /// <summary>
    /// Whether the model can run on this machine
    /// </summary>
    public bool CanRun { get; set; }

    /// <summary>
    /// Reason why the model can or cannot run
    /// </summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// Recommended execution method (CPU/GPU)
    /// </summary>
    public string RecommendedExecution { get; set; } = "CPU";

    /// <summary>
    /// Expected performance level (Fast/Medium/Slow)
    /// </summary>
    public string ExpectedPerformance { get; set; } = "Medium";

    /// <summary>
    /// Model size in bytes
    /// </summary>
    public long SizeBytes { get; set; }

    /// <summary>
    /// Minimum RAM required in GB
    /// </summary>
    public int MinRamGB { get; set; }
}
