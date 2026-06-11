-- ============================================================
-- Task Management System - Database Setup Script
-- Run this script if you prefer manual DB setup over migrations
-- ============================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'TaskManagementDb')
BEGIN
    CREATE DATABASE TaskManagementDb;
END
GO

USE TaskManagementDb;
GO

-- ── Tables ──────────────────────────────────────────────────

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
BEGIN
    CREATE TABLE Users (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        FirstName   NVARCHAR(50)  NOT NULL,
        LastName    NVARCHAR(50)  NOT NULL,
        Email       NVARCHAR(100) NOT NULL,
        CreatedAt   DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt   DATETIME2     NULL,
        CONSTRAINT UQ_Users_Email UNIQUE (Email)
    );
END
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Projects' AND xtype='U')
BEGIN
    CREATE TABLE Projects (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Name        NVARCHAR(100) NOT NULL,
        Description NVARCHAR(500) NULL,
        CreatedAt   DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt   DATETIME2     NULL
    );
END
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='TaskItems' AND xtype='U')
BEGIN
    CREATE TABLE TaskItems (
        Id             INT IDENTITY(1,1) PRIMARY KEY,
        Title          NVARCHAR(200)  NOT NULL,
        Description    NVARCHAR(1000) NULL,
        Status         INT            NOT NULL DEFAULT 0,   -- 0=Todo, 1=InProgress, 2=Done, 3=Cancelled
        ProjectId      INT            NOT NULL,
        AssignedUserId INT            NULL,
        CreatedAt      DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt      DATETIME2      NULL,
        CONSTRAINT FK_TaskItems_Projects FOREIGN KEY (ProjectId)
            REFERENCES Projects(Id) ON DELETE CASCADE,
        CONSTRAINT FK_TaskItems_Users FOREIGN KEY (AssignedUserId)
            REFERENCES Users(Id) ON DELETE SET NULL
    );
    CREATE INDEX IX_TaskItems_ProjectId      ON TaskItems(ProjectId);
    CREATE INDEX IX_TaskItems_AssignedUserId ON TaskItems(AssignedUserId);
END
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Comments' AND xtype='U')
BEGIN
    CREATE TABLE Comments (
        Id        INT IDENTITY(1,1) PRIMARY KEY,
        Content   NVARCHAR(2000) NOT NULL,
        TaskId    INT            NOT NULL,
        CreatedAt DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2      NULL,
        CONSTRAINT FK_Comments_TaskItems FOREIGN KEY (TaskId)
            REFERENCES TaskItems(Id) ON DELETE CASCADE
    );
    CREATE INDEX IX_Comments_TaskId ON Comments(TaskId);
END
GO

-- ── Seed Data ────────────────────────────────────────────────

IF NOT EXISTS (SELECT 1 FROM Users)
BEGIN
    SET IDENTITY_INSERT Users ON;
    INSERT INTO Users (Id, FirstName, LastName, Email, CreatedAt) VALUES
        (1, N'Giorgi', N'Beridze',       N'giorgi.beridze@example.com',       '2024-01-01'),
        (2, N'Nino',   N'Kvaratskhelia', N'nino.kvaratskhelia@example.com',   '2024-01-01'),
        (3, N'Luka',   N'Mchedlishvili', N'luka.mchedlishvili@example.com',   '2024-01-01');
    SET IDENTITY_INSERT Users OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM Projects)
BEGIN
    SET IDENTITY_INSERT Projects ON;
    INSERT INTO Projects (Id, Name, Description, CreatedAt) VALUES
        (1, N'E-Commerce Platform', N'Online shopping platform development', '2024-01-01'),
        (2, N'Mobile App',          N'iOS and Android mobile application',   '2024-01-01');
    SET IDENTITY_INSERT Projects OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM TaskItems)
BEGIN
    SET IDENTITY_INSERT TaskItems ON;
    INSERT INTO TaskItems (Id, Title, Description, Status, ProjectId, AssignedUserId, CreatedAt) VALUES
        (1, N'Setup project structure',   N'Initialize the project and configure dependencies', 2, 1, 1, '2024-01-01'),
        (2, N'Implement authentication',  N'Add JWT-based authentication',                      1, 1, 2, '2024-01-02'),
        (3, N'Design UI mockups',         N'Create Figma mockups for main screens',             0, 2, 3, '2024-01-03');
    SET IDENTITY_INSERT TaskItems OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM Comments)
BEGIN
    SET IDENTITY_INSERT Comments ON;
    INSERT INTO Comments (Id, Content, TaskId, CreatedAt) VALUES
        (1, N'Project structure has been set up successfully.',             1, '2024-01-02'),
        (2, N'Working on JWT implementation, should be done by Friday.',   2, '2024-01-03');
    SET IDENTITY_INSERT Comments OFF;
END
GO

PRINT 'TaskManagementDb setup complete.';
GO
