namespace MeshMotionStudio.App.Services;

/// <summary>
/// Bridges the UI to the MeshForge <c>motion-library</c> Python package (BVH → retarget → .mot).
/// Implement with <see cref="System.Diagnostics.Process"/> (python -m tools.pipeline) or a small local HTTP worker.
/// </summary>
public sealed class PythonPipelineService
{
    /// <summary>Absolute path to the motion-library repo root (contains tools/, pyproject.toml).</summary>
    public string? MotionLibraryRoot { get; set; }

    /// <summary>Override python executable if not on PATH (e.g. venv Scripts\python.exe).</summary>
    public string PythonExecutable { get; set; } = "python";

    public Task<string> RunPipelineDryRunAsync(string configPath, CancellationToken cancellationToken = default)
    {
        _ = configPath;
        _ = cancellationToken;
        throw new NotImplementedException("Wire to: python -m tools.pipeline <config> --dry-run");
    }
}
