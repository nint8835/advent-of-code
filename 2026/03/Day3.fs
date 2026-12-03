module AdventOfCode.Solutions.Y2026.D03

open System.IO
open AdventOfCode.Solutions.Utils

let inputData = File.ReadAllLines "input.txt" |> array2D
let treeIndices = inputData |> Array2D.findIndices ((=) '#') |> Set.ofArray

let countSquares () =
    let squares =
        [|
            for x1, y1 in treeIndices do
                for x2, y2 in treeIndices do
                    let dx = x2 - x1
                    let dy = y2 - y1

                    if
                        dx > 0
                        && dy >= 0
                        && treeIndices |> Set.contains (x1 - dy, y1 + dx)
                        && treeIndices |> Set.contains (x2 - dy, y2 + dx)
                    then
                        yield dy = 0
        |]

    squares
    |> Array.fold
        (fun (straight, all) currentIsStraight ->
            if currentIsStraight then
                straight + 1, all + 1
            else
                straight, all + 1)
        (0, 0)

let solve () =
    let straight, all = countSquares ()
    straight |> printfn "%d"
    all |> printfn "%d"
