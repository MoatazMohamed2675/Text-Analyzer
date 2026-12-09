open System
open System.Drawing
open System.Windows.Forms
open TextAnalysis

// ---------- Colors ----------
let bgColor = Color.FromArgb(30, 30, 46)
let cardColor = Color.FromArgb(49, 50, 68)
let textColor = Color.FromArgb(205, 214, 244)
let blue = Color.FromArgb(137, 180, 250)
let green = Color.FromArgb(166, 227, 161)
let pink = Color.FromArgb(245, 194, 231)
let yellow = Color.FromArgb(249, 226, 175)
let peach = Color.FromArgb(250, 179, 135)
let teal = Color.FromArgb(148, 226, 213)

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
