module Database

// ASSUMPTION: Models.fs (Task 1) defines something like this.
// Adjust field names to match whatever your teammate wrote.
//
// module Models
// type Student = { Id: int; Name: string; Grades: float list }

open Models

/// The "database" is just an immutable list of students.
type Db = Student list

let empty : Db = []

let tryFind (id: int) (db: Db) : Student option =
    db |> List.tryFind (fun s -> s.Id = id)

/// ADD: fails if the ID already exists or the name is empty.
let addStudent (student: Student) (db: Db) : Result<Db, string> =
    if System.String.IsNullOrWhiteSpace student.Name then
        Error "Name cannot be empty."
    elif (tryFind student.Id db).IsSome then
        Error (sprintf "A student with ID %d already exists." student.Id)
    else
        Ok (db @ [ student ])

/// EDIT: replaces the student that has the same Id.
let editStudent (updated: Student) (db: Db) : Result<Db, string> =
    match tryFind updated.Id db with
    | None -> Error (sprintf "No student with ID %d." updated.Id)
    | Some _ ->
        db
        |> List.map (fun s -> if s.Id = updated.Id then updated else s)
        |> Ok

/// REMOVE: deletes the student with the given Id.
let removeStudent (id: int) (db: Db) : Result<Db, string> =
    match tryFind id db with
    | None -> Error (sprintf "No student with ID %d." id)
    | Some _ -> db |> List.filter (fun s -> s.Id <> id) |> Ok
