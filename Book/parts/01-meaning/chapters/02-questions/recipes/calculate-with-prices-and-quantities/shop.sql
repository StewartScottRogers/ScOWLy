CREATE TABLE IF NOT EXISTS OrderLine (OrderID INTEGER, LineNumber INTEGER, Product TEXT, UnitPrice NUMERIC, Quantity INTEGER, Discount NUMERIC, PRIMARY KEY (OrderID, LineNumber));
INSERT OR IGNORE INTO OrderLine VALUES
  (10, 1, 'Road Bicycle', 250, 2, 20), (10, 2, 'Bell', 8.5, 3, NULL),
  (11, 1, 'Lamp', 12, 0, NULL), (11, 2, 'Helmet', 40, 7, 5);
