# Model Download Scripts

Helper scripts to download GGUF models from Hugging Face.

## Usage

### Windows (PowerShell)

```powershell
# Download TinyLlama (1.1B parameters, ~700MB)
.\scripts\download-model.ps1 -Model tinyllama

# Download Qwen2.5 (0.5B parameters, ~350MB)
.\scripts\download-model.ps1 -Model qwen

# Download Phi-3 (3.8B parameters, ~2.3GB)
.\scripts\download-model.ps1 -Model phi3

# Specify custom output directory
.\scripts\download-model.ps1 -Model tinyllama -OutputDir "C:\MyModels"
```

### Linux/macOS (Bash)

```bash
# Download TinyLlama (1.1B parameters, ~700MB)
./scripts/download-model.sh tinyllama

# Download Qwen2.5 (0.5B parameters, ~350MB)
./scripts/download-model.sh qwen

# Download Phi-3 (3.8B parameters, ~2.3GB)
./scripts/download-model.sh phi3
```

## Available Models

### TinyLlama (tinyllama)
- **Size**: ~700MB (Q4_K_M quantization)
- **Parameters**: 1.1B
- **Best for**: Testing, learning, resource-constrained systems
- **RAM required**: ~2GB

### Qwen2.5 (qwen)
- **Size**: ~350MB (Q4_K_M quantization)
- **Parameters**: 0.5B
- **Best for**: Ultra-fast inference, minimal resource usage
- **RAM required**: ~1.5GB

### Phi-3 (phi3)
- **Size**: ~2.3GB (Q4 quantization)
- **Parameters**: 3.8B
- **Best for**: Better quality responses, still runs on consumer hardware
- **RAM required**: ~4GB

## Manual Download

If you prefer to download models manually:

1. Visit [Hugging Face Models](https://huggingface.co/models?library=gguf)
2. Search for a GGUF model
3. Download the `.gguf` file
4. Place it in the `models/` directory
5. Update `appsettings.json` with the model path

## Quantization Levels

The scripts download Q4_K_M quantized models for a balance of size and quality. Other quantization options:

- **Q2_K**: Smallest size, lowest quality (~2 bits per weight)
- **Q4_K_M**: Good balance (recommended) (~4 bits per weight)
- **Q5_K_M**: Better quality, larger size (~5 bits per weight)
- **Q8_0**: Best quality, largest size (~8 bits per weight)
- **F16**: Half precision, very large (~16 bits per weight)

For different quantization levels, download directly from Hugging Face.

## Troubleshooting

### Download fails
- Check your internet connection
- Ensure you have enough disk space
- Try downloading directly from the Hugging Face website

### Model doesn't work
- Verify the file downloaded completely (check file size)
- Ensure the model path in `appsettings.json` is correct
- Check that the file has a `.gguf` extension
