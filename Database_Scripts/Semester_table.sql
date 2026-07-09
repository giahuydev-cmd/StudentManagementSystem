-- =====================================================================
-- Script tao bang Semester (UC-06: Manage Semester Configuration)
-- Theo dung ERD / Data Model cua du an (semesterId la PK, char(10))
-- Chay script nay trong SQL Server Management Studio (SSMS), tren
-- database StudentManagementSystemDB (doi ten cho khop voi App.config)
-- =====================================================================

-- Neu chua co database, tao moi (bo qua neu team da tao san):
-- CREATE DATABASE StudentManagementSystemDB;
-- GO
-- USE StudentManagementSystemDB;
-- GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Semester')
BEGIN
    CREATE TABLE Semester
    (
        semesterId              CHAR(10)      NOT NULL PRIMARY KEY,
        name                    VARCHAR(100)  NOT NULL,
        startDate               DATE          NOT NULL,
        endDate                 DATE          NOT NULL,
        registrationOpenDate    DATE          NOT NULL,
        registrationCloseDate   DATE          NOT NULL,

        CONSTRAINT CK_Semester_EndAfterStart CHECK (endDate > startDate),
        CONSTRAINT CK_Semester_RegWithinRange CHECK (
            registrationOpenDate >= startDate
            AND registrationCloseDate <= endDate
            AND registrationCloseDate > registrationOpenDate
        )
    );
END
GO

-- Du lieu mau de test (co the xoa neu khong can)
IF NOT EXISTS (SELECT * FROM Semester WHERE semesterId = 'HK1_2526')
BEGIN
    INSERT INTO Semester (semesterId, name, startDate, endDate, registrationOpenDate, registrationCloseDate)
    VALUES
        ('HK1_2526', N'Học kỳ 1 - 2025/2026', '2025-09-01', '2026-01-15', '2025-08-01', '2025-08-15'),
        ('HK2_2526', N'Học kỳ 2 - 2025/2026', '2026-01-20', '2026-05-30', '2026-01-05', '2026-01-15');
END
GO
