-- Create CarStore Database
USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'CarStoreDb')
BEGIN
    CREATE DATABASE CarStoreDb;
END
GO

USE CarStoreDb;
GO

-- Enable Entity Framework migrations
-- Run this after creating the database
-- dotnet ef migrations add InitialCreate
-- dotnet ef database update
