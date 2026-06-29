# Model Management Guide

The Local Only Agent Flow includes a comprehensive model management system with **3 pre-installed models** (~3.4 GB total) and support for downloading additional models on-demand.

## Pre-Installed Models ✅

The system includes three **pre-installed models** bundled in the `bundled-models/` directory - ready to use immediately!

### 1. Qwen2.5 0.5B Instruct (Recommended for Beginners) - ✅ PRE-INSTALLED
- **Size**: ~469 MB
- **Parameters**: 0.5B
- **RAM Required**: 2GB
- **Best For**: Testing, learning, ultra-fast inference
- **License**: Apache 2.0
- **Status**: Already included - no download needed!

### 2. TinyLlama 1.1B Chat - ✅ PRE-INSTALLED
- **Size**: ~638 MB
- **Parameters**: 1.1B
- **RAM Required**: 2GB
- **Best For**: General chat, good speed/quality balance
- **License**: Apache 2.0
- **Status**: Already included - no download needed!

### 3. Phi-3 Mini 4K - ✅ PRE-INSTALLED
- **Size**: ~2.3 GB
- **Parameters**: 3.8B
- **RAM Required**: 4GB
- **Best For**: Higher quality responses, still consumer-friendly
- **License**: MIT
- **Status**: Already included - no download needed!

## Additional Downloadable Models

The system also supports these additional models (not built-in by default):

- **Llama 3.2 1B Instruct** (~715 MB, 1B parameters)
- **Gemma 2 2B Instruct** (~1.5 GB, 2B parameters)
- **Mistral 7B Instruct** (~3.9 GB, 7B parameters)

## API Endpoints

### List All Models

Get all available models with their download status:

```bash
curl http://localhost:5000/v1/models
```

Response:
```json
[
  {
    "id": "qwen2.5-0.5b-instruct-q4",
    "name": "Qwen2.5 0.5B Instruct Q4",
    "description": "Ultra-fast tiny model, perfect for testing...",
    "sizeBytes": 352000000,
    "parameters": "0.5B",
    "quantization": "Q4_K_M",
    "minRamGB": 2,
    "isBuiltIn": true,
    "isDownloaded": false,
    "family": "Qwen",
    "tags": ["tiny", "fast", "beginner-friendly"]
  },
  ...
]
```

### Get Built-In Models Only

```bash
curl http://localhost:5000/v1/models/builtin
```

### Get Specific Model

```bash
curl http://localhost:5000/v1/models/qwen2.5-0.5b-instruct-q4
```

### Download a Model

Download a model by ID:

```bash
curl -X POST http://localhost:5000/v1/models/qwen2.5-0.5b-instruct-q4/download
```

Response:
```json
{
  "message": "Model downloaded successfully",
  "modelId": "qwen2.5-0.5b-instruct-q4",
  "path": "models/qwen2.5-0.5b-instruct-q4_k_m.gguf"
}
```

### Check Download Status

Monitor download progress:

```bash
curl http://localhost:5000/v1/models/qwen2.5-0.5b-instruct-q4/status
```

Response:
```json
{
  "isDownloaded": true,
  "isDownloading": false,
  "progressPercentage": 100.0,
  "bytesDownloaded": 352000000,
  "totalBytes": 352000000,
  "error": null
}
```

### Load a Model

Load a downloaded model into the LLM service:

```bash
curl -X POST http://localhost:5000/v1/models/qwen2.5-0.5b-instruct-q4/load
```

This will initialize the LLM service with the selected model.

### Delete a Model

Remove a downloaded model to free up space:

```bash
curl -X DELETE http://localhost:5000/v1/models/qwen2.5-0.5b-instruct-q4
```

## Quick Start Workflow

### With Pre-Installed Models (Fastest - 2 Steps!)

### 1. Load a Pre-Installed Model (No Download Needed!)

```bash
# Load the smallest pre-installed model (Qwen 0.5B)
curl -X POST http://localhost:5000/v1/models/qwen2.5-0.5b-instruct-q4/load
```

### 2. Start Using It!

```bash
curl -X POST http://localhost:5000/v1/chat/completions \
  -H "Content-Type: application/json" \
  -d '{
    "messages": [{"role": "user", "content": "Hello!"}],
    "maxTokens": 50
  }'
```

That's it! Pre-installed models are ready immediately.

### To Download Additional Models

For models beyond the 3 pre-installed ones:

```bash
# 1. Check available models
curl http://localhost:5000/v1/models

# 2. Download an additional model
curl -X POST http://localhost:5000/v1/models/llama3.2-1b-instruct-q4/download

# 3. Load it
curl -X POST http://localhost:5000/v1/models/llama3.2-1b-instruct-q4/load
```

## Model Selection Guide

### For Testing & Learning
**Choose**: Qwen2.5 0.5B
- Smallest size, fastest download
- Quick inference
- Good for understanding the API

### For General Use
**Choose**: TinyLlama 1.1B or Phi-3 Mini
- Better response quality
- Still fast on consumer hardware
- Good balance of size and capability

### For Best Quality
**Choose**: Mistral 7B
- Highest quality responses
- Requires more RAM (6GB+)
- Slower inference

## Model Families

### Qwen (Alibaba)
- Efficient and fast
- Good multilingual support
- Apache 2.0 license

### TinyLlama
- Based on Llama architecture
- Optimized for small size
- Apache 2.0 license

### Phi (Microsoft)
- Excellent performance for size
- Strong reasoning capabilities
- MIT license

### Llama (Meta)
- Industry-leading quality
- Excellent instruction following
- Community license

### Gemma (Google)
- Advanced reasoning
- Large context window
- Google ToS

### Mistral
- High-quality 7B model
- General purpose
- Apache 2.0 license

## Storage Requirements

### Pre-Installed Models
Total size: **~3.4 GB** (already included in `bundled-models/` directory)
- Qwen 0.5B: 469 MB ✅ PRE-INSTALLED
- TinyLlama 1.1B: 638 MB ✅ PRE-INSTALLED
- Phi-3 Mini: 2.3 GB ✅ PRE-INSTALLED

These are included with the application and ready to use immediately.

### Downloaded Models
Additional models you download via API are stored in the `models/` directory.

## Programmatic Usage (C#)

```csharp
// Get model service
var modelService = app.Services.GetRequiredService<IModelService>();

// List models
var models = modelService.GetAvailableModels();

// Download a model
await modelService.DownloadModelAsync("qwen2.5-0.5b-instruct-q4");

// Check if downloaded
bool isDownloaded = modelService.IsModelDownloaded("qwen2.5-0.5b-instruct-q4");

// Get model path
string? path = modelService.GetModelPath("qwen2.5-0.5b-instruct-q4");

// Delete model
await modelService.DeleteModelAsync("qwen2.5-0.5b-instruct-q4");
```

## Troubleshooting

### Model download fails
- Check internet connection
- Ensure sufficient disk space
- Try downloading again (partial downloads are cleaned up automatically)

### Model won't load
- Verify the model is downloaded: `GET /v1/models/{modelId}`
- Check available RAM matches model requirements
- Review server logs for detailed error messages

### Out of disk space
- Delete unused models: `DELETE /v1/models/{modelId}`
- Keep only the models you need
- Smaller models (Qwen 0.5B, TinyLlama 1.1B) are recommended for limited storage

### Slow download speeds
- Downloads come directly from Hugging Face
- Speed depends on your internet connection
- Consider downloading smaller models first

## Advanced: Adding Custom Models

To add your own models to the registry, edit [ModelRegistry.cs](src/LocalOnlyAgentFlow.ModelData/ModelRegistry.cs) and add a new `ModelInfo` entry to the `AvailableModels` list.

Example:
```csharp
new ModelInfo
{
    Id = "my-custom-model",
    Name = "My Custom Model",
    Description = "A custom model",
    SizeBytes = 1_000_000_000,
    Parameters = "1B",
    Quantization = "Q4_K_M",
    MinRamGB = 2,
    DownloadUrl = "https://example.com/model.gguf",
    IsBuiltIn = false,
    Family = "Custom",
    License = "MIT",
    RecommendedContextSize = 2048,
    Tags = new List<string> { "custom" }
}
```

## Next Steps

- See [README.md](README.md) for general usage
- See [QUICKSTART.md](QUICKSTART.md) for quick setup
- Check [API documentation](README.md#api-endpoints) for inference endpoints
