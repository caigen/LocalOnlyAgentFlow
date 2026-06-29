using LocalOnlyAgentFlow.Models;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace LocalOnlyAgentFlow.ModelData;

/// <summary>
/// Service for detecting machine hardware capabilities
/// </summary>
public class MachineCapabilityService : IMachineCapabilityService
{
    private readonly ILogger<MachineCapabilityService> _logger;
    private MachineCapability? _cachedCapabilities;
    private DateTime _cacheTime = DateTime.MinValue;
    private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(5);

    public MachineCapabilityService(ILogger<MachineCapabilityService> logger)
    {
        _logger = logger;
    }

    public async Task<MachineCapability> GetMachineCapabilitiesAsync()
    {
        // Return cached capabilities if still valid
        if (_cachedCapabilities != null && DateTime.UtcNow - _cacheTime < _cacheExpiration)
        {
            return _cachedCapabilities;
        }

        _logger.LogInformation("Detecting machine hardware capabilities...");

        var capabilities = new MachineCapability
        {
            Platform = GetPlatform(),
            OperatingSystem = RuntimeInformation.OSDescription
        };

        // Detect RAM
        DetectRam(capabilities);

        // Detect CPU
        await DetectCpuAsync(capabilities);

        // Detect GPU (best effort)
        await DetectGpuAsync(capabilities);

        _cachedCapabilities = capabilities;
        _cacheTime = DateTime.UtcNow;

        _logger.LogInformation(
            "Machine capabilities detected: {TotalRam}GB RAM, {Cores} cores, GPU: {HasGpu}",
            capabilities.TotalRamGB,
            capabilities.CpuCores,
            capabilities.HasGpu
        );

        return capabilities;
    }

    public async Task<ModelCompatibility> CheckModelCompatibilityAsync(string modelId)
    {
        var model = ModelRegistry.GetModelById(modelId);
        if (model == null)
        {
            return new ModelCompatibility
            {
                ModelId = modelId,
                ModelName = "Unknown",
                CanRun = false,
                Reason = "Model not found in registry"
            };
        }

        var capabilities = await GetMachineCapabilitiesAsync();
        return CheckModelCompatibility(model, capabilities);
    }

    public async Task<List<ModelCompatibility>> GetAllModelsCompatibilityAsync()
    {
        var capabilities = await GetMachineCapabilitiesAsync();
        var models = ModelRegistry.AvailableModels;

        return models.Select(m => CheckModelCompatibility(m, capabilities)).ToList();
    }

    public async Task<List<ModelInfo>> GetCompatibleModelsAsync()
    {
        var capabilities = await GetMachineCapabilitiesAsync();
        var models = ModelRegistry.AvailableModels;

        return models
            .Where(m => m.MinRamGB <= capabilities.TotalRamGB)
            .OrderBy(m => m.MinRamGB)
            .ToList();
    }

    private ModelCompatibility CheckModelCompatibility(ModelInfo model, MachineCapability capabilities)
    {
        var compatibility = new ModelCompatibility
        {
            ModelId = model.Id,
            ModelName = model.Name,
            SizeBytes = model.SizeBytes,
            MinRamGB = model.MinRamGB
        };

        // Check RAM requirements
        if (model.MinRamGB > capabilities.TotalRamGB)
        {
            compatibility.CanRun = false;
            compatibility.Reason = $"Insufficient RAM: Model requires {model.MinRamGB}GB, but only {capabilities.TotalRamGB}GB available";
            compatibility.RecommendedExecution = "N/A";
            compatibility.ExpectedPerformance = "Cannot Run";
            return compatibility;
        }

        // Model can run
        compatibility.CanRun = true;

        // Determine execution method and performance
        if (capabilities.HasGpu && capabilities.GpuVramGB >= model.MinRamGB / 2)
        {
            compatibility.RecommendedExecution = "GPU";
            compatibility.ExpectedPerformance = "Fast";
            compatibility.Reason = $"Can run on GPU with {capabilities.GpuVramGB}GB VRAM";
        }
        else
        {
            compatibility.RecommendedExecution = "CPU";

            // Estimate performance based on RAM headroom
            var ramHeadroom = capabilities.TotalRamGB - model.MinRamGB;

            if (ramHeadroom >= model.MinRamGB)
            {
                compatibility.ExpectedPerformance = "Medium";
                compatibility.Reason = $"Will run on CPU with comfortable RAM headroom ({capabilities.TotalRamGB}GB available)";
            }
            else if (ramHeadroom >= model.MinRamGB / 2)
            {
                compatibility.ExpectedPerformance = "Medium-Slow";
                compatibility.Reason = $"Will run on CPU with moderate RAM headroom ({capabilities.TotalRamGB}GB available)";
            }
            else
            {
                compatibility.ExpectedPerformance = "Slow";
                compatibility.Reason = $"Will run on CPU but may be slow ({capabilities.TotalRamGB}GB available, {model.MinRamGB}GB minimum)";
            }
        }

        return compatibility;
    }

    private string GetPlatform()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            return "Windows";
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            return "Linux";
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            return "macOS";
        return "Unknown";
    }

    private void DetectRam(MachineCapability capabilities)
    {
        try
        {
            var gcMemoryInfo = GC.GetGCMemoryInfo();
            var totalMemoryBytes = gcMemoryInfo.TotalAvailableMemoryBytes;
            capabilities.TotalRamGB = (int)(totalMemoryBytes / 1024 / 1024 / 1024);

            // Estimate available RAM (rough approximation)
            var memoryInfo = GC.GetGCMemoryInfo();
            var heapSize = GC.GetTotalMemory(false);
            var estimatedAvailable = totalMemoryBytes - heapSize;
            capabilities.AvailableRamGB = (int)(estimatedAvailable / 1024 / 1024 / 1024);

            _logger.LogDebug("RAM detected: {Total}GB total, {Available}GB estimated available",
                capabilities.TotalRamGB, capabilities.AvailableRamGB);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to detect RAM, using default estimate");
            capabilities.TotalRamGB = 8; // Conservative default
            capabilities.AvailableRamGB = 4;
        }
    }

    private async Task DetectCpuAsync(MachineCapability capabilities)
    {
        try
        {
            capabilities.LogicalProcessors = Environment.ProcessorCount;

            // Try to get physical cores (estimate as half of logical processors if HT is enabled)
            capabilities.CpuCores = Environment.ProcessorCount;

            // Try to get CPU name
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                capabilities.CpuName = await GetCpuNameWindowsAsync();
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                capabilities.CpuName = await GetCpuNameLinuxAsync();
            }
            else
            {
                capabilities.CpuName = "Unknown CPU";
            }

            _logger.LogDebug("CPU detected: {Name}, {Cores} cores, {Threads} threads",
                capabilities.CpuName, capabilities.CpuCores, capabilities.LogicalProcessors);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to detect CPU details");
            capabilities.CpuName = "Unknown CPU";
            capabilities.CpuCores = Environment.ProcessorCount;
            capabilities.LogicalProcessors = Environment.ProcessorCount;
        }
    }

    private async Task<string> GetCpuNameWindowsAsync()
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "powershell",
                Arguments = "-Command \"Get-CimInstance Win32_Processor | Select-Object -ExpandProperty Name\"",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);
            if (process != null)
            {
                var output = await process.StandardOutput.ReadToEndAsync();
                await process.WaitForExitAsync();
                return output.Trim();
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Failed to get CPU name via PowerShell");
        }

        return "Unknown CPU";
    }

    private async Task<string> GetCpuNameLinuxAsync()
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "bash",
                Arguments = "-c \"cat /proc/cpuinfo | grep 'model name' | head -1 | cut -d ':' -f 2\"",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);
            if (process != null)
            {
                var output = await process.StandardOutput.ReadToEndAsync();
                await process.WaitForExitAsync();
                return output.Trim();
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Failed to get CPU name from /proc/cpuinfo");
        }

        return "Unknown CPU";
    }

    private async Task DetectGpuAsync(MachineCapability capabilities)
    {
        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                await DetectGpuWindowsAsync(capabilities);
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                await DetectGpuLinuxAsync(capabilities);
            }
            else
            {
                capabilities.HasGpu = false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "GPU detection failed, assuming no GPU");
            capabilities.HasGpu = false;
        }
    }

    private async Task DetectGpuWindowsAsync(MachineCapability capabilities)
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "powershell",
                Arguments = "-Command \"Get-CimInstance Win32_VideoController | Select-Object Name, AdapterRAM | ConvertTo-Json\"",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);
            if (process != null)
            {
                var output = await process.StandardOutput.ReadToEndAsync();
                await process.WaitForExitAsync();

                if (!string.IsNullOrWhiteSpace(output) && output.Contains("Name"))
                {
                    // Parse basic GPU info (simplified)
                    capabilities.HasGpu = true;

                    // Try to extract VRAM (AdapterRAM is in bytes)
                    if (output.Contains("AdapterRAM"))
                    {
                        // This is a simplified parser - in production you'd use JSON parsing
                        var lines = output.Split('\n');
                        foreach (var line in lines)
                        {
                            if (line.Contains("\"Name\""))
                            {
                                var parts = line.Split(':');
                                if (parts.Length > 1)
                                {
                                    capabilities.GpuName = parts[1].Trim().Trim('"', ',');
                                }
                            }
                            else if (line.Contains("\"AdapterRAM\"") && !line.Contains("null"))
                            {
                                var parts = line.Split(':');
                                if (parts.Length > 1 && long.TryParse(parts[1].Trim().Trim(','), out var vramBytes))
                                {
                                    capabilities.GpuVramGB = (int)(vramBytes / 1024 / 1024 / 1024);
                                }
                            }
                        }
                    }

                    _logger.LogDebug("GPU detected: {Name}, {VRAM}GB VRAM",
                        capabilities.GpuName ?? "Unknown", capabilities.GpuVramGB ?? 0);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Failed to detect GPU on Windows");
            capabilities.HasGpu = false;
        }
    }

    private async Task DetectGpuLinuxAsync(MachineCapability capabilities)
    {
        try
        {
            // Try nvidia-smi for NVIDIA GPUs
            var psi = new ProcessStartInfo
            {
                FileName = "bash",
                Arguments = "-c \"nvidia-smi --query-gpu=name,memory.total --format=csv,noheader\"",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);
            if (process != null)
            {
                var output = await process.StandardOutput.ReadToEndAsync();
                await process.WaitForExitAsync();

                if (!string.IsNullOrWhiteSpace(output) && process.ExitCode == 0)
                {
                    var parts = output.Trim().Split(',');
                    if (parts.Length >= 2)
                    {
                        capabilities.HasGpu = true;
                        capabilities.GpuName = parts[0].Trim();

                        // Parse VRAM (format: "11441 MiB")
                        var vramStr = parts[1].Trim();
                        var vramParts = vramStr.Split(' ');
                        if (vramParts.Length > 0 && int.TryParse(vramParts[0], out var vramMb))
                        {
                            capabilities.GpuVramGB = vramMb / 1024;
                        }

                        _logger.LogDebug("NVIDIA GPU detected: {Name}, {VRAM}GB VRAM",
                            capabilities.GpuName, capabilities.GpuVramGB ?? 0);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Failed to detect GPU on Linux");
            capabilities.HasGpu = false;
        }
    }
}
