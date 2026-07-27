# Architecture

## Overview and responsibilities

The solution uses a pragmatic layered architecture with MVVM at the desktop boundary. Domain defines the circulation model. Application defines immutable request/query records, validation results, and the `ILibraryService` use-case boundary. Infrastructure implements that boundary with short-lived EF Core contexts, SQLite transactions, constraints, and migrations. Desktop composes dependencies and exposes separate WPF views and view models.

```mermaid
flowchart LR
    WPF[Desktop views] --> VM[MVVM view models]
    VM --> APP[Application contracts]
    VM --> INF[Infrastructure registration]
    INF --> APP
    INF --> DOM[Domain model]
    APP --> DOM
    INF --> DB[(SQLite)]
```

Dependencies point inward; Domain has no framework dependency.

## Database design

Unique indexes protect member user numbers, NIC values, book numbers, accession numbers, author names, classification sequences, and per-title copy numbers. Foreign-key deletes are restricted so loans and reservations cannot disappear through cascading deletion. `ClassificationCounter` persists the last sequence for each classification.

```mermaid
erDiagram
    MEMBER ||--o{ LOAN : borrows
    MEMBER ||--o{ RESERVATION : places
    BOOK_TITLE ||--|{ BOOK_COPY : owns
    BOOK_TITLE ||--o{ RESERVATION : receives
    BOOK_TITLE ||--o{ BOOK_AUTHOR : credits
    AUTHOR ||--o{ BOOK_AUTHOR : writes
    BOOK_COPY ||--o{ LOAN : history
    BOOK_COPY o|--o{ RESERVATION : fulfils
    CLASSIFICATION_COUNTER {
        string ClassificationCode PK
        int LastSequenceNumber
    }
```

The production connection enables SQLite foreign keys. `IDbContextFactory` creates one context per operation, avoiding a desktop-lifetime change tracker.

## Critical transactions

Book registration starts a serializable transaction, advances the persisted classification counter, creates the title/authors, generates copies, and commits once. Adding copies similarly rechecks the current count and commits all new accession numbers together.

Loan confirmation reloads the member and every selected copy inside a serializable transaction. It rechecks member activity, overdue status, the five-loan limit, lending type, copy status, and duplicates before writing one loan per copy and setting all copies `OnLoan`.

A return reloads the active loan transactionally, closes it, records condition, then either makes the copy available, marks it unavailable, or allocates it to the oldest pending reservation by `ReservedAtUtc`. Cancellation of a ready reservation releases the held copy or assigns it to the next pending reservation in the same transaction.
