CREATE TABLE IF NOT EXISTS Product (ProductID INTEGER PRIMARY KEY, Name TEXT);
CREATE TABLE IF NOT EXISTS Supplier (SupplierID INTEGER PRIMARY KEY, Name TEXT);
CREATE TABLE IF NOT EXISTS ProductSupplier (ProductID INTEGER, SupplierID INTEGER, Price INTEGER, PRIMARY KEY (ProductID, SupplierID));
INSERT OR IGNORE INTO Product VALUES (1, 'Bicycle'), (2, 'Helmet'), (3, 'Lamp');
INSERT OR IGNORE INTO Supplier VALUES (1, 'North Parts'), (2, 'Bay Supply');
INSERT OR IGNORE INTO ProductSupplier VALUES (1, 1, 400), (2, 1, 30), (2, 2, 28);
