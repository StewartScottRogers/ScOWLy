CREATE TABLE IF NOT EXISTS Store (StoreID INTEGER PRIMARY KEY, Name TEXT);
CREATE TABLE IF NOT EXISTS Product (ProductID INTEGER PRIMARY KEY, Name TEXT, Kind TEXT);
CREATE TABLE IF NOT EXISTS Sale (SaleID INTEGER PRIMARY KEY, StoreID INTEGER, ProductID INTEGER);
INSERT OR IGNORE INTO Store VALUES (1, 'Hill Bikes'), (2, 'Lake Cycles'), (3, 'Town Wheels'), (4, 'Valley Bikes');
INSERT OR IGNORE INTO Product VALUES (1, 'Bell', 'part'), (2, 'Bicycle', 'vehicle'), (3, 'Lamp', 'part'), (4, 'Lock', 'part');
INSERT OR IGNORE INTO Sale VALUES
  (1, 1, 1), (2, 1, 2), (3, 1, 3), (4, 1, 4), (5, 2, 1), (6, 2, 3), (7, 3, 1), (8, 3, 1), (9, 3, 1);
