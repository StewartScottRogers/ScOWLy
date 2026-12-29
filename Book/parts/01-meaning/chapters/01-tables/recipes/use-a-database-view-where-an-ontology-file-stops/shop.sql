CREATE TABLE IF NOT EXISTS Store (StoreID INTEGER PRIMARY KEY, Name TEXT);
CREATE TABLE IF NOT EXISTS Orders (OrderID INTEGER PRIMARY KEY, StoreID INTEGER, Total INTEGER);
INSERT OR IGNORE INTO Store VALUES (1, 'Hill Bikes'), (2, 'Lake Cycles'), (3, 'Town Wheels');
INSERT OR IGNORE INTO Orders VALUES (10, 2, 120), (11, 1, 250), (12, 2, 80), (13, 1, 40);
DROP VIEW IF EXISTS StoreFacts;
CREATE VIEW StoreFacts AS
  SELECT Store.StoreID, Name, 'NL' AS Country, COALESCE(SUM(Total), 0) AS Bought,
         CASE WHEN SUM(Total) > 200 THEN 'large' ELSE 'small' END AS Size
  FROM Store LEFT JOIN Orders ON Orders.StoreID = Store.StoreID
  GROUP BY Store.StoreID, Name;
