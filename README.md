# MeshForge Motion Studio

C# **WPF** desktop shell (Windows) with [Wpf.Ui](https://github.com/lepoco/wpfui) for Fluent Design (dark theme, Mica). The **motion pipeline** (BVH → retarget → `.mot`) stays in **[`../motion-library`](../motion-library/)** (Python).

## Requirements

- **Windows 10/11** (WPF + Windows targets)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Build

```powershell
cd MotionStudio
dotnet restore
dotnet build MotionStudio.sln -c Release
```

Run the app:

```powershell
dotnet run --project src/MotionStudio.App/MotionStudio.App.csproj
```

Or open `MotionStudio.sln` in Visual Studio 2022.

## Layout

| Path | Purpose |
|------|---------|
| `src/MotionStudio.App/` | WPF app (FluentWindow, future MVVM) |
| `src/MotionStudio.App/Services/PythonPipelineService.cs` | Stub for calling `motion-library` Python (`tools/pipeline`, etc.) |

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
- UI polish (skeleton preview, bone→actuator mapping) layers on top of this shell.
