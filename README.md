# BookNest — Community Library Management System

A web-based library management system built with **ASP.NET Core MVC** and **Entity
Framework Core (SQLite)** for the Software Engineering module (ARU, Level 5).

It replaces a small community library's paper records: members can register, search the
catalogue, and borrow/return books online, while the librarian manages the catalogue,
members and loans and views overdue/popularity reports.

See the full case study in [`docs/01-case-study.md`](docs/01-case-study.md).

## Tech stack
- .NET 8 (ASP.NET Core MVC)
- Entity Framework Core 8 with SQLite
- Cookie authentication with two roles: **Member** and **Librarian**
- Razor views + Bootstrap for the UI

## Running locally
```bash
cd BookNest
dotnet restore
dotnet run
```
Then open the URL shown in the console (e.g. `https://localhost:5001`). The SQLite
database is created and seeded with demo data on first run.

### Demo accounts (seeded)
| Role | Email | Password |
|------|-------|----------|
| Librarian | librarian@booknest.local | Password123 |
| Member | member@booknest.local | Password123 |

## Project layout
```
BookNest/
  Models/        entity classes + view models
  Data/          EF Core DbContext + seed data
  Services/      business rules (borrow limits, due dates, hashing)
  Controllers/   MVC controllers
  Views/         Razor views
docs/            case study, user stories, design, testing, maintenance, report
```

## Documentation
- [`docs/01-case-study.md`](docs/01-case-study.md) — the case study
- [`docs/02-user-stories.md`](docs/02-user-stories.md) — user stories & prioritisation
- [`docs/03-design.md`](docs/03-design.md) — wireframes, ERD, MVC class structure
- [`docs/05-testing.md`](docs/05-testing.md) — manual test log
- [`docs/06-maintenance.md`](docs/06-maintenance.md) — software maintenance plan
