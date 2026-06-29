namespace LocalOnlyAgentFlow.Models;

/// <summary>
/// Response from text completion
/// </summary>
public class CompletionResponse
{
    /// <summary>
    /// The generated text
    /// </summary>
    public string Text { get; set; } = string.Empty;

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
