// aoc-tools:stars 1
module AdventOfCode.Solutions.Y2026.D03

open System.IO
open AdventOfCode.Solutions.Utils

let inputData = File.ReadAllLines "input.txt" |> array2D
let treeIndices = inputData |> Array2D.findIndices ((=) '#')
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
                               treeIndices |> Array.contains (x, y))
                    then
                        yield x2, y2
        |]

    squares |> Array.length

let solve () =
    treeIndices |> Array.sumBy (fun (x, y) -> countSquares x y) |> printfn "%d"
