namespace LocalOnlyAgentFlow.Models;

public class PromptEnhancementConfig
{
    public string EnhancerModelId { get; set; } = string.Empty;

    public string ReviewerModelId { get; set; } = string.Empty;

    public int MaxTokens { get; set; } = 2048;

    public float Temperature { get; set; } = 0.7f;

    public float TopP { get; set; } = 0.9f;

    public bool EnableReview { get; set; } = true;

    public bool IsValid()
    {
        return !string.IsNullOrWhiteSpace(EnhancerModelId) &&
               (!EnableReview || !string.IsNullOrWhiteSpace(ReviewerModelId));
    }
}
