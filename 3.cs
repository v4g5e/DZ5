USE master;
GO

IF DB_ID('BeautySalonDB') IS NOT NULL
    DROP DATABASE [BeautySalonDB];
GO

CREATE DATABASE [BeautySalonDB];
GO

USE [BeautySalonDB];
GO

IF OBJECT_ID('Appointments', 'U') IS NOT NULL
    DROP TABLE Appointments;
IF OBJECT_ID('Services', 'U') IS NOT NULL
    DROP TABLE Services;
IF OBJECT_ID('Employees', 'U') IS NOT NULL
    DROP TABLE Employees;
IF OBJECT_ID('Clients', 'U') IS NOT NULL
    DROP TABLE Clients;
GO

CREATE TABLE Clients (
    ClientID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Phone NVARCHAR(20) UNIQUE NOT NULL,
    Email NVARCHAR(100) NULL,
    RegistrationDate DATE DEFAULT GETDATE()
);
GO

CREATE TABLE Employees (
    EmployeeID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Position NVARCHAR(50) NOT NULL CHECK (Position IN ('Master', 'Administrator', 'Manager')),
    Phone NVARCHAR(20) NULL,
    HireDate DATE NOT NULL,
    Salary DECIMAL(10,2) CHECK (Salary >= 0),
    IsActive BIT DEFAULT 1
);
GO

CREATE TABLE Services (
    ServiceID INT IDENTITY(1,1) PRIMARY KEY,
    ServiceName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(200) NULL,
    Price DECIMAL(10,2) CHECK (Price >= 0),
    Duration INT NOT NULL CHECK (Duration > 0)
);
GO

CREATE TABLE Appointments (
    AppointmentID INT IDENTITY(1,1) PRIMARY KEY,
    ClientID INT NOT NULL,
    EmployeeID INT NOT NULL,
    ServiceID INT NOT NULL,
    AppointmentDate DATETIME NOT NULL,
    Status NVARCHAR(20) DEFAULT 'Scheduled'
        CHECK (Status IN ('Scheduled', 'Completed', 'Cancelled')),
    CONSTRAINT FK_Appointments_Clients
        FOREIGN KEY (ClientID)
        REFERENCES Clients(ClientID)
        ON DELETE CASCADE,
    CONSTRAINT FK_Appointments_Employees
        FOREIGN KEY (EmployeeID)
        REFERENCES Employees(EmployeeID)
        ON DELETE CASCADE,
    CONSTRAINT FK_Appointments_Services
        FOREIGN KEY (ServiceID)
        REFERENCES Services(ServiceID)
        ON DELETE CASCADE
);
GO

SET DATEFORMAT ymd;
GO

INSERT INTO Clients (FirstName, LastName, Phone, Email, RegistrationDate) VALUES
(N'Анна', N'Иванова', N'+79991234567', N'anna.ivanova@email.com', '2025-01-15'),
(N'Мария', N'Петрова', N'+79992345678', N'maria.petrova@email.com', '2025-02-10'),
(N'Екатерина', N'Сидорова', N'+79993456789', N'ekaterina.sidorova@email.com', '2025-03-01');

INSERT INTO Employees (FirstName, LastName, Position, Phone, HireDate, Salary, IsActive) VALUES
(N'Анастасия', N'Смирнова', N'Master', N'+79994567890', '2024-06-01', 60000.00, 1),
(N'Ирина', N'Поталкова', N'Administrator', N'+79995678901', '2024-07-15', 45000.00, 1),
(N'Кристина', N'Лебедева', N'Master', N'+79996789012', '2024-08-01', 65000.00, 1);

INSERT INTO Services (ServiceName, Description, Price, Duration) VALUES
(N'Стрижка женская', N'Стрижка средней длины', 1500.00, 60),
(N'Маникюр', N'Классический маникюр с покрытием', 1200.00, 90),
(N'Окрашивание волос', N'Полное окрашивание', 3500.00, 120);

INSERT INTO Appointments (ClientID, EmployeeID, ServiceID, AppointmentDate, Status) VALUES
(1, 1, 1, '2025-09-23T10:00:00', 'Scheduled');

PRINT 'Данные успешно добавлены. Просмотрите таблицы ниже:';
GO

SELECT 'Clients' AS TableName, * FROM Clients;
SELECT 'Employees' AS TableName, * FROM Employees;
SELECT 'Services' AS TableName, * FROM Services;
SELECT 'Appointments' AS TableName, * FROM Appointments;
