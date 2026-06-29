using LocalOnlyAgentFlow.Models;

namespace LocalOnlyAgentFlow.LLM;

public interface IPromptEnhancer
{
    Task<PromptEnhancementResult> EnhancePromptAsync(
        string modelId,
        PromptEnhancementRequest request,
        CancellationToken cancellationToken = default);
}
