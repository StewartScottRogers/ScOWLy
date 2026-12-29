CREATE TABLE IF NOT EXISTS Store (StoreID INTEGER PRIMARY KEY, Name TEXT, StateCode INTEGER);
CREATE TABLE IF NOT EXISTS State (Code INTEGER PRIMARY KEY, Label TEXT);
INSERT OR IGNORE INTO Store VALUES (1, 'Hill Bikes', 1), (2, 'Lake Cycles', 2), (3, 'Town Wheels', 9), (4, 'Valley Bikes', NULL);
INSERT OR IGNORE INTO State VALUES (1, 'open'), (2, 'closed');
