
SET NOCOUNT ON;
GO

IF DB_ID(N'TarlacScholarship') IS NULL
    CREATE DATABASE [TarlacScholarship];
GO

USE [TarlacScholarship];
GO

-- ------------------------------------------------------------
-- Table: Users
-- ------------------------------------------------------------
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        Id            int IDENTITY(1,1) PRIMARY KEY,
        Username      nvarchar(50)  NOT NULL UNIQUE,
        PasswordHash  nvarchar(256) NOT NULL,
        Salt          nvarchar(128) NOT NULL,
        FullName      nvarchar(120) NOT NULL,
        StudentNumber nvarchar(20)  NULL,
        Email         nvarchar(160) NOT NULL,
        IsAdmin       bit NOT NULL DEFAULT 0
    );
END;
GO

IF OBJECT_ID(N'dbo.Applications', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Applications
    (
        Id                   int IDENTITY(1,1) PRIMARY KEY,   -- 1
        StudentNumber        nvarchar(20)  NOT NULL,          -- 2
        FullName             nvarchar(120) NOT NULL,          -- 3
        Email                nvarchar(160) NOT NULL,          -- 4
        ScholarshipType      nvarchar(50)  NOT NULL,          -- 5
        Gpa                  decimal(4,2)  NOT NULL,          -- 6
        AnnualIncome         decimal(18,2) NOT NULL,          -- 7
        Status               nvarchar(20)  NOT NULL DEFAULT N'Submitted', -- 8
        SubmittedAt          datetime2     NOT NULL DEFAULT SYSUTCDATETIME(), -- 9
        Remarks              nvarchar(400) NULL,              -- 10
        IsRecommended        bit NOT NULL DEFAULT 0,          -- 11
        RecommendedAward     decimal(18,2) NOT NULL DEFAULT 0, -- 12
        RecommendationReason nvarchar(200) NOT NULL DEFAULT N'', -- 13
        Photo                varbinary(max) NULL              -- 14
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'admin')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, Salt, FullName, Email, StudentNumber, IsAdmin)
    VALUES
        (N'admin', N'OAi6INikwdHG8Q96UPyyaDz6EGbSUY4dhO2He3hHXpY=',
         N'VGFybGFjU2VlZFNhbHQwMQ==', N'City Scholarship Office Admin', N'admin@tarlac.gov.ph', NULL, 1),
        (N'ana',   N'vz46/xAEX8dKrgUfiLPqIFB91OwED8x4M0WS3/ZT9Ws=',
         N'VGFybGFjU2VlZFNhbHQwMQ==', N'Ana Marisol Reyes', N'ana.reyes@tarlac.gov.ph', N'2023-0001', 0);
END;
GO

-- ------------------------------------------------------------
-- Seed sample applications
-- ------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.Applications)
BEGIN
    INSERT INTO dbo.Applications
        (StudentNumber, FullName, Email, ScholarshipType, Gpa, AnnualIncome,
         Status, SubmittedAt, Remarks, IsRecommended, RecommendedAward, RecommendationReason)
    VALUES
        (N'2023-0001', N'Ana Marisol Reyes', N'ana.reyes@tarlac.gov.ph',
         N'Merit', 3.80, 350000, N'Under Review', DATEADD(day, -2, SYSUTCDATETIME()),
         NULL, 1, 50000, N'Meets the merit requirement (GWA >= 3.50).'),
        (N'2023-0002', N'Jose Miguel Cruz', N'jose.cruz@tarlac.gov.ph',
         N'Need-based', 3.10, 180000, N'Submitted', DATEADD(day, -1, SYSUTCDATETIME()),
         NULL, 1, 80000, N'Household income is within the need-based threshold.'),
        (N'2023-0003', N'Karla Santos', N'karla.santos@tarlac.gov.ph',
         N'General', 2.10, 700000, N'Rejected', DATEADD(day, -3, SYSUTCDATETIME()),
         N'Below program requirements.', 0, 0, N'General requires a GWA of at least 2.50.');
END;
GO

-- ------------------------------------------------------------
-- Verify
-- ------------------------------------------------------------
SELECT 'Users' AS [Table], COUNT(*) AS [Rows] FROM dbo.Users
UNION ALL
SELECT 'Applications', COUNT(*) FROM dbo.Applications;

SELECT Id, Username, FullName, IsAdmin FROM dbo.Users ORDER BY Id;
SELECT Id, StudentNumber, FullName, Status FROM dbo.Applications ORDER BY Id;
GO