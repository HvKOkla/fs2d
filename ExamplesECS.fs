namespace ClassLibrary1

module ExamplesECS =
    open ECS

    type Position = { X: float; Y: float }
    type Velocity = { VX: float; VY: float }

    let demo () =
        // create world and an entity with position and velocity
        let w0 = ECS.empty
        let w1, e1 = ECS.createEntity w0
        let w2 = ECS.addComponent<Position> e1 { X = 0.0; Y = 0.0 } w1
        let w3 = ECS.addComponent<Velocity> e1 { VX = 1.0; VY = 0.5 } w2

        // query entities having both Position and Velocity
        let results = ECS.query2<Position, Velocity> w3 |> Seq.toList
        results
