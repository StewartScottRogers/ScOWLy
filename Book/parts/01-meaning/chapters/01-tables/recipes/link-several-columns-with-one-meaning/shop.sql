CREATE TABLE IF NOT EXISTS Store (StoreID INTEGER PRIMARY KEY, Name TEXT, Phone1 TEXT, Phone2 TEXT);
INSERT OR IGNORE INTO Store VALUES
  (1, 'Hill Bikes', '555-0101', '555-0102'), (2, 'Lake Cycles', NULL, '555-0103'),
  (3, 'Town Wheels', '555-0104', '555-0104'), (4, 'Valley Bikes', NULL, NULL);
