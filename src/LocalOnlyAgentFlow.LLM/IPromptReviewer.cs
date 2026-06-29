using LocalOnlyAgentFlow.Models;

namespace LocalOnlyAgentFlow.LLM;

public interface IPromptReviewer
{
    Task<PromptReviewResult> ReviewPromptAsync(
        string modelId,
        PromptEnhancementResult enhancementResult,
        PromptEnhancementRequest request,
        CancellationToken cancellationToken = default);
}
