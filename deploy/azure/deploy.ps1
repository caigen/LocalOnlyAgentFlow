#!/usr/bin/env pwsh
<#
.SYNOPSIS
    One-click deployment script for Local Only Agent Flow to Azure Container Apps
.DESCRIPTION
    This script builds a Docker image, pushes it to Azure Container Registry,
    and deploys the application to Azure Container Apps.
.PARAMETER ResourceGroupName
    The name of the Azure resource group (will be created if it doesn't exist)
.PARAMETER Location
    The Azure region for deployment (default: eastus)
.PARAMETER AppName
    The name prefix for the application (default: localagentflow)
.PARAMETER SkipBuild
    Skip the Docker build step (use existing image)
.EXAMPLE
    ./deploy.ps1 -ResourceGroupName "rg-localagentflow" -Location "eastus"
#>

[CmdletBinding()]
param(
    [Parameter(Mandatory=$false)]
    [string]$ResourceGroupName = "rg-localagentflow-$(Get-Random -Minimum 1000 -Maximum 9999)",

    [Parameter(Mandatory=$false)]
    [string]$Location = "eastus",

    [Parameter(Mandatory=$false)]
    [string]$AppName = "localagentflow",

    [Parameter(Mandatory=$false)]
    [switch]$SkipBuild
)

$ErrorActionPreference = "Stop"

# Color functions
function Write-Info { Write-Host "ℹ️  $args" -ForegroundColor Cyan }
function Write-Success { Write-Host "✅ $args" -ForegroundColor Green }
function Write-Warning { Write-Host "⚠️  $args" -ForegroundColor Yellow }
function Write-Error { Write-Host "❌ $args" -ForegroundColor Red }

Write-Info "Starting deployment of Local Only Agent Flow to Azure..."

# Check prerequisites
Write-Info "Checking prerequisites..."

# Check Azure CLI
if (!(Get-Command az -ErrorAction SilentlyContinue)) {
    Write-Error "Azure CLI not found. Please install: https://docs.microsoft.com/cli/azure/install-azure-cli"
    exit 1
}

# Check Docker
if (!(Get-Command docker -ErrorAction SilentlyContinue)) {
    Write-Error "Docker not found. Please install: https://www.docker.com/get-started"
    exit 1
}

Write-Success "Prerequisites check passed"

# Login to Azure
Write-Info "Checking Azure login status..."
$account = az account show 2>$null | ConvertFrom-Json
if (!$account) {
    Write-Info "Not logged in. Starting Azure login..."
    az login
    $account = az account show | ConvertFrom-Json
}
Write-Success "Logged in as: $($account.user.name)"
Write-Info "Subscription: $($account.name) ($($account.id))"

# Create resource group
Write-Info "Creating resource group '$ResourceGroupName' in '$Location'..."
az group create --name $ResourceGroupName --location $Location --output none
Write-Success "Resource group ready"

# Create Azure Container Registry
$acrName = $AppName.ToLower() + "acr" + (Get-Random -Minimum 1000 -Maximum 9999)
Write-Info "Creating Azure Container Registry '$acrName'..."
az acr create `
    --resource-group $ResourceGroupName `
    --name $acrName `
    --sku Basic `
    --admin-enabled true `
    --output none
Write-Success "Container registry created"

# Get ACR credentials
Write-Info "Getting ACR credentials..."
$acrCreds = az acr credential show --name $acrName | ConvertFrom-Json
$acrServer = "$acrName.azurecr.io"
$acrUsername = $acrCreds.username
$acrPassword = $acrCreds.passwords[0].value

# Build and push Docker image
$imageName = "$acrServer/${AppName}:latest"

if (!$SkipBuild) {
    Write-Info "Building Docker image..."
    Write-Warning "This will include ~9 GB of model files and may take 10-20 minutes..."

    # Navigate to project root
    $scriptPath = Split-Path -Parent $PSCommandPath
    $projectRoot = Split-Path -Parent (Split-Path -Parent $scriptPath)
    Push-Location $projectRoot

    docker build -t $imageName . --platform linux/amd64
    if ($LASTEXITCODE -ne 0) {
        Write-Error "Docker build failed"
        Pop-Location
        exit 1
    }
    Pop-Location
    Write-Success "Docker image built"

    # Login to ACR
    Write-Info "Logging in to Azure Container Registry..."
    az acr login --name $acrName

    # Push image
    Write-Info "Pushing image to Azure Container Registry..."
    Write-Warning "Pushing ~10 GB image may take 15-30 minutes depending on your connection..."
    docker push $imageName
    if ($LASTEXITCODE -ne 0) {
        Write-Error "Docker push failed"
        exit 1
    }
    Write-Success "Image pushed to registry"
} else {
    Write-Warning "Skipping build step (using existing image)"
}

# Deploy to Azure Container Apps
Write-Info "Deploying to Azure Container Apps..."
$deploymentName = "deploy-$(Get-Date -Format 'yyyyMMddHHmmss')"

az deployment group create `
    --resource-group $ResourceGroupName `
    --name $deploymentName `
    --template-file "$PSScriptRoot/main.bicep" `
    --parameters `
        appName=$AppName `
        location=$Location `
        containerImage=$imageName `
        containerRegistryServer=$acrServer `
        containerRegistryUsername=$acrUsername `
        containerRegistryPassword=$acrPassword `
        cpuCores="2.0" `
        memorySize="4.0" `
        minReplicas=1 `
        maxReplicas=3 `
    --output json | ConvertFrom-Json | Set-Variable deployment

if ($LASTEXITCODE -ne 0) {
    Write-Error "Deployment failed"
    exit 1
}

# Get output
$appUrl = ($deployment.properties.outputs.containerAppUrl.value)

Write-Success "Deployment completed successfully!"
Write-Info ""
Write-Info "=================================="
Write-Info "  Deployment Summary"
Write-Info "=================================="
Write-Info "Resource Group: $ResourceGroupName"
Write-Info "Location: $Location"
Write-Info "Container Registry: $acrServer"
Write-Info "Application URL: $appUrl"
Write-Info ""
Write-Success "Your application is now running on Azure!"
Write-Info "Open this URL in your browser: $appUrl"
Write-Info ""
Write-Warning "Note: First startup may take 30-60 seconds as models load into memory"
Write-Info ""
Write-Info "To view logs:"
Write-Info "  az containerapp logs show --name $($deployment.properties.outputs.containerAppName.value) --resource-group $ResourceGroupName --follow"
Write-Info ""
Write-Info "To delete all resources:"
Write-Info "  az group delete --name $ResourceGroupName --yes --no-wait"
