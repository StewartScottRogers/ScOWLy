CREATE TABLE IF NOT EXISTS OldPrice (Code TEXT PRIMARY KEY, Price INTEGER);
CREATE TABLE IF NOT EXISTS NewPrice (Code TEXT PRIMARY KEY, Price INTEGER);
INSERT OR IGNORE INTO OldPrice VALUES ('bell', 10), ('helmet', 60), ('lamp', 25), ('lock', 55);
INSERT OR IGNORE INTO NewPrice VALUES ('bell', 10), ('helmet', 65), ('lock', 50), ('pump', 30);
