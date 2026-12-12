open System
open System.Drawing
open System.Windows.Forms
open TextAnalysis

// ---------- Colors ----------
let bgColor = Color.FromArgb(25, 27, 32)
let cardColor = Color.FromArgb(36, 39, 46)
let textColor = Color.FromArgb(232, 232, 226)

let blue = Color.FromArgb(212, 175, 110)     
let green = Color.FromArgb(123, 184, 153)    
let pink = Color.FromArgb(204, 139, 151)    
let yellow = Color.FromArgb(224, 190, 117)   
let peach = Color.FromArgb(210, 151, 119)   
let teal = Color.FromArgb(112, 177, 174)     

// ---------- UI helpers ----------
let makeButton (text: string) (color: Color) =
    let b =
        new Button(
            Text = text, AutoSize = true, FlatStyle = FlatStyle.Flat,
            BackColor = color,
            ForeColor = Color.FromArgb(25, 27, 32),
            Font = new Font("Segoe UI", 10.0f, FontStyle.Bold),
            Padding = Padding(8, 4, 8, 4), Margin = Padding(0, 0, 8, 0),
            Cursor = Cursors.Hand)
    b.FlatAppearance.BorderSize <- 0
    b

let makeCard (title: string) (color: Color) =
    let panel = new Panel(Dock = DockStyle.Fill, BackColor = cardColor, Margin = Padding(5))
    let value =
        new Label(
            Text = "0", Dock = DockStyle.Fill, ForeColor = color,
            Font = new Font("Segoe UI", 20.0f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter)
    let caption =
        new Label(
            Text = title, Dock = DockStyle.Top, Height = 26, ForeColor = textColor,
            Font = new Font("Segoe UI", 9.0f), TextAlign = ContentAlignment.MiddleCenter)
    panel.Controls.Add value
    panel.Controls.Add caption
    panel, value

let sectionLabel (text: string) =
    new Label(
        Text = text, Dock = DockStyle.Top, Height = 30, ForeColor = textColor,
        Font = new Font("Segoe UI", 11.0f, FontStyle.Bold))

[<EntryPoint; STAThread>]
let main _ =
    Application.EnableVisualStyles()

    let form =
        new Form(
            Text = "Text Analyzer", Width = 1150, Height = 720,
            MinimumSize = Size(900, 600), BackColor = bgColor,
            StartPosition = FormStartPosition.CenterScreen)

    // ---------- Header ----------
    let header =
        new Label(
            Text = "Text Analyzer", Dock = DockStyle.Top, Height = 60,
            ForeColor = blue, Font = new Font("Segoe UI", 20.0f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft, Padding = Padding(15, 0, 0, 0))

    // ---------- Left side: input ----------
    let input =
        new TextBox(
            Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill,
            BackColor = cardColor, ForeColor = textColor, BorderStyle = BorderStyle.None,
            MaxLength = Int32.MaxValue, Font = new Font("Segoe UI", 11.0f))

    let loadBtn = makeButton "Load .txt File" blue
    let analyzeBtn = makeButton "Analyze" green
    let clearBtn = makeButton "Clear" pink

    let buttons =
        new FlowLayoutPanel(Dock = DockStyle.Top, Height = 50, Padding = Padding(0, 5, 0, 5))
    buttons.Controls.AddRange([| loadBtn :> Control; analyzeBtn; clearBtn |])

    let leftPanel = new Panel(Dock = DockStyle.Fill, Margin = Padding(0, 0, 10, 0))
    leftPanel.Controls.Add input
    leftPanel.Controls.Add buttons
    leftPanel.Controls.Add(sectionLabel "Your text")

    // ---------- Right side: cards ----------
    let (wordsCard, wordsVal) = makeCard "Words" blue
    let (sentCard, sentVal) = makeCard "Sentences" green
    let (paraCard, paraVal) = makeCard "Paragraphs" pink
    let (avgSentCard, avgSentVal) = makeCard "Avg sentence length" yellow
    let (avgWordCard, avgWordVal) = makeCard "Avg word length" peach
    let (readCard, readVal) = makeCard "Readability" teal

    let cards =
        new TableLayoutPanel(Dock = DockStyle.Top, Height = 190, ColumnCount = 3, RowCount = 2)
    for _ in 1 .. 3 do
        cards.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 33.33f)) |> ignore
    for _ in 1 .. 2 do
        cards.RowStyles.Add(RowStyle(SizeType.Percent, 50.0f)) |> ignore
    cards.Controls.Add(wordsCard, 0, 0)
    cards.Controls.Add(sentCard, 1, 0)
    cards.Controls.Add(paraCard, 2, 0)
    cards.Controls.Add(avgSentCard, 0, 1)
    cards.Controls.Add(avgWordCard, 1, 1)
    cards.Controls.Add(readCard, 2, 1)

    // ---------- Right side: options ----------
    let topLabel = new Label(Text = "Top words:", AutoSize = true, ForeColor = textColor, Margin = Padding(5, 8, 5, 0))
    let topN = new NumericUpDown(Minimum = 1M, Maximum = 100M, Value = 10M, Width = 60)
    let ignoreCommon = new CheckBox(Text = "Ignore common words", AutoSize = true, ForeColor = textColor, Margin = Padding(20, 6, 0, 0))
    let options = new FlowLayoutPanel(Dock = DockStyle.Top, Height = 45, Padding = Padding(0, 8, 0, 0))
    options.Controls.AddRange([| topLabel :> Control; topN; ignoreCommon |])

    // ---------- Right side: grid ----------
    let grid =
        new DataGridView(
            Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
            RowHeadersVisible = false, BackgroundColor = cardColor,
            BorderStyle = BorderStyle.None, EnableHeadersVisualStyles = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect)
    grid.Columns.Add("rank", "#") |> ignore
    grid.Columns.Add("word", "Word") |> ignore
    grid.Columns.Add("count", "Count") |> ignore
    grid.ColumnHeadersDefaultCellStyle.BackColor <-Color.FromArgb(47, 50, 58)
    grid.ColumnHeadersDefaultCellStyle.ForeColor <- Color.FromArgb(212, 175, 110)
    grid.ColumnHeadersDefaultCellStyle.SelectionBackColor <-Color.FromArgb(47, 50, 58)
    grid.ColumnHeadersDefaultCellStyle.SelectionForeColor <-Color.FromArgb(212, 175, 110)

    grid.DefaultCellStyle.BackColor <- cardColor
    grid.DefaultCellStyle.ForeColor <- textColor

    grid.DefaultCellStyle.SelectionBackColor <-Color.FromArgb(78, 70, 57)

    grid.DefaultCellStyle.SelectionForeColor <- Color.White

    grid.GridColor <- Color.FromArgb(54, 57, 64)
    grid.BackgroundColor <- cardColor

    let rightPanel = new Panel(Dock = DockStyle.Fill)
    rightPanel.Controls.Add grid
    rightPanel.Controls.Add options
    rightPanel.Controls.Add cards

    // ---------- Main layout ----------
    let mainLayout = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = Padding(12))
    mainLayout.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 45.0f)) |> ignore
    mainLayout.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 55.0f)) |> ignore
    mainLayout.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore
    mainLayout.Controls.Add(leftPanel, 0, 0)
    mainLayout.Controls.Add(rightPanel, 1, 0)

    form.Controls.Add mainLayout
    form.Controls.Add header

    // ---------- Logic ----------
    let refresh () =
        let text = input.Text
        match String.IsNullOrWhiteSpace text with
        | true -> ()
        | false ->
            let avgSent = avgSentenceLength text
            wordsVal.Text <- string (countWords text)
            sentVal.Text <- string (countSentences text)
            paraVal.Text <- string (countParagraphs text)
            avgSentVal.Text <- sprintf "%.1f" avgSent
            avgWordVal.Text <- sprintf "%.1f" (avgWordLength text)
            readVal.Text <- readabilityLevel avgSent

            grid.Rows.Clear()
            topWords (int topN.Value) ignoreCommon.Checked text
            |> Seq.iteri (fun i (w, c) -> grid.Rows.Add([| box (i + 1); box w; box c |]) |> ignore)

    loadBtn.Click.Add(fun _ ->
        use dlg = new OpenFileDialog(Filter = "Text files|*.txt")
        match dlg.ShowDialog() with
        | DialogResult.OK ->
            match readFile dlg.FileName with
            | Some content ->
                input.Text <- content
                refresh ()
            | None -> MessageBox.Show("File not found") |> ignore
        | _ -> ())

    analyzeBtn.Click.Add(fun _ ->
        match String.IsNullOrWhiteSpace input.Text with
        | true -> MessageBox.Show("Please enter or load some text first.", "Text Analyzer") |> ignore
        | false -> refresh ())

    clearBtn.Click.Add(fun _ ->
        input.Clear()
        grid.Rows.Clear()
        [ wordsVal; sentVal; paraVal; avgSentVal; avgWordVal ] |> List.iter (fun l -> l.Text <- "0")
        readVal.Text <- "N/A")

    topN.ValueChanged.Add(fun _ -> refresh ())
    ignoreCommon.CheckedChanged.Add(fun _ -> refresh ())

    Application.Run form
    0