module AdventOfCode.Solutions.Y2026.D04

open System.IO

let inputData = File.ReadAllLines "input.txt"

let isLoopPoint (line: string) (index: int) : bool =
    seq { 0 .. index - 1 }
    |> Seq.forall (fun remainder ->
        seq { remainder..index .. line.Length - 1 }
        |> Seq.map (fun i -> line[i])
        |> Seq.filter ((<>) '?')
        |> Seq.distinct
        |> Seq.length
        |> (>=) 1)

let shortestPattern (line: string) : int =
    seq { 1 .. line.Length - 1 }
    |> Seq.tryFind (isLoopPoint line)
    |> Option.defaultValue line.Length

let solve () =
    inputData |> Array.sumBy shortestPattern |> printfn "%d"
    inputData |> String.concat "" |> shortestPattern |> printfn "%d"
