using LocalOnlyAgentFlow.Models;

namespace LocalOnlyAgentFlow.LLM;

/// <summary>
/// Interface for LLM inference service
/// </summary>
public interface ILLMService
{
    /// <summary>
    /// Initialize the LLM with a model
    /// </summary>
    Task InitializeAsync(LLMConfig config, CancellationToken cancellationToken = default);

    /// <summary>
    /// Generate text completion from a prompt
    /// </summary>
    Task<CompletionResponse> CompleteAsync(CompletionRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Generate chat completion from conversation history
    /// </summary>
    Task<ChatResponse> ChatAsync(ChatRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if the service is initialized
    /// </summary>
    bool IsInitialized { get; }

    /// <summary>
    /// Dispose resources
    /// </summary>
    void Dispose();
}
