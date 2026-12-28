-- =============================================
-- Database: PeteDatabase
-- SQL Server: localhost\SQLExpress
-- =============================================

-- =============================================
-- 5. CREATE TABLE: jncProjectEmployees
-- =============================================

USE [PeteDatabase];
GO

IF OBJECT_ID(N'dbo.jncProjectEmployees', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[jncProjectEmployees]
    (
        [fkProjectID] VARCHAR(50) NOT NULL,
        [fkEmployeeID] VARCHAR(50) NOT NULL,

        [CreatedDate] DATETIME NOT NULL
            CONSTRAINT [DF_jncProjectEmployees_CreatedDate]
            DEFAULT (GETDATE()),

        [ModifiedDate] DATETIME NOT NULL
            CONSTRAINT [DF_jncProjectEmployees_ModifiedDate]
            DEFAULT (GETDATE()),

        CONSTRAINT [PK_jncProjectEmployees]
            PRIMARY KEY CLUSTERED
            (
                [fkProjectID] ASC,
                [fkEmployeeID] ASC
            )
    );
END
GO
