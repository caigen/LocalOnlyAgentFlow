using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace LocalOnlyAgentFlow.ModelData;

/// <summary>
/// Service for managing LLM models
/// </summary>
public class ModelService : IModelService
{
    private readonly string _modelsDirectory;
    private readonly ILogger<ModelService>? _logger;
    private readonly HttpClient _httpClient;
    private readonly ConcurrentDictionary<string, ModelDownloadStatus> _downloadStatuses = new();

    public ModelService(string modelsDirectory, ILogger<ModelService>? logger = null, HttpClient? httpClient = null)
    {
        _modelsDirectory = modelsDirectory;
        _logger = logger;
        _httpClient = httpClient ?? new HttpClient();

        // Ensure models directory exists
        Directory.CreateDirectory(_modelsDirectory);

        // Initialize download statuses
        _ = Task.Run(RefreshModelStatesAsync);
    }

    public List<ModelInfo> GetAvailableModels()
    {
        var models = ModelRegistry.AvailableModels.Select(m => CloneWithStatus(m)).ToList();
        return models;
    }

    public ModelInfo? GetModel(string modelId)
    {
        var model = ModelRegistry.GetModelById(modelId);
        return model != null ? CloneWithStatus(model) : null;
    }

    public List<ModelInfo> GetBuiltInModels()
    {
        return ModelRegistry.GetBuiltInModels().Select(m => CloneWithStatus(m)).ToList();
    }

    public bool IsModelDownloaded(string modelId)
    {
        var model = ModelRegistry.GetModelById(modelId);
        if (model == null) return false;

        var localPath = GetModelPath(modelId);
        return !string.IsNullOrEmpty(localPath) && File.Exists(localPath);
    }

    public string? GetModelPath(string modelId)
    {
        var model = ModelRegistry.GetModelById(modelId);
        if (model == null) return null;

        // Check if there's a bundled/local path set in the registry
        if (!string.IsNullOrEmpty(model.LocalPath))
        {
            // Try as absolute path first
            if (File.Exists(model.LocalPath))
            {
                return model.LocalPath;
            }

            // Try relative to current directory (for bundled models)
            var bundledPath = Path.Combine(Directory.GetCurrentDirectory(), model.LocalPath);
            if (File.Exists(bundledPath))
            {
                return bundledPath;
            }

            // Try relative to application directory
            var appPath = Path.Combine(AppContext.BaseDirectory, model.LocalPath);
            if (File.Exists(appPath))
            {
                return appPath;
            }
        }

        // Check in models directory (downloaded models)
        if (!string.IsNullOrEmpty(model.DownloadUrl))
        {
            var fileName = Path.GetFileName(new Uri(model.DownloadUrl).LocalPath);
            var localPath = Path.Combine(_modelsDirectory, fileName);

            if (File.Exists(localPath))
            {
                return localPath;
            }
        }

        // Try alternative naming in models directory
        var alternativePath = Path.Combine(_modelsDirectory, $"{modelId}.gguf");
        if (File.Exists(alternativePath))
        {
            return alternativePath;
        }

        return null;
    }

    public async Task<bool> DownloadModelAsync(string modelId, IProgress<double>? progress = null, CancellationToken cancellationToken = default)
    {
        var model = ModelRegistry.GetModelById(modelId);
        if (model == null)
        {
            _logger?.LogError("Model not found: {ModelId}", modelId);
            return false;
        }

        if (string.IsNullOrEmpty(model.DownloadUrl))
        {
            _logger?.LogError("Model {ModelId} does not have a download URL", modelId);
            return false;
        }

        if (IsModelDownloaded(modelId))
        {
            _logger?.LogInformation("Model {ModelId} is already downloaded", modelId);
            return true;
        }

        var fileName = Path.GetFileName(new Uri(model.DownloadUrl).LocalPath);
        var localPath = Path.Combine(_modelsDirectory, fileName);

        // Initialize download status
        var status = new ModelDownloadStatus
        {
            IsDownloading = true,
            TotalBytes = model.SizeBytes
        };
        _downloadStatuses[modelId] = status;

        try
        {
            _logger?.LogInformation("Downloading model {ModelId} from {Url}", modelId, model.DownloadUrl);

            using var response = await _httpClient.GetAsync(model.DownloadUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            response.EnsureSuccessStatusCode();

            var totalBytes = response.Content.Headers.ContentLength ?? model.SizeBytes;
            status.TotalBytes = totalBytes;

            using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var fileStream = new FileStream(localPath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true);

            var buffer = new byte[8192];
            long totalBytesRead = 0;
            int bytesRead;

            while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken)) > 0)
            {
                await fileStream.WriteAsync(buffer, 0, bytesRead, cancellationToken);
                totalBytesRead += bytesRead;

                status.BytesDownloaded = totalBytesRead;
                status.ProgressPercentage = totalBytes > 0 ? (double)totalBytesRead / totalBytes * 100 : 0;

                progress?.Report(status.ProgressPercentage);
            }

            status.IsDownloading = false;
            status.IsDownloaded = true;
            status.ProgressPercentage = 100;

            _logger?.LogInformation("Successfully downloaded model {ModelId} to {Path}", modelId, localPath);
            return true;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Failed to download model {ModelId}", modelId);
            status.IsDownloading = false;
            status.Error = ex.Message;

            // Clean up partial download
            if (File.Exists(localPath))
            {
                try
                {
                    File.Delete(localPath);
                }
                catch
                {
                    // Ignore cleanup errors
                }
            }

            return false;
        }
    }

    public async Task<bool> DeleteModelAsync(string modelId)
    {
        var localPath = GetModelPath(modelId);
        if (string.IsNullOrEmpty(localPath) || !File.Exists(localPath))
        {
            _logger?.LogWarning("Model {ModelId} is not downloaded", modelId);
            return false;
        }

        try
        {
            await Task.Run(() => File.Delete(localPath));
            _logger?.LogInformation("Deleted model {ModelId} from {Path}", modelId, localPath);

            // Update status
            if (_downloadStatuses.TryGetValue(modelId, out var status))
            {
                status.IsDownloaded = false;
                status.ProgressPercentage = 0;
                status.BytesDownloaded = 0;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Failed to delete model {ModelId}", modelId);
            return false;
        }
    }

    public ModelDownloadStatus GetDownloadStatus(string modelId)
    {
        if (_downloadStatuses.TryGetValue(modelId, out var status))
        {
            return status;
        }

        return new ModelDownloadStatus
        {
            IsDownloaded = IsModelDownloaded(modelId)
        };
    }

    public async Task RefreshModelStatesAsync()
    {
        await Task.Run(() =>
        {
            foreach (var model in ModelRegistry.AvailableModels)
            {
                var isDownloaded = IsModelDownloaded(model.Id);
                if (!_downloadStatuses.ContainsKey(model.Id))
                {
                    _downloadStatuses[model.Id] = new ModelDownloadStatus
                    {
                        IsDownloaded = isDownloaded
                    };
                }
                else
                {
                    _downloadStatuses[model.Id].IsDownloaded = isDownloaded;
                }
            }
        });
    }

    private ModelInfo CloneWithStatus(ModelInfo model)
    {
        var clone = new ModelInfo
        {
            Id = model.Id,
            Name = model.Name,
            Description = model.Description,
            SizeBytes = model.SizeBytes,
            Parameters = model.Parameters,
            Quantization = model.Quantization,
            MinRamGB = model.MinRamGB,
            DownloadUrl = model.DownloadUrl,
            LocalPath = GetModelPath(model.Id),
            IsBuiltIn = model.IsBuiltIn,
            IsDownloaded = IsModelDownloaded(model.Id),
            Family = model.Family,
            License = model.License,
            RecommendedContextSize = model.RecommendedContextSize,
            Tags = new List<string>(model.Tags)
        };

        return clone;
    }
}
