-- =============================================
-- Database: PeteDatabase
-- SQL Server: localhost\SQLExpress
-- =============================================

-- =============================================
-- 5. CREATE FOREIGN KEY CONSTRAINTS
-- =============================================

USE [PeteDatabase];
GO

-- Project relationship
IF NOT EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_jncProjectEmployees_tblEmployeeInfo'
      AND parent_object_id =
          OBJECT_ID(N'dbo.jncProjectEmployees')
)
BEGIN
    ALTER TABLE [dbo].[jncProjectEmployees]
    WITH CHECK ADD CONSTRAINT
        [FK_jncProjectEmployees_tblEmployeeInfo]
    FOREIGN KEY ([fkProjectID])
    REFERENCES [dbo].[tblProjects] ([ProjectID])
    ON DELETE NO ACTION;
END
GO

-- Employee relationship
IF NOT EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_jncProjectEmployees_tblEmployeeInfo1'
      AND parent_object_id =
          OBJECT_ID(N'dbo.jncProjectEmployees')
)
BEGIN
    ALTER TABLE [dbo].[jncProjectEmployees]
    WITH CHECK ADD CONSTRAINT
        [FK_jncProjectEmployees_tblEmployeeInfo1]
    FOREIGN KEY ([fkEmployeeID])
    REFERENCES [dbo].[tblEmployeeInfo] ([EmployeeID])
    ON DELETE NO ACTION;
END
GO
