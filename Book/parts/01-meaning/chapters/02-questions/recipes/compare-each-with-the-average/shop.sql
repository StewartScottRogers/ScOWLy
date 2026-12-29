CREATE TABLE IF NOT EXISTS Product (ProductID INTEGER PRIMARY KEY, Name TEXT, Kind TEXT, Price INTEGER);
INSERT OR IGNORE INTO Product VALUES
  (1, 'Bell', 'part', 10), (2, 'Bicycle', 'vehicle', 900), (3, 'Helmet', 'part', 20), (4, 'Lamp', 'part', 30),
  (5, 'Pump', 'part', NULL);
