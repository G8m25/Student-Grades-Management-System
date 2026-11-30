module StudentGrades.MainForm

open System
open System.Windows.Forms
open StudentGrades.Models
open StudentGrades.Database
open StudentGrades.Statistics

let private showError (msg: string) =
    MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning) |> ignore

/// Builds the main window for the given role.
/// Admin: can add / edit / remove students.  Viewer: read-only (the editing panel is hidden).
let create (role: Role) : Form =
    // The only "state" of the app: one reference cell holding an immutable Map.
    let db : Db ref = ref (Storage.load Storage.defaultPath)
    let statsControl, updateStats = StatsPanel.create ()

    // ---------- Editing panel (top) ----------
    let panelTop = new Panel(Dock = DockStyle.Top, Height = 125, Visible = (role = Admin))
    let add (c: Control) = panelTop.Controls.Add c

    let txtId = new TextBox(Left = 90, Top = 14, Width = 100)
    let txtName = new TextBox(Left = 280, Top = 14, Width = 250)
    let txtGrades = new TextBox(Left = 90, Top = 48, Width = 440)
    let btnAdd = new Button(Text = "Add", Left = 90, Top = 85, Width = 100)
    let btnEdit = new Button(Text = "Edit", Left = 200, Top = 85, Width = 100)
    let btnRemove = new Button(Text = "Remove", Left = 310, Top = 85, Width = 100)
    let btnClear = new Button(Text = "Clear fields", Left = 420, Top = 85, Width = 110)

    add (new Label(Text = "Student ID", Left = 15, Top = 17, AutoSize = true))
    add (new Label(Text = "Name", Left = 220, Top = 17, AutoSize = true))
    add (new Label(Text = "Grades", Left = 15, Top = 51, AutoSize = true))
    add (new Label(Text = "separate grades with commas (0-100), e.g. 85, 90, 72.5", Left = 545, Top = 51, AutoSize = true))
    add txtId
    add txtName
    add txtGrades
    add btnAdd
    add btnEdit
    add btnRemove
    add btnClear

    // ---------- Student table ----------
    let grid =
        new DataGridView(
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            MultiSelect = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        )

    for (name, header) in [ ("id", "ID"); ("name", "Name"); ("grades", "Grades"); ("avg", "Average"); ("status", "Status") ] do
        grid.Columns.Add(name, header) |> ignore

    let clearFields () =
        txtId.Clear()
        txtName.Clear()
        txtGrades.Clear()

    let refresh () =
        grid.Rows.Clear()

        for s in toList db.Value do
            let avgText, status =
                match average s.Grades with
                | Some a -> a.ToString("0.00"), (if isPass a then "Pass" else "Fail")
                | None -> "-", "No grades"

            grid.Rows.Add([| box s.Id; box s.Name; box (formatGrades s.Grades); box avgText; box status |])
            |> ignore

        grid.ClearSelection()
        updateStats db.Value

    // Selecting a row copies it into the editing fields.
    grid.SelectionChanged.Add(fun _ ->
        if grid.SelectedRows.Count > 0 then
            let id = unbox<int> grid.SelectedRows.[0].Cells.[0].Value

            match db.Value.TryFind id with
            | Some s ->
                txtId.Text <- string s.Id
                txtName.Text <- s.Name
                txtGrades.Text <- formatGrades s.Grades
            | None -> ())

    // ---------- Actions ----------
    /// Read the three text boxes into a Student (or an error message).
    let readInput () : Result<Student, string> =
        let idResult =
            match Int32.TryParse(txtId.Text.Trim()) with
            | true, v when v > 0 -> Ok v
            | _ -> Error "ID must be a positive whole number."

        idResult
        |> Result.bind (fun id ->
            parseGrades txtGrades.Text
            |> Result.map (fun grades -> { Id = id; Name = txtName.Text.Trim(); Grades = grades }))

    /// On success: store the new database, save it to disk, refresh the screen.
    let applyResult (result: Result<Db, string>) =
        match result with
        | Ok newDb ->
            db.Value <- newDb
            Storage.save Storage.defaultPath newDb
            refresh ()
            clearFields ()
        | Error msg -> showError msg

    /// Even if a Viewer somehow triggered an action, it is refused here too.
    let adminOnly (action: unit -> unit) =
        fun (_: EventArgs) ->
            match role with
            | Admin -> action ()
            | Viewer -> showError "Viewers have read-only access."

    let removeAction () =
        match Int32.TryParse(txtId.Text.Trim()) with
        | true, id ->
            let answer =
                MessageBox.Show($"Remove student {id}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            if answer = DialogResult.Yes then
                removeStudent id db.Value |> applyResult
        | _ -> showError "Select a student in the table or type a valid ID."

    btnAdd.Click.Add(adminOnly (fun () -> readInput () |> Result.bind (fun s -> addStudent s db.Value) |> applyResult))
    btnEdit.Click.Add(adminOnly (fun () -> readInput () |> Result.bind (fun s -> editStudent s db.Value) |> applyResult))
    btnRemove.Click.Add(adminOnly removeAction)
    btnClear.Click.Add(fun _ -> clearFields (); grid.ClearSelection())

    // ---------- Window ----------
    let roleText =
        match role with
        | Admin -> "Admin"
        | Viewer -> "Viewer (read-only)"

    let form =
        new Form(
            Text = $"Student Grades Management - {roleText}",
            Width = 1000,
            Height = 640,
            StartPosition = FormStartPosition.CenterScreen
        )

    statsControl.Dock <- DockStyle.Right
    statsControl.Width <- 340

    // Fill control first, then the docked edges.
    form.Controls.Add grid
    form.Controls.Add statsControl
    form.Controls.Add panelTop

    refresh ()
    form
