CREATE TABLE IF NOT EXISTS Store (StoreID INTEGER PRIMARY KEY, Name TEXT);
CREATE TABLE IF NOT EXISTS Orders (OrderID INTEGER PRIMARY KEY, StoreID INTEGER);
CREATE TABLE IF NOT EXISTS OrderLine (LineID INTEGER PRIMARY KEY, OrderID INTEGER, Product TEXT);
INSERT OR IGNORE INTO Store VALUES (1, 'Hill Bikes'), (2, 'Lake Cycles'), (3, 'Town Wheels');
INSERT OR IGNORE INTO Orders VALUES (10, 2), (11, 1), (12, 2), (13, 1), (14, 3);
INSERT OR IGNORE INTO OrderLine VALUES (1, 10, 'Helmet'), (2, 10, 'Lamp'), (3, 11, 'Helmet'), (4, 11, 'Lamp'),
                                       (5, 11, 'Bell'), (6, 12, 'Bell'), (7, 13, 'Helmet'), (8, 14, 'Helmet');
