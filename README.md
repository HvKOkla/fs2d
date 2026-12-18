
# Fs2D

**Fs2D** is a lightweight, idiomatic 2D game development library for **F#**.  
It provides vector math, sprites, tilemaps, collision helpers, an Entity Component System (ECS), and a minimal rendering abstraction — designed for rapid prototyping and small-scale 2D games.

> ⚠️ **Status:** Early development (v0.1.0). The API is unstable and may change.

## Features

- **Math2D** — `Vec2` helpers: `add`, `sub`, `dot`, `lerp`, `clamp`, `normalize`, `distance`
- **ECS** — lightweight Entity Component System with typed queries (`query1`, `query2`, `query3`)
- **Sprite** — position, size, rotation, origin, scale, tint, layer, bounding box, collision
- **Tilemap** — create, get, set, fill, iterate, world/tile conversions
- **Collision** — AABB and Rect intersection, point-in-AABB
- **Input** — engine-agnostic input state (keys, mouse, buttons)
- **Graphics** — minimal rendering abstraction (`ITexture`, `RenderCommand`, `Camera2D`) to plug into OpenTK, MonoGame, raylib, etc.

## Quick start

### Reference the project

```powershell
dotnet add reference ..\fs2d\Fs2d.fsproj
```

### Or pack and consume as a NuGet package

```powershell
dotnet pack -c Release
dotnet add package Fs2D --source ./nupkgs
```

## Build

Requires **.NET 10+**.

```powershell
dotnet build
```

To produce a NuGet package:

```powershell
dotnet pack -c Release
```

## Usage examples

### Math2D

```fsharp
open ClassLibrary1
open ClassLibrary1.Math2D

let a = Math2D.ofTuple (0.0, 0.0)
let b = Math2D.ofTuple (10.0, 5.0)
let mid = Math2D.lerp a b 0.5
```

### ECS

```fsharp
open ClassLibrary1
open ClassLibrary1.ECS

type Position = { X: float; Y: float }
type Velocity = { VX: float; VY: float }

let w0 = ECS.empty ()
let w1, e1 = ECS.createEntity w0
let w2 = ECS.addComponent<Position> e1 { X = 0.0; Y = 0.0 } w1
let w3 = ECS.addComponent<Velocity> e1 { VX = 1.0; VY = 0.5 } w2

// Query entities with both Position and Velocity
let moving = ECS.query2<Position, Velocity> w3 |> Seq.toList
```

### Sprite

```fsharp
open ClassLibrary1
open ClassLibrary1.Sprite
open ClassLibrary1.Math2D

let s = Sprite.create (Math2D.ofTuple (10.0, 20.0)) (Math2D.ofTuple (32.0, 32.0))
let moved = Sprite.translate (Math2D.ofTuple (5.0, 0.0)) s
let box = Sprite.bbox moved
```

### Systems

```fsharp
open ClassLibrary1.ECS

let movementSystem (dt: float) : System =
    fun w ->
        w
        |> ECS.query2<Position, Velocity>
        |> Seq.toList
        |> List.fold (fun acc (id, pos, vel) ->
            let newPos = { X = pos.X + vel.VX * dt; Y = pos.Y + vel.VY * dt }
            ECS.addComponent<Position> id newPos acc
        ) w
```

## Roadmap

- [x] Core math, sprites, tilemap, collision
- [x] Minimal ECS (entities, components, systems, queries)
- [ ] Query1 / Query3 (done in ECS)
- [ ] Render backend adapter (raylib / Silk.NET / MonoGame)
- [ ] Game loop helper
- [ ] More ECS systems (collision, rendering, animation)
- [ ] Unit tests
- [ ] CI (GitHub Actions)
- [ ] NuGet release v0.2.0

## Contributing

Contributions, issues and feature requests are welcome.  
Please open issues or pull requests on the repository.

## License

MIT — see the [LICENSE](LICENSE) file for details.