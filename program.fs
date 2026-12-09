open System
open System.Drawing
open System.Windows.Forms
open TextAnalysis

// ---------- Colors ----------
let bgColor = Color.FromArgb(245, 247, 250)
let cardColor = Color.FromArgb(255, 255, 255)
let textColor = Color.FromArgb(45, 55, 72)
let blue = Color.FromArgb(37, 99, 235)
let green = Color.FromArgb(16, 163, 116)
let pink = Color.FromArgb(235, 70, 105)
let yellow = Color.FromArgb(217, 119, 6)
let peach = Color.FromArgb(234, 88, 12)
let teal = Color.FromArgb(13, 148, 136)

// ---------- UI helpers ----------
let makeButton (text: string) (color: Color) =
    let b =
        new Button(
            Text = text, AutoSize = true, FlatStyle = FlatStyle.Flat,
            BackColor = color, ForeColor = bgColor,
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
