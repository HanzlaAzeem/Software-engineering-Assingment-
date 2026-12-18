# User Stories & Prioritisation — BookNest

Format: *As a **role**, I want **goal**, so that **benefit**.*
Prioritisation uses **MoSCoW** (Must / Should / Could / Won't-for-now).
Each story has acceptance criteria (AC) that the test cases in `05-testing.md` check.

Story points (SP) use a simple 1/2/3/5 scale to show relative effort (Agile planning).

---

## Epic A — Account management

### US-01 (Must, 3 SP) — Register as a member
*As a visitor, I want to create an account with my name, email and a password, so that
I can borrow books.*

**Acceptance criteria**
- AC1: I must supply name, a valid email and a password of at least 8 characters.
- AC2: If the email is already registered, I see an error and no account is created (BR1).
- AC3: My password is stored only as a hash, never as plain text (BR2).
- AC4: On success I am logged in and taken to the catalogue.

### US-02 (Must, 2 SP) — Log in and log out
*As a registered user, I want to log in and log out, so that my account and loans are
protected.*

**Acceptance criteria**
- AC1: Correct email + password logs me in and shows a menu matching my role.
- AC2: A wrong email or password shows one generic "invalid credentials" message.
- AC3: Logging out ends my session and returns me to the home page.

---

## Epic B — Catalogue management (Librarian)

### US-03 (Must, 3 SP) — Manage book categories
*As a librarian, I want to add, edit and delete categories, so that books are organised.*

**Acceptance criteria**
- AC1: I can create a category with a unique, non-empty name.
- AC2: I can rename or delete a category.
- AC3: I cannot delete a category that still has books assigned (BR8).

### US-04 (Must, 5 SP) — Manage books (CRUD)
*As a librarian, I want to add, edit, view and delete books with their details and number
of copies, so that the catalogue is accurate.*

**Acceptance criteria**
- AC1: A book has title, author, ISBN, category and total copies (all required; copies ≥ 1).
- AC2: When I add a book, available copies equals total copies.
- AC3: I cannot delete a book that has active (not-returned) loans (BR8).
- AC4: Invalid input (e.g. empty title, copies = 0) is rejected with a clear message.

---

## Epic C — Catalogue browsing (Everyone)

### US-05 (Must, 3 SP) — Search and browse the catalogue
*As a member, I want to search books by title, author or category, so that I can find
something to read.*

**Acceptance criteria**
- AC1: The catalogue lists all books with their availability.
- AC2: A search term filters by title or author (case-insensitive).
- AC3: I can filter by category.
- AC4: Each book shows whether copies are currently available.

---

## Epic D — Borrowing

### US-06 (Must, 5 SP) — Borrow a book
*As a member, I want to borrow an available book, so that I can take it home.*

**Acceptance criteria**
- AC1: I can only borrow when `AvailableCopies > 0` (BR3).
- AC2: I cannot hold more than 3 books at once (BR4); a 4th attempt is refused.
- AC3: Borrowing records a loan with today's date and a due date 14 days later (BR5).
- AC4: Borrowing reduces the book's available copies by one.

### US-07 (Must, 3 SP) — Return a book
*As a member, I want to return a borrowed book, so that someone else can borrow it.*

**Acceptance criteria**
- AC1: Returning marks the loan returned with today's date.
- AC2: Returning increases the book's available copies by one (BR7).
- AC3: A loan that is already returned cannot be returned again.

---

## Epic E — Loan tracking

### US-08 (Must, 2 SP) — View my loans
*As a member, I want to see my current and past loans with due dates, so that I know what
I have and when it is due.*

**Acceptance criteria**
- AC1: I see all my loans, newest first, with status (On loan / Returned / Overdue).
- AC2: Overdue loans (BR6) are clearly marked.

### US-09 (Should, 3 SP) — Overdue and all-loans views
*As a librarian, I want to see all loans and a list of overdue loans, so that I can chase
late returns.*

**Acceptance criteria**
- AC1: I can see every loan in the system with the member and book.
- AC2: I can filter to only overdue loans.

---

## Epic F — Reporting

### US-10 (Should, 3 SP) — Most-borrowed report
*As a librarian, I want to see which books are borrowed most, so that I can plan which
titles to buy more copies of.*

**Acceptance criteria**
- AC1: I see books ranked by total number of loans.
- AC2: The report shows the count next to each book.

### US-11 (Could, 2 SP) — Dashboard summary
*As a librarian, I want a dashboard with totals (books, members, active loans, overdue),
so that I get an at-a-glance view.*

**Acceptance criteria**
- AC1: The dashboard shows counts for books, members, active loans and overdue loans.

---

## Won't-have (this version)

- **US-W1** Online fine payment.
- **US-W2** Email/SMS overdue reminders.
- **US-W3** Reservations / holds and waiting lists.

These are recorded so the boundary of the project is explicit and so they can feed the
maintenance plan.

---

## Prioritisation summary

| Priority | Stories | Rationale |
|----------|---------|-----------|
| **Must** | US-01 … US-08 | The core loop: without accounts, a catalogue and borrow/return, the library cannot replace paper at all. |
| **Should** | US-09, US-10 | Add real operational value (chasing overdue, stock planning) but the system works without them. |
| **Could** | US-11 | A convenience view; nice to have if time allows. |
| **Won't (now)** | US-W1–W3 | Valuable later but out of scope for one developer in this timebox. |

## Delivery order (incremental / Agile)

Sprint 1: US-01, US-02 (accounts) → US-03, US-04 (catalogue) → US-05 (browse).
Sprint 2: US-06, US-07 (borrow/return) → US-08 (my loans).
Sprint 3: US-09, US-10 (librarian views & reports) → US-11 (dashboard) → hardening & tests.

This order is also the order the Git commits follow, so the repository history matches the
plan.
