using LocalOnlyAgentFlow.Models;

namespace LocalOnlyAgentFlow.LLM;

/// <summary>
/// Routes chat requests to the appropriate loaded model instance
/// Manages a pool of LLM service instances, one per loaded model
/// </summary>
public interface IModelRouter
{
    /// <summary>
    /// Load a model into memory if not already loaded
    /// Returns true if loaded successfully or already loaded
    /// </summary>
    Task<bool> LoadModelAsync(string modelId, LLMConfig config, CancellationToken cancellationToken = default);

    /// <summary>
    /// Unload a model from memory
    /// </summary>
    Task<bool> UnloadModelAsync(string modelId);

    /// <summary>
    /// Check if a model is currently loaded in memory
    /// </summary>
    bool IsModelLoaded(string modelId);

    /// <summary>
    /// Send a chat request to a specific model
    /// </summary>
    Task<ChatResponse> ChatAsync(string modelId, ChatRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get list of currently loaded model IDs
    /// </summary>
    List<string> GetLoadedModels();

    /// <summary>
    /// Unload all models from memory
    /// </summary>
    Task UnloadAllAsync();
}
