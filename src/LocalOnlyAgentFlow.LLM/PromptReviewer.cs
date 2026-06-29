using System.Diagnostics;
using LocalOnlyAgentFlow.Models;
using Microsoft.Extensions.Logging;

namespace LocalOnlyAgentFlow.LLM;

public class PromptReviewer : IPromptReviewer
{
    private readonly IModelRouter _modelRouter;
    private readonly ILogger<PromptReviewer>? _logger;

    private const string SYSTEM_PROMPT = @"Review the enhanced prompt against the original. Refine it if needed to better preserve the user's intent. Keep it concise.";

    public PromptReviewer(IModelRouter modelRouter, ILogger<PromptReviewer>? logger = null)
    {
        _modelRouter = modelRouter;
        _logger = logger;
    }

    public async Task<PromptReviewResult> ReviewPromptAsync(
        string modelId,
        PromptEnhancementResult enhancementResult,
        PromptEnhancementRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger?.LogInformation("Starting prompt review with model {ModelId}", modelId);

        var sw = Stopwatch.StartNew();

        try
        {
            var reviewContext = $@"Original: {enhancementResult.OriginalPrompt}

Enhanced: {enhancementResult.EnhancedPrompt}";

            var chatRequest = new ChatRequest
            {
                ModelId = modelId,
                Messages = new List<ChatMessage>
                {
                    new() { Role = "system", Content = SYSTEM_PROMPT },
                    new() { Role = "user", Content = reviewContext }
                },
                MaxTokens = Math.Min(request.MaxTokens, 1024), // Allow up to 1024 tokens
                Temperature = request.Temperature,
                TopP = request.TopP,
                Stop = new List<string> { "\n\n", "User:", "System:" }
            };

            var response = await _modelRouter.ChatAsync(modelId, chatRequest, cancellationToken);
            sw.Stop();

            var result = ParseReviewResponse(
                response.Message.Content,
                enhancementResult.OriginalPrompt,
                enhancementResult.EnhancedPrompt);

            result.TokensGenerated = response.TokensGenerated;
            result.ReviewTimeMs = sw.ElapsedMilliseconds;

            _logger?.LogInformation(
                "Prompt review completed in {ElapsedMs}ms, generated {Tokens} tokens",
                result.ReviewTimeMs,
                result.TokensGenerated);

            return result;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error during prompt review");
            sw.Stop();

            return new PromptReviewResult
            {
                OriginalPrompt = enhancementResult.OriginalPrompt,
                EnhancedPrompt = enhancementResult.EnhancedPrompt,
                ReviewedPrompt = enhancementResult.EnhancedPrompt,
                ReviewComments = $"Error occurred during review: {ex.Message}",
                MakesSense = true,
                RefinementNeeded = false,
                TokensGenerated = 0,
                ReviewTimeMs = sw.ElapsedMilliseconds
            };
        }
    }

    private PromptReviewResult ParseReviewResponse(
        string content,
        string originalPrompt,
        string enhancedPrompt)
    {
        // Clean up the response
        var reviewedPrompt = content.Trim();

        // Remove common prefixes that models might add
        var prefixes = new[] { "Reviewed:", "Final:", "Refined:", "Here's the refined version:" };
        foreach (var prefix in prefixes)
        {
            if (reviewedPrompt.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                reviewedPrompt = reviewedPrompt[prefix.Length..].Trim();
                break;
            }
        }

        // If reviewed prompt is too short or looks invalid, use enhanced
        if (string.IsNullOrWhiteSpace(reviewedPrompt))
        {
            reviewedPrompt = enhancedPrompt;
        }

        // Determine if refinement was made
        var refinementNeeded = !reviewedPrompt.Equals(enhancedPrompt, StringComparison.OrdinalIgnoreCase);

        return new PromptReviewResult
        {
            OriginalPrompt = originalPrompt,
            EnhancedPrompt = enhancedPrompt,
            ReviewedPrompt = reviewedPrompt,
            ReviewComments = refinementNeeded ? "Refinement applied" : "Enhancement approved",
            MakesSense = true,
            RefinementNeeded = refinementNeeded
        };
    }
}
