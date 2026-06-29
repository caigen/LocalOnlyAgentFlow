# Azure Deployment Guide

This guide explains how to deploy the Local Only Agent Flow application to Azure Container Apps using the one-click deployment script.

## Overview

The deployment creates the following Azure resources:
- **Azure Container Registry (ACR)**: Stores your Docker image
- **Azure Container Apps Environment**: Managed environment for your containers
- **Azure Container App**: Runs your application
- **Log Analytics Workspace**: Stores application logs

## Prerequisites

Before deploying, ensure you have:

1. **Azure CLI** installed
   ```bash
   # Install Azure CLI
   # Windows: https://docs.microsoft.com/cli/azure/install-azure-cli-windows
   # macOS: brew install azure-cli
   # Linux: curl -sL https://aka.ms/InstallAzureCLIDeb | sudo bash
   ```

2. **Docker** installed and running
   ```bash
   # Verify Docker is running
   docker --version
   ```

3. **Azure Subscription** with sufficient permissions to create resources

4. **~10 GB of disk space** for the Docker image (includes all 6 models)

## Quick Start - One-Click Deployment

The simplest way to deploy is using the PowerShell script:

```powershell
# Navigate to deployment directory
cd deploy/azure

# Run the deployment script
./deploy.ps1 -ResourceGroupName "rg-localagentflow" -Location "eastus"
```

The script will:
1. Check prerequisites ✅
2. Create Azure resources ✅
3. Build Docker image (~10-20 minutes) ✅
4. Push to Azure Container Registry (~15-30 minutes) ✅
5. Deploy to Azure Container Apps ✅
6. Provide you with the application URL ✅

### Script Parameters

```powershell
./deploy.ps1 `
    -ResourceGroupName "rg-localagentflow" `   # Resource group name (created if doesn't exist)
    -Location "eastus" `                       # Azure region
    -AppName "localagentflow" `                # App name prefix
    -SkipBuild                                 # Skip Docker build (use existing image)
```

### Supported Azure Regions

Recommended regions for Azure Container Apps:
- `eastus` (US East)
- `westus2` (US West 2)
- `centralus` (US Central)
- `northeurope` (North Europe)
- `westeurope` (West Europe)
- `southeastasia` (Southeast Asia)

Check availability: https://azure.microsoft.com/global-infrastructure/services/?products=container-apps

## Manual Deployment Steps

If you prefer manual control, follow these steps:

### 1. Build the Docker Image

```bash
# From project root
docker build -t localagentflow:latest . --platform linux/amd64
```

**Note:** This builds a ~10 GB image including all 6 models.

### 2. Create Azure Container Registry

```bash
# Login to Azure
az login

# Create resource group
az group create --name rg-localagentflow --location eastus

# Create container registry
az acr create \
    --resource-group rg-localagentflow \
    --name localagentflowacr1234 \
    --sku Basic \
    --admin-enabled true
```

### 3. Push Image to ACR

```bash
# Tag image
docker tag localagentflow:latest localagentflowacr1234.azurecr.io/localagentflow:latest

# Login to ACR
az acr login --name localagentflowacr1234

# Push image (~15-30 minutes)
docker push localagentflowacr1234.azurecr.io/localagentflow:latest
```

### 4. Deploy with Bicep

```bash
# Get ACR credentials
ACR_USERNAME=$(az acr credential show --name localagentflowacr1234 --query username -o tsv)
ACR_PASSWORD=$(az acr credential show --name localagentflowacr1234 --query passwords[0].value -o tsv)

# Deploy
az deployment group create \
    --resource-group rg-localagentflow \
    --template-file main.bicep \
    --parameters \
        appName=localagentflow \
        location=eastus \
        containerImage=localagentflowacr1234.azurecr.io/localagentflow:latest \
        containerRegistryServer=localagentflowacr1234.azurecr.io \
        containerRegistryUsername=$ACR_USERNAME \
        containerRegistryPassword=$ACR_PASSWORD
```

## Configuration

### Resource Sizing

The default configuration allocates:
- **CPU**: 2.0 cores
- **Memory**: 4.0 GB
- **Replicas**: 1-3 (auto-scaling)

For larger models or higher load, adjust in `main.bicep`:

```bicep
param cpuCores string = '2.0'    // Increase for better performance
param memorySize string = '4.0'  // Increase if running out of memory
param minReplicas int = 1        // Minimum instances
param maxReplicas int = 5        // Maximum instances for scaling
```

### Environment Variables

Configure in `main.bicep` under `template.containers[0].env`:

```bicep
env: [
    {
        name: 'ASPNETCORE_ENVIRONMENT'
        value: 'Production'
    }
    {
        name: 'LLM__ContextSize'
        value: '8192'                // Token context size
    }
    {
        name: 'LLM__Threads'
        value: '4'                   // CPU threads for inference
    }
]
```

## Post-Deployment

### Access Your Application

After deployment, the script will output the application URL:
```
Application URL: https://localagentflow-abc123.eastus.azurecontainerapps.io
```

Open this URL in your browser to access the web interface.

**Note:** First startup may take 30-60 seconds as the application initializes.

### View Logs

```bash
# Get container app name
CONTAINER_APP_NAME=$(az containerapp list --resource-group rg-localagentflow --query [0].name -o tsv)

# Stream logs
az containerapp logs show \
    --name $CONTAINER_APP_NAME \
    --resource-group rg-localagentflow \
    --follow
```

### Monitor Performance

```bash
# View metrics
az containerapp show \
    --name $CONTAINER_APP_NAME \
    --resource-group rg-localagentflow \
    --query properties.configuration.ingress
```

### Update Application

To deploy a new version:

```bash
# Rebuild and push image
docker build -t localagentflowacr1234.azurecr.io/localagentflow:latest .
docker push localagentflowacr1234.azurecr.io/localagentflow:latest

# Restart container app (pulls new image)
az containerapp update \
    --name $CONTAINER_APP_NAME \
    --resource-group rg-localagentflow \
    --image localagentflowacr1234.azurecr.io/localagentflow:latest
```

## Cost Estimation

Approximate monthly costs (as of 2025):

| Resource | Estimated Cost |
|----------|----------------|
| Container Apps (2 vCPU, 4 GB, always-on) | ~$60/month |
| Container Registry (Basic) | ~$5/month |
| Log Analytics (30-day retention) | ~$10/month |
| **Total** | **~$75/month** |

Costs vary by region and usage. Use the [Azure Pricing Calculator](https://azure.microsoft.com/pricing/calculator/) for accurate estimates.

### Cost Optimization Tips

1. **Use scale-to-zero**: Set `minReplicas=0` to save costs when not in use
2. **Reduce retention**: Lower Log Analytics retention to 7 days
3. **Choose cheaper regions**: Some regions are less expensive
4. **Delete when not needed**: Use `az group delete` to remove all resources

## Troubleshooting

### Build Issues

**Problem:** Docker build fails with "no space left on device"
```bash
# Clean up Docker
docker system prune -a --volumes
```

**Problem:** Build is very slow
```bash
# The ~10 GB of models take time to copy. This is expected.
# Consider building on a machine with fast disk I/O.
```

### Push Issues

**Problem:** Docker push is very slow
```bash
# Expected - you're uploading ~10 GB.
# Use a fast internet connection.
# Time varies: 10-60 minutes depending on upload speed.
```

### Deployment Issues

**Problem:** Container app fails to start
```bash
# Check logs
az containerapp logs show --name $CONTAINER_APP_NAME --resource-group rg-localagentflow --tail 100
```

**Problem:** "Out of memory" errors
```bash
# Increase memory in main.bicep:
param memorySize string = '8.0'  # Increase to 8 GB
```

**Problem:** Application is slow
```bash
# Increase CPU cores in main.bicep:
param cpuCores string = '4.0'  # Increase to 4 cores
```

## Alternative: Deploy Without Models

To reduce image size, you can deploy without pre-installed models and download them on-demand:

1. Comment out this line in `Dockerfile`:
   ```dockerfile
   # COPY bundled-models/ ./bundled-models/
   ```

2. Models will be downloaded when users load them in the UI
3. Image size: ~1 GB instead of ~10 GB
4. Faster build and push times
5. **Downside:** First model load will be slower

## Clean Up

To delete all resources:

```bash
# Delete resource group (deletes all contained resources)
az group delete --name rg-localagentflow --yes --no-wait
```

This removes:
- Container App
- Container Apps Environment
- Container Registry (including images)
- Log Analytics Workspace

## Security Considerations

1. **HTTPS Only**: Container Apps provides automatic HTTPS
2. **Managed Identity**: Consider using managed identity instead of ACR passwords
3. **Secrets**: Use Azure Key Vault for sensitive configuration
4. **Network Security**: Enable VNet integration for private access
5. **Authentication**: Add Azure AD authentication if needed

## Next Steps

- **Custom Domain**: [Configure custom domain](https://learn.microsoft.com/azure/container-apps/custom-domains-managed-certificates)
- **CI/CD**: Set up GitHub Actions for automated deployments
- **Monitoring**: Configure Application Insights for detailed telemetry
- **Scaling**: Adjust scaling rules based on your traffic patterns

## Support

- [Azure Container Apps Documentation](https://learn.microsoft.com/azure/container-apps/)
- [Report Issues](https://github.com/your-repo/issues)
- [Azure Support](https://azure.microsoft.com/support/)
