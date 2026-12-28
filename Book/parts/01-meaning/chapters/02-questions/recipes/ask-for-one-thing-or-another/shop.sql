CREATE TABLE IF NOT EXISTS Product (ProductID INTEGER PRIMARY KEY, Name TEXT, Colour TEXT, Price INTEGER);
INSERT OR IGNORE INTO Product VALUES
  (1, 'Bicycle', 'red', 900), (2, 'Lamp', 'black', 30), (3, 'Helmet', 'red', 60),
  (4, 'Bell', NULL, 8), (5, 'Sticker', 'red', 1), (6, 'Pump', 'blue', 20), (7, 'Basket', 'white', 45), (8, 'Ribbon', 'red', NULL);
