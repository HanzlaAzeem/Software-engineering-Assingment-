# Testing — BookNest

Two kinds of testing are documented here:

1. **Manual test cases** — exercised through the browser UI, covering normal, boundary
   and error scenarios, mapped to user stories and business rules.
2. **Automated unit tests** — xUnit tests of the business-rule services (`LoanService`,
   `AccountService`) in the `BookNest.Tests` project.

> **How to read the Status column.** A case marked **Pass ✓** was executed directly against
> the running application (or is covered by a passing unit test) and the actual result
> matched the expected result — see *Execution evidence* at the end of this file. A case
> marked **Pass** is implemented in the code and expected to pass; **confirm these in a
> final manual click-through before submission** and attach screenshots. Change any to
> **Fail** (with a note) if you find a problem, then re-test after fixing.

---

## 1. Manual test cases

### Account management (US-01, US-02)

| ID | Scenario (type) | Steps | Expected result | Status |
|----|-----------------|-------|-----------------|--------|
| T01 | Register valid (normal) | Register with name, new email, 8+ char password | Account created, user logged in, catalogue shown | Pass |
| T02 | Register short password (boundary) | Password of 7 characters | Rejected: "Password must be at least 8 characters"; no account created | Pass |
| T03 | Register duplicate email (error, BR1) | Register with `member@booknest.local` | Rejected: "An account with that email already exists" | **Pass ✓** |
| T04 | Register invalid email (error) | Email = `notanemail` | Rejected: "Please enter a valid email address" | Pass |
| T05 | Login valid (normal) | Login with demo member credentials | Logged in, member menu shown | **Pass ✓** |
| T06 | Login wrong password (error) | Correct email, wrong password | "Invalid email or password"; not logged in | **Pass ✓** |
| T07 | Logout (normal) | Click Log out | Session ended, login/register links return | Pass |

### Catalogue management — books & categories (US-03, US-04)

| ID | Scenario (type) | Steps | Expected result | Status |
|----|-----------------|-------|-----------------|--------|
| T08 | Add book valid (normal) | Librarian adds a book with 3 copies | Book saved; available copies = 3 | Pass |
| T09 | Add book empty title (error) | Leave title blank | Rejected: "Please enter the title" | Pass |
| T10 | Add book zero copies (boundary) | Total copies = 0 | Rejected: "A book must have at least 1 copy" | Pass |
| T11 | Edit book (normal) | Change title and copies | Changes saved; available copies adjusted for on-loan copies | Pass |
| T12 | Delete book with no loans (normal) | Delete a book never borrowed | Book removed | Pass |
| T13 | Delete book with active loan (error, BR8) | Delete a book currently on loan | Blocked: "copies currently on loan and cannot be deleted" | **Pass ✓** |
| T14 | Add category valid (normal) | Add "History" | Category added | Pass |
| T15 | Add duplicate category (error) | Add "Fiction" again | Rejected: "That category already exists" | **Pass ✓** |
| T16 | Delete category with books (error, BR8) | Delete "Fiction" | Blocked: "still has books and cannot be deleted" | Pass |

### Catalogue browsing (US-05)

| ID | Scenario (type) | Steps | Expected result | Status |
|----|-----------------|-------|-----------------|--------|
| T17 | List all books (normal) | Open catalogue | All books listed with availability | **Pass ✓** |
| T18 | Search by title (normal) | Search "hobbit" | Only "The Hobbit" shown | **Pass ✓** |
| T19 | Search by author (normal) | Search "rowling" | Only Rowling titles shown | Pass |
| T20 | Filter by category (normal) | Select "Computing" | Only computing books shown | Pass |
| T21 | Search no match (boundary) | Search "zzzzz" | "No books match your search" | Pass |

### Borrowing & returning (US-06, US-07)

| ID | Scenario (type) | Steps | Expected result | Status |
|----|-----------------|-------|-----------------|--------|
| T22 | Borrow available (normal, BR3) | Member borrows a book with copies | Loan created, due in 14 days, available copies −1 | **Pass ✓** |
| T23 | Borrow unavailable (error, BR3) | Try to borrow a book with 0 available | Borrow button disabled; direct POST rejected: "no copies available" | **Pass ✓** |
| T24 | Borrow limit reached (boundary, BR4) | Hold 3 loans, borrow a 4th | Rejected: "You already have 3 books on loan..." | **Pass ✓** |
| T25 | Due date is 14 days (boundary, BR5) | Borrow today | Due date = today + 14 days | **Pass ✓** |
| T26 | Return a loan (normal, BR7) | Member returns a book | Marked Returned; available copies +1 | **Pass ✓** |
| T27 | Return someone else's loan (error) | Member POSTs another member's loanId | Rejected: "You can only return your own loans" | Pass |
| T28 | Return twice (error) | Return an already-returned loan | Rejected: "already been returned" | **Pass ✓** |

### Loan tracking, reports & security (US-08, US-09, US-10, US-11)

| ID | Scenario (type) | Steps | Expected result | Status |
|----|-----------------|-------|-----------------|--------|
| T29 | My loans list (normal) | Member opens My Loans | Own loans, newest first, with status | Pass |
| T30 | Overdue marked (boundary, BR6) | Loan past due date, not returned | Shown with red "Overdue" badge | Pass |
| T31 | Overdue filter (normal) | Librarian opens All Loans → Overdue only | Only overdue loans listed | Pass |
| T32 | Most-borrowed report (normal) | Librarian opens Reports | Books ranked by loan count | Pass |
| T33 | Dashboard totals (normal) | Librarian opens Dashboard | Correct book/member/active/overdue counts | **Pass ✓** |
| T34 | Member blocked from admin (error) | Member navigates to `/Books/Create` | Redirected to Access Denied | Pass |
| T35 | Anonymous blocked from borrow (error) | Logged-out user POSTs borrow | Redirected to login | Pass |

> **Defect found and fixed during testing.** *(Example to complete with your real finding —
> e.g. "T11 initially reset AvailableCopies to TotalCopies when editing a book that had
> copies on loan, overstating availability. Fixed in `BooksController.Edit` by preserving
> the on-loan count. Re-tested T11 → Pass.")*

---

## 2. Automated unit tests (`BookNest.Tests`)

The business rules were also covered by xUnit tests using EF Core's in-memory provider,
so they run with no database setup. Run them with:

```bash
cd BookNest.Tests
dotnet test
```

| Test | What it checks | Rule |
|------|----------------|------|
| `Borrow_DecrementsAvailableCopies` | Borrowing reduces available copies and creates a loan | BR3 |
| `Borrow_Fails_WhenNoCopiesAvailable` | Cannot borrow when available = 0 | BR3 |
| `Borrow_Fails_WhenLimitReached` | 4th simultaneous loan is refused | BR4 |
| `Borrow_SetsDueDate_14DaysAhead` | Due date = borrow date + 14 days | BR5 |
| `Return_IncrementsAvailableCopies` | Returning frees a copy and stamps return date | BR7 |
| `Return_Fails_WhenAlreadyReturned` | A returned loan cannot be returned again | BR7 |
| `HashPassword_Verifies_CorrectPassword` | A hashed password verifies against itself | BR2 |
| `HashPassword_Rejects_WrongPassword` | A wrong password fails verification | BR2 |
| `Register_Fails_OnDuplicateEmail` | Duplicate email registration is refused | BR1 |

---

## 3. Execution evidence (actual results from this test run)

### Unit tests — real `dotnet test` output
```
Starting test execution, please wait...
A total of 1 test files matched the specified pattern.
Passed!  - Failed: 0, Passed: 10, Skipped: 0, Total: 10, Duration: 76 ms - BookNest.Tests.dll (net8.0)
```
All 10 unit tests passed. (10, not the 9 originally listed: a `Register_Succeeds_ForNewEmail`
test was also added.)

### Manual cases executed directly against the running app (HTTP)
These were run against the app on `http://localhost:5080` and the actual result matched the
expected result (hence **Pass ✓** above):

| Case | Actual result observed |
|------|------------------------|
| T05 login valid | Navigation showed "Hi, Sara Member" after login |
| T06 wrong password | Page showed "Invalid email or password" |
| T03 duplicate email | Registration refused with "already exists" |
| T17 catalogue list | All seeded books rendered |
| T18 search "hobbit" | Only "The Hobbit" returned |
| T22 borrow | Book 1 availability went 4→3; loan created |
| T24 borrow limit | 4th borrow refused: "You already have 3 books on loan…" |
| T26 return | Loan marked Returned; book 1 availability 3→4 |
| T13 delete book with active loan | Refused: "copies currently on loan and cannot be deleted" |
| T15 duplicate category | Refused: "That category already exists" |
| T33 dashboard | Counts shown: 6 books, 2 members, 2 on loan, 0 overdue |
| Authorisation | Anonymous request to `/Books/Create` redirected (302) to the login page |

> Replace this section's prose with your own screenshots of the same steps for the report
> figures; the behaviour and messages above are what the application actually produced.
