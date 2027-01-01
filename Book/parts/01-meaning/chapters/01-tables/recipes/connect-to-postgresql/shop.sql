SELECT 'CREATE DATABASE shop'
  WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'shop') \gexec
SELECT 'CREATE ROLE shop_reader LOGIN PASSWORD ''Change-Me-1'''
  WHERE NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'shop_reader') \gexec
\connect shop
CREATE TABLE IF NOT EXISTS Store (StoreID INTEGER PRIMARY KEY, Name TEXT);
CREATE TABLE IF NOT EXISTS Orders (OrderID INTEGER PRIMARY KEY, StoreID INTEGER, Total INTEGER);
CREATE TABLE IF NOT EXISTS Payment (PaymentID INTEGER PRIMARY KEY, Amount INTEGER);
INSERT INTO Store VALUES (1, 'Hill Bikes'), (2, 'Lake Cycles'), (3, 'Town Wheels')
  ON CONFLICT DO NOTHING;
INSERT INTO Orders VALUES (10, 2, 120), (11, 1, 250), (12, 2, 80), (13, 1, 40)
  ON CONFLICT DO NOTHING;
GRANT SELECT ON Store, Orders TO shop_reader;
CREATE SCHEMA IF NOT EXISTS sales;
CREATE TABLE IF NOT EXISTS sales.Invoice (InvoiceID INTEGER PRIMARY KEY, Amount INTEGER);
GRANT SELECT ON sales.Invoice TO shop_reader;
CREATE SCHEMA IF NOT EXISTS stock;
CREATE TABLE IF NOT EXISTS stock.Item (ItemID INTEGER PRIMARY KEY, Price INTEGER);
GRANT USAGE ON SCHEMA stock TO shop_reader;
GRANT SELECT ON stock.Item TO shop_reader;
SELECT 'CREATE ROLE shop_signs LOGIN PASSWORD ''A@b/c#d?e%f'''
  WHERE NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'shop_signs') \gexec
GRANT SELECT ON Store, Orders TO shop_signs;
CREATE OR REPLACE VIEW Link AS
  SELECT 1 AS LinkID, CASE WHEN ssl THEN 'yes' ELSE 'no' END AS Encrypted
  FROM pg_stat_ssl WHERE pid = pg_backend_pid();
GRANT SELECT ON Link TO shop_reader;
