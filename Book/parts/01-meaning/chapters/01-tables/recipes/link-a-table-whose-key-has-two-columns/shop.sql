CREATE TABLE IF NOT EXISTS OrderLine (OrderID INTEGER, LineNumber INTEGER, Product TEXT, Quantity INTEGER,
                                      PRIMARY KEY (OrderID, LineNumber));
CREATE TABLE IF NOT EXISTS Delivery (DeliveryID INTEGER PRIMARY KEY, OrderID INTEGER, LineNumber INTEGER, Day TEXT);
INSERT OR IGNORE INTO OrderLine VALUES (10, 1, 'Helmet', 2), (10, 2, 'Lamp', 4), (11, 1, 'Helmet', 5);
INSERT OR IGNORE INTO Delivery VALUES (100, 10, 1, '2026-03-02'), (101, 10, 2, '2026-03-05'), (102, 11, 1, '2026-03-06');
