# Model Validation Script
# Tests each model file for corruption by attempting to load it

$modelsToTest = @(
    @{ id = "codellama-7b-instruct-q4"; name = "CodeLlama 7B" },
    @{ id = "deepseek-coder-6.7b-instruct-q4"; name = "DeepSeek Coder 6.7B" },
    @{ id = "phi3-mini-4k-q4"; name = "Phi-3 Mini 4K" },
    @{ id = "qwen2.5-0.5b-instruct-q4"; name = "Qwen2.5 0.5B" },
    @{ id = "qwen2.5-coder-0.5b-instruct-q4"; name = "Qwen2.5 Coder 0.5B" },
    @{ id = "tinyllama-1.1b-chat-q4"; name = "TinyLlama 1.1B" }
)

$apiUrl = "http://localhost:5000"
$corruptedModels = @()
$corruptedFiles = @()

Write-Host "`n=== Model Validation Test ===" -ForegroundColor Cyan
Write-Host "Testing $($modelsToTest.Count) models for corruption...`n"

foreach ($model in $modelsToTest) {
    Write-Host "Testing: $($model.name) ($($model.id))" -ForegroundColor Yellow

    try {
        # Attempt to load the model
        $response = Invoke-WebRequest -Uri "$apiUrl/v1/models/$($model.id)/load" -Method POST -ErrorAction Stop -TimeoutSec 120

        if ($response.StatusCode -eq 200) {
            Write-Host "  ✓ Model loaded successfully" -ForegroundColor Green
        } else {
            Write-Host "  ⚠ Unexpected response: $($response.StatusCode)" -ForegroundColor Yellow
        }
    }
    catch {
        $errorMessage = $_.Exception.Message
        $responseContent = ""

        # Try to get more details from the response
        try {
            $responseContent = $_.ErrorDetails.Message
        } catch {}

        # Check if error indicates corruption
        if ($errorMessage -like "*corrupted*" -or $errorMessage -like "*incomplete*" -or
            $errorMessage -like "*not within the file bounds*" -or
            $responseContent -like "*corrupted*" -or $responseContent -like "*incomplete*" -or
            $responseContent -like "*not within the file bounds*") {
            Write-Host "  ❌ CORRUPTED" -ForegroundColor Red
            $corruptedModels += $model

            # Map model ID to file name
            $fileName = switch ($model.id) {
                "codellama-7b-instruct-q4" { "codellama-7b-instruct.Q4_K_M.gguf" }
                "deepseek-coder-6.7b-instruct-q4" { "deepseek-coder-6.7b-instruct.Q4_K_M.gguf" }
                "phi3-mini-4k-q4" { "Phi-3-mini-4k-instruct-q4.gguf" }
                "qwen2.5-0.5b-instruct-q4" { "qwen2.5-0.5b-instruct-q4_k_m.gguf" }
                "qwen2.5-coder-0.5b-instruct-q4" { "qwen2.5-coder-0.5b-instruct-q4_k_m.gguf" }
                "tinyllama-1.1b-chat-q4" { "tinyllama-1.1b-chat-v1.0.Q4_K_M.gguf" }
            }
            $corruptedFiles += $fileName
        } else {
            Write-Host "  ⚠ Error: $errorMessage" -ForegroundColor Yellow
        }
    }

    # Wait a bit between tests
    Start-Sleep -Seconds 2
}

Write-Host "`n=== Validation Complete ===" -ForegroundColor Cyan
Write-Host "Tested: $($modelsToTest.Count) models"
Write-Host "Corrupted: $($corruptedModels.Count) models`n"

if ($corruptedModels.Count -gt 0) {
    Write-Host "Corrupted models found:" -ForegroundColor Red
    foreach ($model in $corruptedModels) {
        Write-Host "  - $($model.name) ($($model.id))" -ForegroundColor Red
    }

    Write-Host "`nDeleting corrupted model files..." -ForegroundColor Yellow
    foreach ($file in $corruptedFiles) {
        $filePath = "src\LocalOnlyAgentFlow.API\models\$file"
        if (Test-Path $filePath) {
            try {
                Remove-Item $filePath -Force
                Write-Host "  ✓ Deleted: $file" -ForegroundColor Green
            } catch {
                Write-Host "  ❌ Failed to delete: $file - $($_.Exception.Message)" -ForegroundColor Red
            }
        } else {
            Write-Host "  ⚠ File not found: $file" -ForegroundColor Yellow
        }
    }
} else {
    Write-Host "All models are valid! ✓" -ForegroundColor Green
}
