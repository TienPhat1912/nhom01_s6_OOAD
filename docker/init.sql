-- Run as the SQL Server administrator after the service is healthy.
USE [master];
GO

IF DB_ID(N'ClinicBooking') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE [ClinicBooking]');
END;
GO
