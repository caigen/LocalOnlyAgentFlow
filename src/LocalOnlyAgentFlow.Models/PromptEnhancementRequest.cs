namespace LocalOnlyAgentFlow.Models;

public class PromptEnhancementRequest
{
    public string RawPrompt { get; set; } = string.Empty;

    public int MaxTokens { get; set; } = 2048;

    public float Temperature { get; set; } = 0.7f;

    public float TopP { get; set; } = 0.9f;
}
