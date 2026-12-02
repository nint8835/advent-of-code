module AdventOfCode.Solutions.Y2026.D02

open System.IO

let waypoints = "roygbv"

let inputData = File.ReadAllText "input.txt"

let waypointDistance (currentWaypoint: char) (nextWaypoint: char) =
    let currentIndex = waypoints |> Seq.findIndex ((=) currentWaypoint)
    let nextIndex = waypoints |> Seq.findIndex ((=) nextWaypoint)

    if nextIndex = currentIndex then
        waypoints |> String.length
    elif nextIndex >= currentIndex then
        nextIndex - currentIndex
    else
        (waypoints |> String.length) - (currentIndex - nextIndex)

[<TailCall>]
let rec evaluateProgram (distance: int) (waypointIndex: int) (input: string) =
    if input |> String.length = 0 then
        distance
    else
        let nextWaypoint = input |> Seq.head

        let remainingInput =
            input
            |> Seq.skip 1
            |> Seq.toArray
            |> Array.map string
            |> String.concat ""

        let nextWaypointIndex = waypoints |> Seq.findIndex ((=) nextWaypoint)

        let distanceIncrement =
            waypointDistance waypoints.[waypointIndex] nextWaypoint

        evaluateProgram
            (distance + distanceIncrement)
            nextWaypointIndex
            remainingInput

let solve () =
    inputData |> evaluateProgram 0 0 |> printfn "%d"

    inputData
    |> Seq.sortByDescending (waypointDistance waypoints.[0])
    |> Seq.toArray
    |> Array.map string
    |> String.concat ""
    |> evaluateProgram 0 0
    |> printfn "%d"
