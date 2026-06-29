namespace LocalOnlyAgentFlow.Models;

public class PromptReviewResult
{
    public string OriginalPrompt { get; set; } = string.Empty;

    public string EnhancedPrompt { get; set; } = string.Empty;

    public string ReviewedPrompt { get; set; } = string.Empty;

    public string ReviewComments { get; set; } = string.Empty;

    public bool MakesSense { get; set; }

    public bool RefinementNeeded { get; set; }

    public int TokensGenerated { get; set; }

    public long ReviewTimeMs { get; set; }
}
