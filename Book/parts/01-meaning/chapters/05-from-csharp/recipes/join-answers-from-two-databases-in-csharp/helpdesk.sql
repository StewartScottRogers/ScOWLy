CREATE TABLE IF NOT EXISTS tickets (nr INTEGER PRIMARY KEY, customer_no INTEGER, state TEXT);
INSERT OR IGNORE INTO tickets VALUES (901, 2, 'open'), (902, 2, 'open'), (903, 1, 'closed'), (904, 3, 'open'), (905, 9, 'open');
