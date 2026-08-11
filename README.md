# Fs2D

Fs2D is a lightweight, professional 2D game development library for F#. It provides vector math, sprite utilities, tilemap support, collision helpers and a minimal rendering abstraction to accelerate prototyping and small-scale game projects.

## Features

- Vec2 math helpers (add, sub, dot, lerp, clamp)
- Sprite structure with origin, scale, rotation and bounding box helpers
- Simple tilemap utilities (create, get, set, iterate)
- Collision helpers (AABB and rect intersection)
- Minimal rendering abstraction (ITexture + RenderCommand) to integrate with OpenTK or MonoGame adapters

## Quick start

1. Reference the project from your game project (recommended during development):

   dotnet add reference ..\ClassLibrary1\ClassLibrary1.fsproj

2. Or pack and consume as a NuGet package (after configuring package metadata):

   dotnet pack -c Release
   dotnet add package Fs2D --source ./nupkgs

## Build

Build with the .NET SDK (requires .NET 10+):

```powershell
dotnet build
```

To produce a NuGet package automatically on build (release):

```powershell
dotnet pack -c Release
```

## Usage example

Open the library namespace(s) in your F# code and use the modules:

```fsharp
open ClassLibrary1
open ClassLibrary1.Math2D

let a = Math2D.ofTuple (0.0, 0.0)
let b = Math2D.ofTuple (10.0, 5.0)
let mid = Math2D.lerp a b 0.5
```

Rendering is adapter-driven: implement or use one of the adapters to provide an ITexture and execute RenderCommand sequences (see AdapterMonoGame.fs and AdapterOpenTK.fs stubs).

## Contributing

Contributions, issues and feature requests are welcome. Please open issues or merge requests on the project repository.

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Project URL

Project repository: https://gitlab.com/hvkokla/Fs2D
