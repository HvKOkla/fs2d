namespace ClassLibrary1

module ExamplesECS =
    open ECS

    
    type Position = { X: float; Y: float }
    type Velocity = { VX: float; VY: float }
    type Health = { Current: int; Max: int }
    type Name = { Value: string }

    
   
    let movementSystem (dt: float) : System =
        fun w ->
            w |> ECS.query2<Position, Velocity> |> Seq.iter (fun (id, pos, vel) ->
                let newPos = { X = pos.X + vel.VX * dt; Y = pos.Y + vel.VY * dt }
                ECS.addComponent<Position> id newPos w |> ignore
            )
            w

  
    let damageSystem : System =
        fun w ->
            w |> ECS.query1<Health> |> Seq.iter (fun (id, hp) ->
                if hp.Current > 0 then
                    ECS.addComponent<Health> id { hp with Current = hp.Current - 1 } w |> ignore
            )
            w

    
    let deathSystem : System =
        fun w ->
            w |> ECS.query1<Health> |> Seq.iter (fun (id, hp) ->
                if hp.Current <= 0 then
                    ECS.destroyEntity id w |> ignore
            )
            w

    
    let demo () =
        let w0 = ECS.empty ()

        
        let w1, e1 = ECS.createEntity w0
        let w2, e2 = ECS.createEntity w1

       
        let w3 = ECS.addComponent<Position> e1 { X = 0.0; Y = 0.0 } w2
        let w4 = ECS.addComponent<Velocity> e1 { VX = 1.0; VY = 0.5 } w3
        let w5 = ECS.addComponent<Name> e1 { Value = "Player" } w4
        let w6 = ECS.addComponent<Health> e1 { Current = 3; Max = 3 } w5

        let w7 = ECS.addComponent<Position> e2 { X = 10.0; Y = 5.0 } w6
        let w8 = ECS.addComponent<Velocity> e2 { VX = -1.0; VY = 0.0 } w7
        let w9 = ECS.addComponent<Name> e2 { Value = "Enemy" } w8
        let w10 = ECS.addComponent<Health> e2 { Current = 1; Max = 1 } w9

        
        let systems = [ movementSystem 1.0; damageSystem; deathSystem ]
        let mutable world = w10
        for frame in 1 .. 3 do
            world <- ECS.runSystems systems world
            printfn "=== Frame %d ===" frame
            world |> ECS.query2<Name, Position> |> Seq.iter (fun (_, name, pos) ->
                printfn "  %s at (%.1f, %.1f)" name.Value pos.X pos.Y
            )

        
        printfn "=== Final state ==="
        world |> ECS.query1<Name> |> Seq.iter (fun (id, name) ->
            printfn "  Entity %d: %s" id name.Value
        )

        world