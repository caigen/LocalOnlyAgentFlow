namespace LocalOnlyAgentFlow.ModelData;

/// <summary>
/// Interface for model management service
/// </summary>
public interface IModelService
{
    /// <summary>
    /// Get all available models
    /// </summary>
    List<ModelInfo> GetAvailableModels();

    /// <summary>
    /// Get a specific model by ID
    /// </summary>
    ModelInfo? GetModel(string modelId);

    /// <summary>
    /// Get all built-in models
    /// </summary>
    List<ModelInfo> GetBuiltInModels();

    /// <summary>
    /// Check if a model is downloaded
    /// </summary>
    bool IsModelDownloaded(string modelId);

    /// <summary>
    /// Get the local path for a model
    /// </summary>
    string? GetModelPath(string modelId);

    /// <summary>
    /// Download a model
    /// </summary>
    Task<bool> DownloadModelAsync(string modelId, IProgress<double>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete a downloaded model
    /// </summary>
    Task<bool> DeleteModelAsync(string modelId);

    /// <summary>
    /// Get download status of a model
    /// </summary>
    ModelDownloadStatus GetDownloadStatus(string modelId);

    /// <summary>
    /// Refresh model states (check which models are downloaded)
    /// </summary>
    Task RefreshModelStatesAsync();
}

/// <summary>
/// Download status for a model
/// </summary>
public class ModelDownloadStatus
{
    public bool IsDownloaded { get; set; }
    public bool IsDownloading { get; set; }
    public double ProgressPercentage { get; set; }
    public long BytesDownloaded { get; set; }
    public long TotalBytes { get; set; }
    public string? Error { get; set; }
}
