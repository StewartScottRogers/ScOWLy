CREATE TABLE IF NOT EXISTS Store (StoreID INTEGER PRIMARY KEY, Name TEXT, City TEXT, Code TEXT);
INSERT OR IGNORE INTO Store VALUES
  (1, 'Valley Bikes', 'Zwolle', '9'), (2, 'corner Cycles', 'Delft', '10'), (3, 'Town Wheels', NULL, '2'),
  (4, 'Éclair', 'delft', '11'), (5, 'apple Bikes', 'Zwolle', '1');
