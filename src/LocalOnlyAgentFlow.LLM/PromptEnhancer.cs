using System.Diagnostics;
using LocalOnlyAgentFlow.Models;
using Microsoft.Extensions.Logging;

namespace LocalOnlyAgentFlow.LLM;

public class PromptEnhancer : IPromptEnhancer
{
    private readonly IModelRouter _modelRouter;
    private readonly ILogger<PromptEnhancer>? _logger;

    private const string SYSTEM_PROMPT = @"You are a prompt enhancement assistant. Your job is to take the user's short prompt and expand it into a clearer, more specific version.

Rules:
1. Keep the SAME topic and subject as the original prompt
2. Add more context and clarity to what the user is asking for
3. DO NOT solve the problem or provide answers
4. DO NOT generate code or solutions
5. DO NOT change the topic - only expand and clarify it

Examples:
Input: ""BFS in C#""
Output: ""Please explain how to implement a Breadth-First Search (BFS) algorithm in C# programming language, including the data structures and step-by-step approach.""

Input: ""sort array python""
Output: ""Show me how to sort an array in Python, including different sorting methods and their use cases.""

Now enhance the following prompt by making it clearer and more specific, but keeping the same topic:";

    public PromptEnhancer(IModelRouter modelRouter, ILogger<PromptEnhancer>? logger = null)
    {
        _modelRouter = modelRouter;
        _logger = logger;
    }

    public async Task<PromptEnhancementResult> EnhancePromptAsync(
        string modelId,
        PromptEnhancementRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger?.LogInformation("Starting prompt enhancement with model {ModelId}", modelId);

        var sw = Stopwatch.StartNew();

        try
        {
            var chatRequest = new ChatRequest
            {
                ModelId = modelId,
                Messages = new List<ChatMessage>
                {
                    new() { Role = "system", Content = SYSTEM_PROMPT },
                    new() { Role = "user", Content = request.RawPrompt }
                },
                MaxTokens = Math.Min(request.MaxTokens, 200), // Limit to 200 tokens to prevent repetition
                Temperature = request.Temperature,
                TopP = request.TopP,
                Stop = new List<string> { "\n\n", "User:", "System:", "Please let me know", "I am ready", "Input:", "Example:" }
            };

            var response = await _modelRouter.ChatAsync(modelId, chatRequest, cancellationToken);
            sw.Stop();

            var result = ParseEnhancementResponse(response.Message.Content, request.RawPrompt);
            result.TokensGenerated = response.TokensGenerated;
            result.EnhancementTimeMs = sw.ElapsedMilliseconds;

            _logger?.LogInformation(
                "Prompt enhancement completed in {ElapsedMs}ms, generated {Tokens} tokens",
                result.EnhancementTimeMs,
                result.TokensGenerated);

            return result;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error during prompt enhancement");
            sw.Stop();

            return new PromptEnhancementResult
            {
                OriginalPrompt = request.RawPrompt,
                EnhancedPrompt = request.RawPrompt,
                IdentifiedIntention = "Error occurred during enhancement",
                IdentifiedPurpose = ex.Message,
                TokensGenerated = 0,
                EnhancementTimeMs = sw.ElapsedMilliseconds
            };
        }
    }

    private PromptEnhancementResult ParseEnhancementResponse(string content, string originalPrompt)
    {
        // Get the enhanced prompt - just use the raw content
        var enhancedPrompt = content.Trim();

        // Remove any common prefixes/labels that might be added
        var prefixes = new[] {
            "Enhanced Prompt:", "Enhanced:", "Improved:", "Better version:",
            "Here's a clearer version:", "Clearer version:", "Rephrased:"
        };

        foreach (var prefix in prefixes)
        {
            if (enhancedPrompt.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                enhancedPrompt = enhancedPrompt[prefix.Length..].Trim();
                break;
            }
        }

        // Detect and remove repetitive patterns
        enhancedPrompt = RemoveRepetition(enhancedPrompt);

        // If enhanced prompt is too short or looks invalid, use original
        if (string.IsNullOrWhiteSpace(enhancedPrompt) || enhancedPrompt.Length < 3)
        {
            enhancedPrompt = originalPrompt;
        }

        // If the enhanced prompt contains code blocks or looks like a solution, use original
        if (enhancedPrompt.Contains("```") || enhancedPrompt.Contains("public static") ||
            enhancedPrompt.Contains("class ") || enhancedPrompt.Contains("def ") ||
            enhancedPrompt.Contains("function ") || enhancedPrompt.Contains("void "))
        {
            _logger?.LogWarning("Enhanced prompt contains code, using original prompt instead");
            enhancedPrompt = originalPrompt;
        }

        // Extract intention and purpose from the enhanced prompt context
        string intention = "Clarify and improve user request";
        string purpose = "Make the prompt more specific and clear";

        return new PromptEnhancementResult
        {
            OriginalPrompt = originalPrompt,
            EnhancedPrompt = enhancedPrompt,
            IdentifiedIntention = intention,
            IdentifiedPurpose = purpose
        };
    }

    private string RemoveRepetition(string text)
    {
        // Split into sentences
        var sentences = text.Split(new[] { ". ", ".\n", "! ", "?\n" }, StringSplitOptions.RemoveEmptyEntries);

        if (sentences.Length <= 1)
            return text;

        // Find first repeated sentence
        var seenSentences = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = new List<string>();

        foreach (var sentence in sentences)
        {
            var trimmedSentence = sentence.Trim();
            if (string.IsNullOrWhiteSpace(trimmedSentence))
                continue;

            // If we've seen this sentence before, stop here
            if (seenSentences.Contains(trimmedSentence))
            {
                _logger?.LogWarning("Detected repetition in enhanced prompt, truncating");
                break;
            }

            seenSentences.Add(trimmedSentence);
            result.Add(sentence);
        }

        // Reconstruct text with proper punctuation
        if (result.Count == 0)
            return text;

        var output = string.Join(". ", result);
        if (!output.EndsWith(".") && !output.EndsWith("!") && !output.EndsWith("?"))
            output += ".";

        return output;
    }

}
