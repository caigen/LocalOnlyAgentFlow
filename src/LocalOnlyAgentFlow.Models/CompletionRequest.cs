namespace LocalOnlyAgentFlow.Models;

/// <summary>
/// Request for text completion
/// </summary>
public class CompletionRequest
{
    /// <summary>
    /// The prompt text to complete
    /// </summary>
    public string Prompt { get; set; } = string.Empty;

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
