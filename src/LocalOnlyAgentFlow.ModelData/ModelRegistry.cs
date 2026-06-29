namespace LocalOnlyAgentFlow.ModelData;

/// <summary>
/// Registry of available LLM models
/// </summary>
public static class ModelRegistry
{
    /// <summary>
    /// All available models (built-in and downloadable)
    /// </summary>
    public static readonly List<ModelInfo> AvailableModels = new()
    {
        // Qwen2.5-0.5B-Instruct (Very small, ultra-fast)
        new ModelInfo
        {
            Id = "qwen2.5-0.5b-instruct-q4",
            Name = "Qwen2.5 0.5B Instruct Q4",
            Description = "Ultra-fast tiny model, perfect for testing and resource-constrained environments",
            SizeBytes = 352_000_000, // ~335 MB
            Parameters = "0.5B",
            Quantization = "Q4_K_M",
            MinRamGB = 2,
            DownloadUrl = "https://huggingface.co/Qwen/Qwen2.5-0.5B-Instruct-GGUF/resolve/main/qwen2.5-0.5b-instruct-q4_k_m.gguf",
            LocalPath = "models/qwen2.5-0.5b-instruct-q4_k_m.gguf",
            IsBuiltIn = true,
            Family = "Qwen",
            License = "Apache 2.0",
            RecommendedContextSize = 2048,
            Tags = new List<string> { "chat" }
        },

        // Qwen2.5-Coder-0.5B-Instruct (Code-focused tiny model)
        new ModelInfo
        {
            Id = "qwen2.5-coder-0.5b-instruct-q4",
            Name = "Qwen2.5-Coder 0.5B Instruct Q4",
            Description = "Ultra-fast tiny code model, specialized for programming tasks",
            SizeBytes = 360_000_000, // ~343 MB
            Parameters = "0.5B",
            Quantization = "Q4_K_M",
            MinRamGB = 2,
            DownloadUrl = "https://huggingface.co/Qwen/Qwen2.5-Coder-0.5B-Instruct-GGUF/resolve/main/qwen2.5-coder-0.5b-instruct-q4_k_m.gguf",
            LocalPath = "models/qwen2.5-coder-0.5b-instruct-q4_k_m.gguf",
            IsBuiltIn = false,
            Family = "Qwen",
            License = "Apache 2.0",
            RecommendedContextSize = 32768,
            Tags = new List<string> { "coding" }
        },

        // Qwen2.5-Coder-1.5B-Instruct (Code-focused small model)
        new ModelInfo
        {
            Id = "qwen2.5-coder-1.5b-instruct-q4",
            Name = "Qwen2.5-Coder 1.5B Instruct Q4",
            Description = "Small code model with excellent programming capabilities",
            SizeBytes = 975_000_000, // ~930 MB
            Parameters = "1.5B",
            Quantization = "Q4_K_M",
            MinRamGB = 3,
            DownloadUrl = "https://huggingface.co/Qwen/Qwen2.5-Coder-1.5B-Instruct-GGUF/resolve/main/qwen2.5-coder-1.5b-instruct-q4_k_m.gguf",
            LocalPath = "models/qwen2.5-coder-1.5b-instruct-q4_k_m.gguf",
            IsBuiltIn = false,
            Family = "Qwen",
            License = "Apache 2.0",
            RecommendedContextSize = 32768,
            Tags = new List<string> { "coding" }
        },

        // DeepSeek-Coder-1.3B-Instruct (Code-focused small model)
        new ModelInfo
        {
            Id = "deepseek-coder-1.3b-instruct-q4",
            Name = "DeepSeek-Coder 1.3B Instruct Q4",
            Description = "Fast code model specialized for code generation and understanding",
            SizeBytes = 840_000_000, // ~801 MB
            Parameters = "1.3B",
            Quantization = "Q4_K_M",
            MinRamGB = 2,
            DownloadUrl = "https://huggingface.co/TheBloke/deepseek-coder-1.3b-instruct-GGUF/resolve/main/deepseek-coder-1.3b-instruct.Q4_K_M.gguf",
            LocalPath = "models/deepseek-coder-1.3b-instruct.Q4_K_M.gguf",
            IsBuiltIn = false,
            Family = "DeepSeek",
            License = "DeepSeek License",
            RecommendedContextSize = 16384,
            Tags = new List<string> { "coding" }
        },

        // Qwen2.5-Coder-3B-Instruct
        new ModelInfo
        {
            Id = "qwen2.5-coder-3b-instruct-q4",
            Name = "Qwen2.5-Coder 3B Instruct Q4",
            Description = "Medium-sized code model with strong programming capabilities and 32K context",
            SizeBytes = 2_000_000_000, // ~1.9 GB
            Parameters = "3B",
            Quantization = "Q4_K_M",
            MinRamGB = 4,
            DownloadUrl = "https://huggingface.co/Qwen/Qwen2.5-Coder-3B-Instruct-GGUF/resolve/main/qwen2.5-coder-3b-instruct-q4_k_m.gguf",
            LocalPath = "models/qwen2.5-coder-3b-instruct-q4_k_m.gguf",
            IsBuiltIn = false,
            Family = "Qwen",
            License = "Apache 2.0",
            RecommendedContextSize = 32768,
            Tags = new List<string> { "coding" }
        },

        // Qwen2.5-Coder-7B-Instruct
        new ModelInfo
        {
            Id = "qwen2.5-coder-7b-instruct-q4",
            Name = "Qwen2.5-Coder 7B Instruct Q4",
            Description = "High-quality code model, excellent for complex programming tasks with 128K context",
            SizeBytes = 4_700_000_000, // ~4.4 GB
            Parameters = "7B",
            Quantization = "Q4_K_M",
            MinRamGB = 8,
            DownloadUrl = "https://huggingface.co/Qwen/Qwen2.5-Coder-7B-Instruct-GGUF/resolve/main/qwen2.5-coder-7b-instruct-q4_k_m.gguf",
            LocalPath = "models/qwen2.5-coder-7b-instruct-q4_k_m.gguf",
            IsBuiltIn = false,
            Family = "Qwen",
            License = "Apache 2.0",
            RecommendedContextSize = 32768,
            Tags = new List<string> { "coding" }
        },

        // DeepSeek-Coder-6.7B-Instruct
        new ModelInfo
        {
            Id = "deepseek-coder-6.7b-instruct-q4",
            Name = "DeepSeek-Coder 6.7B Instruct Q4",
            Description = "Powerful code model with strong performance on coding benchmarks",
            SizeBytes = 3_900_000_000, // ~3.7 GB
            Parameters = "6.7B",
            Quantization = "Q4_K_M",
            MinRamGB = 8,
            DownloadUrl = "https://huggingface.co/TheBloke/deepseek-coder-6.7B-instruct-GGUF/resolve/main/deepseek-coder-6.7b-instruct.Q4_K_M.gguf",
            LocalPath = "models/deepseek-coder-6.7b-instruct.Q4_K_M.gguf",
            IsBuiltIn = false,
            Family = "DeepSeek",
            License = "DeepSeek License",
            RecommendedContextSize = 16384,
            Tags = new List<string> { "coding" }
        },

        // CodeLlama-7B-Instruct
        new ModelInfo
        {
            Id = "codellama-7b-instruct-q4",
            Name = "CodeLlama 7B Instruct Q4",
            Description = "Meta's CodeLlama model, excellent for code generation and completion",
            SizeBytes = 3_800_000_000, // ~3.6 GB
            Parameters = "7B",
            Quantization = "Q4_K_M",
            MinRamGB = 8,
            DownloadUrl = "https://huggingface.co/TheBloke/CodeLlama-7B-Instruct-GGUF/resolve/main/codellama-7b-instruct.Q4_K_M.gguf",
            LocalPath = "models/codellama-7b-instruct.Q4_K_M.gguf",
            IsBuiltIn = false,
            Family = "CodeLlama",
            License = "Llama 2 Community License",
            RecommendedContextSize = 16384,
            Tags = new List<string> { "coding" }
        },

        // CodeLlama-13B-Instruct
        new ModelInfo
        {
            Id = "codellama-13b-instruct-q4",
            Name = "CodeLlama 13B Instruct Q4",
            Description = "Larger CodeLlama model, superior code quality (requires 16GB+ RAM)",
            SizeBytes = 7_400_000_000, // ~6.9 GB
            Parameters = "13B",
            Quantization = "Q4_K_M",
            MinRamGB = 16,
            DownloadUrl = "https://huggingface.co/TheBloke/CodeLlama-13B-Instruct-GGUF/resolve/main/codellama-13b-instruct.Q4_K_M.gguf",
            LocalPath = "models/codellama-13b-instruct.Q4_K_M.gguf",
            IsBuiltIn = false,
            Family = "CodeLlama",
            License = "Llama 2 Community License",
            RecommendedContextSize = 16384,
            Tags = new List<string> { "coding" }
        },

        // StarCoder2-7B
        new ModelInfo
        {
            Id = "starcoder2-7b-q4",
            Name = "StarCoder2 7B Q4",
            Description = "Advanced code model trained on diverse programming languages",
            SizeBytes = 4_200_000_000, // ~4.0 GB
            Parameters = "7B",
            Quantization = "Q4_K_M",
            MinRamGB = 8,
            DownloadUrl = "https://huggingface.co/second-state/StarCoder2-7B-GGUF/resolve/main/starcoder2-7b-Q4_K_M.gguf",
            LocalPath = "models/starcoder2-7b-Q4_K_M.gguf",
            IsBuiltIn = false,
            Family = "StarCoder",
            License = "BigCode OpenRAIL-M",
            RecommendedContextSize = 16384,
            Tags = new List<string> { "coding" }
        },

        // StarCoder2-15B
        new ModelInfo
        {
            Id = "starcoder2-15b-q4",
            Name = "StarCoder2 15B Q4",
            Description = "Large code model with exceptional multi-language support (requires 24GB+ RAM)",
            SizeBytes = 9_100_000_000, // ~8.5 GB
            Parameters = "15B",
            Quantization = "Q4_K_M",
            MinRamGB = 24,
            DownloadUrl = "https://huggingface.co/second-state/StarCoder2-15B-GGUF/resolve/main/starcoder2-15b-Q4_K_M.gguf",
            LocalPath = "models/starcoder2-15b-Q4_K_M.gguf",
            IsBuiltIn = false,
            Family = "StarCoder",
            License = "BigCode OpenRAIL-M",
            RecommendedContextSize = 16384,
            Tags = new List<string> { "coding" }
        },

        // DeepSeek-Coder-V2-Lite-Instruct
        new ModelInfo
        {
            Id = "deepseek-coder-v2-lite-instruct-q4",
            Name = "DeepSeek-Coder-V2-Lite 16B Instruct Q4",
            Description = "Latest DeepSeek coder with strong reasoning and code generation (requires 24GB+ RAM)",
            SizeBytes = 9_800_000_000, // ~9.1 GB
            Parameters = "16B",
            Quantization = "Q4_K_M",
            MinRamGB = 24,
            DownloadUrl = "https://huggingface.co/bartowski/DeepSeek-Coder-V2-Lite-Instruct-GGUF/resolve/main/DeepSeek-Coder-V2-Lite-Instruct-Q4_K_M.gguf",
            LocalPath = "models/DeepSeek-Coder-V2-Lite-Instruct-Q4_K_M.gguf",
            IsBuiltIn = false,
            Family = "DeepSeek",
            License = "DeepSeek License",
            RecommendedContextSize = 32768,
            Tags = new List<string> { "coding" }
        },

        // TinyLlama-1.1B-Chat
        new ModelInfo
        {
            Id = "tinyllama-1.1b-chat-q4",
            Name = "TinyLlama 1.1B Chat Q4",
            Description = "Small and fast model, good balance of speed and capability",
            SizeBytes = 669_000_000, // ~638 MB
            Parameters = "1.1B",
            Quantization = "Q4_K_M",
            MinRamGB = 2,
            DownloadUrl = "https://huggingface.co/TheBloke/TinyLlama-1.1B-Chat-v1.0-GGUF/resolve/main/tinyllama-1.1b-chat-v1.0.Q4_K_M.gguf",
            LocalPath = "models/tinyllama-1.1b-chat-v1.0.Q4_K_M.gguf",
            IsBuiltIn = true,
            Family = "TinyLlama",
            License = "Apache 2.0",
            RecommendedContextSize = 2048,
            Tags = new List<string> { "chat" }
        },

        // Phi-3-mini-4k-instruct
        new ModelInfo
        {
            Id = "phi3-mini-4k-q4",
            Name = "Phi-3 Mini 4K Q4",
            Description = "High-quality small model from Microsoft, excellent performance for size",
            SizeBytes = 2_300_000_000, // ~2.2 GB
            Parameters = "3.8B",
            Quantization = "Q4_0",
            MinRamGB = 4,
            DownloadUrl = "https://huggingface.co/microsoft/Phi-3-mini-4k-instruct-gguf/resolve/main/Phi-3-mini-4k-instruct-q4.gguf",
            LocalPath = "models/Phi-3-mini-4k-instruct-q4.gguf",
            IsBuiltIn = true,
            Family = "Phi",
            License = "MIT",
            RecommendedContextSize = 4096,
            Tags = new List<string> { "chat" }
        },

        // Llama-3.2-1B-Instruct
        new ModelInfo
        {
            Id = "llama3.2-1b-instruct-q4",
            Name = "Llama 3.2 1B Instruct Q4",
            Description = "Latest small Llama model, excellent instruction following",
            SizeBytes = 808_000_000, // ~771 MB
            Parameters = "1B",
            Quantization = "Q4_K_M",
            MinRamGB = 2,
            DownloadUrl = "https://huggingface.co/lmstudio-community/Llama-3.2-1B-Instruct-GGUF/resolve/main/Llama-3.2-1B-Instruct-Q4_K_M.gguf",
            LocalPath = "models/Llama-3.2-1B-Instruct-Q4_K_M.gguf",
            IsBuiltIn = true,
            Family = "Llama",
            License = "Llama 3.2 Community License",
            RecommendedContextSize = 2048,
            Tags = new List<string> { "chat" }
        },

        // Gemma-2-2B-Instruct
        new ModelInfo
        {
            Id = "gemma2-2b-instruct-q4",
            Name = "Gemma 2 2B Instruct Q4",
            Description = "Google's Gemma 2, excellent reasoning for its size",
            SizeBytes = 721_000_000, // ~688 MB
            Parameters = "2B",
            Quantization = "Q4_K_M",
            MinRamGB = 3,
            DownloadUrl = "https://huggingface.co/lmstudio-community/gemma-2-2b-it-GGUF/resolve/main/gemma-2-2b-it-Q4_K_M.gguf",
            LocalPath = "models/gemma-2-2b-it-Q4_K_M.gguf",
            IsBuiltIn = true,
            Family = "Gemma",
            License = "Gemma Terms of Use",
            RecommendedContextSize = 8192,
            Tags = new List<string> { "chat" }
        },

        // Mistral-7B-Instruct-v0.3
        new ModelInfo
        {
            Id = "mistral-7b-instruct-q4",
            Name = "Mistral 7B Instruct v0.3 Q4",
            Description = "Powerful 7B model, excellent for general tasks (requires more RAM)",
            SizeBytes = 4_368_000_000, // ~4.1 GB
            Parameters = "7B",
            Quantization = "Q4_K_M",
            MinRamGB = 6,
            DownloadUrl = "https://huggingface.co/MaziyarPanahi/Mistral-7B-Instruct-v0.3-GGUF/resolve/main/Mistral-7B-Instruct-v0.3.Q4_K_M.gguf",
            LocalPath = "models/Mistral-7B-Instruct-v0.3.Q4_K_M.gguf",
            IsBuiltIn = true,
            Family = "Mistral",
            License = "Apache 2.0",
            RecommendedContextSize = 8192,
            Tags = new List<string> { "chat" }
        },

        // ========== Vision-Language Models ==========

        // Qwen2-VL-2B-Instruct (Small vision-language model)
        new ModelInfo
        {
            Id = "qwen2-vl-2b-instruct-q4",
            Name = "Qwen2-VL 2B Instruct Q4",
            Description = "Small vision-language model, can process images and text (CPU-friendly)",
            SizeBytes = 1_800_000_000, // ~1.7 GB
            Parameters = "2B",
            Quantization = "Q4_K_M",
            MinRamGB = 8,
            DownloadUrl = "https://huggingface.co/Qwen/Qwen2-VL-2B-Instruct-GGUF/resolve/main/qwen2-vl-2b-instruct-q4_k_m.gguf",
            LocalPath = "models/qwen2-vl-2b-instruct-q4_k_m.gguf",
            IsBuiltIn = false,
            Family = "Qwen",
            License = "Apache 2.0",
            RecommendedContextSize = 4096,
            Tags = new List<string> { "vision" }
        },

        // Qwen2-VL-7B-Instruct (Larger vision-language model)
        new ModelInfo
        {
            Id = "qwen2-vl-7b-instruct-q4",
            Name = "Qwen2-VL 7B Instruct Q4",
            Description = "High-quality vision-language model, excellent image understanding (requires 16GB+ RAM)",
            SizeBytes = 4_900_000_000, // ~4.6 GB
            Parameters = "7B",
            Quantization = "Q4_K_M",
            MinRamGB = 16,
            DownloadUrl = "https://huggingface.co/Qwen/Qwen2-VL-7B-Instruct-GGUF/resolve/main/qwen2-vl-7b-instruct-q4_k_m.gguf",
            LocalPath = "models/qwen2-vl-7b-instruct-q4_k_m.gguf",
            IsBuiltIn = false,
            Family = "Qwen",
            License = "Apache 2.0",
            RecommendedContextSize = 4096,
            Tags = new List<string> { "vision" }
        },

        // LLaVA-1.5-7B (Popular vision-language model)
        new ModelInfo
        {
            Id = "llava-1.5-7b-q4",
            Name = "LLaVA 1.5 7B Q4",
            Description = "Popular vision-language model with strong visual reasoning capabilities",
            SizeBytes = 4_100_000_000, // ~3.9 GB
            Parameters = "7B",
            Quantization = "Q4_K_M",
            MinRamGB = 12,
            DownloadUrl = "https://huggingface.co/mys/ggml_llava-v1.5-7b/resolve/main/ggml-model-q4_k.gguf",
            LocalPath = "models/llava-1.5-7b-q4_k.gguf",
            IsBuiltIn = false,
            Family = "LLaVA",
            License = "Llama 2 Community License",
            RecommendedContextSize = 4096,
            Tags = new List<string> { "vision" }
        },

        // MiniCPM-V-2.6 (Efficient vision-language model)
        new ModelInfo
        {
            Id = "minicpm-v-2.6-8b-q4",
            Name = "MiniCPM-V 2.6 8B Q4",
            Description = "Efficient vision-language model with excellent performance for size",
            SizeBytes = 5_200_000_000, // ~4.9 GB
            Parameters = "8B",
            Quantization = "Q4_K_M",
            MinRamGB = 16,
            DownloadUrl = "https://huggingface.co/openbmb/MiniCPM-V-2_6-gguf/resolve/main/ggml-model-Q4_K_M.gguf",
            LocalPath = "models/minicpm-v-2.6-q4_k_m.gguf",
            IsBuiltIn = false,
            Family = "MiniCPM",
            License = "Apache 2.0",
            RecommendedContextSize = 8192,
            Tags = new List<string> { "vision" }
        }
    };

    /// <summary>
    /// Get a model by its ID
    /// </summary>
    public static ModelInfo? GetModelById(string id)
    {
        return AvailableModels.FirstOrDefault(m => m.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Get all built-in models
    /// </summary>
    public static List<ModelInfo> GetBuiltInModels()
    {
        return AvailableModels.Where(m => m.IsBuiltIn).ToList();
    }

    /// <summary>
    /// Get downloadable models
    /// </summary>
    public static List<ModelInfo> GetDownloadableModels()
    {
        return AvailableModels.Where(m => !string.IsNullOrEmpty(m.DownloadUrl)).ToList();
    }

    /// <summary>
    /// Get models by tag
    /// </summary>
    public static List<ModelInfo> GetModelsByTag(string tag)
    {
        return AvailableModels.Where(m => m.Tags.Contains(tag, StringComparer.OrdinalIgnoreCase)).ToList();
    }

    /// <summary>
    /// Get models by family
    /// </summary>
    public static List<ModelInfo> GetModelsByFamily(string family)
    {
        return AvailableModels.Where(m => m.Family.Equals(family, StringComparison.OrdinalIgnoreCase)).ToList();
    }
}
