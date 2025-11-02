#r "nuget: FSharp.Collections.ParallelSeq"
open FSharp.Collections.ParallelSeq
open System
open System.Net.Http

let loadPrices (ticker: string) =
    let url = $"https://stooq.com/q/d/l/?s={ticker}&i=d"
    use client = new HttpClient()
    let csv = client.GetStringAsync(url).Result
    
    let prices = 
        csv.Split([|'\r'; '\n'|], System.StringSplitOptions.RemoveEmptyEntries)
        |> Seq.skip 1
        |> Seq.map (fun line -> line.Split(','))
        |> Seq.filter (fun values -> values.Length = 6)
        |> Seq.map (fun values -> 
            let date = values.[0]
            let closePrice = 
                match Double.TryParse(values.[4]) with
                | true, price -> price
                | _ -> 0.0
            (date, closePrice))
        |> Seq.toArray
    
    prices
    
let loadPricesAsync (ticker: string) =
    async {
        use client = new HttpClient()
        let url = $"https://stooq.com/q/d/l/?s={ticker}&i=d"
        
        let! csv = client.GetStringAsync(url)
                   |> Async.AwaitTask
        
        let prices = 
            csv.Split([|'\r'; '\n'|], System.StringSplitOptions.RemoveEmptyEntries)
            |> Seq.skip 1
            |> Seq.map (fun line -> line.Split(','))
            |> Seq.filter (fun values -> values.Length = 6)
            |> Seq.map (fun values -> 
                let date = values.[0]
                let closePrice = 
                    match Double.TryParse(values.[4]) with
                    | (true, price) -> price
                    | _ -> 0.0
                (date, closePrice))
            |> Seq.toList
        
        return prices
    }
    
let loadMultipleTickersParallel (tickers: string list) =
    let asyncOperations = 
        tickers 
        |> List.map loadPricesAsync
    
    let parallelOperation = asyncOperations
                            |> Async.Parallel
                            
    let results = parallelOperation
                  |> Async.RunSynchronously
                  
    results
    
let loadMultipleTickersAsync (tickers: string list) =
    async {
        let asyncOperations = 
            tickers 
            |> List.map loadPricesAsync
        
        let parallelOperation = asyncOperations
                                |> Async.Parallel
        
        let! allPrices = parallelOperation
        
        return allPrices
    }
    
let processPricesWithPSeq (prices: (string * float) list) =
    prices
    |> PSeq.ofList
    |> PSeq.map (fun (date, price) -> 
        (date, log price))
    |> PSeq.toArray
    
let loadAndProcessAsync (ticker: string) =
    async {
        let! prices = loadPricesAsync ticker
        
        let processed = 
            prices
            |> PSeq.ofList
            |> PSeq.map (fun (date, price) -> 
                let logPrice = log price
                let sqrtPrice = sqrt price
                (date, price, logPrice, sqrtPrice))
            |> PSeq.toList
        
        return processed
    }
    
printfn $"Test 1: Synchronous loading (BLOCKING)"
printfn $"----------------------------------------"
let test1Start = System.DateTime.Now
let msftSync = loadPrices "msft.us"
let test1End = System.DateTime.Now
let test1Time = (test1End - test1Start).TotalSeconds

printfn $"  Ticker: MSFT"
printfn $"  Prices loaded: {msftSync.Length}"
if msftSync.Length > 0 then
    let firstDate, firstPrice = msftSync.[0]
    let lastDate, lastPrice = msftSync.[msftSync.Length - 1]
    printfn $"  First: {firstDate} @ ${firstPrice:F2}"
    printfn $"  Last:  {lastDate} @ ${lastPrice:F2}"
printfn $"  Time: {test1Time:F2} seconds"
printfn ""

printfn $"Test 2: Asynchronous loading (NON-BLOCKING)"
printfn $"--------------------------------------------"
let test2Start = System.DateTime.Now
let msftAsync = loadPricesAsync "msft.us"
                |> Async.RunSynchronously
let test2End = System.DateTime.Now
let test2Time = (test2End - test2Start).TotalSeconds

printfn $"  Ticker: MSFT"
printfn $"  Prices loaded: {msftAsync.Length}"
if msftAsync.Length > 0 then
    let firstDate, firstPrice = msftAsync.[0]
    let lastDate, lastPrice = msftAsync.[msftAsync.Length - 1]
    printfn $"  First: {firstDate} @ ${firstPrice:F2}"
    printfn $"  Last:  {lastDate} @ ${lastPrice:F2}"
printfn $"  Time: {test2Time:F2} seconds"
printfn ""

printfn $"Test 3: Parallel async loading"
printfn $"------------------------------------------------"
let tickers3 = ["msft.us"; "orcl.us"; "ebay.us"; "goog.us"; "aapl.us"]

let test3Start = System.DateTime.Now
let results3 = loadMultipleTickersParallel tickers3
let test3End = System.DateTime.Now
let test3Time = (test3End - test3Start).TotalSeconds

printfn $"  Tickers loaded: {results3.Length}"
results3
|> Array.iteri (fun i prices ->
    printfn $"    {i+1}. {tickers3.[i]}: {prices.Length} prices")
printfn $"  Total time: {test3Time:F2} seconds"
printfn ""

printfn $"Test 4: Fully async (returns Async<_>)"
printfn $"---------------------------------------"
let tickers4 = ["c.us"; "bac.us"; "jpm.us"]

let test4Start = System.DateTime.Now
let results4 = loadMultipleTickersAsync tickers4 |> Async.RunSynchronously
let test4End = System.DateTime.Now
let test4Time = (test4End - test4Start).TotalSeconds

printfn $"  Tickers loaded: {results4.Length}"
results4
|> Array.iteri (fun i prices ->
    printfn $"    {i+1}. {tickers4.[i]}: {prices.Length} prices")
printfn $"  Time: {test4Time:F2} seconds"
printfn ""

printfn $"Test 5: PSeq parallel processing"
printfn $"---------------------------------"
let test5Start = System.DateTime.Now
let test5Prices = loadPricesAsync "aapl.us"
                  |> Async.RunSynchronously
let test5Processed = processPricesWithPSeq test5Prices
let test5End = System.DateTime.Now
let test5Time = (test5End - test5Start).TotalSeconds

printfn $"  Ticker: AAPL"
printfn $"  Prices processed: {test5Processed.Length}"
if test5Processed.Length > 0 then
    let firstDate, firstLogPrice = test5Processed.[0]
    printfn $"  First: {firstDate} @ log(price) = {firstLogPrice:F4}"
printfn $"  Time: {test5Time:F2} seconds"
printfn ""

printfn $"Test 6: Async loading + PSeq processing"
printfn $"----------------------------------------"
let test6Start = System.DateTime.Now
let test6Results = loadAndProcessAsync "goog.us"
                   |> Async.RunSynchronously
let test6End = System.DateTime.Now
let test6Time = (test6End - test6Start).TotalSeconds

printfn $"  Ticker: GOOG"
printfn $"  Records processed: {test6Results.Length}"
if test6Results.Length > 0 then
    let date, price, logPrice, sqrtPrice = test6Results.[0]
    printfn $"  First record:"
    printfn $"    Date: {date}"
    printfn $"    Price: ${price:F2}"
    printfn $"    Log(price): {logPrice:F4}"
    printfn $"    Sqrt(price): {sqrtPrice:F4}"
printfn $"  Time: {test6Time:F2} seconds"
printfn ""

printfn $"Test 7: BENCHMARK - Sequential vs Parallel"
printfn $"==========================================="
let benchmarkTickers = ["msft.us"; "aapl.us"; "goog.us"]

// Sequential (one at a time)
printfn $"  Sequential loading (one by one)..."
let seqStart = System.DateTime.Now
let seqResults = benchmarkTickers |> List.map (fun t -> loadPricesAsync t |> Async.RunSynchronously)
let seqEnd = System.DateTime.Now
let seqTime = (seqEnd - seqStart).TotalSeconds
printfn $"    Loaded {List.length seqResults} tickers in {seqTime:F2} seconds"

// Parallel (all at once)
printfn $"  Parallel loading (all at once)..."
let parStart = System.DateTime.Now
let parResults = loadMultipleTickersParallel benchmarkTickers
let parEnd = System.DateTime.Now
let parTime = (parEnd - parStart).TotalSeconds
printfn $"    Loaded {parResults.Length} tickers in {parTime:F2} seconds"

printfn ""
printfn $"  COMPARISON:"
printfn $"    Sequential: {seqTime:F2} seconds"
printfn $"    Parallel:   {parTime:F2} seconds"
printfn $"    Speedup:    {(seqTime / parTime):F1}x faster with parallel!"
printfn ""
