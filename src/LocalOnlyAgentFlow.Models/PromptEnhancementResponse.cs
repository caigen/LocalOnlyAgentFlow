namespace LocalOnlyAgentFlow.Models;

public class PromptEnhancementResponse
{
    public string RawPrompt { get; set; } = string.Empty;

    public string EnhancedPrompt { get; set; } = string.Empty;

    public string ReviewedPrompt { get; set; } = string.Empty;

    public string IdentifiedIntention { get; set; } = string.Empty;

    public string IdentifiedPurpose { get; set; } = string.Empty;

    public string ReviewComments { get; set; } = string.Empty;

    public bool MakesSense { get; set; }

    public bool RefinementNeeded { get; set; }

    public int EnhancementTokens { get; set; }

    public int ReviewTokens { get; set; }

    public long TotalProcessingTimeMs { get; set; }
}
