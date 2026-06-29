# Stage 1: Build React Frontend
FROM node:18-alpine AS frontend-build
WORKDIR /app/web-ui

# Copy package files
COPY web-ui/package*.json ./
RUN npm ci

# Copy source and build
COPY web-ui/ ./
RUN npm run build

# Stage 2: Build .NET API
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api-build
WORKDIR /app

# Copy solution and project files
COPY LocalOnlyAgentFlow.slnx ./
COPY src/LocalOnlyAgentFlow.Models/*.csproj ./src/LocalOnlyAgentFlow.Models/
COPY src/LocalOnlyAgentFlow.ModelData/*.csproj ./src/LocalOnlyAgentFlow.ModelData/
COPY src/LocalOnlyAgentFlow.LLM/*.csproj ./src/LocalOnlyAgentFlow.LLM/
COPY src/LocalOnlyAgentFlow.API/*.csproj ./src/LocalOnlyAgentFlow.API/
COPY nuget.config ./

# Restore dependencies (using slnx file) with linux-x64 runtime
RUN dotnet restore LocalOnlyAgentFlow.slnx -r linux-x64

# Copy source code
COPY src/ ./src/

# Build and publish with Linux runtime to include native libraries
# Using self-contained to ensure LLamaSharp native binaries are included
RUN dotnet publish src/LocalOnlyAgentFlow.API/LocalOnlyAgentFlow.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    --runtime linux-x64 \
    --self-contained true

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

# Install dependencies required for llama.cpp native libraries
RUN apt-get update && apt-get install -y \
    libopenblas0 \
    libgomp1 \
    curl \
    && rm -rf /var/lib/apt/lists/*

# Copy published API
COPY --from=api-build /app/publish .

# Copy built frontend to wwwroot
COPY --from=frontend-build /app/src/LocalOnlyAgentFlow.API/wwwroot ./wwwroot

# NOTE: Bundled models are NOT included in the Docker image
# Models will need to be downloaded after deployment or mounted as volumes

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Expose port
EXPOSE 8080

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=40s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

# Run the application
ENTRYPOINT ["dotnet", "LocalOnlyAgentFlow.API.dll"]
