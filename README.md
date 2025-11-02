# F# Learning & Stock Analyzer Project

This project demonstrates basic and advanced F# features, including:

- **Core F# concepts:** `let`, `fun`, lists, recursion, and the pipe (`|>`) operator.
- **Imperative vs functional approaches:** Sum of squares using loops, recursion, and pipe operations.
- **Parallel processing:** Using `FSharp.Collections.ParallelSeq` for CPU-bound tasks.
- **Async workflows:** Fetching stock prices from [stooq.com](https://stooq.com) asynchronously.
- **Custom wrapped types:** Safe strings (`String50`, `String100`) and email addresses (`EmailAddress.T`) with validation.
- **Stock analysis utilities:** Average, standard deviation, return rate calculations, and reports.

## Features

1. **Basic F# Examples**
   - Sum of squares (imperative, recursive, and with the pipe operator).
   - Floating-point recursive sums.

2. **Parallel & Benchmarking**
   - Sequential vs parallel computations using `ParallelSeq`.
   - Simple benchmarks for large arrays.

3. **Stock Price Loader**
   - Synchronous and asynchronous CSV data fetching.
   - Parallel loading of multiple tickers.
   - Processing with `PSeq` (logarithm and square root of prices).

4. **Stock Analyzer**
   - `StockAnalyzer` class to fetch prices and compute:
     - Average price
     - Standard deviation
     - Return rate
   - `GetAnalysersAsync` to run reports for multiple tickers in parallel.
   - Manual access to raw prices for custom calculations.

5. **Wrapped Data Types**
   - `String50` and `String100` with length validation.
   - `EmailAddress` with validation and continuation-style creation.
   - `ContactInfo` union type combining email and/or postal info.
