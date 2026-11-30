module StudentGrades.Ranking

open StudentGrades.Models

/// One single grade together with the student who got it.
type GradeEntry = { Student: string; Grade: float }

/// Flatten every grade of every student into one list.
let allGrades (students: Student list) : GradeEntry list =
    students
    |> List.collect (fun s -> s.Grades |> List.map (fun g -> { Student = s.Name; Grade = g }))

/// The single highest grade in the class (None if no grades exist).
let highestGrade (students: Student list) : GradeEntry option =
    match allGrades students with
    | [] -> None
    | gs -> Some(List.maxBy (fun e -> e.Grade) gs)

/// The single lowest grade in the class (None if no grades exist).
let lowestGrade (students: Student list) : GradeEntry option =
    match allGrades students with
    | [] -> None
    | gs -> Some(List.minBy (fun e -> e.Grade) gs)

/// Students that have grades, best average first.
let rankedByAverage (students: Student list) : (Student * float) list =
    students
    |> List.choose (fun s -> Statistics.average s.Grades |> Option.map (fun a -> s, a))
    |> List.sortByDescending snd

let topStudent (students: Student list) = rankedByAverage students |> List.tryHead
let bottomStudent (students: Student list) = rankedByAverage students |> List.tryLast
