# MeshMotionStudio

C# **WPF** desktop shell (Windows) with [Wpf.Ui](https://github.com/lepoco/wpfui) for Fluent Design (dark theme, Mica) and **[Helix Classic](https://helix-toolkit.github.io/helix-toolkit/develop3/)** (`HelixToolkit.Wpf`) for the 3D viewport. The **motion pipeline** (BVH → retarget → `.mot`) stays in **[`../motion-library`](../motion-library/)** (Python).

## Requirements

- **Windows 10/11** (WPF + Windows targets)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Build

```powershell
cd MeshMotionStudio
dotnet restore
dotnet build MeshMotionStudio.sln -c Release
```

Run the app:

```powershell
dotnet run --project src/MeshMotionStudio.App/MeshMotionStudio.App.csproj
```

Or open `MeshMotionStudio.sln` in Visual Studio 2022.

## Layout

| Path | Purpose |
|------|---------|
| `src/MeshMotionStudio.App/` | WPF app (FluentWindow, Helix viewport, future MVVM) |
| `src/MeshMotionStudio.App/Services/PythonPipelineService.cs` | Stub for calling `motion-library` Python (`tools/pipeline`, etc.) |

## Python backend

From the repo root, install the library and use the same venv for subprocess calls from C#:

```powershell
cd ..\motion-library
python -m venv .venv
.\.venv\Scripts\activate
pip install -e .
```

Point `PythonPipelineService.PythonExecutable` at the venv `python.exe` when you wire the pipeline.

## Notes

- This project lives **next to** `motion-library/`, not inside it.
- **HelixToolkit.Wpf.SharpDX** (DirectX 11) is the upgrade path when you need skinning, PBR, or heavier scenes.
