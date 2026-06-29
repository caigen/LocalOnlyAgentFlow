# Quick Start Guide

Get your local LLM server running in just 2 steps! (Models are pre-installed!)

## Method A: With Pre-Installed Models (Easiest - 2 Steps!)

### Step 1: Start the Server

```bash
# Build and run
dotnet run --project src/LocalOnlyAgentFlow.API/LocalOnlyAgentFlow.API.csproj
```

### Step 2: Load a Pre-Installed Model

```bash
# Load Qwen 0.5B (smallest, fastest - recommended for first time)
# No download needed - it's already included!
curl -X POST http://localhost:5000/v1/models/qwen2.5-0.5b-instruct-q4/load
```

Done! The model is ready to use. Skip to [Test It](#test-it)

**Available Pre-Installed Models:**
- `qwen2.5-0.5b-instruct-q4` - 469 MB, ultra-fast
- `tinyllama-1.1b-chat-q4` - 638 MB, balanced
- `phi3-mini-4k-q4` - 2.3 GB, high quality

## Method B: Script-Based Setup

### Step 1: Download a Model

Choose a model based on your hardware:

**For most users (4-8GB RAM):**
```bash
# Windows PowerShell
.\scripts\download-model.ps1 -Model qwen

# Linux/macOS
./scripts/download-model.sh qwen
```

**For testing (minimal resources):**
```bash
# Windows PowerShell
.\scripts\download-model.ps1 -Model tinyllama

# Linux/macOS
./scripts/download-model.sh tinyllama
```

**For better quality (16GB+ RAM):**
```bash
# Windows PowerShell
.\scripts\download-model.ps1 -Model phi3

# Linux/macOS
./scripts/download-model.sh phi3
```

### Step 2: Configure

Edit [src/LocalOnlyAgentFlow.API/appsettings.json](src/LocalOnlyAgentFlow.API/appsettings.json) and set the model path:

```json
{
  "LLM": {
    "ModelPath": "models/qwen2.5-0.5b-instruct-q4_k_m.gguf",
    "Threads": 4
  }
}
```

**Tip**: Set `Threads` to match your CPU core count for best performance.

### Step 3: Run

```bash
# Build and run
dotnet run --project src/LocalOnlyAgentFlow.API/LocalOnlyAgentFlow.API.csproj
```

Wait for the log message: `LLM initialized successfully`

## Test It

Open a new terminal and try:

```bash
# Health check
curl http://localhost:5000/health

# Generate text
curl -X POST http://localhost:5000/v1/completions \
  -H "Content-Type: application/json" \
  -d '{"prompt": "The meaning of life is", "maxTokens": 50}'

# Chat
curl -X POST http://localhost:5000/v1/chat/completions \
  -H "Content-Type: application/json" \
  -d '{"messages": [{"role": "user", "content": "Tell me a joke"}], "maxTokens": 100}'
```

## What's Next?

- Read the full [README.md](README.md) for detailed documentation
- Explore API endpoints and parameters
- Try different models from [Hugging Face](https://huggingface.co/models?library=gguf)
- Tune performance settings in appsettings.json

## Troubleshooting

**Model not initializing?**
- Check the ModelPath in appsettings.json
- Ensure the model file exists and is complete
- Check logs for error messages

**Slow performance?**
- Increase `Threads` to match your CPU cores
- Try a smaller model (qwen or tinyllama)
- Reduce `ContextSize` if memory-limited

**Out of memory?**
- Use a smaller model
- Reduce `ContextSize` in appsettings.json
- Close other applications

Need help? Check the full [README.md](README.md) or open an issue!
