-- Sarasavi Library Management System
-- Database script for Microsoft SQL Server.
--
-- How to run this:
--   1. Open SQL Server Management Studio and connect to  .\SQLEXPRESS
--   2. File -> Open -> this file
--   3. Press F5
--   4. Then open seed.sql and press F5 as well.

USE master
GO

IF EXISTS (SELECT * FROM sys.databases WHERE name = 'SarasaviLibrary')
BEGIN
    ALTER DATABASE SarasaviLibrary SET SINGLE_USER WITH ROLLBACK IMMEDIATE
    DROP DATABASE SarasaviLibrary
END
GO

CREATE DATABASE SarasaviLibrary
GO

USE SarasaviLibrary
GO


-- Staff accounts for the login screen.
CREATE TABLE librarians
(
    id        INT IDENTITY(1,1) PRIMARY KEY,
    username  VARCHAR(50)  NOT NULL UNIQUE,
    password  VARCHAR(50)  NOT NULL,
    full_name VARCHAR(100) NOT NULL,
    nic       VARCHAR(20)  NOT NULL,
    is_active BIT          NOT NULL DEFAULT 1
)
GO


-- Registered Members and Registered Visitors are both kept in this table.
-- user_type says which one a row is: 'Member' or 'Visitor'.
CREATE TABLE library_users
(
    id            INT IDENTITY(1,1) PRIMARY KEY,
    user_type     VARCHAR(20)  NOT NULL,
    user_number   VARCHAR(20)  NOT NULL UNIQUE,
    full_name     VARCHAR(100) NOT NULL,
    sex           VARCHAR(10)  NOT NULL,
    nic           VARCHAR(20)  NOT NULL,
    address       VARCHAR(200) NOT NULL,
    is_active     BIT          NOT NULL DEFAULT 1,
    registered_on DATETIME     NOT NULL
)
GO


-- One row for each classification letter. It remembers the last number given
-- out so every classification counts 0001, 0002, 0003 on its own.
CREATE TABLE classification_counters
(
    classification VARCHAR(1) PRIMARY KEY,
    last_sequence  INT NOT NULL
)
GO


-- A Title is the class of all identical books.
-- The book number is one letter plus four digits, for example A0001.
CREATE TABLE book_titles
(
    id              INT IDENTITY(1,1) PRIMARY KEY,
    book_number     VARCHAR(5)   NOT NULL UNIQUE,
    classification  VARCHAR(1)   NOT NULL,
    sequence_number INT          NOT NULL,
    title           VARCHAR(200) NOT NULL,
    author          VARCHAR(200) NOT NULL,
    publisher       VARCHAR(150) NOT NULL,
    isbn            VARCHAR(20)  NULL,
    registered_on   DATETIME     NOT NULL
)
GO


-- A Copy is the real book on the shelf. Its accession number is the book
-- number with the copy number added at the end, for example A000101.
-- A book number is allowed a maximum of 10 copies.
-- lending_type is 'Borrowable' or 'Reference'.
-- status is 'Available', 'OnLoan', 'Reserved' or 'Lost'.
CREATE TABLE book_copies
(
    id               INT IDENTITY(1,1) PRIMARY KEY,
    book_title_id    INT         NOT NULL REFERENCES book_titles (id),
    accession_number VARCHAR(10) NOT NULL UNIQUE,
    copy_number      INT         NOT NULL,
    lending_type     VARCHAR(20) NOT NULL,
    status           VARCHAR(20) NOT NULL DEFAULT 'Available'
)
GO


-- Loans are never deleted. Returning a book fills in returned_on and changes
-- the status to 'Returned' so the history is kept.
CREATE TABLE loans
(
    id              INT IDENTITY(1,1) PRIMARY KEY,
    library_user_id INT         NOT NULL REFERENCES library_users (id),
    book_copy_id    INT         NOT NULL REFERENCES book_copies (id),
    loaned_on       DATETIME    NOT NULL,
    due_on          DATETIME    NOT NULL,
    returned_on     DATETIME    NULL,
    status          VARCHAR(20) NOT NULL DEFAULT 'Active'
)
GO


-- A reservation is made against a title, not against one copy.
-- When the reservation is satisfied the row is deleted.
CREATE TABLE reservations
(
    id              INT IDENTITY(1,1) PRIMARY KEY,
    library_user_id INT      NOT NULL REFERENCES library_users (id),
    book_title_id   INT      NOT NULL REFERENCES book_titles (id),
    reserved_on     DATETIME NOT NULL
)
GO


-- When a reserved book comes back, a notification is made for the borrower
-- who has the oldest reservation. The Reservation screen shows it, and
-- acknowledging it puts the copy back on the shelf.
CREATE TABLE notifications
(
    id              INT IDENTITY(1,1) PRIMARY KEY,
    library_user_id INT          NOT NULL REFERENCES library_users (id),
    book_title_id   INT          NOT NULL REFERENCES book_titles (id),
    book_copy_id    INT          NOT NULL REFERENCES book_copies (id),
    message         VARCHAR(255) NOT NULL,
    created_on      DATETIME     NOT NULL,
    is_acknowledged BIT          NOT NULL DEFAULT 0
)
GO
