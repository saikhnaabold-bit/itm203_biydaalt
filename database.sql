-- SSMS эсвэл Visual Studio-ийн SQL Server Object Explorer дээр ажиллуулна.
-- App.config-д заасан SQL Server-тэй ижил сервер дээр ажиллуулаарай.
USE master;
GO
IF DB_ID(N'SalonBookingDb') IS NULL
BEGIN
    CREATE DATABASE SalonBookingDb;
END;
GO
USE SalonBookingDb;
GO
IF OBJECT_ID(N'dbo.Appointments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Appointments
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        CustomerName NVARCHAR(80) NOT NULL,
        Phone NVARCHAR(8) NOT NULL,
        Barber NVARCHAR(50) NOT NULL,
        Service NVARCHAR(50) NOT NULL,
        AppointmentTime DATETIME2(0) NOT NULL,
        CONSTRAINT UQ_Appointments_Barber_Time UNIQUE (Barber, AppointmentTime)
    );
END;
GO
