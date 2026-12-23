-- CodeLens-AI Database Creation Script (Microsoft SQL Server)
IF DB_ID(N'CodeLensAiDb') IS NULL
BEGIN
    CREATE DATABASE [CodeLensAiDb];
END
GO

USE [CodeLensAiDb];
GO
