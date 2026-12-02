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
        waypoints.Length + distance

let evaluateProgram (input: int[]) : int =
    input
    |> Array.fold
        (fun (distance, waypointIndex) nextWaypoint ->
            let distanceIncrement = waypointDistance waypointIndex nextWaypoint
            distance + distanceIncrement, nextWaypoint)
        (0, 0)
    |> fst

let solve () =
    inputData |> evaluateProgram |> printfn "%d"

    inputData
    |> Array.sortByDescending (waypointDistance 0)
    |> evaluateProgram
    |> printfn "%d"
