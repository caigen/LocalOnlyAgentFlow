# Local Only Agent Flow

A local LLM server system with task management capabilities that runs open-source large language models on consumer-level PCs.

## Quick Start

### 1. Clone the Repository

```bash
git clone <repository-url>
cd LocalOnlyAgentFlow
```

### 2. Start the Backend

```bash
cd src/LocalOnlyAgentFlow.API
dotnet run
```

The backend API will start on http://localhost:5000

### 3. Start the Frontend

Open a new terminal:

```bash
cd web-ui
npm install  # First time only
npm run dev
```

The frontend will start on http://localhost:3000

### 4. Open in Browser

Navigate to: **http://localhost:3000**

## Features

- **Standard Chat** - Chat with locally-hosted LLM models
- **Prompt Enhancement** - AI-powered prompt improvement workflow
- **Task Manager** - Schedule and manage recurring AI tasks
- **Machine Info** - View hardware capabilities and model compatibility

## Prerequisites

- .NET 10.0 SDK
- Node.js 18+
- Minimum 4GB RAM (8GB+ recommended)
