using LocalOnlyAgentFlow.Models;

namespace LocalOnlyAgentFlow.LLM;

public interface IPromptEnhancementService
{
    Task<PromptEnhancementResponse> ProcessPromptAsync(
        PromptEnhancementConfig config,
        PromptEnhancementRequest request,
        CancellationToken cancellationToken = default);
}
