module AdventOfCode.Solutions.Y2026.D01

open System.IO

let inputData =
    File.ReadAllLines "input.txt" |> Array.countBy int |> Array.sortBy snd

let getIdProduct (countArray: (int * int)[]) : int =
    countArray |> Array.take 3 |> Array.map fst |> Array.reduce (*)

let solve () =
    inputData |> Array.rev |> getIdProduct |> printfn "%d"

    inputData |> getIdProduct |> printfn "%d"
