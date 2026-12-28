CREATE TABLE IF NOT EXISTS Store (StoreID INTEGER PRIMARY KEY, Name TEXT, Phone TEXT, Employees INTEGER);
INSERT OR IGNORE INTO Store VALUES
  (1, 'Hill Bikes', '555-0101', 12), (2, 'Lake Cycles', NULL, 3), (3, 'Town Wheels', '', 7);
