module StudentGrades.Program

open System
open System.Windows.Forms

[<STAThread; EntryPoint>]
let main (argv: string[]) =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault false

    match LoginForm.show () with
    | Some role -> Application.Run(MainForm.create role)
    | None -> ()

    0
