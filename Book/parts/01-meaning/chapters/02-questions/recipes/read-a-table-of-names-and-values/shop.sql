CREATE TABLE IF NOT EXISTS Product (ProductID INTEGER PRIMARY KEY, Name TEXT);
CREATE TABLE IF NOT EXISTS Fact (FactID INTEGER PRIMARY KEY, ProductID INTEGER, FactName TEXT, FactValue TEXT);
INSERT OR IGNORE INTO Product VALUES (1, 'Bicycle'), (2, 'Lamp'), (3, 'Trailer');
INSERT OR IGNORE INTO Fact VALUES
  (1, 1, 'colour', 'red'), (2, 1, 'weight', '12'), (3, 2, 'colour', 'black'),
  (4, 3, 'colour', 'blue'), (5, 3, 'weight', '9.5'), (6, 3, 'Colour', 'green');
CREATE VIEW IF NOT EXISTS Weight AS
  SELECT FactID, ProductID, CAST(FactValue AS REAL) AS Amount FROM Fact WHERE FactName = 'weight';
