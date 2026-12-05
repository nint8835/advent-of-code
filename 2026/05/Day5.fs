module AdventOfCode.Solutions.Y2026.D05

open System.IO
open System.Text.RegularExpressions
open AdventOfCode.Solutions.Utils

type Button =
    | Digit of int
    | Mul of int
    | Div of int
    | Sub of int * int
    | Oct
    | Bksp

let (|Regex|_|) pattern input =
    let m = Regex.Match(input, pattern)

    if m.Success then
        Some [ for g in m.Groups |> Seq.skip 1 -> g.Value ]
    else
        None

let digit (a: int) (x: int) = if x = 0 then a else x * 10 + a
let mul (a: int) (x: int) = a * x
let div (a: int) (x: int) = x / a

let sub (a: int) (b: int) (x: int) =
    string x |> _.Replace(string a, string b) |> int

let oct (x: int) = int (System.Convert.ToString(x, 8))
let bksp (x: int) = x / 10

let evalButton (x: int) (button: Button) =
    let res =
        match button with
        | Digit a -> digit a x
        | Mul a -> mul a x
        | Div a -> div a x
        | Sub(a, b) -> sub a b x
        | Oct -> oct x
        | Bksp -> bksp x

    if res >= 10000 then x else res

let parseButton (s: string) : Button =
    match s with
    | Regex @"^\[(\d+)\]$" [ a ] -> Digit(int a)
    | Regex @"^\[\*(\d+)\]$" [ a ] -> Mul(int a)
    | Regex @"^\[/(\d+)\]$" [ a ] -> Div(int a)
    | Regex @"^\[(\d+)->(\d+)]$" [ a; b ] -> Sub(int a, int b)
    | "[oct]" -> Oct
    | "[bksp]" -> Bksp
    | _ -> failwithf "Invalid button format: %s" s


let buttons =
    File.ReadAllText "input.txt" |> String.split " " |> Array.map parseButton

[<TailCall>]
let rec evalAllButtons
    (maxSteps: int)
    (currentStep: int)
    (reachable: Set<int>)
    (seen: Set<int>)
    : Set<int> =
    if currentStep >= maxSteps then
        reachable
    else
        let newTargets = Set.difference reachable seen

        if Set.isEmpty newTargets then
            reachable
        else
            buttons
            |> Array.map (fun button ->
                newTargets |> Set.map (fun x -> evalButton x button))
            |> Array.fold Set.union Set.empty
            |> fun newReachable ->
                evalAllButtons
                    maxSteps
                    (currentStep + 1)
                    (newReachable |> Set.union reachable)
                    reachable


let solve () =
    evalAllButtons 3 0 (Set.singleton 0) Set.empty
    |> Set.toArray
    |> Array.sum
    |> printfn "%d"

    evalAllButtons 1_000_000 0 (Set.singleton 0) Set.empty
    |> Set.toArray
    |> Array.sum
    |> printfn "%d"
