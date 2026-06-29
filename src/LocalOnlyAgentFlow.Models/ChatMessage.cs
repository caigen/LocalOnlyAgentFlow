namespace LocalOnlyAgentFlow.Models;

/// <summary>
/// A message in a chat conversation
/// </summary>
public class ChatMessage
{
    /// <summary>
    /// Role of the message sender (system, user, assistant)
    /// </summary>
    public string Role { get; set; } = string.Empty;

    /// <summary>
    /// Content of the message
    /// </summary>
    public string Content { get; set; } = string.Empty;
}

/// <summary>
/// Request for chat completion
/// </summary>
public class ChatRequest
{
    /// <summary>
    /// Model ID to use for chat completion (required for model router)
    /// </summary>
    public string ModelId { get; set; } = string.Empty;

    /// <summary>
    /// List of messages in the conversation
    /// </summary>
    public List<ChatMessage> Messages { get; set; } = new();

    /// <summary>
    /// Maximum number of tokens to generate
    /// </summary>
    public int MaxTokens { get; set; } = 256;

    /// <summary>
    /// Temperature for sampling (0.0 to 2.0)
    /// </summary>
    public float Temperature { get; set; } = 0.7f;

    /// <summary>
    /// Top-p sampling parameter
    /// </summary>
    public float TopP { get; set; } = 0.9f;

    /// <summary>
    /// Stop sequences (optional)
    /// </summary>
    public List<string> Stop { get; set; } = new();
}

/// <summary>
/// Response from chat completion
/// </summary>
public class ChatResponse
{
    /// <summary>
    /// The assistant's message
    /// </summary>
    public ChatMessage Message { get; set; } = new();

    /// <summary>
    /// Number of tokens generated
    /// </summary>
    public int TokensGenerated { get; set; }

    /// <summary>
    /// Whether the generation was stopped by hitting max tokens
    /// </summary>
    public bool FinishedByMaxTokens { get; set; }

    /// <summary>
    /// Time taken for generation in milliseconds
    /// </summary>
    public long GenerationTimeMs { get; set; }
}
