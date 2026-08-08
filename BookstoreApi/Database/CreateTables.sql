

IF DB_ID('BookstoreDb') IS NULL
BEGIN
    CREATE DATABASE BookstoreDb;
END
GO

USE BookstoreDb;
GO

IF OBJECT_ID('dbo.Books', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Books
    (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        Title           NVARCHAR(200)   NOT NULL,
        Author          NVARCHAR(150)   NULL,
        ISBN            NVARCHAR(20)    NOT NULL,
        Category        NVARCHAR(100)   NULL,
        AvailableCopies INT             NOT NULL DEFAULT 0
    );

    
    CREATE UNIQUE INDEX IX_Books_ISBN ON dbo.Books (ISBN);
END
GO

-- Optional: a couple of sample rows to make manual testing easier
IF NOT EXISTS (SELECT 1 FROM dbo.Books)
BEGIN
    INSERT INTO dbo.Books (Title, Author, ISBN, Category, AvailableCopies)
    VALUES
        (N'Clean Code', N'Robert C. Martin', N'9780132350884', N'Software Engineering', 5),
        (N'The Pragmatic Programmer', N'Andrew Hunt', N'9780135957059', N'Software Engineering', 3);
END
GO
