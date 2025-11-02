// Basic F#: let, fun, |> operator, lists, recursion

let y = 0
printfn $"y = {y}\n"

let sqr x = x*x
printfn $"Square of 5 = {sqr 5}\n"

let sumOfSquaresImperative(nums: int list)=
    let mutable sum = 0
    for n in nums do
        sum <- sum + n * n
    sum

printfn $"Sum of squares up to 5 (imperative) {sumOfSquaresImperative [1;2;3;4;5]}\n"

let rec sumOfSquaresRecursive(nums) =
    match nums with
    | [] -> 0
    | h::t -> sqr h + sumOfSquaresRecursive t
    
let rec sumOfSquaresRecursiveFloat(nums: float list) =
    match nums with
    | [] -> 0.0
    | h::t -> h * h + sumOfSquaresRecursiveFloat t

printfn $"Sum of squares up to 5 (recursive) {sumOfSquaresRecursive [1;2;3;4;5]}\n"
printfn $"Sum of squares up to 5 (recursive, float used) {sumOfSquaresRecursiveFloat [1.;2.;3.;4.;5.]}\n"
        
    
let sumOfSquaresPipeOperator(nums)=
    nums
    |> Seq.map(fun n -> n * n)
    |> Seq.sum
    
printfn $"Sum of squares up to 5 (pipe operator) {sumOfSquaresPipeOperator [1;2;3;4;5]}\n"