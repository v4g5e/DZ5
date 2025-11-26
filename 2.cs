USE master;
GO

IF DB_ID('ComicStoreDB') IS NOT NULL
BEGIN
    ALTER DATABASE [ComicStoreDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [ComicStoreDB];
END
GO

CREATE DATABASE [ComicStoreDB];
GO

USE [ComicStoreDB];
GO

IF OBJECT_ID('Publishers') IS NOT NULL
    DROP TABLE Publishers;
GO
CREATE TABLE Publishers (
    PublisherID INT IDENTITY(1,1) PRIMARY KEY,
    PublisherName NVARCHAR(100) NOT NULL,
    Country NVARCHAR(50) NULL,
    ContactEmail NVARCHAR(100) NULL
);
GO

IF OBJECT_ID('Comics') IS NOT NULL
    DROP TABLE Comics;
GO
CREATE TABLE Comics (
    ComicID INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,
    PublisherID INT NOT NULL,
    ReleaseDate DATE NULL,
    Price DECIMAL(10,2) CHECK (Price >= 0),
    StockQuantity INT CHECK (StockQuantity >= 0),
    CONSTRAINT FK_Comics_Publishers
        FOREIGN KEY (PublisherID)
        REFERENCES Publishers(PublisherID)
        ON DELETE CASCADE
);
GO

IF OBJECT_ID('Supplies') IS NOT NULL
    DROP TABLE Supplies;
GO
CREATE TABLE Supplies (
    SupplyID INT IDENTITY(1,1) PRIMARY KEY,
    ComicID INT NOT NULL,
    SupplyDate DATE NOT NULL,
    Quantity INT CHECK (Quantity > 0),
    Supplier NVARCHAR(100) NOT NULL,
    CONSTRAINT FK_Supplies_Comics
        FOREIGN KEY (ComicID)
        REFERENCES Comics(ComicID)
        ON DELETE CASCADE
);
GO

IF OBJECT_ID('Sales') IS NOT NULL
    DROP TABLE Sales;
GO
CREATE TABLE Sales (
    SaleID INT IDENTITY(1,1) PRIMARY KEY,
    ComicID INT NOT NULL,
    SaleDate DATETIME NOT NULL,
    Quantity INT CHECK (Quantity > 0),
    TotalAmount DECIMAL(10,2) CHECK (TotalAmount >= 0),
    CONSTRAINT FK_Sales_Comics
        FOREIGN KEY (ComicID)
        REFERENCES Comics(ComicID)
        ON DELETE CASCADE
);
GO

SET DATEFORMAT ymd;
GO

INSERT INTO Publishers (PublisherName, Country, ContactEmail) VALUES
(N'Marvel Comics', N'USA', N'contact@marvel.com'),
(N'DC Comics', N'USA', N'contact@dccomics.com'),
(N'Image Comics', N'USA', N'contact@imagecomics.com');
GO

INSERT INTO Comics (Title, PublisherID, ReleaseDate, Price, StockQuantity) VALUES
(N'Spider-Man #1', 1, '2025-01-10', 499.00, 50),
(N'Batman: Dark Knight', 2, '2025-02-15', 599.00, 30),
(N'The Walking Dead #1', 3, '2025-03-01', 450.00, 40);
GO

INSERT INTO Supplies (ComicID, SupplyDate, Quantity, Supplier) VALUES
(1, '2025-09-01', 100, N'ComicDistributors'),
(2, '2025-09-05', 80, N'GlobalComics'),
(3, '2025-09-10', 120, N'ComicDistributors');
GO

INSERT INTO Sales (ComicID, SaleDate, Quantity, TotalAmount) VALUES
(1, '2025-09-23T10:00:00', 5, 2495.00),
(2, '2025-09-23T12:00:00', 3, 1797.00),
(3, '2025-09-24T11:00:00', 4, 1800.00);
GO

PRINT 'Contents of Publishers table:';
SELECT * FROM Publishers;
GO

PRINT 'Contents of Comics table:';
SELECT * FROM Comics;
GO

PRINT 'Contents of Supplies table:';
SELECT * FROM Supplies;
GO

PRINT 'Contents of Sales table:';
SELECT * FROM Sales;
GO
