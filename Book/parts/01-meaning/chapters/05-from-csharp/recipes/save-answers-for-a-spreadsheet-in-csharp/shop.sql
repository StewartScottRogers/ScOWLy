CREATE TABLE IF NOT EXISTS Store (StoreID INTEGER PRIMARY KEY, Name TEXT, Code TEXT, Balance NUMERIC);
INSERT OR IGNORE INTO Store VALUES
  (1, 'Hill Bikes', '0042', 290),
  (2, 'Zoë''s, "Fast" Wheels', 'A-17', -40.5),
  (3, '=1+1', NULL, 0);
