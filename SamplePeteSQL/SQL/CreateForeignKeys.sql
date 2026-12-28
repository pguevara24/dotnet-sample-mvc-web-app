-- =============================================
-- Database: PeteDatabase
-- SQL Server: localhost\SQLExpress
-- =============================================

-- =============================================
-- 6. CREATE FOREIGN KEY CONSTRAINTS
-- =============================================

USE [PeteDatabase];
GO

-- =============================================
-- Project relationship
-- jncProjectEmployees.fkProjectID
-- -> tblProjects.ProjectID
-- =============================================

IF NOT EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_jncProjectEmployees_tblProjects'
      AND parent_object_id =
          OBJECT_ID(N'dbo.jncProjectEmployees')
)
BEGIN
    ALTER TABLE [dbo].[jncProjectEmployees]
    WITH CHECK ADD CONSTRAINT
        [FK_jncProjectEmployees_tblProjects]
    FOREIGN KEY ([fkProjectID])
    REFERENCES [dbo].[tblProjects] ([ProjectID])
    ON DELETE NO ACTION;
END
GO

-- =============================================
-- Employee relationship
-- jncProjectEmployees.fkEmployeeID
-- -> tblEmployeeInfo.EmployeeID
-- =============================================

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

-- =============================================
-- Employee Position relationship
-- tblEmployeeInfo.PositionID
-- -> lutPositions.PositionID
-- =============================================

IF NOT EXISTS
(
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_tblEmployeeInfo_lutPositions'
      AND parent_object_id =
          OBJECT_ID(N'dbo.tblEmployeeInfo')
)
BEGIN
    ALTER TABLE [dbo].[tblEmployeeInfo]
    WITH CHECK ADD CONSTRAINT
        [FK_tblEmployeeInfo_lutPositions]
    FOREIGN KEY ([PositionID])
    REFERENCES [dbo].[lutPositions] ([PositionID])
    ON DELETE NO ACTION;
END
GO
