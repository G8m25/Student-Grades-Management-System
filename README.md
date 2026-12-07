# Student-Grades-Management-System
Student Grades Management System


## Features
- Student database (`Map<int, Student>`) with **add / edit / remove**
- Per-student **average** and Pass/Fail (pass mark: average ≥ 50)
- **Class statistics**: class average, pass/fail counts and rates
- **Highest / lowest grade** in the class, plus top and bottom student by average
- **Roles**: Admin (full control) and Viewer (read-only)
- Data saved automatically to `students.csv` next to the program

## Run it
Requires Windows and the [.NET 8 SDK](https://dotnet.microsoft.com/download).

```
dotnet build
dotnet run
```

Demo logins:

| Role   | Username | Password    |
|--------|----------|-------------|
| Admin  | `admin`  | `admin123`  |
| Viewer | `viewer` | `viewer123` |
