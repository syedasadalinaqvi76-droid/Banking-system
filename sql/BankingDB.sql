-- SQL script to create BankingDB and required tables for the finalproject app
CREATE DATABASE BankingDB;
GO
USE BankingDB;
GO

CREATE TABLE Users (
    UserId INT PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(200) NOT NULL,
    Email NVARCHAR(200) NULL UNIQUE,
    Phone NVARCHAR(50) NULL UNIQUE,
    Balance DECIMAL(18,2) NOT NULL DEFAULT 0
);

CREATE TABLE Transactions (
    TransactionId INT PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL,
    Type NVARCHAR(50) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Date DATETIME NOT NULL DEFAULT GETDATE()
);


-- Sample data
INSERT INTO Users (Username, Password, Email, Phone, Balance) VALUES ('alice','password123','alice@example.com','1234567890',1000.00);
INSERT INTO Users (Username, Password, Email, Phone, Balance) VALUES ('bob','password456','bob@example.com','0987654321',500.00);

INSERT INTO Transactions (Username, Type, Amount) VALUES ('alice','Deposit',1000.00);
INSERT INTO Transactions (Username, Type, Amount) VALUES ('bob','Deposit',500.00);


  use BankingDB
  go
  CREATE TABLE backup1(
    b_TransactionId INT PRIMARY KEY,
    b_Username NVARCHAR(100) NOT NULL,
    b_Type NVARCHAR(50) NOT NULL,
    b_Amount DECIMAL(18,2) NOT NULL,
    Date DATETIME NOT NULL DEFAULT GETDATE()
);
  
CREATE TRIGGER trg
ON Transactions
after insert
as
begin
    INSERT INTO backup1 (b_TransactionId, b_Username, b_Type, b_Amount)
    SELECT TransactionId,Username,Type,Amount FROM inserted;
end;
select * from backup1
select * from Transactions