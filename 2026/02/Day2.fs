module AdventOfCode.Solutions.Y2026.D02

open System.IO

let waypoints = "roygbv"

let inputData =
    File.ReadAllText "input.txt"
    |> Seq.map (fun waypoint -> waypoints |> Seq.findIndex ((=) waypoint))
    |> Seq.toArray

let waypointDistance (currentWaypoint: int) (nextWaypoint: int) =
    let distance = nextWaypoint - currentWaypoint

    if distance > 0 then
        distance
    else
        (waypoints |> String.length) + distance

[<TailCall>]
let rec evaluateProgram (distance: int) (waypointIndex: int) (input: int[]) =
    if input |> Array.isEmpty then
        distance
    else
        let nextWaypoint = input |> Array.head
        let remainingInput = input |> Array.skip 1

        let distanceIncrement = waypointDistance waypointIndex nextWaypoint

        evaluateProgram
            (distance + distanceIncrement)
            nextWaypoint
            remainingInput

let solve () =
    inputData |> evaluateProgram 0 0 |> printfn "%d"

    inputData |> Array.sortDescending |> evaluateProgram 0 0 |> printfn "%d"
