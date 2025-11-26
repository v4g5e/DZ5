USE master;
GO

IF DB_ID('VetClinicDB') IS NOT NULL
BEGIN
    ALTER DATABASE [VetClinicDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [VetClinicDB];
END
GO

CREATE DATABASE [VetClinicDB];
GO

USE [VetClinicDB];
GO

IF OBJECT_ID('Owners', 'U') IS NOT NULL
    DROP TABLE Owners;
GO
CREATE TABLE Owners (
    OwnerID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Phone NVARCHAR(20) UNIQUE NOT NULL,
    Email NVARCHAR(100) NULL,
    Address NVARCHAR(200) NULL
);
GO

IF OBJECT_ID('Pets', 'U') IS NOT NULL
    DROP TABLE Pets;
GO
CREATE TABLE Pets (
    PetID INT IDENTITY(1,1) PRIMARY KEY,
    PetName NVARCHAR(50) NOT NULL,
    Species NVARCHAR(50) NOT NULL,
    Breed NVARCHAR(50) NULL,
    BirthDate DATE NULL,
    OwnerID INT NOT NULL,
    CONSTRAINT FK_Pets_Owners
        FOREIGN KEY (OwnerID)
        REFERENCES Owners(OwnerID)
        ON DELETE CASCADE
);
GO

IF OBJECT_ID('Doctors', 'U') IS NOT NULL
    DROP TABLE Doctors;
GO
CREATE TABLE Doctors (
    DoctorID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Specialization NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NULL,
    HireDate DATE NOT NULL,
    Salary DECIMAL(10,2) CHECK (Salary >= 0)
);
GO

IF OBJECT_ID('Visits', 'U') IS NOT NULL
    DROP TABLE Visits;
GO
CREATE TABLE Visits (
    VisitID INT IDENTITY(1,1) PRIMARY KEY,
    PetID INT NOT NULL,
    DoctorID INT NOT NULL,
    VisitDate DATETIME NOT NULL,
    Diagnosis NVARCHAR(200) NULL,
    TreatmentCost DECIMAL(10,2) CHECK (TreatmentCost >= 0),
    CONSTRAINT FK_Visits_Pets
        FOREIGN KEY (PetID)
        REFERENCES Pets(PetID)
        ON DELETE CASCADE,
    CONSTRAINT FK_Visits_Doctors
        FOREIGN KEY (DoctorID)
        REFERENCES Doctors(DoctorID)
        ON DELETE CASCADE
);
GO

SET DATEFORMAT ymd;
GO

DELETE FROM Owners;
GO
INSERT INTO Owners (FirstName, LastName, Phone, Email, Address) VALUES
(N'Иван', N'Соколов', N'+79991112233', N'ivan.sokolov@email.com', N'Москва, ул. Ленина, 10'),
(N'Елена', N'Морозова', N'+79992223344', N'elena.morozova@email.com', N'Москва, ул. Мира, 5'),
(N'Алексей', N'Ковалёв', N'+79993334455', N'alexey.kovalev@email.com', N'Москва, ул. Победы, 15');
GO
PRINT 'Contents of Owners table:';
SELECT * FROM Owners;
GO

DELETE FROM Pets;
GO
INSERT INTO Pets (PetName, Species, Breed, BirthDate, OwnerID) VALUES
(N'Барон', N'Собака', N'Лабрадор', '2022-05-10', 1),
(N'Мурка', N'Кошка', N'Персидская', '2023-01-15', 2),
(N'Рекс', N'Собака', N'Овчарка', '2021-09-20', 3);
GO
PRINT 'Contents of Pets table:';
SELECT * FROM Pets;
GO

DELETE FROM Doctors;
GO
INSERT INTO Doctors (FirstName, LastName, Specialization, Phone, HireDate, Salary) VALUES
(N'Сергей', N'Лебедев', N'Терапевт', N'+79994445566', '2024-01-10', 70000.00),
(N'Анна', N'Громова', N'Хирург', N'+79995556677', '2024-03-15', 80000.00),
(N'Михаил', N'Зайцев', N'Дерматолог', N'+79996667788', '2024-05-01', 75000.00);
GO
PRINT 'Contents of Doctors table:';
SELECT * FROM Doctors;
GO

DELETE FROM Visits;
GO
INSERT INTO Visits (PetID, DoctorID, VisitDate, Diagnosis, TreatmentCost) VALUES
(1, 1, '2025-09-23 09:00:00', N'Простуда', 2500.00),
(2, 2, '2025-09-23 11:00:00', N'Операция на лапе', 15000.00),
(3, 3, '2025-09-24 10:00:00', N'Кожная аллергия', 3000.00);
GO
PRINT 'Contents of Visits table:';
SELECT * FROM Visits;
GO
