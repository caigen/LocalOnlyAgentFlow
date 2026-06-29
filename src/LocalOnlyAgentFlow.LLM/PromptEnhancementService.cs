using System.Diagnostics;
using LocalOnlyAgentFlow.Models;
using Microsoft.Extensions.Logging;

namespace LocalOnlyAgentFlow.LLM;

public class PromptEnhancementService : IPromptEnhancementService
{
    private readonly IPromptEnhancer _enhancer;
    private readonly IPromptReviewer _reviewer;
    private readonly ILogger<PromptEnhancementService>? _logger;

    public PromptEnhancementService(
        IPromptEnhancer enhancer,
        IPromptReviewer reviewer,
        ILogger<PromptEnhancementService>? logger = null)
    {
        _enhancer = enhancer;
        _reviewer = reviewer;
        _logger = logger;
    }

    public async Task<PromptEnhancementResponse> ProcessPromptAsync(
        PromptEnhancementConfig config,
        PromptEnhancementRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!config.IsValid())
        {
            throw new ArgumentException("Invalid prompt enhancement configuration", nameof(config));
        }

        _logger?.LogInformation(
            "Starting prompt enhancement process with enhancer={EnhancerModel}, reviewer={ReviewerModel}, enableReview={EnableReview}",
            config.EnhancerModelId,
            config.ReviewerModelId,
            config.EnableReview);

        var sw = Stopwatch.StartNew();

        try
        {
            var enhancementResult = await _enhancer.EnhancePromptAsync(
                config.EnhancerModelId,
                request,
                cancellationToken);

            PromptReviewResult? reviewResult = null;

            if (config.EnableReview)
            {
                reviewResult = await _reviewer.ReviewPromptAsync(
                    config.ReviewerModelId,
                    enhancementResult,
                    request,
                    cancellationToken);
            }

            sw.Stop();

            var response = new PromptEnhancementResponse
            {
                RawPrompt = request.RawPrompt,
                EnhancedPrompt = enhancementResult.EnhancedPrompt,
                ReviewedPrompt = reviewResult?.ReviewedPrompt ?? enhancementResult.EnhancedPrompt,
                IdentifiedIntention = enhancementResult.IdentifiedIntention,
                IdentifiedPurpose = enhancementResult.IdentifiedPurpose,
                ReviewComments = reviewResult?.ReviewComments ?? "Review not performed",
                MakesSense = reviewResult?.MakesSense ?? true,
                RefinementNeeded = reviewResult?.RefinementNeeded ?? false,
                EnhancementTokens = enhancementResult.TokensGenerated,
                ReviewTokens = reviewResult?.TokensGenerated ?? 0,
                TotalProcessingTimeMs = sw.ElapsedMilliseconds
            };

            _logger?.LogInformation(
                "Prompt enhancement process completed in {ElapsedMs}ms, total tokens={TotalTokens}",
                response.TotalProcessingTimeMs,
                response.EnhancementTokens + response.ReviewTokens);

            return response;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error during prompt enhancement process");
            sw.Stop();

            return new PromptEnhancementResponse
            {
                RawPrompt = request.RawPrompt,
                EnhancedPrompt = request.RawPrompt,
                ReviewedPrompt = request.RawPrompt,
                IdentifiedIntention = "Error",
                IdentifiedPurpose = ex.Message,
                ReviewComments = "Process failed",
                MakesSense = false,
                RefinementNeeded = false,
                EnhancementTokens = 0,
                ReviewTokens = 0,
                TotalProcessingTimeMs = sw.ElapsedMilliseconds
            };
        }
    }
}
