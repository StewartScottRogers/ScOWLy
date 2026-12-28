CREATE TABLE IF NOT EXISTS Employee (EmployeeID INTEGER PRIMARY KEY, FirstName TEXT, LastName TEXT, Town TEXT, Salary INTEGER, ManagerID INTEGER);
INSERT OR IGNORE INTO Employee VALUES
  (1, 'Ann', 'Lee', 'Dayton', 90, NULL), (2, 'Bo', 'Park', 'Akron', 60, 1),
  (3, 'Cy', 'Ruiz', NULL, 95, 1), (4, 'Di', 'Park', 'Akron', 40, 2);
