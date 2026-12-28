-- =============================================
-- Database: PeteDatabase
-- SQL Server: localhost\SQLExpress
-- =============================================

-- =============================================
-- 2. CREATE TABLE: lutPositions
-- =============================================

USE [PeteDatabase];
GO

IF OBJECT_ID(N'dbo.lutPositions', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lutPositions]
    (
        [PositionID] VARCHAR(50) NOT NULL,
        [Position] VARCHAR(100) NOT NULL,

        CONSTRAINT [PK_lutPositions]
            PRIMARY KEY CLUSTERED ([PositionID] ASC)
    );
END
GO
