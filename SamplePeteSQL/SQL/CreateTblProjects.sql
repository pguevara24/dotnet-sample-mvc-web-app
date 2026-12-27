-- =============================================
-- Database: PeteDatabase
-- SQL Server: localhost\SQLExpress
-- =============================================

-- =============================================
-- 2. CREATE TABLE: tblProjects
-- =============================================

USE [PeteDatabase];
GO

IF OBJECT_ID(N'dbo.tblProjects', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[tblProjects]
    (
        [ProjectID] VARCHAR(50) NOT NULL,
        [ProjectName] NVARCHAR(MAX) NOT NULL,
        [StartDate] DATETIME NOT NULL,
        [EndDate] DATETIME NOT NULL,

        CONSTRAINT [PK_tblProjects]
            PRIMARY KEY CLUSTERED ([ProjectID] ASC)
    );
END
GO
