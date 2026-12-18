namespace ClassLibrary1

module ECS =
    open System
    open System.Collections.Generic

    type Entity = int

    /// Component storage: Dictionary from component Type to Dictionary of entity id -> boxed component
    type World = {
        NextId: int
        Alive: Set<Entity>
        Components: Dictionary<Type, Dictionary<Entity, obj>>
    }

    let empty () =
        { NextId = 1
          Alive = Set.empty
          Components = Dictionary<Type, Dictionary<Entity, obj>>() }

    let createEntity (w: World) : World * Entity =
        let id = w.NextId
        let w2 = { w with NextId = id + 1; Alive = w.Alive.Add id }
        w2, id

    let destroyEntity (id: Entity) (w: World) : World =
        for kv in w.Components do
            kv.Value.Remove(id) |> ignore
        { w with Alive = w.Alive.Remove id }

    let private getType<'c> () = typeof<'c>

    let addComponent<'c> (id: Entity) (comp: 'c) (w: World) : World =
        if not (w.Alive.Contains id) then
            invalidOp (sprintf "Entity %d is not alive" id)
        let t = getType<'c>()
        let map =
            match w.Components.TryGetValue(t) with
            | true, m -> m
            | _ ->
                let m = Dictionary<Entity, obj>()
                w.Components.[t] <- m
                m
        map.[id] <- box comp
        w

    let removeComponent<'c> (id: Entity) (w: World) : World =
        let t = getType<'c>()
        match w.Components.TryGetValue(t) with
        | true, m ->
            m.Remove(id) |> ignore
            if m.Count = 0 then w.Components.Remove(t) |> ignore
        | _ -> ()
        w

    let tryGetComponent<'c> (id: Entity) (w: World) : 'c option =
        let t = getType<'c>()
        match w.Components.TryGetValue(t) with
        | true, m ->
            match m.TryGetValue(id) with
            | true, o -> Some (o :?> 'c)
            | _ -> None
        | _ -> None

    let getComponent<'c> id w =
        match tryGetComponent<'c> id w with
        | Some v -> v
        | None -> invalidOp (sprintf "Component %O for entity %d not found" (getType<'c>()) id)

    /// Query for two component types; yields (entity, compA, compB)
    let query2<'a,'b> (w: World) : seq<Entity * 'a * 'b> =
        let ta = getType<'a>()
        let tb = getType<'b>()
        match w.Components.TryGetValue(ta), w.Components.TryGetValue(tb) with
        | (true, ma), (true, mb) ->
            seq {
                for kv in ma do
                    match mb.TryGetValue(kv.Key) with
                    | true, vb -> yield (kv.Key, kv.Value :?> 'a, vb :?> 'b)
                    | _ -> ()
            }
        | _ -> Seq.empty

    /// Query for one component type; yields (entity, comp)
    let query1<'a> (w: World) : seq<Entity * 'a> =
        let ta = getType<'a>()
        match w.Components.TryGetValue(ta) with
        | true, ma ->
            seq {
                for kv in ma do
                    yield (kv.Key, kv.Value :?> 'a)
            }
        | _ -> Seq.empty

    /// Query for three component types; yields (entity, compA, compB, compC)
    let query3<'a,'b,'c> (w: World) : seq<Entity * 'a * 'b * 'c> =
        let ta = getType<'a>()
        let tb = getType<'b>()
        let tc = getType<'c>()
        match w.Components.TryGetValue(ta), w.Components.TryGetValue(tb), w.Components.TryGetValue(tc) with
        | (true, ma), (true, mb), (true, mc) ->
            seq {
                for kv in ma do
                    match mb.TryGetValue(kv.Key), mc.TryGetValue(kv.Key) with
                    | (true, vb), (true, vc) -> yield (kv.Key, kv.Value :?> 'a, vb :?> 'b, vc :?> 'c)
                    | _ -> ()
            }
        | _ -> Seq.empty

    /// Apply a system function over the world
    type System = World -> World

    let runSystems (systems: System list) (w: World) : World =
        systems |> List.fold (fun acc s -> s acc) w