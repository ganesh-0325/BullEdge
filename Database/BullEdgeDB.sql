/* ============================================================
   BullEdgeDB - SQL Server database script
   University project: BullEdge Trading Education Platform

   Run in SSMS (or sqlcmd) on your SQL Server instance.
   Re-runnable: existing objects are left untouched.

   Tables: 16 (Roles, Users, LearnerLevels, Categories,
   Courses, Sections, Videos, PDFResources, Quizzes,
   Questions, Options, Enrollments, Progress,
   QuizResults, Certificates, ContactMessages)

   Column names match the BullEdge DAL layer exactly.
   ============================================================ */

IF DB_ID('BullEdgeDB') IS NULL
BEGIN
    CREATE DATABASE BullEdgeDB;
END
GO

USE BullEdgeDB;
GO

/* ---------------- Roles ---------------- */
IF OBJECT_ID('dbo.Roles', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Roles
    (
        RoleId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        RoleName NVARCHAR(50) NOT NULL UNIQUE
    );
END
GO

/* ---------------- Users ---------------- */
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        RoleId INT NOT NULL FOREIGN KEY REFERENCES dbo.Roles(RoleId),
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(254) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(256) NOT NULL,
        ProfileImage NVARCHAR(255) NULL,
        IsActive BIT NOT NULL DEFAULT(1),
        CreatedAt DATETIME NOT NULL DEFAULT(GETUTCDATE()),
        UpdatedAt DATETIME NULL
    );
END
GO

/* ---------------- LearnerLevels ---------------- */
IF OBJECT_ID('dbo.LearnerLevels', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.LearnerLevels
    (
        LearnerLevelId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        LevelName NVARCHAR(50) NOT NULL,
        Description NVARCHAR(500) NULL,
        IsActive BIT NOT NULL DEFAULT(1)
    );
END
GO

/* ---------------- Categories ---------------- */
IF OBJECT_ID('dbo.Categories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categories
    (
        CategoryId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CategoryName NVARCHAR(100) NOT NULL,
        Description NVARCHAR(500) NULL,
        IsActive BIT NOT NULL DEFAULT(1)
    );
END
GO

/* ---------------- Courses ---------------- */
IF OBJECT_ID('dbo.Courses', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Courses
    (
        CourseId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        LearnerLevelId INT NOT NULL FOREIGN KEY REFERENCES dbo.LearnerLevels(LearnerLevelId),
        CategoryId INT NOT NULL FOREIGN KEY REFERENCES dbo.Categories(CategoryId),
        Title NVARCHAR(200) NOT NULL,
        Slug NVARCHAR(200) NOT NULL UNIQUE,
        ShortDescription NVARCHAR(500) NULL,
        Description NVARCHAR(MAX) NULL,
        Thumbnail NVARCHAR(255) NULL,
        DurationHours INT NOT NULL DEFAULT(0),
        IsFree BIT NOT NULL DEFAULT(1),
        IsPublished BIT NOT NULL DEFAULT(0),
        IsActive BIT NOT NULL DEFAULT(1),
        CreatedAt DATETIME NOT NULL DEFAULT(GETUTCDATE()),
        UpdatedAt DATETIME NULL
    );
END
GO

/* ---------------- Sections ---------------- */
IF OBJECT_ID('dbo.Sections', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Sections
    (
        SectionId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CourseId INT NOT NULL FOREIGN KEY REFERENCES dbo.Courses(CourseId),
        Title NVARCHAR(200) NOT NULL,
        Description NVARCHAR(MAX) NULL,
        DisplayOrder INT NOT NULL DEFAULT(0),
        IsActive BIT NOT NULL DEFAULT(1)
    );
END
GO

/* ---------------- Videos ---------------- */
IF OBJECT_ID('dbo.Videos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Videos
    (
        VideoId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        SectionId INT NOT NULL FOREIGN KEY REFERENCES dbo.Sections(SectionId),
        Title NVARCHAR(200) NOT NULL,
        Description NVARCHAR(1000) NULL,
        VideoUrl NVARCHAR(500) NOT NULL,
        DurationMinutes INT NULL,
        DisplayOrder INT NOT NULL DEFAULT(0),
        IsActive BIT NOT NULL DEFAULT(1)
    );
END
GO

/* ---------------- PDFResources ---------------- */
IF OBJECT_ID('dbo.PDFResources', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PDFResources
    (
        PDFResourceId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        SectionId INT NOT NULL FOREIGN KEY REFERENCES dbo.Sections(SectionId),
        Title NVARCHAR(200) NOT NULL,
        Description NVARCHAR(1000) NULL,
        FilePath NVARCHAR(500) NOT NULL,
        DisplayOrder INT NOT NULL DEFAULT(0),
        IsActive BIT NOT NULL DEFAULT(1)
    );
END
GO

/* ---------------- Quizzes ---------------- */
IF OBJECT_ID('dbo.Quizzes', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Quizzes
    (
        QuizId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        SectionId INT NULL FOREIGN KEY REFERENCES dbo.Sections(SectionId),
        CourseId INT NULL FOREIGN KEY REFERENCES dbo.Courses(CourseId),
        Title NVARCHAR(200) NOT NULL,
        Description NVARCHAR(MAX) NULL,
        PassingScore INT NOT NULL DEFAULT(0),
        IsActive BIT NOT NULL DEFAULT(1)
    );
END
GO

/* ---------------- Questions ---------------- */
IF OBJECT_ID('dbo.Questions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Questions
    (
        QuestionId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        QuizId INT NOT NULL FOREIGN KEY REFERENCES dbo.Quizzes(QuizId),
        QuestionText NVARCHAR(MAX) NOT NULL,
        Points INT NOT NULL DEFAULT(1),
        DisplayOrder INT NOT NULL DEFAULT(0),
        IsActive BIT NOT NULL DEFAULT(1)
    );
END
GO

/* ---------------- Options ---------------- */
IF OBJECT_ID('dbo.Options', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Options
    (
        OptionId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        QuestionId INT NOT NULL FOREIGN KEY REFERENCES dbo.Questions(QuestionId),
        OptionText NVARCHAR(500) NOT NULL,
        IsCorrect BIT NOT NULL DEFAULT(0),
        DisplayOrder INT NOT NULL DEFAULT(0)
    );
END
GO

/* ---------------- Enrollments ---------------- */
IF OBJECT_ID('dbo.Enrollments', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Enrollments
    (
        EnrollmentId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserId INT NOT NULL FOREIGN KEY REFERENCES dbo.Users(UserId),
        CourseId INT NOT NULL FOREIGN KEY REFERENCES dbo.Courses(CourseId),
        EnrolledAt DATETIME NOT NULL DEFAULT(GETUTCDATE()),
        IsCompleted BIT NOT NULL DEFAULT(0),
        CompletedAt DATETIME NULL,
        CONSTRAINT UQ_Enrollments_User_Course UNIQUE(UserId, CourseId)
    );
END
GO

/* ---------------- Progress ---------------- */
IF OBJECT_ID('dbo.Progress', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Progress
    (
        ProgressId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        EnrollmentId INT NOT NULL FOREIGN KEY REFERENCES dbo.Enrollments(EnrollmentId),
        SectionId INT NOT NULL FOREIGN KEY REFERENCES dbo.Sections(SectionId),
        VideoCompleted BIT NOT NULL DEFAULT(0),
        PDFCompleted BIT NOT NULL DEFAULT(0),
        QuizCompleted BIT NOT NULL DEFAULT(0),
        IsCompleted BIT NOT NULL DEFAULT(0),
        CompletedAt DATETIME NULL,
        CONSTRAINT UQ_Progress_Enrollment_Section UNIQUE(EnrollmentId, SectionId)
    );
END
GO

/* ---------------- QuizResults ---------------- */
IF OBJECT_ID('dbo.QuizResults', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.QuizResults
    (
        QuizResultId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        EnrollmentId INT NOT NULL FOREIGN KEY REFERENCES dbo.Enrollments(EnrollmentId),
        QuizId INT NOT NULL FOREIGN KEY REFERENCES dbo.Quizzes(QuizId),
        Score INT NOT NULL,
        MaxScore INT NOT NULL,
        IsPassed BIT NOT NULL,
        AttemptedAt DATETIME NOT NULL DEFAULT(GETUTCDATE())
    );
END
GO

/* ---------------- Certificates ---------------- */
IF OBJECT_ID('dbo.Certificates', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Certificates
    (
        CertificateId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        EnrollmentId INT NOT NULL UNIQUE FOREIGN KEY REFERENCES dbo.Enrollments(EnrollmentId),
        CertificateCode NVARCHAR(50) NOT NULL UNIQUE,
        IssuedAt DATETIME NOT NULL DEFAULT(GETUTCDATE())
    );
END
GO

/* ---------------- ContactMessages ---------------- */
IF OBJECT_ID('dbo.ContactMessages', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ContactMessages
    (
        ContactMessageId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(254) NOT NULL,
        Subject NVARCHAR(150) NOT NULL,
        Category NVARCHAR(50) NULL,
        Message NVARCHAR(2000) NOT NULL,
        IsRead BIT NOT NULL DEFAULT(0),
        Status NVARCHAR(20) NOT NULL DEFAULT('New'),
        CreatedAt DATETIME NOT NULL DEFAULT(GETUTCDATE())
    );
END
GO

/* ============================================================
   Seed data (only inserted when missing)
   ============================================================ */

IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = 'Admin')
    INSERT INTO dbo.Roles (RoleName) VALUES ('Admin');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = 'Learner')
    INSERT INTO dbo.Roles (RoleName) VALUES ('Learner');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.LearnerLevels WHERE LevelName = 'Beginner')
    INSERT INTO dbo.LearnerLevels (LevelName, Description) VALUES ('Beginner', 'Market fundamentals and basic concepts.');
IF NOT EXISTS (SELECT 1 FROM dbo.LearnerLevels WHERE LevelName = 'Intermediate')
    INSERT INTO dbo.LearnerLevels (LevelName, Description) VALUES ('Intermediate', 'Technical analysis and chart reading.');
IF NOT EXISTS (SELECT 1 FROM dbo.LearnerLevels WHERE LevelName = 'Advanced')
    INSERT INTO dbo.LearnerLevels (LevelName, Description) VALUES ('Advanced', 'Risk management, psychology and strategy evaluation.');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName = 'Trading Fundamentals')
    INSERT INTO dbo.Categories (CategoryName, Description) VALUES ('Trading Fundamentals', 'How markets work and essential terminology.');
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName = 'Technical Analysis')
    INSERT INTO dbo.Categories (CategoryName, Description) VALUES ('Technical Analysis', 'Charts, trends and indicators.');
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName = 'Risk Management')
    INSERT INTO dbo.Categories (CategoryName, Description) VALUES ('Risk Management', 'Protecting capital and managing risk.');
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName = 'Market Psychology')
    INSERT INTO dbo.Categories (CategoryName, Description) VALUES ('Market Psychology', 'Emotions, bias and discipline.');
GO

/* ============================================================
   No demo content is seeded.

   Courses, sections, videos, readings, quizzes, questions and
   learners are created by hand through the admin interface, so a
   fresh install starts from a genuinely empty catalogue. The only
   rows inserted above are reference data the application needs in
   order to function: roles, learner levels, categories and the
   platform settings.

   To produce a brand-new database from this script, create the
   first administrator yourself: passwords are PBKDF2 hashes made by
   Helpers\PasswordHelper.cs, so register through the site first and
   then promote that account:

       UPDATE dbo.Users SET RoleId = 1 WHERE Email = '<your email>';

   (RoleId 1 is 'Admin'.)
   ============================================================ */


/* ============================================================
   PART 10 migration: active flags for existing databases.
   Safe to re-run; fresh installs already include the columns.
   ============================================================ */
IF COL_LENGTH('dbo.LearnerLevels', 'IsActive') IS NULL
    ALTER TABLE dbo.LearnerLevels ADD IsActive BIT NOT NULL DEFAULT(1);
IF COL_LENGTH('dbo.Categories', 'IsActive') IS NULL
    ALTER TABLE dbo.Categories ADD IsActive BIT NOT NULL DEFAULT(1);
IF COL_LENGTH('dbo.Sections', 'IsActive') IS NULL
    ALTER TABLE dbo.Sections ADD IsActive BIT NOT NULL DEFAULT(1);
IF COL_LENGTH('dbo.Videos', 'IsActive') IS NULL
    ALTER TABLE dbo.Videos ADD IsActive BIT NOT NULL DEFAULT(1);
IF COL_LENGTH('dbo.PDFResources', 'IsActive') IS NULL
    ALTER TABLE dbo.PDFResources ADD IsActive BIT NOT NULL DEFAULT(1);
IF COL_LENGTH('dbo.Quizzes', 'IsActive') IS NULL
    ALTER TABLE dbo.Quizzes ADD IsActive BIT NOT NULL DEFAULT(1);
IF COL_LENGTH('dbo.Questions', 'IsActive') IS NULL
    ALTER TABLE dbo.Questions ADD IsActive BIT NOT NULL DEFAULT(1);
GO

/* ============================================================
   PART 15 migration: per-activity progress flags.
   Safe to re-run; fresh installs already include the columns.
   ============================================================ */
IF COL_LENGTH('dbo.Progress', 'VideoCompleted') IS NULL
    ALTER TABLE dbo.Progress ADD VideoCompleted BIT NOT NULL DEFAULT(0);
IF COL_LENGTH('dbo.Progress', 'PDFCompleted') IS NULL
    ALTER TABLE dbo.Progress ADD PDFCompleted BIT NOT NULL DEFAULT(0);
IF COL_LENGTH('dbo.Progress', 'QuizCompleted') IS NULL
    ALTER TABLE dbo.Progress ADD QuizCompleted BIT NOT NULL DEFAULT(0);
GO

/* ============================================================
   PART 21 migration: descriptions for media resources.
   Safe to re-run; fresh installs already include the columns.
   ============================================================ */
IF COL_LENGTH('dbo.Courses', 'IsActive') IS NULL
    ALTER TABLE dbo.Courses ADD IsActive BIT NOT NULL DEFAULT(1);
IF COL_LENGTH('dbo.Videos', 'Description') IS NULL
    ALTER TABLE dbo.Videos ADD Description NVARCHAR(1000) NULL;
IF COL_LENGTH('dbo.PDFResources', 'Description') IS NULL
    ALTER TABLE dbo.PDFResources ADD Description NVARCHAR(1000) NULL;
GO
/* ============================================================
   PART 19 migration: course-level final assessments.
   A quiz with SectionId NULL and CourseId set is a final
   assessment; section quizzes keep both semantics intact.
   Safe to re-run.
   ============================================================ */
IF COL_LENGTH('dbo.Quizzes', 'CourseId') IS NULL
BEGIN
    ALTER TABLE dbo.Quizzes ADD CourseId INT NULL
        FOREIGN KEY REFERENCES dbo.Courses(CourseId);
END
GO
DECLARE @QuizzesSectionFk NVARCHAR(128);
SELECT @QuizzesSectionFk = fk.name
FROM sys.foreign_keys AS fk
INNER JOIN sys.foreign_key_columns AS fkc ON fk.object_id = fkc.constraint_object_id
INNER JOIN sys.columns AS c ON fkc.parent_object_id = c.object_id AND fkc.parent_column_id = c.column_id
WHERE fk.parent_object_id = OBJECT_ID('dbo.Quizzes') AND c.name = 'SectionId';
IF @QuizzesSectionFk IS NOT NULL
    AND EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Quizzes') AND name = 'SectionId' AND is_nullable = 0)
BEGIN
    DECLARE @DropSql NVARCHAR(500);
    SET @DropSql = 'ALTER TABLE dbo.Quizzes DROP CONSTRAINT ' + QUOTENAME(@QuizzesSectionFk);
    EXEC(@DropSql);
    ALTER TABLE dbo.Quizzes ALTER COLUMN SectionId INT NULL;
    ALTER TABLE dbo.Quizzes ADD FOREIGN KEY (SectionId) REFERENCES dbo.Sections(SectionId);
END
GO

/* ============================================================
   PART 23 migration: non-clustered indexes for reporting
   aggregates (enrollment/course/date/quiz lookups).
   Safe to re-run.
   ============================================================ */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.Enrollments') AND name = 'IX_Enrollments_CourseId')
    CREATE NONCLUSTERED INDEX IX_Enrollments_CourseId ON dbo.Enrollments(CourseId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.Enrollments') AND name = 'IX_Enrollments_EnrolledAt')
    CREATE NONCLUSTERED INDEX IX_Enrollments_EnrolledAt ON dbo.Enrollments(EnrolledAt);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.QuizResults') AND name = 'IX_QuizResults_QuizId')
    CREATE NONCLUSTERED INDEX IX_QuizResults_QuizId ON dbo.QuizResults(QuizId);
GO

/* ============================================================
   PART 24 migration: message status workflow + system settings.
   ContactMessages keeps IsRead in sync (read = anything but New)
   so existing readers keep working. Safe to re-run.
   ============================================================ */
IF COL_LENGTH('dbo.ContactMessages', 'Status') IS NULL
    ALTER TABLE dbo.ContactMessages ADD Status NVARCHAR(20) NOT NULL DEFAULT('New');
GO
UPDATE dbo.ContactMessages SET Status = 'Read' WHERE IsRead = 1 AND Status <> 'Read';
GO
IF OBJECT_ID('dbo.SystemSettings', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SystemSettings
    (
        SettingId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        SettingKey NVARCHAR(100) NOT NULL UNIQUE,
        SettingValue NVARCHAR(500) NULL,
        UpdatedAt DATETIME NOT NULL DEFAULT(GETUTCDATE())
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'PlatformName')
    INSERT INTO dbo.SystemSettings (SettingKey, SettingValue) VALUES ('PlatformName', 'BullEdge');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'PlatformTagline')
    INSERT INTO dbo.SystemSettings (SettingKey, SettingValue) VALUES ('PlatformTagline', 'Master the Markets at Your Own Pace');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'ContactEmail')
    INSERT INTO dbo.SystemSettings (SettingKey, SettingValue) VALUES ('ContactEmail', 'support@bulledge.local');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'ContactPhone')
    INSERT INTO dbo.SystemSettings (SettingKey, SettingValue) VALUES ('ContactPhone', '');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'ContactAddress')
    INSERT INTO dbo.SystemSettings (SettingKey, SettingValue) VALUES ('ContactAddress', 'Kathmandu, Nepal');
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'FooterCopyright')
    INSERT INTO dbo.SystemSettings (SettingKey, SettingValue) VALUES ('FooterCopyright', '© 2026 BullEdge. All rights reserved.');
GO

/* ============================================================
   PART 25b migration: password-reset tokens. Only the SHA-256
   hash of a token is stored; tokens expire and are single-use.
   Safe to re-run.
   ============================================================ */
IF OBJECT_ID('dbo.PasswordResets', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PasswordResets
    (
        ResetId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserId INT NOT NULL FOREIGN KEY REFERENCES dbo.Users(UserId),
        TokenHash NVARCHAR(128) NOT NULL,
        ExpiresAt DATETIME NOT NULL,
        UsedAt DATETIME NULL,
        CreatedAt DATETIME NOT NULL DEFAULT(GETUTCDATE())
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.PasswordResets') AND name = 'IX_PasswordResets_TokenHash')
    CREATE NONCLUSTERED INDEX IX_PasswordResets_TokenHash ON dbo.PasswordResets(TokenHash);
GO
