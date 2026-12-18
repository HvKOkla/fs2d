namespace ClassLibrary1

module Math2D =
    type Vec2 = { X: float; Y: float }

    let zero = { X = 0.0; Y = 0.0 }
    let one = { X = 1.0; Y = 1.0 }

    let add a b = { X = a.X + b.X; Y = a.Y + b.Y }
    let sub a b = { X = a.X - b.X; Y = a.Y - b.Y }
    let scale s v = { X = v.X * s; Y = v.Y * s }
    let dot (a:Vec2) (b:Vec2) = a.X * b.X + a.Y * b.Y
    let length v = sqrt (v.X * v.X + v.Y * v.Y)
    let lengthSquared v = v.X * v.X + v.Y * v.Y
    let normalize v =
        let l = length v
        if l = 0.0 then zero else scale (1.0 / l) v
    let ofTuple (x, y) = { X = x; Y = y }
    let toTuple v = (v.X, v.Y)
    let lerp (a:Vec2) (b:Vec2) (t:float) = { X = a.X + (b.X - a.X) * t; Y = a.Y + (b.Y - a.Y) * t }
    let clamp (v:Vec2) (minV:Vec2) (maxV:Vec2) = { X = max minV.X (min maxV.X v.X); Y = max minV.Y (min maxV.Y v.Y) }
    let neg v = { X = -v.X; Y = -v.Y }
    let distance a b = length (sub a b)

module Types =
    open Math2D

    type Color = byte * byte * byte * byte
    let rgba (r:byte) (g:byte) (b:byte) (a:byte) = (r,g,b,a)
    let rgb (r:byte) (g:byte) (b:byte) = (r,g,b,255uy)

    type Rect = { X: float; Y: float; W: float; H: float }
    type AABB = { Min: Vec2; Max: Vec2 }

    let rectContains (r:Rect) (p:Vec2) = p.X >= r.X && p.X <= r.X + r.W && p.Y >= r.Y && p.Y <= r.Y + r.H
    let rectCenter (r:Rect) = { X = r.X + r.W / 2.0; Y = r.Y + r.H / 2.0 }
    let rectArea (r:Rect) = r.W * r.H
    let rectIntersect (a:Rect) (b:Rect) =
        not (a.X + a.W < b.X || b.X + b.W < a.X || a.Y + a.H < b.Y || b.Y + b.H < a.Y)
    let toAABB (r:Rect) = { Min = { X = r.X; Y = r.Y }; Max = { X = r.X + r.W; Y = r.Y + r.H } }
    let rectFromAABB (a:AABB) = { X = a.Min.X; Y = a.Min.Y; W = a.Max.X - a.Min.X; H = a.Max.Y - a.Min.Y }

module Collision =
    open Math2D
    open Types

    let ofRect (r:Rect) = { Min = { X = r.X; Y = r.Y }; Max = { X = r.X + r.W; Y = r.Y + r.H } }
    let intersectsAABB (a:AABB) (b:AABB) =
        not (a.Max.X < b.Min.X || a.Min.X > b.Max.X || a.Max.Y < b.Min.Y || a.Min.Y > b.Max.Y)
    let intersectsRect (a:Rect) (b:Rect) = rectIntersect a b
    let pointInAABB (p:Vec2) (a:AABB) =
        p.X >= a.Min.X && p.X <= a.Max.X && p.Y >= a.Min.Y && p.Y <= a.Max.Y

module Sprite =
    open Math2D
    open Types

    type Sprite = {
        Position: Vec2
        Size: Vec2
        Rotation: float
        Origin: Vec2
        Scale: float
        Tint: Color option
        Layer: float
    }

    let create position size =
        { Position = position; Size = size; Rotation = 0.0
          Origin = { X = 0.0; Y = 0.0 }; Scale = 1.0
          Tint = None; Layer = 0.0 }

    let createWithOrigin origin position size =
        { create position size with Origin = origin }

    let translate v s = { s with Position = add s.Position v }
    let setPosition p s = { s with Position = p }
    let setRotation r s = { s with Rotation = r }
    let setScale sc s = { s with Scale = sc }
    let setTint t s = { s with Tint = Some t }
    let setLayer l s = { s with Layer = l }
    let center s = { X = s.Position.X + s.Size.X * s.Scale / 2.0; Y = s.Position.Y + s.Size.Y * s.Scale / 2.0 }
    let bbox s =
        let x = s.Position.X - s.Origin.X * s.Scale
        let y = s.Position.Y - s.Origin.Y * s.Scale
        { X = x; Y = y; W = s.Size.X * s.Scale; H = s.Size.Y * s.Scale }
    let collides s1 s2 = Collision.intersectsRect (bbox s1) (bbox s2)

module Tilemap =
    type Tile = int
    type Tilemap = { Width: int; Height: int; Tiles: Tile[] }

    let create w h defaultTile = { Width = w; Height = h; Tiles = Array.create (w * h) defaultTile }
    let private index x y m = y * m.Width + x
    let get x y m =
        if x < 0 || y < 0 || x >= m.Width || y >= m.Height then None
        else Some m.Tiles.[index x y m]
    let set x y value m =
        if x < 0 || y < 0 || x >= m.Width || y >= m.Height then m
        else m.Tiles.[index x y m] <- value; m
    let fill value m = Array.fill m.Tiles 0 m.Tiles.Length value; m
    let worldToTile (x: float) (y: float) tileSize = (int (floor (x / tileSize)), int (floor (y / tileSize)))
    let tileToWorld (tx:int) (ty:int) tileSize = (float tx * tileSize, float ty * tileSize)
    let iter f m =
        for y in 0 .. m.Height - 1 do
            for x in 0 .. m.Width - 1 do
                f x y m.Tiles.[index x y m]
    let toList m = [ for y in 0 .. m.Height - 1 do for x in 0 .. m.Width - 1 -> (x,y,m.Tiles.[index x y m]) ]

module Input =
    open Math2D

    type Key = string
    type MouseButton = Left | Right | Middle
    type InputState = { KeysDown: Set<Key>; MousePos: Vec2; Buttons: Set<MouseButton> }

    let empty = { KeysDown = Set.empty; MousePos = Math2D.zero; Buttons = Set.empty }
    let pressKey k s = { s with KeysDown = s.KeysDown.Add k }
    let releaseKey k s = { s with KeysDown = s.KeysDown.Remove k }
    let setMousePos (p:Vec2) s = { s with MousePos = p }
    let pressButton b s = { s with Buttons = s.Buttons.Add b }
    let releaseButton b s = { s with Buttons = s.Buttons.Remove b }
    let isKeyDown k s = s.KeysDown.Contains k
    let isButtonDown b s = s.Buttons.Contains b

module Graphics =
    open Types
    open Math2D
    open Sprite

    type ITexture =
        abstract member Width: int
        abstract member Height: int
        inherit System.IDisposable

    type SourceRect = { X:int; Y:int; W:int; H:int }

    type DrawOptions = { Source: SourceRect option; Tint: Color option; LayerDepth: float option }

    type Camera2D = {
        Position: Vec2
        Zoom: float
        Rotation: float
        ViewportWidth: float
        ViewportHeight: float
    }

    let defaultCamera = {
        Position = Math2D.zero
        Zoom = 1.0
        Rotation = 0.0
        ViewportWidth = 800.0
        ViewportHeight = 600.0
    }

    type RenderCommand =
        | Clear of Color
        | DrawSprite of ITexture * Sprite * DrawOptions option
        | SetCamera of Camera2D

    let drawSprite tex sprite = DrawSprite (tex, sprite, None)
    let drawSpriteWith opts tex sprite = DrawSprite (tex, sprite, Some opts)
    let clearColor c = Clear c
    let setCamera cam = SetCamera cam