# Software Design — BookNest

This document covers the three design artefacts the rubric asks for:
1. Wireframes (UI design)
2. Database design / ERD
3. MVC class structure

---

## 1. Wireframes

Low-fidelity wireframes for the main screens. Each is annotated with the user story it
serves. (In the report, place 4–6 of these as figures; the most important are Catalogue,
Book details/Borrow, My Loans, and the Librarian book form.)

### W1 — Home / Catalogue (US-05) — seen by everyone
```
+----------------------------------------------------------------------+
|  BookNest            [ Catalogue ]  [ My Loans ]        Hi, Sara  v  |
+----------------------------------------------------------------------+
|  Search: [ harry____________ ]  Category: [ All v ]   [ Search ]     |
+----------------------------------------------------------------------+
|  Title                  Author            Category     Available      |
|  --------------------------------------------------------------       |
|  Harry Potter 1         J.K. Rowling      Fiction      3 / 4   [View] |
|  Clean Code             R. C. Martin      Computing    0 / 2   [View] |
|  A Brief History...     S. Hawking        Science      1 / 1   [View] |
|  ...                                                                  |
+----------------------------------------------------------------------+
```

### W2 — Book details + Borrow (US-06)
```
+----------------------------------------------------------------------+
|  < Back to catalogue                                                 |
+----------------------------------------------------------------------+
|  Clean Code                                                          |
|  Author : Robert C. Martin                                           |
|  ISBN   : 978-0132350884                                             |
|  Category: Computing                                                 |
|  Availability: 2 of 2 copies available                              |
|                                                                      |
|                 [  Borrow this book  ]                               |
|   (button disabled + "No copies available" when AvailableCopies = 0) |
+----------------------------------------------------------------------+
```

### W3 — My Loans (US-08) — member
```
+----------------------------------------------------------------------+
|  My Loans                                                            |
+----------------------------------------------------------------------+
|  Book             Borrowed      Due          Status      Action      |
|  ------------------------------------------------------------------  |
|  Clean Code       01 Dec 2026   15 Dec 2026  OVERDUE     [Return]    |
|  Harry Potter 1   10 Dec 2026   24 Dec 2026  On loan     [Return]    |
|  A Brief History  02 Nov 2026   16 Nov 2026  Returned       -        |
+----------------------------------------------------------------------+
```

### W4 — Register (US-01)
```
+-------------------------------+
|  Create your account          |
+-------------------------------+
|  Name     [________________]  |
|  Email    [________________]  |
|  Password [________________]  |
|  (min 8 characters)           |
|          [  Register  ]       |
|  Already a member?  Log in    |
+-------------------------------+
```

### W5 — Librarian: Add / Edit book (US-04)
```
+----------------------------------------------------------------------+
|  Add book                                                            |
+----------------------------------------------------------------------+
|  Title        [__________________________]                          |
|  Author       [__________________________]                          |
|  ISBN         [__________________________]                          |
|  Category     [ Computing          v ]                              |
|  Total copies [ 3 ]                                                 |
|                                                                      |
|                [ Save ]   [ Cancel ]                                 |
|   (validation messages appear in red beside each field)             |
+----------------------------------------------------------------------+
```

### W6 — Librarian: Dashboard & Overdue (US-09, US-11)
```
+----------------------------------------------------------------------+
|  Dashboard                                                           |
|  [ Books: 312 ]  [ Members: 804 ]  [ On loan: 97 ]  [ Overdue: 12 ] |
+----------------------------------------------------------------------+
|  Overdue loans                                                       |
|  Member         Book            Due          Days late              |
|  Ali Khan       Clean Code      15 Dec 2026   3                     |
|  ...                                                                 |
+----------------------------------------------------------------------+
```

**Design decisions (explain these in the report):**
- A single top navigation bar whose links change with the user's role keeps the UI simple.
- Availability is always shown as `available / total` so members never click Borrow on an
  unavailable book; the Borrow button is also disabled server-side (defence in depth).
- Validation messages sit next to each field (inline) rather than one banner, which is
  easier for users to fix.

---

## 2. Database design / ERD

### Entities and attributes

**Category**
| Attribute | Type | Notes |
|-----------|------|-------|
| CategoryId (PK) | int | Identity |
| Name | string(60) | Required, unique |

**Book**
| Attribute | Type | Notes |
|-----------|------|-------|
| BookId (PK) | int | Identity |
| Title | string(200) | Required |
| Author | string(100) | Required |
| ISBN | string(20) | Required |
| CategoryId (FK) | int | → Category |
| TotalCopies | int | ≥ 1 |
| AvailableCopies | int | 0 … TotalCopies |

**Member**
| Attribute | Type | Notes |
|-----------|------|-------|
| MemberId (PK) | int | Identity |
| FullName | string(100) | Required |
| Email | string(256) | Required, unique (login) |
| PasswordHash | string | Salted hash (BR2) |
| Role | string(20) | "Member" or "Librarian" |
| JoinDate | DateTime | Set on registration |

**Loan**
| Attribute | Type | Notes |
|-----------|------|-------|
| LoanId (PK) | int | Identity |
| BookId (FK) | int | → Book |
| MemberId (FK) | int | → Member |
| BorrowDate | DateTime | Set on borrow |
| DueDate | DateTime | BorrowDate + 14 days (BR5) |
| ReturnDate | DateTime? | Null until returned |

### Relationships
- **Category 1 — ∞ Book** (a category has many books; a book has one category).
- **Member 1 — ∞ Loan** (a member has many loans; a loan belongs to one member).
- **Book 1 — ∞ Loan** (a book has many loans over time; a loan is for one book).

### ERD (Mermaid — renders on GitHub)
```mermaid
erDiagram
    CATEGORY ||--o{ BOOK : "classifies"
    MEMBER   ||--o{ LOAN : "makes"
    BOOK     ||--o{ LOAN : "is borrowed in"

    CATEGORY {
        int CategoryId PK
        string Name
    }
    BOOK {
        int BookId PK
        string Title
        string Author
        string ISBN
        int CategoryId FK
        int TotalCopies
        int AvailableCopies
    }
    MEMBER {
        int MemberId PK
        string FullName
        string Email
        string PasswordHash
        string Role
        datetime JoinDate
    }
    LOAN {
        int LoanId PK
        int BookId FK
        int MemberId FK
        datetime BorrowDate
        datetime DueDate
        datetime ReturnDate
    }
```

**Normalisation note:** the schema is in 3rd Normal Form — every non-key attribute depends
only on its table's primary key, and category names are factored into their own table
rather than repeated on each book (no update anomalies).

---

## 3. MVC class structure

BookNest follows the ASP.NET Core **Model–View–Controller** pattern with a thin **service**
layer for the business rules (BR1–BR8), which keeps controllers small and makes the rules
unit-testable.

### Layers
```
          HTTP request
               |
          [ Controllers ]   <- handle requests, call services, choose a View
               |
          [ Services ]      <- business rules (borrow limits, due dates, availability)
               |
          [ Data (EF Core) ]<- BookNestContext, maps entities <-> SQLite
               |
          [ Models ]        <- Category, Book, Member, Loan (+ ViewModels for forms)
```

### Class diagram (Mermaid)
```mermaid
classDiagram
    class BookNestContext {
        +DbSet~Category~ Categories
        +DbSet~Book~ Books
        +DbSet~Member~ Members
        +DbSet~Loan~ Loans
    }

    class AccountController {
        +Register()
        +Login()
        +Logout()
    }
    class BooksController {
        +Index(search, categoryId)
        +Details(id)
        +Create()
        +Edit(id)
        +Delete(id)
    }
    class CategoriesController {
        +Index()
        +Create()
        +Edit(id)
        +Delete(id)
    }
    class LoansController {
        +Borrow(bookId)
        +Return(loanId)
        +My()
        +All(overdueOnly)
    }
    class ReportsController {
        +MostBorrowed()
        +Dashboard()
    }

    class LoanService {
        +BorrowBook(memberId, bookId)
        +ReturnBook(loanId)
        +IsOverdue(loan) bool
    }
    class AccountService {
        +Register(vm)
        +ValidateLogin(email, password) Member
        +HashPassword(pw) string
    }

    BooksController --> BookNestContext
    CategoriesController --> BookNestContext
    LoansController --> LoanService
    AccountController --> AccountService
    LoanService --> BookNestContext
    AccountService --> BookNestContext
    BookNestContext --> Category
    BookNestContext --> Book
    BookNestContext --> Member
    BookNestContext --> Loan
```

### Responsibilities
| Component | Responsibility |
|-----------|----------------|
| **Models** (Category, Book, Member, Loan) | Plain C# entity classes with data-annotation validation; mapped to tables by EF Core. |
| **ViewModels** (RegisterVm, LoginVm, BookFormVm) | Shape data for a specific form/view; hold validation that is UI-specific. |
| **BookNestContext** | EF Core `DbContext`; the single gateway to the SQLite database; also seeds demo data. |
| **AccountService** | Registration, password hashing, login validation (BR1, BR2). |
| **LoanService** | Borrow/return logic, availability and limit checks, overdue calculation (BR3–BR7). |
| **Controllers** | Accept requests, run model validation, call services, pick a View; no business rules of their own. |
| **Views** (Razor `.cshtml`) | Render HTML; a shared `_Layout` holds the role-aware navigation. |

**Why a service layer?** The rubric rewards modularity and clear design decisions. Putting
BR3–BR7 in `LoanService` (not in the controller) means the borrow rules can be unit-tested
without a web request, and the same rule is reused if borrowing is ever triggered from a
second place (e.g. a future API). This is the main deliberate design decision to highlight
in the report.
