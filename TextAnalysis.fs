module TextAnalysis
open System
open System.IO
let readFile (path: string) =
    match File.Exists path with
    | true -> Some (File.ReadAllText path)
    | false -> None


let private stopWords =
    set [ "the"; "a"; "an"; "and"; "or"; "of"; "to"; "in"; "is"; "it"; "on"
          "for"; "with"; "as"; "at"; "by"; "this"; "that"; "are"; "was"; "be" ]

let wordFrequency (ignoreCommon: bool) (text: string) =
    getWords text
    |> Seq.filter (fun w -> not ignoreCommon || not (stopWords.Contains w))
    |> Seq.countBy id
    |> Seq.sortByDescending snd

let topWords (n: int) (ignoreCommon: bool) (text: string) =
    wordFrequency ignoreCommon text |> Seq.truncate n

let avgSentenceLength (text: string) =
    match countSentences text with
    | 0 -> 0.0
    | sc -> float (countWords text) / float sc

let avgWordLength (text: string) =
    match getWords text |> Seq.toList with
    | [] -> 0.0
    | ws -> ws |> List.averageBy (fun w -> float w.Length)

let readabilityLevel (avgSentLen: float) =
    match avgSentLen with
    | a when a <= 0.0 -> "N/A"
    | a when a < 12.0 -> "Easy"
    | a when a < 20.0 -> "Medium"
    | _ -> "Hard"