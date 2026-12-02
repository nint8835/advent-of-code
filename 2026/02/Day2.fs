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
let rec evaluateProgram
    (distance: int)
    (waypointIndex: int)
    (shouldSort: bool)
    (input: string)
    =
    if input |> String.length = 0 then
        distance
    else
        let sortedInput =
            if shouldSort then
                input
                |> Seq.sortByDescending (
                    waypointDistance waypoints.[waypointIndex]
                )
                |> Seq.toArray
                |> Array.map string
                |> String.concat ""
            else
                input

        let nextWaypoint = sortedInput |> Seq.head

        let remainingInput =
            sortedInput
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
            shouldSort
            remainingInput

let solve () =
    evaluateProgram 0 0 false inputData |> printfn "%d"
    evaluateProgram 0 0 true inputData |> printfn "%d"
