CREATE TABLE IF NOT EXISTS Store (StoreID INTEGER PRIMARY KEY, Name TEXT, Town TEXT, Phone TEXT);
INSERT OR IGNORE INTO Store VALUES
  (1, 'Hill Bikes', 'Akron', '555-0101'), (2, 'Lake Cycles', 'Dayton', NULL), (3, 'hill bikes', 'Akron', '555-0101'),
  (4, 'Town Wheels', 'Akron', NULL), (5, 'Hill Bikes', 'Dayton', '555-0105'), (6, 'Hill  Bikes', 'Akron', '555-0106');
