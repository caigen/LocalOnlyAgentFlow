using LocalOnlyAgentFlow.Models;

namespace LocalOnlyAgentFlow.ModelData;

/// <summary>
/// Service for detecting and reporting machine hardware capabilities
/// </summary>
public interface IMachineCapabilityService
{
    /// <summary>
    /// Get the current machine's hardware capabilities
    /// </summary>
    Task<MachineCapability> GetMachineCapabilitiesAsync();

    /// <summary>
    /// Check if a specific model can run on this machine
    /// </summary>
    Task<ModelCompatibility> CheckModelCompatibilityAsync(string modelId);

    /// <summary>
    /// Get all models with their compatibility status
    /// </summary>
    Task<List<ModelCompatibility>> GetAllModelsCompatibilityAsync();

    /// <summary>
    /// Get only models that can run on this machine
    /// </summary>
    Task<List<ModelInfo>> GetCompatibleModelsAsync();
}
