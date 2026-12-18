# Software Maintenance Plan — BookNest

Maintenance is the work done on the system after it is delivered. This plan uses the four
standard categories of software maintenance (ISO/IEC 14764) and then sets out how BookNest
is kept maintainable and sustainable.

## 1. Types of maintenance planned

### Corrective — fixing defects
- Bugs reported by the librarian or members are logged as GitHub Issues with steps to
  reproduce.
- Each fix is made on a branch, covered by a test that reproduces the bug, and merged only
  after the test passes, so the same defect cannot silently return (regression protection).

### Adaptive — keeping up with the environment
- **.NET and package updates.** BookNest targets .NET 8 (an LTS release supported until
  November 2026). Before that date it will be moved to the next LTS (.NET 10). EF Core and
  Bootstrap are updated when security patches are released.
- **Database.** SQLite is used for the single-PC deployment. If the library grows, the
  same EF Core code can be re-pointed to SQL Server by changing one line in `Program.cs`
  and the connection string — no entity or query changes needed. This portability is a
  deliberate design choice made for maintainability.

### Perfective — improving and extending
Prioritised from the "Won't-have (this version)" list in the user stories:
1. **Overdue email reminders** (US-W2) — the highest-value next feature.
2. **Reservations / holds** (US-W3) — lets members queue for popular books.
3. **Fine calculation** (US-W1) — automatic overdue fines.
4. CSV export of the reports for the council funding return.

### Preventive — reducing future problems
- Keep unit-test coverage of the business rules (`LoanService`, `AccountService`) and add
  a test with every bug fix and feature.
- Periodic dependency-vulnerability scan (`dotnet list package --vulnerable`).
- Refactor any method that grows too large, keeping controllers thin and rules in services.

## 2. What makes BookNest maintainable (design choices)

| Choice | Why it helps maintenance |
|--------|--------------------------|
| **MVC + a service layer** | Business rules live in `LoanService`/`AccountService`, so they can be changed and tested in one place without touching controllers or views. |
| **EF Core with migrations** | Schema changes are version-controlled and applied with one command; the database can be rebuilt from code. |
| **Data-annotation validation on models** | Validation rules sit next to the data they protect, so they are easy to find and update. |
| **Clear, consistent naming + comments** | Each class and section is commented with its responsibility and the business rule it enforces (BR1–BR8). |
| **Unit tests** | Give confidence to change code safely; failing tests catch regressions early. |
| **Git history with small commits** | Each change is small and described, so a future maintainer can see *why* code exists and revert precisely if needed. |

## 3. Operational sustainability

- **Backups.** The single SQLite file (`booknest.db`) is copied to external storage nightly;
  restoring is a file copy. On SQL Server, a scheduled backup job replaces this.
- **Configuration, not code.** The connection string and environment settings live in
  `appsettings.json`, so moving or re-pointing the app needs no recompilation.
- **Documentation.** This `docs/` folder (case study, design, tests, this plan) travels with
  the code in the repository, so a new maintainer can get up to speed quickly.
- **Low running cost.** The stack (ASP.NET Core + SQLite) runs on the library's existing PC
  with no licence cost, which keeps the system sustainable for a small community library.

## 4. Roles and cadence (if the library had a maintainer)

| Activity | Frequency |
|----------|-----------|
| Triage reported bugs | Weekly |
| Apply security/package updates | Monthly, or immediately for critical CVEs |
| Review and plan perfective features | Each term/quarter |
| Verify backups restore correctly | Quarterly |
| .NET LTS upgrade | Before the current LTS goes out of support |
