module StudentGrades.Statistics

open System
open System.Globalization
open StudentGrades.Models

/// A student passes with an average of at least this value.
let passMark = 50.0

/// Average of a list of grades; None when the student has no grades yet.
let average (grades: float list) : float option =
    match grades with
    | [] -> None
    | gs -> Some(List.average gs)

let isPass (avg: float) = avg >= passMark

/// Class-wide numbers, computed over students who have at least one grade.
type ClassStats =
    { Graded: int
      ClassAverage: float
      Passed: int
      Failed: int
      PassRate: float   // percentage 0-100
      FailRate: float } // percentage 0-100

let classStats (students: Student list) : ClassStats option =
    let averages = students |> List.choose (fun s -> average s.Grades)

    match averages with
    | [] -> None
    | _ ->
        let total = List.length averages
        let passed = averages |> List.filter isPass |> List.length
        let failed = total - passed

        Some
            { Graded = total
              ClassAverage = List.average averages
              Passed = passed
              Failed = failed
              PassRate = float passed * 100.0 / float total
              FailRate = float failed * 100.0 / float total }

// ---- Text <-> grade list helpers (used by the GUI and by file storage) ----

/// Parse "85, 90 72.5" into [85.0; 90.0; 72.5]. Use a dot as the decimal mark.
let parseGrades (text: string) : Result<float list, string> =
    let parts = text.Split([| ','; ';'; ' '; '\t' |], StringSplitOptions.RemoveEmptyEntries)

    let parsed =
        parts
        |> Array.map (fun p ->
            match Double.TryParse(p, NumberStyles.Float, CultureInfo.InvariantCulture) with
            | true, v -> Ok v
            | _ -> Error p)

    match parsed |> Array.tryPick (function Error p -> Some p | Ok _ -> None) with
    | Some bad -> Error $"'{bad}' is not a valid number."
    | None -> parsed |> Array.choose (function Ok v -> Some v | Error _ -> None) |> Array.toList |> Ok

/// [85.0; 72.5] -> "85, 72.5"
let formatGrades (grades: float list) : string =
    grades
    |> List.map (fun g -> g.ToString("0.##", CultureInfo.InvariantCulture))
    |> String.concat ", "
