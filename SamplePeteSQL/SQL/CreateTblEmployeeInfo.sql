-- =============================================
-- Database: PeteDatabase
-- SQL Server: localhost\SQLExpress
-- =============================================

-- =============================================
-- 4. CREATE TABLE: tblEmployeeInfo
-- =============================================

USE [PeteDatabase];
GO

IF OBJECT_ID(N'dbo.tblEmployeeInfo', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[tblEmployeeInfo]
    (
        [EmployeeID] VARCHAR(50) NOT NULL,
        [FirstName] NVARCHAR(MAX) NOT NULL,
        [LastName] NVARCHAR(MAX) NOT NULL,
        [PositionID] VARCHAR(50) NOT NULL,
        [DateHired] DATETIME NOT NULL,

        CONSTRAINT [PK_tblEmployeeInfo]
            PRIMARY KEY CLUSTERED ([EmployeeID] ASC)
    );
END
GO
