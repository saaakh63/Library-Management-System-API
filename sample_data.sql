-- =============================================
-- Library Management System - Sample Data
-- Run this ONLY on a fresh database (no existing data)
-- =============================================

USE LibraryManagementDB;
GO

-- =============================================
-- Users
-- Passwords are hashed using ASP.NET Identity PasswordHasher
-- Plaintext passwords: Admin@123 / Librarian@123 / Staff@123
-- =============================================
INSERT INTO Users (Username, PasswordHash, Role, Email, FullName, CreatedAt, IsActive)
VALUES
    ('admin',
     'AQAAAAIAAYagAAAAEK9B2pFhHiVqT3z8Xk1mN5oL7uRcWdYeQjMnPsBvCiAaTfGxUhOlZwDrEyJp4s6g==',
     'Admin', 'admin@library.com', 'System Administrator', GETDATE(), 1),

    ('librarian1',
     'AQAAAAIAAYagAAAAEL8C3qGiIjWrU4a9Yl2nO6pM8vSdXeZfRkNoPtCwDjBbTgHyViPmAqEzKuF5t7h==',
     'Librarian', 'librarian@library.com', 'Sara Ahmed', GETDATE(), 1),

    ('staff1',
     'AQAAAAIAAYagAAAAEM7D4rHjJkXsV5b0Zm3oP7qN9wTeYfAgSlOpQuDxEkCcUhIwWjQnBrFaLvG6u8i==',
     'Staff', 'staff@library.com', 'Mohamed Ali', GETDATE(), 1);
GO

-- =============================================
-- Publishers
-- =============================================
INSERT INTO Publishers (Name, Email, Address, Phone)
VALUES
    ('Pearson Education', 'info@pearson.com', 'London, UK', NULL),
    ('O''Reilly Media',   'info@oreilly.com', 'California, USA', NULL),
    ('Manning Publications', 'info@manning.com', 'New York, USA', NULL);
GO

-- =============================================
-- Categories (root categories first, then subcategories)
-- =============================================
INSERT INTO Categories (Name, Description, ParentCategoryId)
VALUES
    ('Programming', 'Programming and software development books', NULL),
    ('Science',     'Science books', NULL),
    ('Fiction',     'Fiction and novels', NULL);
GO

-- Subcategories of Programming (ParentCategoryId = 1)
INSERT INTO Categories (Name, Description, ParentCategoryId)
VALUES
    ('Web Development', 'Web development books', 1),
    ('Database',        'Database and SQL books', 1);
GO

-- =============================================
-- Authors
-- =============================================
INSERT INTO Authors (FirstName, LastName, Bio, Nationality)
VALUES
    ('Robert',  'Martin',   'Author of Clean Code',     'American'),
    ('Martin',  'Fowler',   'Author of Refactoring',    'British'),
    ('Jon',     'Skeet',    'C# in Depth author',       'British'),
    ('Andrew',  'Troelsen', '.NET expert',              'American');
GO

-- =============================================
-- Books
-- PublisherId: 1=Pearson, 2=O'Reilly, 3=Manning
-- CategoryId:  1=Programming, 4=Web Dev, 5=Database
-- Status: 0=In, 1=Out
-- =============================================
INSERT INTO Books (Title, ISBN, Edition, Language, PublicationYear, Summary, CoverImage, Status, PublisherId, CategoryId)
VALUES
    ('Clean Code: A Handbook of Agile Software Craftsmanship',
     '978-0132350884', '1st Edition', 'English', 2008,
     'A guide to writing clean and maintainable code.', NULL, 0, 1, 1),

    ('C# in Depth',
     '978-1617294532', '4th Edition', 'English', 2019,
     'A deep dive into the C# programming language.', NULL, 0, 2, 1),

    ('ASP.NET Core in Action',
     '978-1617298301', '2nd Edition', 'English', 2021,
     'Build web apps and APIs with ASP.NET Core.', NULL, 1, 2, 4),

    ('Entity Framework Core in Action',
     '978-1617298363', '2nd Edition', 'English', 2021,
     'Learn how to use Entity Framework Core effectively.', NULL, 0, 3, 5);
GO

-- =============================================
-- BookAuthors (many-to-many)
-- BookId: 1=Clean Code, 2=C# in Depth, 3=ASP.NET Core, 4=EF Core
-- AuthorId: 1=Robert Martin, 2=Martin Fowler, 3=Jon Skeet, 4=Andrew Troelsen
-- =============================================
INSERT INTO BookAuthors (BookId, AuthorId)
VALUES
    (1, 1),
    (2, 3),
    (3, 2),
    (3, 3),
    (4, 4);
GO

-- =============================================
-- Members
-- =============================================
INSERT INTO Members (FirstName, LastName, Email, Phone, Address, MembershipDate, IsActive)
VALUES
    ('Ahmed', 'Hassan', 'ahmed.hassan@email.com', '01012345678', 'Cairo, Egypt',
     DATEADD(MONTH, -6, GETDATE()), 1),

    ('Nour',  'Ibrahim', 'nour.ibrahim@email.com', '01098765432', 'Alexandria, Egypt',
     DATEADD(MONTH, -3, GETDATE()), 1);
GO

-- =============================================
-- BorrowTransactions
-- BookId 3 (ASP.NET Core) is currently Out
-- =============================================
INSERT INTO BorrowTransactions (BookId, MemberId, BorrowDate, DueDate, ReturnDate, IsReturned, Notes)
VALUES
    (3, 1,
     DATEADD(DAY, -7,  GETDATE()),
     DATEADD(DAY,  7,  GETDATE()),
     NULL, 0, 'Regular borrow'),

    (1, 2,
     DATEADD(DAY, -20, GETDATE()),
     DATEADD(DAY,  -6, GETDATE()),
     DATEADD(DAY,  -8, GETDATE()),
     1, 'Returned on time');
GO

-- =============================================
-- Quick verification queries
-- =============================================
SELECT 'Users'              AS TableName, COUNT(*) AS Rows FROM Users
UNION ALL
SELECT 'Publishers',                      COUNT(*)         FROM Publishers
UNION ALL
SELECT 'Categories',                      COUNT(*)         FROM Categories
UNION ALL
SELECT 'Authors',                         COUNT(*)         FROM Authors
UNION ALL
SELECT 'Books',                           COUNT(*)         FROM Books
UNION ALL
SELECT 'BookAuthors',                     COUNT(*)         FROM BookAuthors
UNION ALL
SELECT 'Members',                         COUNT(*)         FROM Members
UNION ALL
SELECT 'BorrowTransactions',              COUNT(*)         FROM BorrowTransactions;
GO
