# Tarlac City Scholarship Application

A Windows desktop application for the City Government of Tarlac scholarship application workflow.
WinForms frontend with a SQL Server LocalDB database. Real login accounts, persistent applications,
and 2x2 photo uploads. Demo accounts and sample applications are created automatically on first run.

## Tech

- C# / .NET 10, Windows Forms
- Microsoft.Data.SqlClient against SQL Server LocalDB `(localdb)\MSSQLLocalDB`
- Database: `TarlacScholarship` (created automatically on first start)

## How to run

1. Install **Visual Studio** (includes SQL Server LocalDB by default).
2. Download or clone this repository.
3. Open `scholarship Application.slnx` in Visual Studio.
4. Press **F5** to build and run.

The database, tables, and seed accounts are created automatically on first start — **no manual SQL script required**.

## Default logins

| Username | Password | Role |
|----------|----------|------|
| `admin` | `admin123` | Admin |
| `ana` | `student123` | Student |

## What happens on first run

1. Database `TarlacScholarship` is created if missing
2. Tables `Users` and `Applications` are created
3. Default accounts and sample applications are seeded

## Project layout

- `Forms/` - Windows: login, dashboards, admin application dialog
- `Controls/` - screens hosted inside dashboards, shared styling (`Ui.cs`)
- `Data/` - database helper (`Db.cs`), repository (`AppRepository.cs`), password hashing, session
- `Models/` - `User`, `ScholarshipApplication`
- `Database\scholarship_db.sql` - backup SQL schema script
- `Database\erd.md` - Entity Relationship Diagram

## Windows ZIP download note

If you download the ZIP from GitHub, Windows may block the files. Before extracting:

1. Right-click the `.zip` → **Properties** → check **Unblock** → OK
2. Extract, then open in Visual Studio and press **F5**

## License

MIT License
