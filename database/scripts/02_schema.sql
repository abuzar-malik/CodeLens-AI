-- CodeLens-AI Relational Schema (Microsoft SQL Server)
USE [CodeLensAiDb];
GO

IF OBJECT_ID(N'dbo.SupportedLanguages', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SupportedLanguages
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SupportedLanguages PRIMARY KEY,
        [Key] NVARCHAR(50) NOT NULL,
        DisplayName NVARCHAR(100) NOT NULL,
        FileExtension NVARCHAR(20) NOT NULL,
        IsEnabled BIT NOT NULL CONSTRAINT DF_SupportedLanguages_IsEnabled DEFAULT (0),
        Phase INT NOT NULL CONSTRAINT DF_SupportedLanguages_Phase DEFAULT (2),
        Description NVARCHAR(500) NOT NULL,
        SampleCode NVARCHAR(MAX) NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_SupportedLanguages_CreatedAt DEFAULT (SYSUTCDATETIME())
    );

    CREATE UNIQUE INDEX IX_SupportedLanguages_Key ON dbo.SupportedLanguages ([Key]);
END
GO

IF OBJECT_ID(N'dbo.CodeReviews', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CodeReviews
    (
        Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_CodeReviews PRIMARY KEY,
        LanguageKey NVARCHAR(50) NOT NULL,
        FileName NVARCHAR(255) NOT NULL,
        SourceCode NVARCHAR(MAX) NOT NULL,
        SourceCodeHash NVARCHAR(64) NOT NULL,
        Summary NVARCHAR(MAX) NOT NULL,
        OverallScore INT NOT NULL CONSTRAINT DF_CodeReviews_OverallScore DEFAULT (100),
        Status NVARCHAR(50) NOT NULL,
        WarningsJson NVARCHAR(MAX) NOT NULL CONSTRAINT DF_CodeReviews_WarningsJson DEFAULT ('[]'),
        AiModelUsed NVARCHAR(100) NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_CodeReviews_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_CodeReviews_UpdatedAt DEFAULT (SYSUTCDATETIME())
    );

    CREATE INDEX IX_CodeReviews_CreatedAt ON dbo.CodeReviews (CreatedAt DESC);
    CREATE INDEX IX_CodeReviews_LanguageKey ON dbo.CodeReviews (LanguageKey);
END
GO

IF OBJECT_ID(N'dbo.ReviewIssues', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReviewIssues
    (
        Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_ReviewIssues PRIMARY KEY,
        CodeReviewId UNIQUEIDENTIFIER NOT NULL,
        RuleId NVARCHAR(150) NOT NULL,
        SourceTool NVARCHAR(100) NOT NULL,
        Category NVARCHAR(50) NOT NULL,
        Severity NVARCHAR(50) NOT NULL,
        Title NVARCHAR(300) NOT NULL,
        [Message] NVARCHAR(MAX) NOT NULL,
        Explanation NVARCHAR(MAX) NOT NULL,
        FixSuggestion NVARCHAR(MAX) NOT NULL,
        ImprovedCodeExample NVARCHAR(MAX) NOT NULL,
        LineStart INT NOT NULL,
        LineEnd INT NOT NULL,
        ColumnStart INT NULL,
        ColumnEnd INT NULL,
        CodeSnippet NVARCHAR(MAX) NULL,
        CONSTRAINT FK_ReviewIssues_CodeReviews
            FOREIGN KEY (CodeReviewId) REFERENCES dbo.CodeReviews (Id) ON DELETE CASCADE
    );

    CREATE INDEX IX_ReviewIssues_CodeReviewId ON dbo.ReviewIssues (CodeReviewId);
    CREATE INDEX IX_ReviewIssues_Severity ON dbo.ReviewIssues (Severity);
END
GO
