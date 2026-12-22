USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'HotelDB')
BEGIN
    CREATE DATABASE HotelDB;
END
GO

USE HotelDB;
GO

IF OBJECT_ID('dbo.Bills', 'U') IS NOT NULL DROP TABLE dbo.Bills;
IF OBJECT_ID('dbo.Payments', 'U') IS NOT NULL DROP TABLE dbo.Payments;
IF OBJECT_ID('dbo.Reservations', 'U') IS NOT NULL DROP TABLE dbo.Reservations;
IF OBJECT_ID('dbo.RatePlans', 'U') IS NOT NULL DROP TABLE dbo.RatePlans;
IF OBJECT_ID('dbo.PromoCodes', 'U') IS NOT NULL DROP TABLE dbo.PromoCodes;
IF OBJECT_ID('dbo.Rooms', 'U') IS NOT NULL DROP TABLE dbo.Rooms;
IF OBJECT_ID('dbo.Guests', 'U') IS NOT NULL DROP TABLE dbo.Guests;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
GO

CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId NVARCHAR(50) NOT NULL UNIQUE,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    FirstName NVARCHAR(50) NOT NULL,
    MiddleName NVARCHAR(50) NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    Birthday DATETIME NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Super Admin', 'Front Desk')),
    IsActive BIT NOT NULL DEFAULT 1,
    DateAdded DATETIME NOT NULL DEFAULT GETDATE(),
    LastUpdated DATETIME NOT NULL DEFAULT GETDATE(),
    LastActive DATETIME NULL
);

CREATE TABLE Guests (
    GuestId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(30) NOT NULL,
    IdNumber NVARCHAR(50) NOT NULL,
    Classification NVARCHAR(30) NOT NULL DEFAULT 'Regular'
);

CREATE TABLE Rooms (
    RoomId INT IDENTITY(1,1) PRIMARY KEY,
    RoomNumber NVARCHAR(10) NOT NULL UNIQUE,
    RoomType NVARCHAR(50) NOT NULL,
    RoomStatus NVARCHAR(30) NOT NULL DEFAULT 'Available',
    MaxOccupancy INT NOT NULL DEFAULT 2,
    Description NVARCHAR(255) NULL
);

CREATE TABLE RatePlans (
    RateId INT IDENTITY(1,1) PRIMARY KEY,
    RoomType NVARCHAR(50) NOT NULL,
    Season NVARCHAR(50) NOT NULL,
    BaseRate DECIMAL(10, 2) NOT NULL,
    WeekendSurcharge DECIMAL(10, 2) NOT NULL DEFAULT 0,
    EffectiveFrom DATETIME NOT NULL,
    EffectiveTo DATETIME NOT NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT 'Active',
    Description NVARCHAR(255) NULL
);

CREATE TABLE PromoCodes (
    PromoId INT IDENTITY(1,1) PRIMARY KEY,
    Code NVARCHAR(50) NOT NULL UNIQUE,
    DiscountType NVARCHAR(20) NOT NULL CHECK (DiscountType IN ('Percentage', 'Fixed')),
    DiscountValue DECIMAL(10, 2) NOT NULL,
    ExpiryDate DATETIME NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1
);

CREATE TABLE Reservations (
    ReservationId INT IDENTITY(1,1) PRIMARY KEY,
    GuestId INT NOT NULL FOREIGN KEY REFERENCES Guests(GuestId),
    RoomId INT NOT NULL FOREIGN KEY REFERENCES Rooms(RoomId),
    CheckInDate DATETIME NOT NULL,
    CheckOutDate DATETIME NOT NULL,
    NumGuests INT NOT NULL DEFAULT 1,
    PromoCode NVARCHAR(50) NULL,
    DiscountAmount DECIMAL(10, 2) NOT NULL DEFAULT 0,
    TotalAmount DECIMAL(10, 2) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Confirmed'
        CHECK (Status IN ('Pending', 'Confirmed', 'CheckedIn', 'CheckedOut', 'Cancelled')),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Bills (
    BillId INT IDENTITY(1,1) PRIMARY KEY,
    ReservationId INT NOT NULL,
    BillDate DATETIME NOT NULL,
    Subtotal DECIMAL(10,2) NOT NULL,
    Discount DECIMAL(10,2) NOT NULL DEFAULT 0,
    Tax DECIMAL(10,2) NOT NULL,
    TotalAmount DECIMAL(10,2) NOT NULL,

    FOREIGN KEY (ReservationId)
        REFERENCES Reservations(ReservationID)
);

CREATE TABLE Payments (
    PaymentId INT IDENTITY(1,1) PRIMARY KEY,
    ReservationId INT NOT NULL FOREIGN KEY REFERENCES Reservations(ReservationId),
    Amount DECIMAL(10, 2) NOT NULL,
    PaymentMethod NVARCHAR(50) NOT NULL,
    PaymentDate DATETIME NOT NULL DEFAULT GETDATE()
);
GO

INSERT INTO Rooms (RoomNumber, RoomType, RoomStatus, MaxOccupancy, Description)
VALUES
('101', 'Standard Single', 'Available', 1, 'Cozy single room with city view'),
('102', 'Standard Double', 'Available', 2, 'Comfortable double bed room'),
('201', 'Deluxe King', 'Available', 2, 'Spacious deluxe room with king bed'),
('202', 'Family Suite', 'Available', 4, 'Two-bedroom suite ideal for families'),
('301', 'Presidential Suite', 'Available', 6, 'Luxury penthouse suite with panoramic view');

INSERT INTO RatePlans (RoomType, Season, BaseRate, WeekendSurcharge, EffectiveFrom, EffectiveTo, Status, Description)
VALUES
('Standard Single', 'Regular', 1500.00, 15.00, '2026-01-01', '2027-12-31', 'Active', 'Standard weekday/weekend rate'),
('Standard Double', 'Regular', 2200.00, 15.00, '2026-01-01', '2027-12-31', 'Active', 'Standard double weekday/weekend rate'),
('Deluxe King', 'Regular', 3500.00, 20.00, '2026-01-01', '2027-12-31', 'Active', 'Deluxe king room rate'),
('Family Suite', 'Regular', 5000.00, 20.00, '2026-01-01', '2027-12-31', 'Active', 'Family suite weekday/weekend rate'),
('Presidential Suite', 'Regular', 8500.00, 25.00, '2026-01-01', '2027-12-31', 'Active', 'Presidential suite weekday/weekend rate');

INSERT INTO Guests (Name, Email, Phone, IdNumber, Classification)
VALUES ('Juan Dela Cruz', 'juan@email.com', '09171234567', 'P1234567A', 'Regular');

INSERT INTO PromoCodes (Code, DiscountType, DiscountValue, ExpiryDate, IsActive)
VALUES ('WELCOME20', 'Percentage', 20.00, '2026-12-31', 1);
GO


