-- DevPulse Portfolio Hub — Initial Database Script
-- Run this if you prefer manual SQL setup instead of EF Core EnsureCreated.

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'DevPulseDb')
    CREATE DATABASE DevPulseDb;
GO

USE DevPulseDb;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        Id            INT IDENTITY(1,1) PRIMARY KEY,
        Username      NVARCHAR(50)  NOT NULL UNIQUE,
        Email         NVARCHAR(100) NOT NULL UNIQUE,
        PasswordHash  NVARCHAR(256) NOT NULL,
        Role          NVARCHAR(20)  NOT NULL DEFAULT 'Admin',
        IsActive      BIT           NOT NULL DEFAULT 1,
        CreatedAt     DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt     DATETIME2     NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Projects', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Projects (
        Id               INT IDENTITY(1,1) PRIMARY KEY,
        Title            NVARCHAR(150) NOT NULL,
        Description      NVARCHAR(500) NOT NULL,
        LongDescription  NVARCHAR(MAX) NULL,
        Technologies     NVARCHAR(300) NOT NULL,
        GitHubUrl        NVARCHAR(300) NULL,
        LiveUrl          NVARCHAR(300) NULL,
        ImageUrl         NVARCHAR(300) NULL,
        Category         NVARCHAR(50)  NOT NULL DEFAULT 'Full Stack',
        DisplayOrder     INT           NOT NULL DEFAULT 0,
        IsFeatured       BIT           NOT NULL DEFAULT 0,
        IsPublished      BIT           NOT NULL DEFAULT 1,
        ViewCount        INT           NOT NULL DEFAULT 0,
        CreatedAt        DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt        DATETIME2     NULL
    );

    CREATE INDEX IX_Projects_DisplayOrder ON dbo.Projects (DisplayOrder);
    CREATE INDEX IX_Projects_IsPublished ON dbo.Projects (IsPublished);
END
GO

IF OBJECT_ID(N'dbo.Skills', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Skills (
        Id               INT IDENTITY(1,1) PRIMARY KEY,
        Name             NVARCHAR(100) NOT NULL,
        Category         NVARCHAR(50)  NOT NULL,
        ProficiencyLevel INT           NOT NULL DEFAULT 0,
        DisplayOrder     INT           NOT NULL DEFAULT 0,
        IconClass        NVARCHAR(50)  NULL,
        CreatedAt        DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt        DATETIME2     NULL
    );

    CREATE INDEX IX_Skills_Category ON dbo.Skills (Category);
END
GO

IF OBJECT_ID(N'dbo.Experiences', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Experiences (
        Id           INT IDENTITY(1,1) PRIMARY KEY,
        Company      NVARCHAR(150) NOT NULL,
        Role         NVARCHAR(100) NOT NULL,
        Description  NVARCHAR(1000) NOT NULL,
        StartDate    DATETIME2     NOT NULL,
        EndDate      DATETIME2     NULL,
        IsCurrent    BIT           NOT NULL DEFAULT 0,
        DisplayOrder INT           NOT NULL DEFAULT 0,
        CreatedAt    DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt    DATETIME2     NULL
    );
END
GO

IF OBJECT_ID(N'dbo.ContactMessages', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ContactMessages (
        Id        INT IDENTITY(1,1) PRIMARY KEY,
        Name      NVARCHAR(100) NOT NULL,
        Email     NVARCHAR(100) NOT NULL,
        Subject   NVARCHAR(200) NOT NULL,
        Message   NVARCHAR(2000) NOT NULL,
        IsRead    BIT           NOT NULL DEFAULT 0,
        ReadAt    DATETIME2     NULL,
        CreatedAt DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2     NULL
    );

    CREATE INDEX IX_ContactMessages_IsRead ON dbo.ContactMessages (IsRead);
END
GO

PRINT 'DevPulseDb schema ready. Start the API to auto-seed admin user and sample data.';
GO

-- Phase 2: Site Visits table for analytics
IF OBJECT_ID(N'dbo.SiteVisits', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SiteVisits (
        Id        INT IDENTITY(1,1) PRIMARY KEY,
        PagePath  NVARCHAR(300) NOT NULL,
        VisitedAt DATETIME2     NOT NULL,
        CreatedAt DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2     NULL
    );

    CREATE INDEX IX_SiteVisits_VisitedAt ON dbo.SiteVisits (VisitedAt);
END
GO
