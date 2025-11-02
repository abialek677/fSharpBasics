#r "nuget: FSharp.Collections.ParallelSeq"
open FSharp.Collections.ParallelSeq
open System.Diagnostics

let nums = [| 1 .. 10_000_000 |]  

let heavyComputation x =
    let mutable sum = 0L
    for i in 1 .. 100 do
        sum <- sum + int64 x * int64 i
    sum

let sumHeavySeq (nums: int[]) : int64 =
    nums
    |> Seq.map heavyComputation
    |> Seq.sum

let sumHeavyPSeq (nums: int[]) : int64 =
    nums
    |> PSeq.map heavyComputation
    |> PSeq.sum

let measureTime (name: string) (func: int[] -> int64) (arg: int[]) : int64 =
    let sw = Stopwatch.StartNew()
    let result = func arg
    sw.Stop()
    printfn $"{name} took {sw.ElapsedMilliseconds}ms"
    result

let normal = measureTime "Seq" sumHeavySeq nums
let par = measureTime "ParallelSeq" sumHeavyPSeq nums

printfn $"Seq: {normal}"
printfn $"PSeq: {par}"