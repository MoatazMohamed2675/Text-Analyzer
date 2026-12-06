module TextAnalysis
open System
open System.IO
let readFile (path: string) =
    match File.Exists path with
    | true -> Some (File.ReadAllText path)
    | false -> None