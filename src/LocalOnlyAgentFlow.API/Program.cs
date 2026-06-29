using LocalOnlyAgentFlow.LLM;
using LocalOnlyAgentFlow.Models;
using LocalOnlyAgentFlow.ModelData;
using LocalOnlyAgentFlow.Tasks.Data;
using LocalOnlyAgentFlow.Tasks.Services;
using LocalOnlyAgentFlow.Tasks.Scheduling;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Register LLM configuration
builder.Services.Configure<LLMConfig>(builder.Configuration.GetSection("LLM"));

// Register Model Service as singleton
builder.Services.AddSingleton<IModelService>(sp =>
{
    var logger = sp.GetService<ILogger<ModelService>>();
    var modelsDir = Path.Combine(Directory.GetCurrentDirectory(), "models");
    return new ModelService(modelsDir, logger);
});

// Register Machine Capability Service as singleton
builder.Services.AddSingleton<IMachineCapabilityService, MachineCapabilityService>();

// Register Model Router as singleton (manages pool of LLM instances)
builder.Services.AddSingleton<IModelRouter>(sp =>
{
    var logger = sp.GetService<ILogger<ModelRouter>>();
    return new ModelRouter(logger);
});

// Register Prompt Enhancement Services
builder.Services.AddSingleton<IPromptEnhancer>(sp =>
{
    var modelRouter = sp.GetRequiredService<IModelRouter>();
    var logger = sp.GetService<ILogger<PromptEnhancer>>();
    return new PromptEnhancer(modelRouter, logger);
});

builder.Services.AddSingleton<IPromptReviewer>(sp =>
{
    var modelRouter = sp.GetRequiredService<IModelRouter>();
    var logger = sp.GetService<ILogger<PromptReviewer>>();
    return new PromptReviewer(modelRouter, logger);
});

builder.Services.AddSingleton<IPromptEnhancementService>(sp =>
{
    var enhancer = sp.GetRequiredService<IPromptEnhancer>();
    var reviewer = sp.GetRequiredService<IPromptReviewer>();
    var logger = sp.GetService<ILogger<PromptEnhancementService>>();
    return new PromptEnhancementService(enhancer, reviewer, logger);
});

// Register Task Manager Services
var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "tasks.db");
builder.Services.AddDbContext<TaskDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddHostedService<TaskSchedulerService>();

var app = builder.Build();

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<TaskDbContext>();
    dbContext.Database.EnsureCreated();
    app.Logger.LogInformation("Task database initialized at {DbPath}", dbPath);
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors();

// Serve static files from wwwroot (React build output)
app.UseDefaultFiles();
app.UseStaticFiles();

// Get model router for use in endpoints
var modelRouter = app.Services.GetRequiredService<IModelRouter>();

app.Logger.LogInformation("Model Router initialized. Models will be loaded on-demand through API endpoints.");

// Health check endpoint
app.MapGet("/health", ([FromServices] IModelRouter router) =>
{
    var loadedModels = router.GetLoadedModels();
    return Results.Ok(new
    {
        status = loadedModels.Count > 0 ? "ready" : "initializing",
        loadedModels = loadedModels.Count,
        models = loadedModels,
        timestamp = DateTime.UtcNow
    });
})
.WithName("HealthCheck")
.WithDescription("Check the health status and loaded models");

// Text completion endpoint - Not implemented with Model Router
// Use chat completions with ModelId instead
app.MapPost("/v1/completions", async (
    [FromBody] CompletionRequest request) =>
{
    return Results.Problem(
        statusCode: StatusCodes.Status501NotImplemented,
        title: "Not Implemented",
        detail: "Text completions are not supported with Model Router. Use /v1/chat/completions with modelId instead."
    );
})
.WithName("TextCompletion")
.WithDescription("Legacy endpoint - use chat completions instead");

// Chat completion endpoint
app.MapPost("/v1/chat/completions", async (
    [FromBody] ChatRequest request,
    [FromServices] IModelRouter modelRouter,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrEmpty(request.ModelId))
    {
        return Results.BadRequest(new { error = "ModelId is required" });
    }

    if (!modelRouter.IsModelLoaded(request.ModelId))
    {
        return Results.Problem(
            statusCode: StatusCodes.Status503ServiceUnavailable,
            title: "Service Unavailable",
            detail: $"Model '{request.ModelId}' is not loaded. Please load it first."
        );
    }

    if (request.Messages == null || request.Messages.Count == 0)
    {
        return Results.BadRequest(new { error = "At least one message is required" });
    }

    try
    {
        var response = await modelRouter.ChatAsync(request.ModelId, request, cancellationToken);
        return Results.Ok(response);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Error during chat completion for model {ModelId}", request.ModelId);
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Chat Completion Error",
            detail: ex.Message
        );
    }
})
.WithName("ChatCompletion")
.WithDescription("Generate chat completion from conversation history");

// Prompt Enhancement Endpoint
app.MapPost("/v1/prompt/enhance", async (
    [FromBody] PromptEnhancementRequest request,
    [FromQuery] string enhancerModelId,
    [FromQuery] string? reviewerModelId = null,
    [FromQuery] bool enableReview = true,
    [FromServices] IPromptEnhancementService enhancementService = null!,
    [FromServices] IModelRouter modelRouter = null!,
    CancellationToken cancellationToken = default) =>
{
    if (string.IsNullOrWhiteSpace(request.RawPrompt))
    {
        return Results.BadRequest(new { error = "RawPrompt is required" });
    }

    if (string.IsNullOrWhiteSpace(enhancerModelId))
    {
        return Results.BadRequest(new { error = "enhancerModelId query parameter is required" });
    }

    if (!modelRouter.IsModelLoaded(enhancerModelId))
    {
        return Results.Problem(
            statusCode: StatusCodes.Status503ServiceUnavailable,
            title: "Service Unavailable",
            detail: $"Enhancer model '{enhancerModelId}' is not loaded. Please load it first."
        );
    }

    if (enableReview)
    {
        if (string.IsNullOrWhiteSpace(reviewerModelId))
        {
            return Results.BadRequest(new { error = "reviewerModelId query parameter is required when enableReview is true" });
        }

        if (!modelRouter.IsModelLoaded(reviewerModelId))
        {
            return Results.Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Service Unavailable",
                detail: $"Reviewer model '{reviewerModelId}' is not loaded. Please load it first."
            );
        }
    }

    var config = new PromptEnhancementConfig
    {
        EnhancerModelId = enhancerModelId,
        ReviewerModelId = reviewerModelId ?? string.Empty,
        EnableReview = enableReview,
        MaxTokens = request.MaxTokens,
        Temperature = request.Temperature,
        TopP = request.TopP
    };

    try
    {
        var response = await enhancementService.ProcessPromptAsync(config, request, cancellationToken);
        return Results.Ok(response);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Error during prompt enhancement");
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Prompt Enhancement Error",
            detail: ex.Message
        );
    }
})
.WithName("EnhancePrompt")
.WithDescription("Enhance user prompt with intention identification and review");

// Model Management Endpoints

// Get all available models
app.MapGet("/v1/models", ([FromServices] IModelService modelService) =>
{
    var models = modelService.GetAvailableModels();
    return Results.Ok(models);
})
.WithName("GetModels")
.WithDescription("Get all available models");

// Get a specific model
app.MapGet("/v1/models/{modelId}", (
    string modelId,
    [FromServices] IModelService modelService) =>
{
    var model = modelService.GetModel(modelId);
    if (model == null)
    {
        return Results.NotFound(new { error = $"Model '{modelId}' not found" });
    }
    return Results.Ok(model);
})
.WithName("GetModel")
.WithDescription("Get a specific model by ID");

// Get built-in models
app.MapGet("/v1/models/builtin", ([FromServices] IModelService modelService) =>
{
    var models = modelService.GetBuiltInModels();
    return Results.Ok(models);
})
.WithName("GetBuiltInModels")
.WithDescription("Get all built-in models");

// Download a model
app.MapPost("/v1/models/{modelId}/download", async (
    string modelId,
    [FromServices] IModelService modelService,
    CancellationToken cancellationToken) =>
{
    var model = modelService.GetModel(modelId);
    if (model == null)
    {
        return Results.NotFound(new { error = $"Model '{modelId}' not found" });
    }

    if (modelService.IsModelDownloaded(modelId))
    {
        return Results.Ok(new { message = "Model already downloaded", modelId, path = modelService.GetModelPath(modelId) });
    }

    app.Logger.LogInformation("Starting download of model {ModelId}", modelId);

    var success = await modelService.DownloadModelAsync(modelId, cancellationToken: cancellationToken);

    if (success)
    {
        return Results.Ok(new { message = "Model downloaded successfully", modelId, path = modelService.GetModelPath(modelId) });
    }
    else
    {
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Download Failed",
            detail: $"Failed to download model '{modelId}'"
        );
    }
})
.WithName("DownloadModel")
.WithDescription("Download a model");

// Get download status
app.MapGet("/v1/models/{modelId}/status", (
    string modelId,
    [FromServices] IModelService modelService) =>
{
    var status = modelService.GetDownloadStatus(modelId);
    return Results.Ok(status);
})
.WithName("GetModelStatus")
.WithDescription("Get download status of a model");

// Delete a model
app.MapDelete("/v1/models/{modelId}", async (
    string modelId,
    [FromServices] IModelService modelService) =>
{
    var success = await modelService.DeleteModelAsync(modelId);
    if (success)
    {
        return Results.Ok(new { message = "Model deleted successfully", modelId });
    }
    else
    {
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Delete Failed",
            detail: $"Failed to delete model '{modelId}'"
        );
    }
})
.WithName("DeleteModel")
.WithDescription("Delete a downloaded model");

// Load a specific model into memory
app.MapPost("/v1/models/{modelId}/load", async (
    string modelId,
    [FromServices] IModelService modelService,
    [FromServices] IModelRouter modelRouter,
    CancellationToken cancellationToken) =>
{
    // Check if already loaded
    if (modelRouter.IsModelLoaded(modelId))
    {
        return Results.Ok(new { message = "Model already loaded", modelId, alreadyLoaded = true });
    }

    var model = modelService.GetModel(modelId);
    if (model == null)
    {
        return Results.NotFound(new { error = $"Model '{modelId}' not found" });
    }

    if (!modelService.IsModelDownloaded(modelId))
    {
        return Results.BadRequest(new { error = $"Model '{modelId}' is not downloaded. Download it first." });
    }

    var modelPath = modelService.GetModelPath(modelId);
    if (string.IsNullOrEmpty(modelPath))
    {
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Model Path Error",
            detail: "Could not determine model path"
        );
    }

    var config = new LLMConfig
    {
        ModelPath = modelPath,
        ContextSize = 8192, // Use larger context to avoid running out during multiple requests
        Threads = 4,
        GpuLayerCount = 0,
        BatchSize = 512
    };

    try
    {
        var success = await modelRouter.LoadModelAsync(modelId, config, cancellationToken);
        if (success)
        {
            return Results.Ok(new { message = "Model loaded successfully", modelId, path = modelPath });
        }
        else
        {
            return Results.Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Model Load Error",
                detail: "Failed to load model"
            );
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Failed to load model {ModelId}", modelId);
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Model Load Error",
            detail: ex.Message
        );
    }
})
.WithName("LoadModel")
.WithDescription("Load a model into the LLM service");

// Machine Capability Endpoints

// Get machine capabilities
app.MapGet("/v1/machine/capabilities", async ([FromServices] IMachineCapabilityService capabilityService) =>
{
    var capabilities = await capabilityService.GetMachineCapabilitiesAsync();
    return Results.Ok(capabilities);
})
.WithName("GetMachineCapabilities")
.WithDescription("Get current machine hardware capabilities (RAM, CPU, GPU)");

// Get model compatibility for specific model
app.MapGet("/v1/machine/compatibility/{modelId}", async (
    string modelId,
    [FromServices] IMachineCapabilityService capabilityService) =>
{
    var compatibility = await capabilityService.CheckModelCompatibilityAsync(modelId);
    return Results.Ok(compatibility);
})
.WithName("GetModelCompatibility")
.WithDescription("Check if a specific model can run on this machine");

// Get all models with compatibility status
app.MapGet("/v1/machine/compatibility", async ([FromServices] IMachineCapabilityService capabilityService) =>
{
    var compatibilities = await capabilityService.GetAllModelsCompatibilityAsync();
    return Results.Ok(compatibilities);
})
.WithName("GetAllModelsCompatibility")
.WithDescription("Get all models with their compatibility status for this machine");

// Get only compatible models
app.MapGet("/v1/models/compatible", async ([FromServices] IMachineCapabilityService capabilityService) =>
{
    var models = await capabilityService.GetCompatibleModelsAsync();
    return Results.Ok(models);
})
.WithName("GetCompatibleModels")
.WithDescription("Get only models that can run on this machine");

// Task Management Endpoints

// Get all tasks
app.MapGet("/v1/tasks", async ([FromServices] ITaskService taskService, [FromQuery] bool includeInactive = false) =>
{
    var tasks = await taskService.GetAllTasksAsync(includeInactive);
    return Results.Ok(tasks);
})
.WithName("GetAllTasks")
.WithDescription("Get all tasks");

// Get task by ID
app.MapGet("/v1/tasks/{id:int}", async (int id, [FromServices] ITaskService taskService) =>
{
    var task = await taskService.GetTaskByIdAsync(id);
    if (task == null)
    {
        return Results.NotFound(new { error = $"Task with id {id} not found" });
    }
    return Results.Ok(task);
})
.WithName("GetTaskById")
.WithDescription("Get a specific task by ID");

// Get tasks by status
app.MapGet("/v1/tasks/status/{status}", async (string status, [FromServices] ITaskService taskService) =>
{
    if (!Enum.TryParse<LocalOnlyAgentFlow.Tasks.Models.TaskStatus>(status, true, out var taskStatus))
    {
        return Results.BadRequest(new { error = $"Invalid status: {status}" });
    }
    var tasks = await taskService.GetTasksByStatusAsync(taskStatus);
    return Results.Ok(tasks);
})
.WithName("GetTasksByStatus")
.WithDescription("Get tasks by status");

// Create task
app.MapPost("/v1/tasks", async ([FromBody] CreateTaskRequest request, [FromServices] ITaskService taskService) =>
{
    try
    {
        var task = await taskService.CreateTaskAsync(request);
        return Results.Created($"/v1/tasks/{task.Id}", task);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Error creating task");
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Task Creation Error",
            detail: ex.Message
        );
    }
})
.WithName("CreateTask")
.WithDescription("Create a new task");

// Update task
app.MapPut("/v1/tasks/{id:int}", async (int id, [FromBody] UpdateTaskRequest request, [FromServices] ITaskService taskService) =>
{
    try
    {
        var task = await taskService.UpdateTaskAsync(id, request);
        return Results.Ok(task);
    }
    catch (InvalidOperationException ex)
    {
        return Results.NotFound(new { error = ex.Message });
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Error updating task {TaskId}", id);
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Task Update Error",
            detail: ex.Message
        );
    }
})
.WithName("UpdateTask")
.WithDescription("Update a task");

// Delete task
app.MapDelete("/v1/tasks/{id:int}", async (int id, [FromServices] ITaskService taskService) =>
{
    try
    {
        await taskService.DeleteTaskAsync(id);
        return Results.Ok(new { message = "Task deleted successfully", id });
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Error deleting task {TaskId}", id);
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Task Deletion Error",
            detail: ex.Message
        );
    }
})
.WithName("DeleteTask")
.WithDescription("Delete a task");

// Execute task
app.MapPost("/v1/tasks/{id:int}/execute", async (int id, [FromServices] ITaskService taskService) =>
{
    try
    {
        var task = await taskService.ExecuteTaskAsync(id);
        return Results.Ok(task);
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Error executing task {TaskId}", id);
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Task Execution Error",
            detail: ex.Message
        );
    }
})
.WithName("ExecuteTask")
.WithDescription("Execute a task immediately");

// Replay task
app.MapPost("/v1/tasks/{id:int}/replay", async (int id, [FromServices] ITaskService taskService) =>
{
    try
    {
        var task = await taskService.ReplayTaskAsync(id);
        return Results.Ok(task);
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Error replaying task {TaskId}", id);
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Task Replay Error",
            detail: ex.Message
        );
    }
})
.WithName("ReplayTask")
.WithDescription("Replay a task");

// Cancel task
app.MapPost("/v1/tasks/{id:int}/cancel", async (int id, [FromServices] ITaskService taskService) =>
{
    try
    {
        var task = await taskService.CancelTaskAsync(id);
        return Results.Ok(task);
    }
    catch (InvalidOperationException ex)
    {
        return Results.NotFound(new { error = ex.Message });
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Error cancelling task {TaskId}", id);
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Task Cancellation Error",
            detail: ex.Message
        );
    }
})
.WithName("CancelTask")
.WithDescription("Cancel a task");

// Pause task
app.MapPost("/v1/tasks/{id:int}/pause", async (int id, [FromServices] ITaskService taskService) =>
{
    try
    {
        var task = await taskService.PauseTaskAsync(id);
        return Results.Ok(task);
    }
    catch (InvalidOperationException ex)
    {
        return Results.NotFound(new { error = ex.Message });
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Error pausing task {TaskId}", id);
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Task Pause Error",
            detail: ex.Message
        );
    }
})
.WithName("PauseTask")
.WithDescription("Pause a task");

// Resume task
app.MapPost("/v1/tasks/{id:int}/resume", async (int id, [FromServices] ITaskService taskService) =>
{
    try
    {
        var task = await taskService.ResumeTaskAsync(id);
        return Results.Ok(task);
    }
    catch (InvalidOperationException ex)
    {
        return Results.NotFound(new { error = ex.Message });
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Error resuming task {TaskId}", id);
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Task Resume Error",
            detail: ex.Message
        );
    }
})
.WithName("ResumeTask")
.WithDescription("Resume a task");

// Get task executions
app.MapGet("/v1/tasks/{id:int}/executions", async (int id, [FromServices] ITaskService taskService, [FromQuery] int limit = 10) =>
{
    try
    {
        var executions = await taskService.GetTaskExecutionsAsync(id, limit);
        return Results.Ok(executions);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Error getting task executions for task {TaskId}", id);
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Error Getting Executions",
            detail: ex.Message
        );
    }
})
.WithName("GetTaskExecutions")
.WithDescription("Get execution history for a task");

// Template Management Endpoints

// Get all templates
app.MapGet("/v1/templates", async ([FromServices] ITaskService taskService, [FromQuery] bool includeInactive = false) =>
{
    var templates = await taskService.GetAllTemplatesAsync(includeInactive);
    return Results.Ok(templates);
})
.WithName("GetAllTemplates")
.WithDescription("Get all task templates");

// Get template by ID
app.MapGet("/v1/templates/{id:int}", async (int id, [FromServices] ITaskService taskService) =>
{
    var template = await taskService.GetTemplateByIdAsync(id);
    if (template == null)
    {
        return Results.NotFound(new { error = $"Template with id {id} not found" });
    }
    return Results.Ok(template);
})
.WithName("GetTemplateById")
.WithDescription("Get a specific template by ID");

// Create template
app.MapPost("/v1/templates", async ([FromBody] CreateTemplateRequest request, [FromServices] ITaskService taskService) =>
{
    try
    {
        var template = await taskService.CreateTemplateAsync(request);
        return Results.Created($"/v1/templates/{template.Id}", template);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Error creating template");
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Template Creation Error",
            detail: ex.Message
        );
    }
})
.WithName("CreateTemplate")
.WithDescription("Create a new task template");

// Update template
app.MapPut("/v1/templates/{id:int}", async (int id, [FromBody] UpdateTemplateRequest request, [FromServices] ITaskService taskService) =>
{
    try
    {
        var template = await taskService.UpdateTemplateAsync(id, request);
        return Results.Ok(template);
    }
    catch (InvalidOperationException ex)
    {
        return Results.NotFound(new { error = ex.Message });
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Error updating template {TemplateId}", id);
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Template Update Error",
            detail: ex.Message
        );
    }
})
.WithName("UpdateTemplate")
.WithDescription("Update a template");

// Delete template
app.MapDelete("/v1/templates/{id:int}", async (int id, [FromServices] ITaskService taskService) =>
{
    try
    {
        await taskService.DeleteTemplateAsync(id);
        return Results.Ok(new { message = "Template deleted successfully", id });
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Error deleting template {TemplateId}", id);
        return Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Template Deletion Error",
            detail: ex.Message
        );
    }
})
.WithName("DeleteTemplate")
.WithDescription("Delete a template");

// SPA fallback routing - serve index.html for all non-API routes
app.MapFallbackToFile("index.html");

app.Run();
