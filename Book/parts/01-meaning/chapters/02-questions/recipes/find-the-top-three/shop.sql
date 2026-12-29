CREATE TABLE IF NOT EXISTS Product (ProductID INTEGER PRIMARY KEY, Name TEXT, Kind TEXT, Price INTEGER);
INSERT OR IGNORE INTO Product VALUES
  (1, 'Bicycle', 'vehicle', 900), (2, 'Helmet', 'part', 60), (3, 'Lamp', 'part', 25),
  (4, 'Lock', 'part', 60), (5, 'Pump', 'part', NULL), (6, 'Trailer', 'vehicle', 300);
