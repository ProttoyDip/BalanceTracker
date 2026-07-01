IF DB_ID(N'PersonalFinanceDashboard') IS NULL
BEGIN
    CREATE DATABASE [PersonalFinanceDashboard];
END;
GO

USE [PersonalFinanceDashboard];
GO

IF OBJECT_ID(N'DebtPayments', N'U') IS NOT NULL
BEGIN
    DROP TABLE DebtPayments;
END;
GO

IF OBJECT_ID(N'Debts', N'U') IS NOT NULL
BEGIN
    DROP TABLE Debts;
END;
GO

CREATE TABLE Debts
(
    DebtId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Type NVARCHAR(20) NOT NULL,
    OriginalAmount DECIMAL(18,2) NOT NULL,
    InterestRate DECIMAL(5,2) NOT NULL,
    AmountPaid DECIMAL(18,2) NOT NULL DEFAULT 0,
    DueDate DATE NOT NULL
);
GO

CREATE TABLE DebtPayments
(
    PaymentId INT IDENTITY(1,1) PRIMARY KEY,
    DebtId INT NOT NULL,
    PaymentAmount DECIMAL(18,2) NOT NULL,
    PaymentDate DATE NOT NULL,
    CONSTRAINT FK_DebtPayments_Debts
        FOREIGN KEY (DebtId) REFERENCES Debts(DebtId)
);
GO
