module StudentGrades.StatsPanel

open System
open System.Drawing
open System.Globalization
open System.Windows.Forms
open StudentGrades.Database
open StudentGrades.Statistics
open StudentGrades.Ranking

// Number formatting helpers (kept outside the $"..." strings to keep them simple).
let private f2 (v: float) = v.ToString("0.00", CultureInfo.InvariantCulture)
let private f1 (v: float) = v.ToString("0.0", CultureInfo.InvariantCulture)
let private f0 (v: float) = v.ToString("0", CultureInfo.InvariantCulture)
let private fg (v: float) = v.ToString("0.##", CultureInfo.InvariantCulture)

let private showGrade (e: GradeEntry option) : string =
    match e with
    | Some x -> fg x.Grade + "  (" + x.Student + ")"
    | None -> "-"

let private showStudent (s: (Models.Student * float) option) : string =
    match s with
    | Some(st, avg) -> st.Name + "  (" + f2 avg + ")"
    | None -> "-"

/// Builds the report text for a list of students.
let private buildReport (students: Models.Student list) : string list =
    let classLines =
        match classStats students with
        | Some c ->
            [ "CLASS STATISTICS"
              "----------------"
              "Students with grades : " + string c.Graded
              "Class average        : " + f2 c.ClassAverage
              "Passed (avg >= " + f0 passMark + ")  : " + string c.Passed + "  (" + f1 c.PassRate + " %)"
              "Failed               : " + string c.Failed + "  (" + f1 c.FailRate + " %)" ]
        | None -> [ "No grades have been entered yet." ]

    [ [ "Students in database : " + string (List.length students); "" ]
      classLines
      [ ""
        "HIGHEST / LOWEST GRADE"
        "----------------------"
        "Highest : " + showGrade (highestGrade students)
        "Lowest  : " + showGrade (lowestGrade students)
        ""
        "BY AVERAGE"
        "----------"
        "Top student    : " + showStudent (topStudent students)
        "Lowest average : " + showStudent (bottomStudent students) ] ]
    |> List.concat

/// Builds the read-only "Class report" box.
/// Returns the control to place on the form and a function that refreshes it from the database.
let create () : Control * (Db -> unit) =
    let box =
        new TextBox(
            Multiline = true,
            ReadOnly = true,
            Dock = DockStyle.Fill,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Consolas", 10.0f),
            BackColor = Color.White
        )

    let update (db: Db) =
        box.Text <- String.Join(Environment.NewLine, buildReport (toList db))

    (box :> Control), update
