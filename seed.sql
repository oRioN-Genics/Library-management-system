-- Sarasavi Library Management System
-- Demonstration data. Run this after schema.sql.
--
-- Open it in SQL Server Management Studio and press F5.
--
-- The ids are not typed in. The tables use IDENTITY so the rows get the
-- numbers 1, 2, 3 ... in the order they are inserted here.

USE SarasaviLibrary
GO

-- Login accounts for the login screen.
INSERT INTO librarians (username, password, full_name, nic, is_active) VALUES
 ('admin', 'admin123', 'Head Librarian', '199012345678', 1),
 ('nimal', 'lib456',   'Nimal Perera',   '198523456789', 1)
GO


-- Four Members (may borrow and refer) and two Visitors (may refer only).
INSERT INTO library_users (user_type, user_number, full_name, sex, nic, address, is_active, registered_on) VALUES
 ('Member',  'M0001', 'Kamal Silva',         'Male',   '921234567V', '12 Galle Road, Colombo 03', 1, GETDATE()),
 ('Member',  'M0002', 'Sunethra Fernando',   'Female', '945678123V', '45 Kandy Road, Kadawatha',  1, GETDATE()),
 ('Member',  'M0003', 'Ruwan Jayasuriya',    'Male',   '890011223V', '7 Temple Lane, Matara',     1, GETDATE()),
 ('Member',  'M0004', 'Dilani Gunawardena',  'Female', '963344556V', '88 Lake Drive, Kurunegala', 1, GETDATE()),
 ('Visitor', 'V0001', 'Ajith Bandara',       'Male',   '870099887V', '3 Hill Street, Kandy',      1, GETDATE()),
 ('Visitor', 'V0002', 'Nadeeka Weerasinghe', 'Female', '990022334V', '21 Beach Road, Negombo',    1, GETDATE())
GO


-- Three classifications are already in use. So registering a new 'A' book
-- must give A0004, and the first 'D' book must give D0001.
INSERT INTO classification_counters (classification, last_sequence) VALUES
 ('A', 3), ('B', 2), ('C', 1)
GO


-- Titles 1 to 6.
INSERT INTO book_titles (book_number, classification, sequence_number, title, author, publisher, isbn, registered_on) VALUES
 ('A0001', 'A', 1, 'Access 2022 All-in-One Desk Reference For Dummies', 'Alan Simpson, Margaret Levine Young, Alison Barrows', 'Wiley',                   '978-0-470-03649-5', GETDATE()),
 ('A0002', 'A', 2, 'Clean Code',                                       'Robert C. Martin',                                   'Prentice Hall',           '978-0-13-235088-4', GETDATE()),
 ('A0003', 'A', 3, 'Head First Design Patterns',                       'Eric Freeman, Elisabeth Robson',                     'O''Reilly',               '978-0-596-00712-6', GETDATE()),
 ('B0001', 'B', 1, 'A History of Sri Lanka',                           'K. M. de Silva',                                     'Vijitha Yapa',            NULL,                GETDATE()),
 ('B0002', 'B', 2, 'Introduction to Algorithms',                       'Cormen, Leiserson, Rivest, Stein',                   'MIT Press',               '978-0-262-03384-8', GETDATE()),
 ('C0001', 'C', 1, 'Oxford English Dictionary',                        'Oxford Editors',                                     'Oxford University Press', NULL,                GETDATE())
GO


-- Copies 1 to 14. A0001 has borrowable and reference copies mixed together.
-- C0001 is reference only so it can never be lent.
INSERT INTO book_copies (book_title_id, accession_number, copy_number, lending_type, status) VALUES
 (1, 'A000101', 1, 'Borrowable', 'Available'),
 (1, 'A000102', 2, 'Borrowable', 'OnLoan'),
 (1, 'A000103', 3, 'Reference',  'Available'),
 (2, 'A000201', 1, 'Borrowable', 'OnLoan'),
 (2, 'A000202', 2, 'Borrowable', 'OnLoan'),
 (3, 'A000301', 1, 'Borrowable', 'Available'),
 (4, 'B000101', 1, 'Borrowable', 'OnLoan'),
 (4, 'B000102', 2, 'Borrowable', 'Available'),
 (5, 'B000201', 1, 'Borrowable', 'OnLoan'),
 (5, 'B000202', 2, 'Borrowable', 'Available'),
 (5, 'B000203', 3, 'Borrowable', 'Available'),
 (5, 'B000204', 4, 'Borrowable', 'Available'),
 (6, 'C000101', 1, 'Reference',  'Available'),
 (6, 'C000102', 2, 'Reference',  'Available')
GO


-- Kamal (M0001) holds one overdue book, so he must be refused a new loan
-- until it is returned.
INSERT INTO loans (library_user_id, book_copy_id, loaned_on, due_on, returned_on, status) VALUES
 (1, 2, DATEADD(day, -20, GETDATE()), DATEADD(day, -6, GETDATE()), NULL, 'Active')
GO

-- Sunethra (M0002) holds four active loans, so one more is allowed and a
-- sixth must be refused.
INSERT INTO loans (library_user_id, book_copy_id, loaned_on, due_on, returned_on, status) VALUES
 (2, 4, DATEADD(day, -3, GETDATE()), DATEADD(day, 11, GETDATE()), NULL, 'Active'),
 (2, 5, DATEADD(day, -3, GETDATE()), DATEADD(day, 11, GETDATE()), NULL, 'Active'),
 (2, 7, DATEADD(day, -3, GETDATE()), DATEADD(day, 11, GETDATE()), NULL, 'Active'),
 (2, 9, DATEADD(day, -3, GETDATE()), DATEADD(day, 11, GETDATE()), NULL, 'Active')
GO


-- Two members are waiting for title A0001. Dilani reserved first, so
-- returning copy A000102 must notify Dilani and delete only her reservation.
INSERT INTO reservations (library_user_id, book_title_id, reserved_on) VALUES
 (4, 1, DATEADD(day, -5, GETDATE())),
 (3, 1, DATEADD(day, -2, GETDATE()))
GO
