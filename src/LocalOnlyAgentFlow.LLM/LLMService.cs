using LLama;
using LLama.Common;
using LLama.Sampling;
using LocalOnlyAgentFlow.Models;
using System.Diagnostics;
using System.Text;

namespace LocalOnlyAgentFlow.LLM;

/// <summary>
/// LLM inference service using LLamaSharp
/// </summary>
public class LLMService : ILLMService, IDisposable
{
    private LLamaWeights? _model;
    private LLamaContext? _context;
    private bool _isInitialized;
    private readonly SemaphoreSlim _initLock = new(1, 1);
    private readonly SemaphoreSlim _inferLock = new(1, 1);

    public bool IsInitialized => _isInitialized;

    /// <summary>
    /// Initialize the LLM with a model
    /// Each LLMService instance should only be initialized once with one model
    /// </summary>
    public async Task InitializeAsync(LLMConfig config, CancellationToken cancellationToken = default)
    {
        await _initLock.WaitAsync(cancellationToken);
        try
        {
            if (_isInitialized)
            {
                // Already initialized, skip
                return;
            }

            if (string.IsNullOrEmpty(config.ModelPath))
            {
                throw new ArgumentException("Model path is required", nameof(config));
            }

            if (!File.Exists(config.ModelPath))
            {
                throw new FileNotFoundException($"Model file not found: {config.ModelPath}");
            }

            // Configure model parameters
            var parameters = new ModelParams(config.ModelPath)
            {
                ContextSize = config.ContextSize,
                GpuLayerCount = config.GpuLayerCount,
                BatchSize = config.BatchSize,
                Threads = (int?)config.Threads
            };

            // Load the model
            _model = await Task.Run(() => LLamaWeights.LoadFromFile(parameters), cancellationToken);
            _context = await Task.Run(() => _model.CreateContext(parameters), cancellationToken);

            _isInitialized = true;
        }
        finally
        {
            _initLock.Release();
        }
    }

    /// <summary>
    /// Generate text completion from a prompt
    /// </summary>
    public async Task<CompletionResponse> CompleteAsync(CompletionRequest request, CancellationToken cancellationToken = default)
    {
        if (!_isInitialized || _context == null || _model == null)
        {
            throw new InvalidOperationException("LLM service is not initialized. Call InitializeAsync first.");
        }

        await _inferLock.WaitAsync(cancellationToken);
        try
        {

            var sw = Stopwatch.StartNew();
            var executor = new StatelessExecutor(_model, _context.Params);

            // Configure inference parameters
            var inferenceParams = new InferenceParams
            {
                MaxTokens = request.MaxTokens,
                SamplingPipeline = new DefaultSamplingPipeline
                {
                    Temperature = request.Temperature,
                    TopP = request.TopP
                },
                AntiPrompts = request.Stop
            };

            var result = new StringBuilder();
            int tokenCount = 0;

            // Create a timeout cancellation token (60 seconds max per request)
            using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(60));
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);

            try
            {
                await foreach (var token in executor.InferAsync(request.Prompt, inferenceParams, linkedCts.Token))
                {
                    result.Append(token);
                    tokenCount++;
                }
            }
            catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested)
            {
                // Timeout - return partial result
            }

            sw.Stop();

            return new CompletionResponse
            {
                Text = result.ToString(),
                TokensGenerated = tokenCount,
                FinishedByMaxTokens = tokenCount >= request.MaxTokens,
                GenerationTimeMs = sw.ElapsedMilliseconds
            };
        }
        finally
        {
            _inferLock.Release();
        }
    }

    /// <summary>
    /// Generate chat completion from conversation history
    /// </summary>
    public async Task<ChatResponse> ChatAsync(ChatRequest request, CancellationToken cancellationToken = default)
    {
        if (!_isInitialized || _context == null || _model == null)
        {
            throw new InvalidOperationException("LLM service is not initialized. Call InitializeAsync first.");
        }

        await _inferLock.WaitAsync(cancellationToken);
        try
        {

            var sw = Stopwatch.StartNew();
            var executor = new StatelessExecutor(_model, _context.Params);

            // Build the chat prompt from messages
            var promptBuilder = new StringBuilder();

            foreach (var message in request.Messages)
            {
                switch (message.Role.ToLower())
                {
                    case "system":
                        promptBuilder.AppendLine($"System: {message.Content}");
                        break;
                    case "user":
                        promptBuilder.AppendLine($"User: {message.Content}");
                        break;
                    case "assistant":
                        promptBuilder.AppendLine($"Assistant: {message.Content}");
                        break;
                }
            }

            // Add the assistant prefix to prompt a response
            promptBuilder.Append("Assistant:");

            // Configure inference parameters
            var inferenceParams = new InferenceParams
            {
                MaxTokens = request.MaxTokens,
                SamplingPipeline = new DefaultSamplingPipeline
                {
                    Temperature = request.Temperature,
                    TopP = request.TopP
                },
                AntiPrompts = request.Stop.Count > 0 ? request.Stop : new List<string> { "User:", "System:" }
            };

            var result = new StringBuilder();
            int tokenCount = 0;

            // Create a timeout cancellation token (60 seconds max per request)
            using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(60));
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);

            try
            {
                await foreach (var token in executor.InferAsync(promptBuilder.ToString(), inferenceParams, linkedCts.Token))
                {
                    result.Append(token);
                    tokenCount++;
                }
            }
            catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested)
            {
                // Timeout - return partial result
            }

            sw.Stop();

            return new ChatResponse
            {
                Message = new ChatMessage
                {
                    Role = "assistant",
                    Content = result.ToString().Trim()
                },
                TokensGenerated = tokenCount,
                FinishedByMaxTokens = tokenCount >= request.MaxTokens,
                GenerationTimeMs = sw.ElapsedMilliseconds
            };
        }
        finally
        {
            _inferLock.Release();
        }
    }

    public void Dispose()
    {
        _context?.Dispose();
        _model?.Dispose();
        _initLock.Dispose();
        _inferLock.Dispose();
        _isInitialized = false;
    }
}
