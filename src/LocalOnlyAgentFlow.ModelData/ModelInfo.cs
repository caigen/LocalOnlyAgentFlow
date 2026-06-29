namespace LocalOnlyAgentFlow.ModelData;

/// <summary>
/// Information about an LLM model
/// </summary>
public class ModelInfo
{
    /// <summary>
    /// Unique identifier for the model
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Display name of the model
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Model description
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Model size in bytes
    /// </summary>
    public long SizeBytes { get; set; }

    /// <summary>
    /// Number of parameters (e.g., "0.5B", "1.1B", "3.8B")
    /// </summary>
    public string Parameters { get; set; } = string.Empty;

    /// <summary>
    /// Quantization level (e.g., "Q4_K_M", "Q5_K_M")
    /// </summary>
    public string Quantization { get; set; } = string.Empty;

    /// <summary>
    /// Recommended minimum RAM in GB
    /// </summary>
    public int MinRamGB { get; set; }

    /// <summary>
    /// Download URL (if downloadable)
    /// </summary>
    public string? DownloadUrl { get; set; }

    /// <summary>
    /// Local file path (if already downloaded or built-in)
    /// </summary>
    public string? LocalPath { get; set; }

    /// <summary>
    /// Whether this is a built-in model
    /// </summary>
    public bool IsBuiltIn { get; set; }

    /// <summary>
    /// Whether the model is currently downloaded
    /// </summary>
    public bool IsDownloaded { get; set; }

    /// <summary>
    /// Model family (e.g., "TinyLlama", "Qwen", "Phi")
    /// </summary>
    public string Family { get; set; } = string.Empty;

    /// <summary>
    /// License information
    /// </summary>
    public string License { get; set; } = string.Empty;

    /// <summary>
    /// Recommended context size
    /// </summary>
    public uint RecommendedContextSize { get; set; } = 2048;

    /// <summary>
    /// Tags for categorization
    /// </summary>
    public List<string> Tags { get; set; } = new();
}
