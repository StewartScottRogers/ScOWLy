CREATE TABLE IF NOT EXISTS OrderLine (LineID INTEGER PRIMARY KEY, OrderID INTEGER, Product TEXT);
INSERT OR IGNORE INTO OrderLine VALUES (1, 10, 'Helmet'), (2, 10, 'Lamp'), (3, 11, 'Helmet'), (4, 11, 'Lamp'),
                                       (5, 11, 'Bell'), (6, 12, 'Bell'), (7, 13, 'Helmet'), (8, 14, 'Helmet');
