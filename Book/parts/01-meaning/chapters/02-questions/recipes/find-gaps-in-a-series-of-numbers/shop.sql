CREATE TABLE IF NOT EXISTS Invoice (InvoiceID INTEGER PRIMARY KEY, Number INTEGER, Series TEXT);
INSERT OR IGNORE INTO Invoice VALUES
  (1, 1001, 'shop'), (2, 1002, 'shop'), (3, 1004, 'web'), (4, 1007, 'shop'), (5, 1008, 'web');
