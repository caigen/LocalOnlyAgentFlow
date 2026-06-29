namespace LocalOnlyAgentFlow.Models;

public class PromptEnhancementResult
{
    public string OriginalPrompt { get; set; } = string.Empty;

    public string EnhancedPrompt { get; set; } = string.Empty;

    public string IdentifiedIntention { get; set; } = string.Empty;

    public string IdentifiedPurpose { get; set; } = string.Empty;

    public int TokensGenerated { get; set; }

    public long EnhancementTimeMs { get; set; }
}
