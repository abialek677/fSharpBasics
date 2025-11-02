module fSharpBasics.StockAnalyzer.StockAnalyzer

open System

module StockUtils =
    val loadPrices : ticker:string -> Async<(DateTime * float) list>
    val average : values:float list -> float
    val stdDev : values:float list -> float
    val returnRate : prices:float list -> float

type StockAnalyzer =
    new : ticker:string -> StockAnalyzer
    member Ticker : string
    member GetPricesAsync : unit -> Async<(DateTime * float) list>
    member GetAnalysisAsync : daysBack:int -> Async<float * float * float * int>
    member PrintReportAsync : daysBack:int -> Async<unit>
    static member GetAnalysersAsync :
        tickers:string list * daysBack:int -> Async<StockAnalyzer list>