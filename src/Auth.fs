module StudentGrades.Auth

open System
open System.Security.Cryptography
open System.Text
open StudentGrades.Models

let private hash (text: string) : string =
    SHA256.HashData(Encoding.UTF8.GetBytes text) |> Convert.ToHexString

/// (username, password hash, role). Passwords are stored hashed, not as plain text.
/// Demo accounts:  admin / admin123   and   viewer / viewer123
let private users : (string * string * Role) list =
    [ ("admin", hash "admin123", Admin)
      ("viewer", hash "viewer123", Viewer) ]

/// Returns Some role when the username/password are correct, otherwise None.
let login (username: string) (password: string) : Role option =
    let name = username.Trim().ToLowerInvariant()
    let h = hash password

    users
    |> List.tryPick (fun (u, ph, role) -> if u = name && ph = h then Some role else None)
