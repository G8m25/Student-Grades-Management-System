module StudentGrades.Storage

open System
open System.IO
open StudentGrades.Models
open StudentGrades.Database

/// students.csv is created next to the .exe.
let defaultPath = Path.Combine(AppContext.BaseDirectory, "students.csv")

/// Shown the very first time the program runs (no file yet).
let private sampleStudents : Student list =
    [ { Id = 1; Name = "Ahmed Hassan"; Grades = [ 85.0; 90.0; 78.0 ] }
      { Id = 2; Name = "Sara Mostafa"; Grades = [ 95.0; 98.0; 92.0 ] }
      { Id = 3; Name = "Omar Khaled"; Grades = [ 40.0; 35.0; 52.0 ] }
      { Id = 4; Name = "Mona Ali"; Grades = [ 60.0; 71.0; 66.0 ] }
      { Id = 5; Name = "Youssef Adel"; Grades = [] } ]

let private toLine (s: Student) =
    // ';' separates columns, so it is not allowed inside a name.
    let safeName = s.Name.Replace(';', ',')
    let grades = (Statistics.formatGrades s.Grades).Replace(", ", ",")
    $"{s.Id};{safeName};{grades}"

let private parseLine (line: string) : Student option =
    match line.Split(';') with
    | [| idText; name; gradesText |] ->
        (match Int32.TryParse(idText), Statistics.parseGrades gradesText with
         | (true, id), Ok grades -> Some { Id = id; Name = name; Grades = grades }
         | _ -> None)
    | _ -> None

/// Save the whole database, one student per line: id;name;g1,g2,g3
let save (path: string) (db: Db) : unit =
    db |> toList |> List.map toLine |> List.toArray |> fun lines -> File.WriteAllLines(path, lines)

/// Load the database. If the file does not exist yet, start with sample data.
let load (path: string) : Db =
    if File.Exists path then
        File.ReadAllLines path
        |> Array.choose parseLine
        |> Array.map (fun s -> s.Id, s)
        |> Map.ofArray
    else
        sampleStudents |> List.map (fun s -> s.Id, s) |> Map.ofList
