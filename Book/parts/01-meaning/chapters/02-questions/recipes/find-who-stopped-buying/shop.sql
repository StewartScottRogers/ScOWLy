CREATE TABLE IF NOT EXISTS Store (StoreID INTEGER PRIMARY KEY, Name TEXT);
CREATE TABLE IF NOT EXISTS Orders (OrderID INTEGER PRIMARY KEY, StoreID INTEGER, PlacedOn TEXT);
INSERT OR IGNORE INTO Store VALUES
  (1, 'Hill Bikes'), (2, 'Lake Cycles'), (3, 'Town Wheels'), (4, 'Valley Bikes'), (5, 'Old Mill');
INSERT OR IGNORE INTO Orders VALUES
  (10, 1, '2026-01-10'), (11, 1, '2026-06-20'), (12, 2, '2026-02-01'), (13, 2, '2026-03-15'),
  (14, 3, '2025-11-30'), (15, 5, NULL);
