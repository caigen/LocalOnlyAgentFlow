# Custom Domain Configuration Guide

This guide explains how to configure custom URLs for your Local Only Agent Flow deployment on Azure.

## URL Options

### Option 1: Auto-Generated URL (Default)

Azure automatically generates a URL based on your app name and region.

**Format:** `https://{appName}-{uniqueSuffix}.{region}.azurecontainerapps.io`

**Example:** `https://localagentflow-abc123xyz.eastus.azurecontainerapps.io`

#### Customize the Auto-Generated URL

Control the subdomain by setting the `appName` parameter:

```powershell
# Creates: https://mychat-xyz789.eastus.azurecontainerapps.io
./deploy.ps1 -AppName "mychat" -Location "eastus"

# Creates: https://aiassistant-abc456.westus2.azurecontainerapps.io
./deploy.ps1 -AppName "aiassistant" -Location "westus2"
```

**Region affects the URL:**
- `eastus` → `.eastus.azurecontainerapps.io`
- `westus2` → `.westus2.azurecontainerapps.io`
- `westeurope` → `.westeurope.azurecontainerapps.io`

### Option 2: Custom Domain (Advanced)

Use your own domain name like `chat.yourdomain.com`.

## Setting Up a Custom Domain

### Prerequisites

1. **Own a domain** (from registrar like GoDaddy, Namecheap, Cloudflare, etc.)
2. **Access to DNS settings** for your domain
3. **SSL certificate** (Azure can provide a free managed certificate)

### Step 1: Deploy Without Custom Domain First

```powershell
# Initial deployment with auto-generated URL
./deploy.ps1 -ResourceGroupName "rg-localagentflow" -Location "eastus"
```

Note the auto-generated URL from the output. You'll need it for DNS configuration.

### Step 2: Add DNS Record

Add a CNAME record in your domain's DNS settings:

**Example for `chat.yourdomain.com`:**

| Type  | Name  | Value                                           | TTL  |
|-------|-------|-------------------------------------------------|------|
| CNAME | chat  | localagentflow-abc123.eastus.azurecontainerapps.io | 3600 |

**DNS Providers:**
- **Cloudflare:** DNS → Add record → Type: CNAME
- **GoDaddy:** DNS Management → Add → Type: CNAME
- **Namecheap:** Advanced DNS → Add new record → Type: CNAME

**Wait 5-10 minutes** for DNS propagation.

### Step 3: Get the Container App Resource ID

```bash
# Get resource ID
CONTAINER_APP_NAME=$(az containerapp list --resource-group rg-localagentflow --query [0].name -o tsv)
RESOURCE_ID=$(az containerapp show --name $CONTAINER_APP_NAME --resource-group rg-localagentflow --query id -o tsv)
echo $RESOURCE_ID
```

### Step 4: Add Custom Domain with Managed Certificate

```bash
# Add custom domain with free Azure-managed certificate
az containerapp hostname add \
    --resource-group rg-localagentflow \
    --name $CONTAINER_APP_NAME \
    --hostname chat.yourdomain.com

# Bind managed certificate (Azure provides free SSL)
az containerapp hostname bind \
    --resource-group rg-localagentflow \
    --name $CONTAINER_APP_NAME \
    --hostname chat.yourdomain.com \
    --environment $ENVIRONMENT_NAME \
    --validation-method CNAME
```

### Step 5: Verify

Visit your custom domain: `https://chat.yourdomain.com`

## Alternative: Deploy with Custom Domain from Start

### Step 1: Upload Your SSL Certificate (if you have one)

```bash
# If you have your own certificate
az containerapp env certificate upload \
    --resource-group rg-localagentflow \
    --name $ENV_NAME \
    --certificate-file /path/to/cert.pfx \
    --certificate-password "YourPassword"

# Get certificate ID
CERT_ID=$(az containerapp env certificate list \
    --resource-group rg-localagentflow \
    --name $ENV_NAME \
    --query "[0].id" -o tsv)
```

### Step 2: Deploy with Custom Domain

```bash
# Deploy with custom domain and certificate
az deployment group create \
    --resource-group rg-localagentflow \
    --template-file main.bicep \
    --parameters \
        appName=localagentflow \
        location=eastus \
        containerImage=yourregistry.azurecr.io/localagentflow:latest \
        customDomain=chat.yourdomain.com \
        certificateId=$CERT_ID
```

## Using Azure Front Door (Recommended for Production)

For advanced features like CDN, WAF, and global load balancing:

### Benefits

- **Global CDN**: Cache static assets worldwide
- **WAF**: Web Application Firewall protection
- **Custom SSL**: Use your own certificates easily
- **Better URLs**: Use apex domain (yourdomain.com, not chat.yourdomain.com)
- **DDoS Protection**: Built-in protection

### Setup

```bash
# 1. Create Front Door profile
az afd profile create \
    --resource-group rg-localagentflow \
    --profile-name myapp-frontdoor \
    --sku Standard_AzureFrontDoor

# 2. Add endpoint (this becomes your URL)
az afd endpoint create \
    --resource-group rg-localagentflow \
    --profile-name myapp-frontdoor \
    --endpoint-name myapp \
    --enabled-state Enabled

# Your URL: https://myapp-abc123.azurefd.net

# 3. Add custom domain
az afd custom-domain create \
    --resource-group rg-localagentflow \
    --profile-name myapp-frontdoor \
    --custom-domain-name mycustomdomain \
    --host-name chat.yourdomain.com \
    --certificate-type ManagedCertificate

# 4. Create origin group
az afd origin-group create \
    --resource-group rg-localagentflow \
    --profile-name myapp-frontdoor \
    --origin-group-name myapp-origin

# 5. Add Container App as origin
az afd origin create \
    --resource-group rg-localagentflow \
    --profile-name myapp-frontdoor \
    --origin-group-name myapp-origin \
    --origin-name containerapp-origin \
    --host-name localagentflow-abc123.eastus.azurecontainerapps.io \
    --origin-host-header localagentflow-abc123.eastus.azurecontainerapps.io \
    --priority 1 \
    --weight 1000 \
    --enabled-state Enabled

# 6. Create route
az afd route create \
    --resource-group rg-localagentflow \
    --profile-name myapp-frontdoor \
    --endpoint-name myapp \
    --route-name default-route \
    --origin-group myapp-origin \
    --supported-protocols Https \
    --https-redirect Enabled \
    --forwarding-protocol HttpsOnly
```

Now your app is available at:
- `https://myapp-abc123.azurefd.net` (Front Door URL)
- `https://chat.yourdomain.com` (Your custom domain)

## URL Configuration Summary

### Quick Reference

| Method | URL Format | Cost | Setup Time | Best For |
|--------|------------|------|------------|----------|
| **Auto-Generated** | `app-xyz.region.azurecontainerapps.io` | Free | 0 min | Testing, dev |
| **Custom via AppName** | `myapp-xyz.region.azurecontainerapps.io` | Free | 0 min | Dev/staging |
| **Custom Domain** | `chat.yourdomain.com` | ~$0-10/mo | 10-30 min | Production |
| **Azure Front Door** | `yourdomain.com` | ~$35/mo | 30-60 min | Enterprise |

### Examples

```powershell
# Simple: Auto-generated URL
./deploy.ps1 -AppName "chat"
# Result: https://chat-abc123.eastus.azurecontainerapps.io

# Better: Readable subdomain
./deploy.ps1 -AppName "ai-assistant"
# Result: https://ai-assistant-xyz789.eastus.azurecontainerapps.io

# Best: Your own domain (requires DNS setup)
# 1. Deploy first
./deploy.ps1 -AppName "myapp"
# 2. Add CNAME: chat.yourdomain.com → myapp-abc123.eastus.azurecontainerapps.io
# 3. Run: az containerapp hostname add ...
# Result: https://chat.yourdomain.com
```

## Troubleshooting

### Custom Domain Not Working

**Problem:** "Failed to validate domain ownership"
```bash
# Verify DNS is propagated
nslookup chat.yourdomain.com

# Should return the Container App URL
# If not, wait 5-30 minutes for DNS propagation
```

**Problem:** "Certificate validation failed"
```bash
# Ensure CNAME points to Container App URL, not an IP
# Use CNAME, not A record
```

**Problem:** "SSL certificate error"
```bash
# Azure managed certs take 10-15 minutes to provision
# Check status:
az containerapp hostname list \
    --resource-group rg-localagentflow \
    --name $CONTAINER_APP_NAME
```

### Front Door Issues

**Problem:** "Origin is unhealthy"
```bash
# Verify Container App is running
az containerapp show --name $CONTAINER_APP_NAME --resource-group rg-localagentflow --query properties.runningStatus

# Check health endpoint
curl https://your-containerapp-url.azurecontainerapps.io/health
```

## Security Best Practices

1. **Always use HTTPS** (enabled by default)
2. **Enable WAF** with Front Door for production
3. **Use managed certificates** (free and auto-renewed)
4. **Restrict origins** if using API keys
5. **Enable DDoS protection** for public apps

## Cost Optimization

- **Free**: Auto-generated URLs (Container Apps includes SSL)
- **~$0-10/month**: Custom domain with managed cert
- **~$35+/month**: Azure Front Door (includes CDN + WAF)

## Next Steps

- [Azure Container Apps Custom Domains](https://learn.microsoft.com/azure/container-apps/custom-domains-certificates)
- [Azure Front Door Documentation](https://learn.microsoft.com/azure/frontdoor/)
- [DNS Provider Guides](https://docs.github.com/en/pages/configuring-a-custom-domain-for-your-github-pages-site)
