SELECT 'CREATE DATABASE bikes'
  WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'bikes') \gexec
SELECT 'CREATE ROLE bikes_reader LOGIN PASSWORD ''Change;Me-1'''
  WHERE NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'bikes_reader') \gexec
\connect bikes
CREATE TABLE IF NOT EXISTS Store (StoreID INTEGER PRIMARY KEY, Name TEXT);
CREATE TABLE IF NOT EXISTS Orders (OrderID INTEGER PRIMARY KEY, StoreID INTEGER, Total INTEGER, PlacedAt TIMESTAMPTZ);
INSERT INTO Store VALUES (1, 'Hill Bikes'), (2, 'Lake Cycles'), (3, 'Town Wheels')
  ON CONFLICT DO NOTHING;
INSERT INTO Orders VALUES (10, 2, 120, '2026-01-31 23:30:00+02:00'), (11, 1, 250, NULL), (12, 2, 80, NULL)
  ON CONFLICT DO NOTHING;
GRANT SELECT ON Store, Orders TO bikes_reader;
