module fSharpBasics.StockAnalyzer.StockAnalyzer

open System
open System.Net.Http
open System.Globalization

module StockUtils =
    let loadPrices (ticker: string) =
        async {
            use client = new HttpClient()
            let url = $"https://stooq.pl/q/d/l/?s={ticker}&i=d"
            let! csv = client.GetStringAsync(url) |> Async.AwaitTask

            let prices =
                csv.Split([|'\r'; '\n'|], StringSplitOptions.RemoveEmptyEntries)
                |> Seq.skip 1
                |> Seq.map _.Split(',')
                |> Seq.choose (fun values ->
                    if values.Length >= 5 then
                        match DateTime.TryParse(values.[0], CultureInfo.InvariantCulture),
                              Double.TryParse(values.[4], CultureInfo.InvariantCulture) with
                        | (true, d), (true, p) -> Some (d, p)
                        | _ -> None
                    else None)
                |> Seq.toList
            return prices
        }

    let average (values: float list) =
        if values.IsEmpty then 0.0
        else (List.sum values) / float values.Length

    let stdDev (values: float list) =
        if values.Length < 2 then 0.0
        else
            let avg = average values
            let variance =
                values
                |> List.map (fun x -> (x - avg) ** 2.0)
                |> List.average
            sqrt variance

    let returnRate (prices: float list) =
        if prices.Length >= 2 then
            (prices.[prices.Length - 1] - prices.[0]) / prices.[0] * 100.0
        else 0.0

type public StockAnalyzer(ticker: string) =

    member _.Ticker = ticker

    member this.GetPricesAsync() =
        StockUtils.loadPrices ticker

    member this.GetAnalysisAsync(daysBack: int) =
        async {
            let! prices = this.GetPricesAsync()
            let sorted = prices
                         |> List.sortBy fst
            let recent =
                if sorted.Length > daysBack then
                    sorted
                    |> List.skip (sorted.Length - daysBack)
                else sorted

            let values = recent
                         |> List.map snd
            let avg = StockUtils.average values
            let std = StockUtils.stdDev values
            let ret = StockUtils.returnRate values

            return (avg, std, ret, recent.Length)
        }

    member this.PrintReportAsync(daysBack: int) =
        async {
            let! (avg, std, ret, count) = this.GetAnalysisAsync(daysBack)
            printfn $"Ticker:           {ticker}"
            printfn $"Period:           last {count} days"
            printfn $"Average price:    {avg:F2} USD"
            printfn $"Std deviation:    {std:F2}"
            printfn $"Return rate:      {ret:F2}%%"
            printfn ""
        }

    static member GetAnalysersAsync(tickers: string list, daysBack: int) =
        async {
            let analyzers = tickers |> List.map (fun t -> new StockAnalyzer(t))
            let! _ =
                analyzers
                |> List.map _.PrintReportAsync(daysBack)
                |> Async.Parallel
            return analyzers
        }
