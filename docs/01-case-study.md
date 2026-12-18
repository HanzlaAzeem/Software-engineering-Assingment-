# Case Study — BookNest: Community Library Management System

> This case study is the basis for the software application and the individual report.
> It is written at an undergraduate (BS/Level 5) scope: large enough to demonstrate
> requirements analysis, MVC design, a relational database, and testing, but small
> enough for one developer to build and confidently explain.

## 1. Background

**Greenfield Community Library** is a small public library in a residential area. It
holds roughly 3,000 books and serves about 800 registered members. For years the
library has run entirely on paper: a card index for the catalogue, a paper register
for members, and a stamped slip inside each book to record who borrowed it and when it
is due back.

As the number of members has grown, the paper system has started to cause problems:

- The single librarian cannot quickly tell how many copies of a book are available.
- Members have no way to search the catalogue from home before visiting.
- Overdue books are only noticed by chance when the librarian flicks through the slips.
- There are no reports, so the library cannot see which books are popular or how many
  loans are currently overdue when it applies for its annual council funding.

The library has asked for a simple web application, **BookNest**, to replace the paper
system. It must run on the library's single desktop PC and be usable by the librarian
and by members from their own devices.

## 2. Vision statement

> *BookNest is a web-based library management system that lets members search and borrow
> books online and lets the librarian manage the catalogue, members and loans from one
> place, replacing the error-prone paper records with a single reliable source of truth.*

## 3. Stakeholders and actors

| Actor | Description | Goals |
|-------|-------------|-------|
| **Member** | A registered borrower of the library. | Register, log in, search the catalogue, borrow and return books, and see their current and past loans. |
| **Librarian (Admin)** | The staff member who runs the library day to day. | Manage the book catalogue and categories, register/manage members, issue and return books, and view overdue and popularity reports. |
| **Library Manager** | Oversees the service (not a separate login in v1; uses the librarian's reports). | Sees how the library is used for funding and planning. |
| **System** *(supporting actor)* | The BookNest application itself. | Enforces borrowing rules (copy availability, borrowing limits, due dates) automatically. |

## 4. Scope

### In scope (this project)
- Member self-registration and secure login/logout (passwords are hashed, never stored
  in plain text).
- Two roles: **Member** and **Librarian (Admin)**, with different menus and permissions.
- Book catalogue with categories: create, read, update, delete (CRUD) by the librarian.
- Catalogue search and browse for everyone.
- Borrowing a book (a *loan*): the system checks a copy is available and that the member
  is under the borrowing limit, then records the loan and sets a due date.
- Returning a book: the system marks the loan returned and frees the copy.
- "My Loans" page for members; "All Loans" and "Overdue" views for the librarian.
- Simple reports: most-borrowed books and current overdue loans.
- Input validation and friendly error handling throughout.

### Out of scope (explicitly, to keep the project realistic for one developer)
- Online payments or fines collection (overdue status is shown, but money is handled at
  the desk).
- Email/SMS notifications.
- Book reservations/holds and waiting lists.
- Integration with any external library network or barcode scanner hardware.
- A public REST API or mobile app.

These exclusions are deliberate. They are the kind of features a real product would add
later, and they are discussed again in the *Software Maintenance Plan*.

## 5. Business rules

These rules are enforced by the application (mostly in the service/controller layer) and
are important for both the design and the test cases:

1. **BR1 — Unique email.** A member's email address must be unique; it is the login name.
2. **BR2 — Password security.** Passwords must be at least 8 characters and are stored
   only as a salted hash.
3. **BR3 — Copy availability.** A book can only be borrowed if `AvailableCopies > 0`.
4. **BR4 — Borrowing limit.** A member may hold at most **3** books on loan at once.
5. **BR5 — Loan period.** The default loan period is **14 days**; the due date is
   `BorrowDate + 14 days`.
6. **BR6 — Overdue.** A loan is *overdue* if it has not been returned and
   `today > DueDate`.
7. **BR7 — One active loan per copy.** Returning a loan increments `AvailableCopies` by
   one; a loan cannot be returned twice.
8. **BR8 — Delete protection.** A book or category that still has active (not returned)
   loans cannot be deleted; this protects the integrity of loan history.

## 6. High-level feature list (maps to the user stories in `02-user-stories.md`)

1. Account management — register, log in, log out.
2. Catalogue management — manage categories and books (librarian).
3. Catalogue browsing — search and view books (everyone).
4. Borrowing — borrow a book, return a book (members + librarian at the desk).
5. Loan tracking — my loans, all loans, overdue list.
6. Reporting — most-borrowed and overdue reports.

## 7. Why this case study suits the assessment

- **Requirements:** it produces a clear, prioritised set of user stories with obvious
  acceptance criteria (see `02-user-stories.md`).
- **Design:** it needs exactly four core database entities (Category, Book, Member,
  Loan) with one-to-many relationships — a clean, explainable ERD — and it divides
  naturally into MVC Models, Views and Controllers.
- **Implementation:** CRUD, authentication, roles, business-rule logic and reports give
  enough substance to show real C# and ASP.NET Core skills without being unmanageable.
- **Testing:** the business rules (BR1–BR8) translate directly into normal, boundary and
  error-case tests.
- **Maintenance:** the out-of-scope list gives honest, concrete material for the
  maintenance plan.
