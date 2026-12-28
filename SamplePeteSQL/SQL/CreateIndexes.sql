-- =============================================
-- Database: PeteDatabase
-- SQL Server: localhost\SQLExpress
-- =============================================

-- =============================================
-- 7. CREATE INDEXES
-- =============================================

USE [PeteDatabase];
GO

-- ProjectID is already indexed through
-- the composite primary key.

-- Index for EmployeeID foreign key

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_jncProjectEmployees_fkEmployeeID'
      AND object_id =
          OBJECT_ID(N'dbo.jncProjectEmployees')
)
BEGIN
    CREATE NONCLUSTERED INDEX
        [IX_jncProjectEmployees_fkEmployeeID]
    ON [dbo].[jncProjectEmployees]
    (
        [fkEmployeeID] ASC
    );
END
GO
