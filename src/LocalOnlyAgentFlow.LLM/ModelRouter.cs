using LocalOnlyAgentFlow.Models;
using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace LocalOnlyAgentFlow.LLM;

/// <summary>
/// Manages a pool of LLM service instances, one per loaded model
/// Avoids expensive load/unload cycles by keeping models in memory
/// </summary>
public class ModelRouter : IModelRouter, IDisposable
{
    private readonly ConcurrentDictionary<string, ILLMService> _loadedModels = new();
    private readonly SemaphoreSlim _loadLock = new(1, 1);
    private readonly ILogger<ModelRouter>? _logger;

    public ModelRouter(ILogger<ModelRouter>? logger = null)
    {
        _logger = logger;
    }

    public async Task<bool> LoadModelAsync(string modelId, LLMConfig config, CancellationToken cancellationToken = default)
    {
        // Check if already loaded
        if (_loadedModels.ContainsKey(modelId))
        {
            _logger?.LogInformation("Model {ModelId} is already loaded", modelId);
            return true;
        }

        await _loadLock.WaitAsync(cancellationToken);
        try
        {
            // Double-check after acquiring lock
            if (_loadedModels.ContainsKey(modelId))
            {
                return true;
            }

            _logger?.LogInformation("Loading model {ModelId} into memory", modelId);

            // Create a new LLM service instance for this model
            var llmService = new LLMService();
            await llmService.InitializeAsync(config, cancellationToken);

            // Add to the pool
            if (_loadedModels.TryAdd(modelId, llmService))
            {
                _logger?.LogInformation("Model {ModelId} loaded successfully", modelId);
                return true;
            }
            else
            {
                // Failed to add (race condition?)
                llmService.Dispose();
                _logger?.LogWarning("Failed to add model {ModelId} to pool", modelId);
                return false;
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Failed to load model {ModelId}", modelId);
            return false;
        }
        finally
        {
            _loadLock.Release();
        }
    }

    public async Task<bool> UnloadModelAsync(string modelId)
    {
        if (_loadedModels.TryRemove(modelId, out var llmService))
        {
            await Task.Run(() =>
            {
                llmService.Dispose();
                _logger?.LogInformation("Model {ModelId} unloaded from memory", modelId);
            });
            return true;
        }

        _logger?.LogWarning("Model {ModelId} was not loaded", modelId);
        return false;
    }

    public bool IsModelLoaded(string modelId)
    {
        return _loadedModels.ContainsKey(modelId);
    }

    public async Task<ChatResponse> ChatAsync(string modelId, ChatRequest request, CancellationToken cancellationToken = default)
    {
        if (!_loadedModels.TryGetValue(modelId, out var llmService))
        {
            throw new InvalidOperationException($"Model '{modelId}' is not loaded. Please load it first.");
        }

        if (!llmService.IsInitialized)
        {
            throw new InvalidOperationException($"Model '{modelId}' is loaded but not initialized properly.");
        }

        return await llmService.ChatAsync(request, cancellationToken);
    }

    public List<string> GetLoadedModels()
    {
        return _loadedModels.Keys.ToList();
    }

    public async Task UnloadAllAsync()
    {
        _logger?.LogInformation("Unloading all {Count} models", _loadedModels.Count);

        var tasks = _loadedModels.Keys.Select(modelId => UnloadModelAsync(modelId)).ToList();
        await Task.WhenAll(tasks);

        _logger?.LogInformation("All models unloaded");
    }

    public void Dispose()
    {
        _logger?.LogInformation("Disposing ModelRouter, unloading all models");

        foreach (var kvp in _loadedModels)
        {
            try
            {
                kvp.Value.Dispose();
                _logger?.LogInformation("Disposed model {ModelId}", kvp.Key);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error disposing model {ModelId}", kvp.Key);
            }
        }

        _loadedModels.Clear();
        _loadLock.Dispose();
    }
}
