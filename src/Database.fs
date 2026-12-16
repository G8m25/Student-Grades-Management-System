module StudentGrades.Database

open System
open StudentGrades.Models


type Db = Map<int, Student>

let isValidGrade (g: float) = g >= 0.0 && g <= 100.0


let private validate (s: Student) : Result<Student, string> =
    if s.Id <= 0 then Error "ID must be a positive number."
    elif String.IsNullOrWhiteSpace s.Name then Error "Name cannot be empty."
    elif not (List.forall isValidGrade s.Grades) then Error "Every grade must be between 0 and 100."
    else Ok s


let addStudent (student: Student) (db: Db) : Result<Db, string> =
    validate student
    |> Result.bind (fun s ->
        if db.ContainsKey s.Id then Error $"A student with ID {s.Id} already exists."
        else Ok(db.Add(s.Id, s)))


let editStudent (student: Student) (db: Db) : Result<Db, string> =
    validate student
    |> Result.bind (fun s ->
        if db.ContainsKey s.Id then Ok(db.Add(s.Id, s))
        else Error $"No student with ID {s.Id} was found.")


let removeStudent (id: int) (db: Db) : Result<Db, string> =
    if db.ContainsKey id then Ok(db.Remove id)
    else Error $"No student with ID {id} was found."


let toList (db: Db) : Student list = db |> Map.toList |> List.map snd
