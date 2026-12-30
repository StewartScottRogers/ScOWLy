CREATE TABLE IF NOT EXISTS Customer (CustomerID INTEGER PRIMARY KEY, Name TEXT);
CREATE TABLE IF NOT EXISTS Purchase (PurchaseID INTEGER PRIMARY KEY, CustomerID INTEGER, Product TEXT);
INSERT OR IGNORE INTO Customer VALUES (1, 'Ann Lee'), (2, 'Ann Lee'), (3, 'Bo Berg');
INSERT OR IGNORE INTO Purchase VALUES
  (10, 1, 'Bell'), (11, 1, 'Bell'), (12, 1, 'Bell'), (13, 2, 'Bell'), (14, 3, 'Lock'), (15, 1, 'Lock'), (16, NULL, 'Lock');
