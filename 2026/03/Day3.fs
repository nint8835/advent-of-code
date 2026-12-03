module AdventOfCode.Solutions.Y2026.D03

open System.IO
open AdventOfCode.Solutions.Utils

let inputData = File.ReadAllLines "input.txt" |> array2D
let treeIndices = inputData |> Array2D.findIndices ((=) '#')
let treeIndicesSet = treeIndices |> Set.ofArray
let maxX = Array2D.length1 inputData - 1
let maxY = Array2D.length2 inputData - 1

let countSquares (x1: int) (y1: int) : int =
    let squares =
        [|
            for x2 in (x1 + 1) .. maxX do
                for y2 in (y1 + 1) .. maxY do
                    if
                        x2 - x1 = y2 - y1
                        && [| x1, y1; x2, y1; x1, y2; x2, y2 |]
                           |> Array.forall (fun (x, y) ->
                               treeIndicesSet |> Set.contains (x, y))
                    then
                        yield x2, y2
        |]

    squares |> Array.length

let countAngledSquares (x1: int) (y1: int) : int =
    let squares =
        [|
            for x2 in (x1 + 1) .. maxX do
                for y2 in (y1 + 1) .. maxY do
                    let dx = x2 - x1
                    let dy = y2 - y1

                    if
                        [| x1, y1; x2, y2; x1 - dy, y1 + dx; x2 - dy, y2 + dx |]
                        |> Array.forall (fun (x, y) ->
                            treeIndicesSet |> Set.contains (x, y))
                    then
                        yield x2, y2
        |]

    squares |> Array.length

let solve () =
    treeIndices |> Array.sumBy (fun (x, y) -> countSquares x y) |> printfn "%d"

    treeIndices
    |> Array.sumBy (fun (x, y) -> countAngledSquares x y + countSquares x y)
    |> printfn "%d"
