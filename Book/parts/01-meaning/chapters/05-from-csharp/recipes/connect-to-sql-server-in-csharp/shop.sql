IF DB_ID('Bikes') IS NULL CREATE DATABASE Bikes;
GO
USE Bikes;
IF OBJECT_ID('Store') IS NULL
BEGIN
  CREATE TABLE Store (StoreID INTEGER PRIMARY KEY, Name VARCHAR(50));
  CREATE TABLE Orders (OrderID INTEGER PRIMARY KEY, StoreID INTEGER, Total INTEGER, PlacedAt DATETIMEOFFSET(0));
  INSERT INTO Store VALUES (1, 'Hill Bikes'), (2, 'Lake Cycles'), (3, 'Town Wheels');
  INSERT INTO Orders VALUES (10, 2, 120, '2026-01-31 23:30:00 +02:00'), (11, 1, 250, NULL), (12, 2, 80, NULL);
END
IF SUSER_ID('bikes_reader') IS NULL CREATE LOGIN bikes_reader WITH PASSWORD = 'Change;Me-1';
IF USER_ID('bikes_reader') IS NULL CREATE USER bikes_reader FOR LOGIN bikes_reader;
ALTER ROLE db_datareader ADD MEMBER bikes_reader;
IF SUSER_ID('bikes_braces') IS NULL CREATE LOGIN bikes_braces WITH PASSWORD = '{Change-Me-1}';
IF USER_ID('bikes_braces') IS NULL CREATE USER bikes_braces FOR LOGIN bikes_braces;
ALTER ROLE db_datareader ADD MEMBER bikes_braces;
GO
CREATE OR ALTER VIEW Caller AS SELECT 1 AS CallerID, APP_NAME() AS Name;
GO
