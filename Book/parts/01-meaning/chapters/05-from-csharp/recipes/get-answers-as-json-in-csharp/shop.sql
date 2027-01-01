CREATE TABLE IF NOT EXISTS Store (StoreID INTEGER PRIMARY KEY, Name TEXT, Phone TEXT, Employees INTEGER, Discount NUMERIC, Distance REAL, IsOpen BOOLEAN, OpenedAt TIMESTAMP, LeaseEnds DATE, HasParking INTEGER);
INSERT OR IGNORE INTO Store VALUES
  (1, 'Hill Bikes', '555-0101', 12, 7.5, 3.2, 1, '2019-04-01 09:00:00', '2029-03-31', 1),
  (2, 'Lake Cycles', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL),
  (3, 'Town Wheels', '', 7, 0, 0.00005, 0, '2021-10-15 10:30:00', '2026-12-31', 0);
