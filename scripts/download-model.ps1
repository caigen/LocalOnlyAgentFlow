# PowerShell script to download GGUF models from Hugging Face
param(
    [Parameter(Mandatory=$true)]
    [ValidateSet('tinyllama', 'qwen', 'phi3')]
    [string]$Model,

    [Parameter(Mandatory=$false)]
    [string]$OutputDir = "models"
)

# Create models directory if it doesn't exist
if (!(Test-Path $OutputDir)) {
    New-Item -ItemType Directory -Path $OutputDir | Out-Null
    Write-Host "Created directory: $OutputDir" -ForegroundColor Green
}

# Model URLs (using smaller quantized versions for faster downloads)
$models = @{
    'tinyllama' = @{
        name = 'tinyllama-1.1b-chat-v1.0.Q4_K_M.gguf'
        url = 'https://huggingface.co/TheBloke/TinyLlama-1.1B-Chat-v1.0-GGUF/resolve/main/tinyllama-1.1b-chat-v1.0.Q4_K_M.gguf'
    }
    'qwen' = @{
        name = 'qwen2.5-0.5b-instruct-q4_k_m.gguf'
        url = 'https://huggingface.co/Qwen/Qwen2.5-0.5B-Instruct-GGUF/resolve/main/qwen2.5-0.5b-instruct-q4_k_m.gguf'
    }
    'phi3' = @{
        name = 'Phi-3-mini-4k-instruct-q4.gguf'
        url = 'https://huggingface.co/microsoft/Phi-3-mini-4k-instruct-gguf/resolve/main/Phi-3-mini-4k-instruct-q4.gguf'
    }
}

$selectedModel = $models[$Model]
$outputPath = Join-Path $OutputDir $selectedModel.name

Write-Host "`nDownloading $($selectedModel.name)..." -ForegroundColor Cyan
Write-Host "URL: $($selectedModel.url)" -ForegroundColor Gray
Write-Host "Output: $outputPath`n" -ForegroundColor Gray

try {
    # Download the file
    Invoke-WebRequest -Uri $selectedModel.url -OutFile $outputPath -UseBasicParsing

    Write-Host "`nDownload completed successfully!" -ForegroundColor Green
    Write-Host "`nTo use this model, update your appsettings.json:" -ForegroundColor Yellow
    Write-Host @"
{
  "LLM": {
    "ModelPath": "$outputPath",
    ...
  }
}
"@ -ForegroundColor White
}
catch {
    Write-Host "`nError downloading model: $_" -ForegroundColor Red
    exit 1
}
