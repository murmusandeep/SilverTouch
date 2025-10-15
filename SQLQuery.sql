-- EmployeeDB.sql
-- 1. Create database
IF DB_ID('EmployeeDB') IS NULL
BEGIN
    CREATE DATABASE EmployeeDB;
END
GO

USE EmployeeDB;
GO

-- 2. Create Tables
CREATE TABLE Departments (
    DepartmentID INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentName NVARCHAR(100) NOT NULL UNIQUE,
    CreatedDate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

CREATE TABLE Employees (
    EmployeeID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(256) NOT NULL UNIQUE,
    DepartmentID INT NOT NULL,
    Salary DECIMAL(18,2) NOT NULL CHECK (Salary > 0),
    DateOfJoining DATE NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Employees_Departments FOREIGN KEY (DepartmentID) REFERENCES Departments(DepartmentID)
);
GO

CREATE TABLE Projects (
    ProjectID INT IDENTITY(1,1) PRIMARY KEY,
    ProjectName NVARCHAR(200) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NULL
);
GO

CREATE TABLE EmployeeProjects (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeID INT NOT NULL,
    ProjectID INT NOT NULL,
    AssignedDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    CONSTRAINT FK_EmpProj_Employee FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID),
    CONSTRAINT FK_EmpProj_Project FOREIGN KEY (ProjectID) REFERENCES Projects(ProjectID)
);
GO

-- 3. Sample data (optional)
INSERT INTO Departments (DepartmentName) VALUES ('HR'), ('Finance'), ('Engineering'), ('Sales');
GO

INSERT INTO Employees (FirstName, LastName, Email, DepartmentID, Salary, DateOfJoining, IsActive)
VALUES
('Alice','Kumar','alice.kumar@example.com',3,80000, '2020-03-10', 1),
('Bob','Sharma','bob.sharma@example.com',3,95000, '2019-07-22', 1),
('Carol','Singh','carol.singh@example.com',2,70000, '2021-11-01', 1),
('David','Patel','david.patel@example.com',1,60000, '2018-05-15', 0);
GO

INSERT INTO Projects (ProjectName, StartDate, EndDate)
VALUES ('Project Phoenix', '2023-01-01', NULL),
       ('Payroll Revamp', '2022-06-01', '2023-06-30'),
       ('Website Redesign', '2024-02-15', NULL);
GO

INSERT INTO EmployeeProjects (EmployeeID, ProjectID, AssignedDate)
VALUES (1, 1, '2024-02-20'),
       (1, 3, '2024-03-01'),
       (2, 1, '2024-01-15'),
       (3, 2, '2022-06-10');
GO

-- 4. Create a VIEW to display Employee details with Department name, assigned projects, and formatted joining date.
-- We'll Left Join to aggregated project names for each employee.
IF OBJECT_ID('vw_EmployeeDetails', 'V') IS NOT NULL
    DROP VIEW vw_EmployeeDetails;
GO

CREATE VIEW vw_EmployeeDetails
AS
SELECT
    e.EmployeeID,
    e.FirstName,
    e.LastName,
    e.Email,
    d.DepartmentID,
    d.DepartmentName,
    e.Salary,
    FORMAT(e.DateOfJoining, 'yyyy-MM-dd') AS DateOfJoiningFormatted,
    e.DateOfJoining AS DateOfJoining,
    e.IsActive,
    STUFF((
        SELECT ', ' + p.ProjectName
        FROM EmployeeProjects ep2
        INNER JOIN Projects p ON ep2.ProjectID = p.ProjectID
        WHERE ep2.EmployeeID = e.EmployeeID
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS AssignedProjects
FROM Employees e
LEFT JOIN Departments d ON e.DepartmentID = d.DepartmentID;
GO

-- 5. Stored Procedures
-- sp_GetEmployeesByDepartment
IF OBJECT_ID('sp_GetEmployeesByDepartment', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetEmployeesByDepartment;
GO

CREATE PROCEDURE sp_GetEmployeesByDepartment
    @DepartmentID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_EmployeeDetails
    WHERE DepartmentID = @DepartmentID;
END
GO

-- sp_AddNewEmployee
IF OBJECT_ID('sp_AddNewEmployee', 'P') IS NOT NULL
    DROP PROCEDURE sp_AddNewEmployee;
GO

CREATE PROCEDURE sp_AddNewEmployee
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @Email NVARCHAR(256),
    @DepartmentID INT,
    @Salary DECIMAL(18,2),
    @DateOfJoining DATE,
    @IsActive BIT = 1,
    @NewEmployeeID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Basic server-side validations (duplicates handled by unique constraint)
    IF NOT EXISTS (SELECT 1 FROM Departments WHERE DepartmentID = @DepartmentID)
    BEGIN
        RAISERROR('Department does not exist.', 16, 1);
        RETURN;
    END

    INSERT INTO Employees (FirstName, LastName, Email, DepartmentID, Salary, DateOfJoining, IsActive)
    VALUES (@FirstName, @LastName, @Email, @DepartmentID, @Salary, @DateOfJoining, @IsActive);

    SET @NewEmployeeID = SCOPE_IDENTITY();
END
GO

-- sp_GetEmployeeProjectSummary: returns employee and assigned project count
IF OBJECT_ID('sp_GetEmployeeProjectSummary', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetEmployeeProjectSummary;
GO

CREATE PROCEDURE sp_GetEmployeeProjectSummary
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        e.EmployeeID,
        e.FirstName,
        e.LastName,
        e.Email,
        d.DepartmentName,
        COUNT(ep.ProjectID) AS ProjectCount
    FROM Employees e
    LEFT JOIN EmployeeProjects ep ON e.EmployeeID = ep.EmployeeID
    LEFT JOIN Departments d ON e.DepartmentID = d.DepartmentID
    GROUP BY e.EmployeeID, e.FirstName, e.LastName, e.Email, d.DepartmentName;
END
GO

-- 6. Additional helpful indexes
CREATE INDEX IX_Employees_DepartmentID ON Employees (DepartmentID);
CREATE INDEX IX_EmployeeProjects_EmployeeID ON EmployeeProjects (EmployeeID);
GO

CREATE VIEW vw_EmployeeProjectSummary AS
SELECT 
    e.EmployeeID,
    e.FirstName,
    e.LastName,
    e.Email,
    d.DepartmentName,
    COUNT(ep.ProjectID) AS ProjectCount
FROM Employees e
LEFT JOIN Departments d ON e.DepartmentID = d.DepartmentID
LEFT JOIN EmployeeProjects ep ON e.EmployeeID = ep.EmployeeID
GROUP BY e.EmployeeID, e.FirstName, e.LastName, e.Email, d.DepartmentName
GO
