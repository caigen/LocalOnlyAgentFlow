namespace LocalOnlyAgentFlow.Models;

/// <summary>
/// Configuration for the LLM model
/// </summary>
public class LLMConfig
{
    /// <summary>
    /// Path to the GGUF model file
    /// </summary>
    public string ModelPath { get; set; } = string.Empty;

    /// <summary>
    /// Number of layers to offload to GPU (0 for CPU only)
    /// </summary>
    public int GpuLayerCount { get; set; } = 0;

    /// <summary>
    /// Context size (number of tokens)
    /// </summary>
    public uint ContextSize { get; set; } = 2048;

    /// <summary>
    /// Batch size for prompt processing
    /// </summary>
    public uint BatchSize { get; set; } = 512;

    /// <summary>
    /// Number of threads to use for generation
    /// </summary>
    public uint Threads { get; set; } = 4;

    /// <summary>
    /// Seed for random number generation (-1 for random)
    /// </summary>
    public uint Seed { get; set; } = 0;
}
