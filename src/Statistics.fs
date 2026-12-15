module StudentGrades.Statistics

open System
open System.Globalization
open StudentGrades.Models

let passMark = 50.0

// ---------------- single student ----------------

/// Average of a grade list. None when there are no grades.
let average (grades: float list) : float option =
    match grades with
    | [] -> None
    | _ -> Some (List.average grades)

let isPass (avg: float) : bool = avg >= passMark

let studentAverage (student: Student) : float =
    average student.Grades |> Option.defaultValue 0.0

let isPassing (student: Student) : bool =
    match average student.Grades with
    | Some a -> isPass a
    | None -> false

// ---------------- class-wide ----------------

type ClassStats =
    { Graded: int            // students that have at least one grade
      ClassAverage: float
      Passed: int
      Failed: int
      PassRate: float        // %
      FailRate: float }      // %

/// Class statistics over the students that HAVE grades. None if nobody has grades.
let classStats (students: Student list) : ClassStats option =
    let averages = students |> List.choose (fun s -> average s.Grades)

    match averages with
    | [] -> None
    | _ ->
        let n = List.length averages
        let passed = averages |> List.filter isPass |> List.length
        let rate x = float x / float n * 100.0

        Some
            { Graded = n
              ClassAverage = List.average averages
              Passed = passed
              Failed = n - passed
              PassRate = rate passed
              FailRate = rate (n - passed) }

// ---------------- text <-> grades (used by the GUI and by Storage) ----------------

/// [85; 90; 72.5] -> "85, 90, 72.5"
let formatGrades (grades: float list) : string =
    grades
    |> List.map (fun g -> g.ToString("0.##", CultureInfo.InvariantCulture))
    |> String.concat ", "

/// "85, 90, 72.5" -> Ok [85.0; 90.0; 72.5]   (empty text -> Ok [])
let parseGrades (text: string) : Result<float list, string> =
    if String.IsNullOrWhiteSpace text then
        Ok []
    else
        let parts = text.Split(',') |> Array.map (fun p -> p.Trim()) |> Array.toList

        let parseOne (p: string) =
            match Double.TryParse(p, NumberStyles.Float, CultureInfo.InvariantCulture) with
            | true, v when v >= 0.0 && v <= 100.0 -> Ok v
            | true, _ -> Error (sprintf "Grade '%s' must be between 0 and 100." p)
            | _ -> Error (sprintf "'%s' is not a valid number." p)

        // stop at the first invalid grade
        (Ok [], parts)
        ||> List.fold (fun acc p ->
            acc |> Result.bind (fun done' -> parseOne p |> Result.map (fun v -> done' @ [ v ])))
