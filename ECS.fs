namespace ClassLibrary1

module ECS =
    open System

    type Entity = int

    /// Component storage: map from component System.Type to a map of entity id -> boxed component
    type World = {
        NextId: int
        Alive: Set<Entity>
        Components: Map<Type, Map<Entity, obj>>
    }

    let empty = { NextId = 1; Alive = Set.empty; Components = Map.empty }

    let createEntity (w: World) : World * Entity =
        let id = w.NextId
        let w2 = { w with NextId = id + 1; Alive = w.Alive.Add id }
        w2, id

    let destroyEntity (id: Entity) (w: World) : World =
        let comps =
            w.Components
            |> Map.map (fun _ m -> Map.remove id m)
        { w with Alive = w.Alive.Remove id; Components = comps }

    let private getType<'c> () = typeof<'c>

    let addComponent<'c> (id: Entity) (comp: 'c) (w: World) : World =
        let t = getType<'c>()
        let mapForType = defaultArg (Map.tryFind t w.Components) Map.empty
        let mapForType2 = mapForType.Add(id, box comp)
        { w with Components = w.Components.Add(t, mapForType2) }

    let removeComponent<'c> (id: Entity) (w: World) : World =
        let t = getType<'c>()
        match Map.tryFind t w.Components with
        | Some m ->
            let m2 = m.Remove id
            if m2.IsEmpty then { w with Components = w.Components.Remove t }
            else { w with Components = w.Components.Add(t, m2) }
        | None -> w

    let tryGetComponent<'c> (id: Entity) (w: World) : 'c option =
        let t = getType<'c>()
        match Map.tryFind t w.Components with
        | Some m ->
            match Map.tryFind id m with
            | Some o -> Some (o :?> 'c)
            | None -> None
        | None -> None

    let getComponent<'c> id w =
        match tryGetComponent<'c> id w with
        | Some v -> v
        | None -> invalidOp (sprintf "Component %O for entity %d not found" (getType<'c>()) id)

    /// Query for two component types; yields (entity, compA, compB)
    let query2<'a,'b> (w: World) : seq<Entity * 'a * 'b> =
        let ta = getType<'a>()
        let tb = getType<'b>()
        match Map.tryFind ta w.Components, Map.tryFind tb w.Components with
        | Some ma, Some mb ->
            seq {
                for KeyValue(id, va) in ma do
                    match Map.tryFind id mb with
                    | Some vb -> yield (id, va :?> 'a, vb :?> 'b)
                    | None -> ()
            }
        | _ -> Seq.empty

    /// Apply a system function over the world
    type System = World -> World

    let runSystems (systems: System list) (w: World) : World =
        systems |> List.fold (fun acc s -> s acc) w
