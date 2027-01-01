IF DB_ID('Shop') IS NULL CREATE DATABASE Shop;
GO
USE Shop;
IF OBJECT_ID('Store') IS NULL
BEGIN
  CREATE TABLE Store (StoreID INTEGER PRIMARY KEY, Name VARCHAR(50));
  CREATE TABLE Orders (OrderID INTEGER PRIMARY KEY, StoreID INTEGER, Total INTEGER);
  INSERT INTO Store VALUES (1, 'Hill Bikes'), (2, 'Lake Cycles'), (3, 'Town Wheels');
  INSERT INTO Orders VALUES (10, 2, 120), (11, 1, 250), (12, 2, 80), (13, 1, 40);
END
IF SUSER_ID('shop_reader') IS NULL CREATE LOGIN shop_reader WITH PASSWORD = 'Change-Me-1';
IF USER_ID('shop_reader') IS NULL CREATE USER shop_reader FOR LOGIN shop_reader;
ALTER ROLE db_datareader ADD MEMBER shop_reader;
IF SUSER_ID('shop_semicolon') IS NULL CREATE LOGIN shop_semicolon WITH PASSWORD = 'Change;Me-1';
IF USER_ID('shop_semicolon') IS NULL CREATE USER shop_semicolon FOR LOGIN shop_semicolon;
ALTER ROLE db_datareader ADD MEMBER shop_semicolon;
GO
