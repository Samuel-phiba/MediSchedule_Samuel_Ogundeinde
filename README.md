# MediSchedule

MediSchedule is a complete ASP.NET Core MVC hospital appointment and patient management system created from Samuel Ogundeinde's project proposal.

## Features

- Patient registration and secure role-based sign-in
- Doctor search by name, specialty, and department
- Doctor profiles and appointment booking
- Double-booking and blocked-time protection
- Patient appointment history and cancellation
- Doctor dashboard, appointment notes, statuses, and unavailable-time blocks
- Admin statistics, global appointment access, and department management
- Responsive, polished Bootstrap 5 interface
- SQLite database that works on Windows and macOS without SQL Server setup
- Seeded departments, doctors, roles, and demo users

## Requirements

- .NET 8 SDK: https://dotnet.microsoft.com/download/dotnet/8.0
- Internet connection on the first run to restore NuGet packages

## Run the project

1. Unzip the project.
2. Open Terminal (macOS) or PowerShell (Windows).
3. Change into the unzipped project folder:

   ```bash
   cd MediSchedule
   ```

4. Restore and run:

   ```bash
   dotnet restore
   dotnet run
   ```

5. Open the URL printed in the terminal, usually `http://localhost:5000` or `https://localhost:7000`.

The SQLite database (`medischedule.db`) is created and seeded automatically on first run.

## Demo accounts

All demo accounts use the password `Password123!`.

| Role | Email |
|---|---|
| Admin | admin@medischedule.ca |
| Patient | patient@medischedule.ca |
| Doctor | doctor1@medischedule.ca |
| Doctor | doctor2@medischedule.ca |
| Doctor | doctor3@medischedule.ca |

## Reset demo data

Stop the app, delete `medischedule.db`, and run `dotnet run` again. The application will recreate it.

## Project structure

- `Controllers/` - MVC request handling and authorization
- `Data/` - Entity Framework database context and demo seed data
- `Models/` - domain entities and form models
- `Views/` - Razor UI organized by feature
- `wwwroot/css/` - responsive visual design

## Important note

This is an educational demonstration, not a production medical-record system. Real deployment would require privacy/compliance review, audit logging, verified email, secrets management, backups, and stronger operational security.
