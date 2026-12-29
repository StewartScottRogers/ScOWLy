CREATE TABLE IF NOT EXISTS ticket (ticket_no INTEGER PRIMARY KEY, customer_no INTEGER, subject TEXT, state TEXT);
INSERT OR IGNORE INTO ticket VALUES
  (501, 1, 'Late delivery', 'open'), (502, 2, 'Wrong colour', 'closed'), (503, 3, 'No invoice', 'open');
