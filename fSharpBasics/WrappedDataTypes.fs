module fSharpBasics.WrappedDataTypes

open System
open System.Text.RegularExpressions

module WrappedString =
    type IWrappedString =
        abstract Value : string

    let create canonicalize isValid ctor (s: string) =
        if s = null then None
        else
            let s' = canonicalize s
            if isValid s' then Some (ctor s')
            else None

    let apply f (s: IWrappedString) = f s.Value
    let value s = apply id s
    let equals left right = (value left) = (value right)
    let compareTo left right = (value left).CompareTo(value right)

    let singleLineTrimmed s =
        Regex.Replace(s, "\s+", " ").Trim()

    let lengthValidator len (s: string) = s.Length <= len

    type String100 = String100 of string with
        interface IWrappedString with
            member this.Value = let (String100 s) = this in s

    let string100 = create singleLineTrimmed (lengthValidator 100) String100
    let convertTo100 s = apply string100 s

    type String50 = String50 of string with
        interface IWrappedString with
            member this.Value = let (String50 s) = this in s

    let string50 = create singleLineTrimmed (lengthValidator 50) String50
    let convertTo50 s = apply string50 s

module EmailAddress =
    type T = EmailAddress of string with
        interface WrappedString.IWrappedString with
            member this.Value = let (EmailAddress s) = this in s

    let create =
        let canonicalize = WrappedString.singleLineTrimmed
        let isValid s =
            (WrappedString.lengthValidator 100 s)
            && Regex.IsMatch(s, @"^\S+@\S+\.\S+$")
        WrappedString.create canonicalize isValid EmailAddress

    let convert s = WrappedString.apply create s

    let createWithCont success failure =
        let canonicalize = WrappedString.singleLineTrimmed
        let isValid success failure s =
            if (WrappedString.lengthValidator 100 s)
               && Regex.IsMatch(s, @"^\S+@\S+\.\S+$") then
                success (EmailAddress s)
                true
            else
                failure "Invalid email format or too long"
                false
        WrappedString.create canonicalize (isValid success failure) EmailAddress

type ContactInfo =
    | EmailOnly of EmailAddress.T
    | PostOnly of string
    | EmailAndPost of EmailAddress.T * string
