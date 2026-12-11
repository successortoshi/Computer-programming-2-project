-- =====================================================================
--  Library Management System  |  Database: LibraryDB  (SQL Server)
--  Tables: Members, Books, Loans
--  Loans links a Book and a Member (two foreign keys).
--
--  Run the whole script once: in SSMS, in Visual Studio (SQL Server
--  Object Explorer), or let the C# program run it on its first start.
--  WARNING: running it again DROPS and recreates the three tables, so
--  the data is replaced by the sample data at the bottom of this file.
-- =====================================================================

IF DB_ID(N'LibraryDB') IS NULL
    CREATE DATABASE LibraryDB;
GO

USE LibraryDB;
GO

-- Drop old tables (child table first, because of the foreign keys)
IF OBJECT_ID(N'dbo.Loans', N'U')   IS NOT NULL DROP TABLE dbo.Loans;
IF OBJECT_ID(N'dbo.Books', N'U')   IS NOT NULL DROP TABLE dbo.Books;
IF OBJECT_ID(N'dbo.Members', N'U') IS NOT NULL DROP TABLE dbo.Members;
GO

-- ---------------------------------------------------------------------
-- Tables
-- ---------------------------------------------------------------------
CREATE TABLE dbo.Members (
    MemberID  INT IDENTITY(1,1) NOT NULL,
    FullName  NVARCHAR(100)     NOT NULL,
    Phone     NVARCHAR(20)      NULL,
    JoinDate  DATE              NOT NULL CONSTRAINT DF_Members_JoinDate DEFAULT (CAST(GETDATE() AS DATE)),
    CONSTRAINT PK_Members PRIMARY KEY (MemberID)
);

CREATE TABLE dbo.Books (
    BookID          INT IDENTITY(1,1) NOT NULL,
    Title           NVARCHAR(150)     NOT NULL,
    Author          NVARCHAR(100)     NOT NULL,
    Category        NVARCHAR(50)      NOT NULL,
    TotalCopies     INT               NOT NULL,
    AvailableCopies INT               NOT NULL,
    CONSTRAINT PK_Books PRIMARY KEY (BookID),
    CONSTRAINT CK_Books_Total CHECK (TotalCopies >= 0),
    CONSTRAINT CK_Books_Available CHECK (AvailableCopies >= 0 AND AvailableCopies <= TotalCopies)
);

CREATE TABLE dbo.Loans (
    LoanID     INT IDENTITY(1,1) NOT NULL,
    BookID     INT  NOT NULL,
    MemberID   INT  NOT NULL,
    LoanDate   DATE NOT NULL,
    DueDate    DATE NOT NULL,
    ReturnDate DATE NULL,          -- NULL means the book is still on loan
    CONSTRAINT PK_Loans PRIMARY KEY (LoanID),
    CONSTRAINT FK_Loans_Books   FOREIGN KEY (BookID)   REFERENCES dbo.Books (BookID),
    CONSTRAINT FK_Loans_Members FOREIGN KEY (MemberID) REFERENCES dbo.Members (MemberID),
    CONSTRAINT CK_Loans_Due    CHECK (DueDate >= LoanDate),
    CONSTRAINT CK_Loans_Return CHECK (ReturnDate IS NULL OR ReturnDate >= LoanDate)
);
GO

-- ---------------------------------------------------------------------
-- Sample data (dates are relative to the day you run the script)
-- ---------------------------------------------------------------------
INSERT INTO dbo.Members (FullName, Phone, JoinDate) VALUES
    (N'Ahmed Al-Harbi',    N'0501234501', DATEADD(MONTH, -12, CAST(GETDATE() AS DATE))),
    (N'Sara Al-Otaibi',    N'0501234502', DATEADD(MONTH, -10, CAST(GETDATE() AS DATE))),
    (N'Khalid Al-Ghamdi',  N'0501234503', DATEADD(MONTH,  -8, CAST(GETDATE() AS DATE))),
    (N'Noura Al-Zahrani',  N'0501234504', DATEADD(MONTH,  -6, CAST(GETDATE() AS DATE))),
    (N'Faisal Al-Qahtani', N'0501234505', DATEADD(MONTH,  -3, CAST(GETDATE() AS DATE))),
    (N'Maha Al-Shehri',    N'0501234506', DATEADD(MONTH,  -1, CAST(GETDATE() AS DATE)));

-- AvailableCopies starts equal to TotalCopies; it is corrected after the loans are inserted
INSERT INTO dbo.Books (Title, Author, Category, TotalCopies, AvailableCopies) VALUES
    (N'Clean Code',                        N'Robert C. Martin',        N'Programming',           4, 4),
    (N'C# in Depth',                       N'Jon Skeet',               N'Programming',           3, 3),
    (N'Introduction to Algorithms',        N'Thomas H. Cormen et al.', N'Computer Science',      2, 2),
    (N'Digital Design',                    N'M. Morris Mano',          N'Electrical Engineering',5, 5),
    (N'Fundamentals of Electric Circuits', N'Alexander and Sadiku',    N'Electrical Engineering',4, 4),
    (N'Signals and Systems',               N'Alan V. Oppenheim',       N'Electrical Engineering',3, 3),
    (N'Database System Concepts',          N'Abraham Silberschatz',    N'Databases',             3, 3),
    (N'A Brief History of Time',           N'Stephen Hawking',         N'Science',               2, 2),
    (N'Atomic Habits',                     N'James Clear',             N'Self-Development',      3, 3),
    (N'The Alchemist',                     N'Paulo Coelho',            N'Fiction',               2, 2);
GO

DECLARE @Today DATE = CAST(GETDATE() AS DATE);

-- (BookID, MemberID, LoanDate, DueDate, ReturnDate)  -  NULL return date = still on loan
INSERT INTO dbo.Loans (BookID, MemberID, LoanDate, DueDate, ReturnDate) VALUES
    (1, 1, DATEADD(DAY, -40, @Today), DATEADD(DAY, -26, @Today), DATEADD(DAY, -30, @Today)),  -- returned on time
    (1, 3, DATEADD(DAY, -30, @Today), DATEADD(DAY, -16, @Today), DATEADD(DAY, -20, @Today)),  -- returned on time
    (2, 2, DATEADD(DAY, -25, @Today), DATEADD(DAY, -11, @Today), DATEADD(DAY,  -8, @Today)),  -- returned 3 days late
    (4, 1, DATEADD(DAY, -20, @Today), DATEADD(DAY,  -6, @Today), DATEADD(DAY, -10, @Today)),  -- returned on time
    (7, 3, DATEADD(DAY, -18, @Today), DATEADD(DAY,  -4, @Today), NULL),                       -- OVERDUE (4 days)
    (9, 5, DATEADD(DAY, -20, @Today), DATEADD(DAY,  -6, @Today), NULL),                       -- OVERDUE (6 days)
    (4, 4, DATEADD(DAY, -12, @Today), DATEADD(DAY,   2, @Today), NULL),                       -- on loan
    (1, 4, DATEADD(DAY, -10, @Today), DATEADD(DAY,   4, @Today), NULL),                       -- on loan
    (5, 2, DATEADD(DAY,  -9, @Today), DATEADD(DAY,   5, @Today), NULL),                       -- on loan
    (10, 6, DATEADD(DAY, -5, @Today), DATEADD(DAY,   9, @Today), NULL),                       -- on loan
    (3, 1, DATEADD(DAY,  -3, @Today), DATEADD(DAY,  11, @Today), NULL);                       -- on loan
GO

-- Available copies = total copies - copies that are currently on loan
UPDATE dbo.Books
SET AvailableCopies = TotalCopies - (SELECT COUNT(*)
                                     FROM dbo.Loans
                                     WHERE Loans.BookID = Books.BookID
                                       AND Loans.ReturnDate IS NULL);
GO
