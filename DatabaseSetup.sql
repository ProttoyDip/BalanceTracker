IF DB_ID(N'PersonalFinanceDashboardDB') IS NULL
BEGIN
    CREATE DATABASE [PersonalFinanceDashboardDB];
END;
GO

USE [PersonalFinanceDashboardDB];
GO

IF OBJECT_ID(N'DebtPayments', N'U') IS NULL
BEGIN
    CREATE TABLE DebtPayments
    (
        PaymentId INT IDENTITY(1,1) PRIMARY KEY,
        DebtId INT NOT NULL,
        UserId INT NOT NULL,
        PaymentAmount DECIMAL(18,2) NOT NULL,
        PaymentDate DATE NOT NULL
    );
END;
GO

IF OBJECT_ID(N'Debts', N'U') IS NULL
BEGIN
    CREATE TABLE Debts
    (
        DebtId INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        Name NVARCHAR(100) NOT NULL,
        DebtType NVARCHAR(20) NOT NULL,
        OriginalAmount DECIMAL(18,2) NOT NULL,
        InterestRate DECIMAL(5,2) NOT NULL,
        AmountPaid DECIMAL(18,2) NOT NULL DEFAULT 0,
        DueDate DATE NOT NULL,
        CreatedAt DATETIME DEFAULT GETDATE()
    );
END;
GO

IF OBJECT_ID(N'FinanceTransactions', N'U') IS NULL
BEGIN
    CREATE TABLE FinanceTransactions
    (
        TransactionId INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        TransactionDate DATE NOT NULL,
        TransactionType NVARCHAR(20) NOT NULL,
        Category NVARCHAR(50) NOT NULL,
        Amount DECIMAL(18,2) NOT NULL,
        Notes NVARCHAR(255) NULL
    );
END;
GO

IF OBJECT_ID(N'Users', N'U') IS NULL
BEGIN
    CREATE TABLE Users
    (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100) NULL,
        CreatedAt DATETIME DEFAULT GETDATE()
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM Users WHERE UserId = 1)
BEGIN
    SET IDENTITY_INSERT Users ON;

    INSERT INTO Users (UserId, FullName, Email)
    VALUES (1, N'Default User', N'default@example.com');

    SET IDENTITY_INSERT Users OFF;
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_FinanceTransactions_Users')
BEGIN
    ALTER TABLE FinanceTransactions
    ADD CONSTRAINT FK_FinanceTransactions_Users
        FOREIGN KEY (UserId) REFERENCES Users(UserId);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Debts_Users')
BEGIN
    ALTER TABLE Debts
    ADD CONSTRAINT FK_Debts_Users
        FOREIGN KEY (UserId) REFERENCES Users(UserId);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_DebtPayments_Debts')
BEGIN
    ALTER TABLE DebtPayments
    ADD CONSTRAINT FK_DebtPayments_Debts
        FOREIGN KEY (DebtId) REFERENCES Debts(DebtId) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_DebtPayments_Users')
BEGIN
    ALTER TABLE DebtPayments
    ADD CONSTRAINT FK_DebtPayments_Users
        FOREIGN KEY (UserId) REFERENCES Users(UserId);
END;
GO
