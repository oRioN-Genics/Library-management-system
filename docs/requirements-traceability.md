# Requirements traceability

| Requirement | Entity/model | Service operation | View / view model | Automated coverage |
|---|---|---|---|---|
| Member registration, edit, search, activation | `Member`, `MemberInput` | `SaveMemberAsync`, `SearchMembersAsync`, `SetMemberActiveAsync` | `MembersView` / `MembersViewModel` | valid, required, duplicate user/NIC, inactive rules |
| Generated book numbers | `BookTitle`, `ClassificationCounter` | `RegisterBookAsync` | `BooksView` / `BooksViewModel` | first/next A, first B, independent sequences, unique constraint |
| Physical copies and ten-copy maximum | `BookCopy` | `RegisterBookAsync`, `AddCopiesAsync`, `GetCopiesAsync` | `BooksView` / `BooksViewModel` | accession format and maximum rejection |
| Multiple authors and bibliographic editing | `Author`, `BookAuthor`, `BookTitle` | `RegisterBookAsync`, `UpdateBookAsync` | `BooksView` / `BooksViewModel` | exercised by registration and catalogue tests |
| Atomic loans and restrictions | `Loan`, `BookCopy`, `Member` | `GetMemberLoanStatusAsync`, `GetLoanCandidateAsync`, `ConfirmLoansAsync` | `LoansView` / `LoansViewModel` | due date, reference/unavailable, sixth loan, overdue, duplicate, atomic success/failure |
| Accession-based returns | `Loan`, `BookCopy` | `FindActiveLoanAsync`, `ReturnAsync` | `ReturnsView` / `ReturnsViewModel` | closed loan, available, damaged, lost |
| FIFO allocation on return | `Reservation`, `BookCopy` | `ReturnAsync` | `ReturnsView` / `ReturnsViewModel` | oldest reservation and held status |
| Reservation creation and queue | `Reservation` | `CreateReservationAsync`, `GetReservationsAsync` | `ReservationsView` / `ReservationsViewModel` | valid, duplicate, FIFO |
| Cancel, reassign, fulfil | `Reservation`, `BookCopy` | `CancelReservationAsync`, `FulfillReservationAsync` | `ReservationsView` / `ReservationsViewModel` | pending cancel, held reassignment, retained history |
| Catalogue inquiry and copy status | `CatalogueTitle`, `CopyRow` | `SearchCatalogueAsync` | `CatalogueView` / `CatalogueViewModel` | accession, number, title, author, borrower/status |
| Real dashboard values | `DashboardStats` | `GetDashboardAsync` | `DashboardView` / `DashboardViewModel` | service queries share tested relational model |
| UTC and deterministic time | timestamp properties | all time-sensitive operations | local-format WPF bindings | fake `TimeProvider` loan/overdue/queue tests |
| Startup migration and per-user DB | EF migrations/configuration | `MigrateDatabaseAsync` | `App` | migration build plus manual startup checklist |
