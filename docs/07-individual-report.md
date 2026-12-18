# Individual Report — BookNest Community Library Management System

> **How to use this file.** This is the full draft of your individual report, built from
> the rubric (no official template was available). Convert it to Word/PDF, keep it to **15
> pages**, and **insert screenshots/figures where marked `[FIGURE: …]`**. Two sections —
> **8. Individual Contribution** and **9. Individual Reflection** — must be completed in
> *your own words* about what *you* actually did; they are marked on your real experience.
> Placeholders in those sections are written as `«fill in …»`.

**Module:** Software Engineering (Level 5) · **Student:** «your name / SID» ·
**Repository:** https://github.com/HanzlaAzeem/Software-engineering-Assingment-

---

## 1. Introduction

BookNest is a web application that replaces the paper-based records of a small community
library. It lets members register, search the catalogue and borrow/return books online,
and lets the librarian manage the catalogue, members and loans and view overdue and
popularity reports. It was built with **ASP.NET Core 8 MVC** and **Entity Framework Core**
with a **SQLite** database.

This report presents the requirements, design, implementation, testing and maintenance of
BookNest, followed by my individual contribution and reflection.

> **Note on team context.** The brief describes a team project. I developed and documented
> the application as a single contributor; this report therefore describes my own work
> across the whole application. *(If your tutor has agreed arrangements for working alone,
> state them here.)*

## 2. Case study and requirements

### 2.1 The case study (summary)
Greenfield Community Library (~3,000 books, ~800 members) runs on paper: a card catalogue,
a paper member register and date-stamped slips in each book. This causes slow availability
checks, no remote catalogue, missed overdue books and no reports. BookNest replaces this
with a single web system. *(Full case study in `docs/01-case-study.md`.)*

### 2.2 Requirements as user stories
Requirements were captured as 11 user stories across 6 epics, each with acceptance
criteria, and prioritised with **MoSCoW**. Examples:

- **US-01 (Must):** *As a visitor, I want to create an account … so that I can borrow
  books* — email must be unique (BR1), password ≥ 8 chars and hashed (BR2).
- **US-06 (Must):** *As a member, I want to borrow an available book* — only when a copy is
  free (BR3), max 3 loans (BR4), 14-day due date (BR5).
- **US-10 (Should):** *As a librarian, I want a most-borrowed report* — to plan stock.

### 2.3 Prioritisation
| Priority | Stories | Reason |
|----------|---------|--------|
| Must | US-01–US-08 | The core loop: accounts, catalogue, borrow/return. |
| Should | US-09, US-10 | Operational value (overdue chasing, stock planning). |
| Could | US-11 | Convenience dashboard. |
| Won't (now) | fines, reminders, reservations | Out of scope for the timebox. |

*(Full list and acceptance criteria in `docs/02-user-stories.md`.)*

`[FIGURE: optional — a screenshot of your backlog/board if you used one]`

## 3. Software design

### 3.1 Wireframes
Low-fidelity wireframes were produced for the main screens before coding.
`[FIGURE: Catalogue wireframe (W1)]` `[FIGURE: Borrow wireframe (W2)]`
`[FIGURE: My Loans wireframe (W3)]` `[FIGURE: Add-book wireframe (W5)]`
Key decisions: a single role-aware navigation bar; availability always shown as
`available / total`; the Borrow button is disabled server-side when no copies are free;
inline validation beside each field. *(All wireframes in `docs/03-design.md`.)*

### 3.2 Database design (ERD)
Four entities in 3rd Normal Form:
- **Category** 1–∞ **Book**
- **Member** 1–∞ **Loan**
- **Book** 1–∞ **Loan**

`[FIGURE: ERD from docs/03-design.md]`

Key attributes: `Member.Email` is unique (login, BR1); `Book.AvailableCopies` tracks
borrowable copies; `Loan.ReturnDate` is null until returned, which is how overdue (BR6) is
computed.

### 3.3 MVC class structure
BookNest uses MVC with a thin **service layer**:
- **Models:** `Category`, `Book`, `Member`, `Loan` (+ view models).
- **Data:** `BookNestContext` (EF Core) — the only gateway to the database.
- **Services:** `AccountService` (registration, hashing, login — BR1, BR2) and
  `LoanService` (borrow/return rules — BR3–BR7).
- **Controllers:** `Account`, `Books`, `Categories`, `Loans`, `Reports` — thin; they
  validate input, call services and choose a view.
- **Views:** Razor `.cshtml` with a shared role-aware `_Layout`.

`[FIGURE: MVC class diagram from docs/03-design.md]`

**Main design decision:** putting the borrowing rules in `LoanService` rather than in the
controller makes them reusable and unit-testable, and keeps controllers simple. This is the
decision I would most highlight in a viva.

## 4. Software implementation

### 4.1 Architecture and modularity
The request flow is **Controller → Service → DbContext → database**, with Models shared
across layers. Each controller has one clear responsibility and no business logic of its
own. Cross-cutting concerns are handled by the framework: routing, model binding,
validation, authentication and dependency injection (services are registered in
`Program.cs` and injected into controllers).

### 4.2 Key features (and how they work)
- **Authentication & roles:** cookie authentication; on login a cookie carries the
  member's id, name and role as claims. Management actions are protected with
  `[Authorize(Roles = "Librarian")]`.
- **Password security:** PBKDF2 (SHA-256) with a per-user random salt and 100,000
  iterations; verification is constant-time. Plain passwords are never stored (BR2).
- **Borrowing logic:** `LoanService.BorrowBookAsync` checks availability (BR3) and the
  3-book limit (BR4), sets a 14-day due date (BR5) and decrements available copies.
- **Returning:** `ReturnBookAsync` stamps the return date, frees a copy (BR7) and blocks
  double returns and returning another member's loan.
- **Data integrity:** unique indexes on email and category name; restricted deletes; BR8
  blocks deleting a book/category that is still in use, with a friendly message.

`[FIGURE: Catalogue screenshot]` `[FIGURE: Book details / borrow screenshot]`
`[FIGURE: Librarian dashboard screenshot]`

### 4.3 Exception handling and robustness
- A global exception handler (`app.UseExceptionHandler("/Home/Error")`) shows a friendly
  error page in production instead of a stack trace.
- Service methods return a `(bool Success, string? Error)` result so expected business
  failures (e.g. no copies) are shown as clear messages rather than thrown exceptions.
- All forms use anti-forgery tokens; model validation rejects bad input before it reaches
  the database; `NotFound()` is returned for missing ids.

### 4.4 Code quality
The code follows the brief's checklist: consistent indentation, no dead/commented-out
code, no unused variables, descriptive section comments, and each class documented with
its responsibility and the business rule it enforces.

## 5. Testing
Testing combined **manual UI tests** and **automated unit tests**.
- **35 manual test cases** covering normal, boundary and error scenarios across all user
  stories (e.g. duplicate email T03, borrow limit T24, delete-with-loan T13, role
  protection T34). Each has expected and actual results and a pass/fail status.
- **9 xUnit unit tests** of the business rules in `BookNest.Tests`, run with `dotnet test`.

`[FIGURE: dotnet test summary output]` `[FIGURE: 2–3 representative manual test rows]`

A defect found during testing and how it was fixed is documented in `docs/05-testing.md`
(complete with your real example). *(Full test log in `docs/05-testing.md`.)*

## 6. Software maintenance plan
The plan covers corrective, adaptive, perfective and preventive maintenance. Highlights:
.NET 8 LTS with a planned move to the next LTS; SQLite→SQL Server portability by changing
one line; business rules isolated in services for safe change; unit tests and small,
described commits for regression safety; nightly backup of the SQLite file.
*(Full plan in `docs/06-maintenance.md`.)*

## 7. Conclusion
BookNest meets all Must-have user stories and most Should/Could stories, with a clean MVC
architecture, enforced business rules, and both manual and automated testing. It is a solid
basis for the perfective features (reminders, reservations, fines) listed in the plan.

---

## 8. Individual contribution  «COMPLETE IN YOUR OWN WORDS»

> Fill the table with what *you* did. Because you built the whole application, you can
> claim all areas — but describe them honestly and point to real evidence (commit messages,
> file names, screenshots). Markers cross-check this against the code and GitHub.

| Area | What I contributed | Evidence |
|------|--------------------|----------|
| Requirements | «e.g. wrote the user stories and MoSCoW prioritisation» | `docs/02-user-stories.md`; commit "docs: add user stories…" |
| Design | «wireframes, ERD, MVC/service structure» | `docs/03-design.md`; commit "docs: add software design…" |
| Implementation — data/models | «entities, DbContext, relationships» | commits "add domain models", "add EF Core DbContext…" |
| Implementation — auth | «PBKDF2 hashing, login/roles» | `AccountService.cs`; commit "add AccountService…" |
| Implementation — borrowing | «borrow/return rules» | `LoanService.cs`; commit "add LoanService…" |
| Implementation — UI | «Razor views, role-aware layout» | `Views/`; commits "add … views" |
| Testing | «manual test log + xUnit tests; found & fixed «defect»» | `docs/05-testing.md`; `BookNest.Tests/` |
| Maintenance plan | «wrote the maintenance plan» | `docs/06-maintenance.md` |

**Summary paragraph (write ~120 words):** «In 3–4 sentences, summarise your overall
contribution and the part you are most proud of, naming specific files/commits.»

## 9. Individual reflection  «COMPLETE IN YOUR OWN WORDS»

> This is marked on depth of reflection, not description. Use the prompts; refer to
> *specific* things that happened. Aim for ~400–500 words. The STAR idea (Situation, Task,
> Action, Result) helps keep each point concrete.

1. **A real challenge you hit and how you solved it.** «e.g. getting `AvailableCopies` to
   stay correct when a librarian edits a book that already has copies on loan — what went
   wrong, how you diagnosed it, the fix in `BooksController.Edit`, and how you re-tested.»
2. **A technical decision and why.** «e.g. why you put the borrowing rules in a service
   instead of the controller; what the alternative was and its trade-offs.»
3. **Something about Agile/teamwork.** «Working to a prioritised backlog and in sprints —
   what helped, what you would change; if you worked alone, reflect on how you planned and
   paced the work and what a team would have added.»
4. **What you learned.** «1–2 concrete skills or ideas you understand better now, e.g. MVC
   separation, password hashing, EF Core relationships.»
5. **What you would improve next time.** «e.g. write tests earlier (TDD), add reservations,
   improve accessibility.»

> **Honesty note:** keep this truthful — it is your experience, and generic reflection
> scores poorly. The specific project evidence is what earns the marks.

---

## Appendices (optional)
- A. Link to the GitHub repository and a note on your commit history.
- B. Additional screenshots.
- C. Full user-story list and test log (or reference the `docs/` files).
