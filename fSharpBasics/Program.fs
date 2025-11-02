module Program

open fSharpBasics.StockAnalyzer.StockAnalyzer
open fSharpBasics.WrappedDataTypes
open fSharpBasics.WrappedDataTypes.WrappedString

[<EntryPoint>]
let main argv =
    // --- Test String50 (valid and too long) ---
    let good50 = string50 "The quick brown fox"
    let bad50 = string50 (String.replicate 51 "x")
    printfn $"Valid String50: {good50}"
    printfn $"Too long String50: {bad50}"

    // --- Test String100 (valid) ---
    let good100 = string100 "This is a sample string (less than 100 characters)."
    printfn $"Valid String100: {good100}"

    // --- Test EmailAddress (valid and invalid) ---
    let goodEmail = EmailAddress.create "user@example.com"
    let badEmail = EmailAddress.create "invalid@email"
    printfn $"Valid email: {goodEmail}"
    printfn $"Invalid email: {badEmail}"

    // --- Test value extraction from wrapped types ---
    match good50 with
    | Some s -> printfn $"String50 value: {value s}"
    | None -> ()

    match good100 with
    | Some s -> printfn $"String100 value: {value s}"
    | None -> ()

    match goodEmail with
    | Some e -> printfn $"Email value: {value e}"
    | None -> ()

    // --- equals and compareTo example ---
    let s1 = string50 "Cat"
    let s2 = string50 "Cat"
    let s3 = string50 "Dog"
    match (s1, s2, s3) with
    | (Some a, Some b, Some c) ->
        printfn $"Equals (a, b): {equals a b}"
        printfn $"Equals (a, c): {equals a c}"
        printfn $"compareTo (a, c): {compareTo a c}"
    | _ -> ()

    // --- Creating ContactInfo ---
    let contact1 = goodEmail |> Option.map (fun m -> EmailOnly m)
    let contact2 = Some (PostOnly "Sample Street 123")
    let contact3 =
        match (goodEmail, good50) with
        | Some m, Some a -> Some (EmailAndPost (m, value a))
        | _ -> None

    printfn $"ContactInfo - EmailOnly: {contact1}"
    printfn $"ContactInfo - PostOnly: {contact2}"
    printfn $"ContactInfo - EmailAndPost: {contact3}"

    // --- Test createWithCont ---
    let testEmail =
        EmailAddress.createWithCont
            (fun em -> printfn $"Created email: {value em}")
            (fun err -> printfn $"Error: {err}")
            "test@domain.com"
    printfn $"createWithCont result: {testEmail}"
    
    async {
        let tickers = ["AAPL.US"; "MSFT.US"; "GOOG.US"]
        let daysBack = 30
    
        printfn "\n--- Stock Analysis ---\n"
    
        do! StockAnalyzer.GetAnalysersAsync(tickers, daysBack)
            |> Async.Ignore
    
        let analyzer = StockAnalyzer("AAPL.US")
        let! prices = analyzer.GetPricesAsync()
        printfn $"Fetched {List.length prices} prices for {analyzer.Ticker}"
    
        let! (avg, std, ret, _) = analyzer.GetAnalysisAsync(daysBack)
        printfn $"Manual analysis for {analyzer.Ticker} (last {daysBack} days) — Avg: {avg:F2}, Std: {std:F2}, Return: {ret:F2}%%"
    }
    |> Async.RunSynchronously

    0
