# Prompt Enhancement - Backend Integration Guide

## Overview

The prompt enhancement backend has been implemented as a set of decoupled, reusable components that can be easily integrated into the existing LocalOnlyAgentFlow API.

## Components Created

### 1. Data Models (LocalOnlyAgentFlow.Models)

- **[PromptEnhancementRequest.cs](../src/LocalOnlyAgentFlow.Models/PromptEnhancementRequest.cs)** - Input for enhancement process
- **[PromptEnhancementResult.cs](../src/LocalOnlyAgentFlow.Models/PromptEnhancementResult.cs)** - Output from enhancer
- **[PromptReviewResult.cs](../src/LocalOnlyAgentFlow.Models/PromptReviewResult.cs)** - Output from reviewer
- **[PromptEnhancementResponse.cs](../src/LocalOnlyAgentFlow.Models/PromptEnhancementResponse.cs)** - Combined response
- **[PromptEnhancementConfig.cs](../src/LocalOnlyAgentFlow.Models/PromptEnhancementConfig.cs)** - Configuration model

### 2. Service Interfaces (LocalOnlyAgentFlow.LLM)

- **[IPromptEnhancer.cs](../src/LocalOnlyAgentFlow.LLM/IPromptEnhancer.cs)** - Prompt enhancement interface
- **[IPromptReviewer.cs](../src/LocalOnlyAgentFlow.LLM/IPromptReviewer.cs)** - Prompt review interface
- **[IPromptEnhancementService.cs](../src/LocalOnlyAgentFlow.LLM/IPromptEnhancementService.cs)** - Coordinator interface

### 3. Service Implementations (LocalOnlyAgentFlow.LLM)

- **[PromptEnhancer.cs](../src/LocalOnlyAgentFlow.LLM/PromptEnhancer.cs)** - Analyzes and enhances prompts
- **[PromptReviewer.cs](../src/LocalOnlyAgentFlow.LLM/PromptReviewer.cs)** - Reviews and refines enhanced prompts
- **[PromptEnhancementService.cs](../src/LocalOnlyAgentFlow.LLM/PromptEnhancementService.cs)** - Orchestrates the full flow

## Architecture

### Design Principles

1. **Decoupled** - Components are independent and can be used separately
2. **Interface-driven** - Easy to test and swap implementations
3. **Follows existing patterns** - Uses ModelRouter, same DI approach as existing services
4. **Error-resilient** - Graceful fallbacks if enhancement fails
5. **Observable** - Comprehensive logging at each step

### Component Flow

```
User Request
    ↓
PromptEnhancementService (Coordinator)
    ↓
    ├─→ PromptEnhancer
    │       ├─→ ModelRouter.ChatAsync(enhancerModelId)
    │       └─→ PromptEnhancementResult
    │
    └─→ PromptReviewer
            ├─→ ModelRouter.ChatAsync(reviewerModelId)
            └─→ PromptReviewResult
    ↓
PromptEnhancementResponse
```

## Integration Steps

### Step 1: Register Services in DI Container

Add to `Program.cs` (after ModelRouter registration):

```csharp
// Register prompt enhancement services
builder.Services.AddSingleton<IPromptEnhancer>(sp =>
{
    var modelRouter = sp.GetRequiredService<IModelRouter>();
    var logger = sp.GetService<ILogger<PromptEnhancer>>();
    return new PromptEnhancer(modelRouter, logger);
});

builder.Services.AddSingleton<IPromptReviewer>(sp =>
{
    var modelRouter = sp.GetRequiredService<IModelRouter>();
    var logger = sp.GetService<ILogger<PromptReviewer>>();
    return new PromptReviewer(modelRouter, logger);
});

builder.Services.AddSingleton<IPromptEnhancementService>(sp =>
{
    var enhancer = sp.GetRequiredService<IPromptEnhancer>();
    var reviewer = sp.GetRequiredService<IPromptReviewer>();
    var logger = sp.GetService<ILogger<PromptEnhancementService>>();
    return new PromptEnhancementService(enhancer, reviewer, logger);
});
```

### Step 2: Create API Endpoint

Add endpoint to `Program.cs`:

```csharp
app.MapPost("/v1/prompt/enhance", async (
    [FromBody] PromptEnhancementRequest request,
    [FromQuery] string enhancerModelId,
    [FromQuery] string? reviewerModelId,
    [FromQuery] bool enableReview = true,
    IPromptEnhancementService enhancementService,
    IModelRouter modelRouter,
    CancellationToken cancellationToken) =>
{
    // Validation
    if (string.IsNullOrWhiteSpace(request.RawPrompt))
        return Results.BadRequest("RawPrompt is required");

    if (string.IsNullOrWhiteSpace(enhancerModelId))
        return Results.BadRequest("enhancerModelId query parameter is required");

    if (!modelRouter.IsModelLoaded(enhancerModelId))
        return Results.BadRequest($"Enhancer model '{enhancerModelId}' is not loaded");

    if (enableReview)
    {
        if (string.IsNullOrWhiteSpace(reviewerModelId))
            return Results.BadRequest("reviewerModelId query parameter is required when enableReview is true");

        if (!modelRouter.IsModelLoaded(reviewerModelId))
            return Results.BadRequest($"Reviewer model '{reviewerModelId}' is not loaded");
    }

    // Create config
    var config = new PromptEnhancementConfig
    {
        EnhancerModelId = enhancerModelId,
        ReviewerModelId = reviewerModelId ?? string.Empty,
        EnableReview = enableReview,
        MaxTokens = request.MaxTokens,
        Temperature = request.Temperature,
        TopP = request.TopP
    };

    try
    {
        var response = await enhancementService.ProcessPromptAsync(config, request, cancellationToken);
        return Results.Ok(response);
    }
    catch (Exception ex)
    {
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Prompt Enhancement Error",
            detail: ex.Message);
    }
})
.WithName("EnhancePrompt")
.WithOpenApi();
```

### Step 3: Usage Example

```bash
# 1. Load models (use tiny models for enhancement)
curl -X POST "http://localhost:5000/v1/models/qwen2.5-0.5b-instruct-q4/load"
curl -X POST "http://localhost:5000/v1/models/tinyllama-1.1b-chat-q4/load"

# 2. Enhance a prompt
curl -X POST "http://localhost:5000/v1/prompt/enhance?enhancerModelId=qwen2.5-0.5b-instruct-q4&reviewerModelId=tinyllama-1.1b-chat-q4" \
  -H "Content-Type: application/json" \
  -d '{
    "rawPrompt": "write code for login",
    "maxTokens": 1024,
    "temperature": 0.7
  }'
```

Response:
```json
{
  "rawPrompt": "write code for login",
  "enhancedPrompt": "Write a complete login implementation with proper authentication...",
  "reviewedPrompt": "Write a complete, secure login implementation...",
  "identifiedIntention": "User wants to implement authentication",
  "identifiedPurpose": "Create a secure login system",
  "reviewComments": "Enhancement is accurate and comprehensive",
  "makesSense": true,
  "refinementNeeded": false,
  "enhancementTokens": 234,
  "reviewTokens": 156,
  "totalProcessingTimeMs": 1250
}
```

## Advanced Integration: Chat with Enhancement

You can create a combined endpoint that enhances the prompt before chatting:

```csharp
app.MapPost("/v1/chat/enhanced", async (
    [FromBody] EnhancedChatRequest request,
    IPromptEnhancementService enhancementService,
    IModelRouter modelRouter,
    CancellationToken cancellationToken) =>
{
    // 1. Enhance the user's last message
    var lastMessage = request.Messages.Last();
    var enhancementRequest = new PromptEnhancementRequest
    {
        RawPrompt = lastMessage.Content,
        MaxTokens = 1024,
        Temperature = 0.7f
    };

    var enhancementConfig = new PromptEnhancementConfig
    {
        EnhancerModelId = request.EnhancerModelId,
        ReviewerModelId = request.ReviewerModelId,
        EnableReview = request.EnableReview
    };

    var enhancementResponse = await enhancementService.ProcessPromptAsync(
        enhancementConfig,
        enhancementRequest,
        cancellationToken);

    // 2. Replace last message with enhanced prompt
    var enhancedMessages = request.Messages.ToList();
    enhancedMessages[enhancedMessages.Count - 1] = new ChatMessage
    {
        Role = "user",
        Content = enhancementResponse.ReviewedPrompt
    };

    // 3. Send to chat models
    var chatRequest = new ChatRequest
    {
        ModelId = request.ChatModelId,
        Messages = enhancedMessages,
        MaxTokens = request.MaxTokens,
        Temperature = request.Temperature,
        TopP = request.TopP
    };

    var chatResponse = await modelRouter.ChatAsync(
        request.ChatModelId,
        chatRequest,
        cancellationToken);

    // 4. Return combined response
    return Results.Ok(new
    {
        Enhancement = enhancementResponse,
        Chat = chatResponse
    });
});
```

## Testing the Components

### Unit Testing Example

```csharp
[Test]
public async Task PromptEnhancer_EnhancesPrompt_Successfully()
{
    // Arrange
    var mockRouter = new Mock<IModelRouter>();
    var enhancer = new PromptEnhancer(mockRouter.Object);

    var request = new PromptEnhancementRequest
    {
        RawPrompt = "write login code"
    };

    // Setup mock to return enhancement
    mockRouter.Setup(r => r.ChatAsync(It.IsAny<string>(), It.IsAny<ChatRequest>(), default))
        .ReturnsAsync(new ChatResponse
        {
            Message = new ChatMessage
            {
                Content = "{\"intention\": \"...\", \"purpose\": \"...\", \"enhancedPrompt\": \"...\"}"
            }
        });

    // Act
    var result = await enhancer.EnhancePromptAsync("test-model", request);

    // Assert
    Assert.IsNotNull(result);
    Assert.That(result.EnhancedPrompt, Is.Not.Empty);
}
```

## Performance Considerations

1. **Sequential Processing**: Enhancement → Review runs sequentially (required for flow)
2. **Model Selection**: Use tiny models (qwen2.5-0.5b, tinyllama-1.1b) for fast enhancement
3. **Caching**: Consider caching enhancement results for identical prompts
4. **Optional Review**: Set `EnableReview = false` to skip review step for faster processing

## Recommended Model Combinations

| Use Case | Enhancer | Reviewer |
|----------|----------|----------|
| **Fast** | qwen2.5-0.5b-instruct-q4 | tinyllama-1.1b-chat-q4 |
| **Balanced** | tinyllama-1.1b-chat-q4 | phi3-mini-4k-q4 |
| **Quality** | phi3-mini-4k-q4 | gemma2-2b-instruct-q4 |

## Next Steps for Frontend Integration

1. Add UI controls to select enhancer/reviewer models
2. Display enhancement flow visually:
   - Raw Prompt
   - ↓ (with enhancer model name)
   - Enhanced Prompt
   - ↓ (with reviewer model name)
   - Reviewed Prompt
   - ↓ (with chat model names)
   - Chat Results
3. Create side-by-side view showing:
   - **Left**: Raw → Chat (baseline)
   - **Right**: Raw → Enhanced → Reviewed → Chat (enhanced flow)

## Error Handling

All components gracefully degrade:
- If JSON parsing fails → falls back to text extraction
- If enhancement fails → returns original prompt
- If review fails → uses enhanced prompt without review
- All errors are logged for debugging

## Conclusion

The prompt enhancement backend is complete and ready for integration. The components are:
- ✅ Fully decoupled from existing code
- ✅ Follow the existing architectural patterns
- ✅ Include comprehensive error handling
- ✅ Have detailed logging
- ✅ Can be tested independently
- ✅ Easy to integrate via DI and Minimal APIs

You can now proceed with frontend development or integrate these services into your existing chat endpoints.
