module TextAnalysis
open System
open System.IO
let readFile (path: string) =
    match File.Exists path with
    | true -> Some (File.ReadAllText path)
    | false -> None

// Punctuation removed from the start and end of every word (English, Arabic and typographic marks)
let private trimChars =
    [| '.'; ','; '!'; '?'; ';'; ':'; '"'; '\''; '('; ')'; '['; ']'; '-'; '_'
       '،'; '؛'; '؟'; '“'; '”'; '‘'; '’'; '«'; '»'; '—'; '–'; '…' |]

// Characters that always separate two words, even without a space ("hello,world")
let private separators =
    [| ' '; '\n'; '\r'; '\t'; ','; ';'; ':'; '!'; '?'; '('; ')'; '['; ']'; '"'
       '،'; '؛'; '؟'; '“'; '”'; '«'; '»'; '—'; '–'; '…' |]

let getWords (text: string) =
    text.Split(separators, StringSplitOptions.RemoveEmptyEntries)
    |> Seq.map (fun w -> w.Trim(trimChars).ToLowerInvariant())
    |> Seq.filter (fun w -> w <> "")

let countWords (text: string) =
    getWords text |> Seq.length

// A sentence ends with . ! ? ؟ or … followed by whitespace or the end of the text.
// Decimals (3.14), dotted names (U.S.A) and common abbreviations (Dr. e.g.) do not end a sentence.
let private abbreviations = @"(?:dr|mr|mrs|ms|prof|sr|jr|vs|e\.g|i\.e)"

let private sentenceEnd =
    Regex(@"(?<!\b" + abbreviations + @")[.!?؟…]+(?=\s|$)", RegexOptions.IgnoreCase)

let countSentences (text: string) =
    sentenceEnd.Split(text)
    |> Seq.filter (fun s -> not (String.IsNullOrWhiteSpace s))
    |> Seq.length

// Paragraphs are separated by at least one blank line (a line with only spaces counts as blank)
let private paragraphBreak = Regex(@"\n\s*\n")

let countParagraphs (text: string) =
    paragraphBreak.Split(text.Replace("\r\n", "\n"))
    |> Seq.filter (fun p -> not (String.IsNullOrWhiteSpace p))
    |> Seq.length
