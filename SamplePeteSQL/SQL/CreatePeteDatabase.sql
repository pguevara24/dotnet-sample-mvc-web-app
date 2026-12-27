-- =============================================
-- Database: PeteDatabase
-- SQL Server: localhost\SQLExpress
-- =============================================

-- =============================================
-- 1. CREATE DATABASE
-- =============================================

USE [master];
GO

IF DB_ID(N'PeteDatabase') IS NULL
BEGIN
    CREATE DATABASE [PeteDatabase]
    COLLATE SQL_Latin1_General_CP1_CI_AS;
END
GO

USE [PeteDatabase];
GO
