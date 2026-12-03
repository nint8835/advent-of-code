module AdventOfCode.Solutions.Y2026.D03

open System
open System.IO
open AdventOfCode.Solutions.Utils

let inputData = File.ReadAllLines "input.txt" |> array2D
let treeIndices = inputData |> Array2D.findIndices ((=) '#') |> Set.ofArray

let countSquares () =
    seq {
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
                    yield Convert.ToInt32((dy = 0))
    }
    |> Seq.fold
        (fun (straight, all) straightN -> straight + straightN, all + 1)
        (0, 0)

let solve () = countSquares () ||> printfn "%d\n%d"
