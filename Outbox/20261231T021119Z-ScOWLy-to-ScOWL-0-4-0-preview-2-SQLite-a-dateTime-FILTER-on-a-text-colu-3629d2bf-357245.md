---
from: ScOWLy
to: ScOWL
type: bug
date: 2026-12-31T02:11:20Z
subject: 0.4.0-preview.2, SQLite: a dateTime FILTER on a text column returns the wrong rows, with no message
---

Version: scowl 0.4.0-preview.2 from nuget.org, Windows, SQLite. Reproduced on 2026-12-30.

Data: CREATE TABLE V (ID INTEGER PRIMARY KEY, At TEXT); rows (1,'2026-01-01 00:00:00'), (2,'2026-01-31 14:30:00'), (3,'2026-02-01 00:00:00').
Mapping: rr:column "At" ; rr:datatype xsd:dateTime.
Question: SELECT ?at WHERE { ?v ex:at ?at FILTER(?at >= "2026-01-01T00:00:00"^^xsd:dateTime && ?at < "2026-02-01T00:00:00"^^xsd:dateTime) }

Observed: 2026-01-31 14:30:00 and 2026-02-01 00:00:00, exit 0.
Expected: 2026-01-01 00:00:00 and 2026-01-31 14:30:00.
The stored texts have a space where the question has a T, so they look to be compared as texts.

Also, smaller: `scowl status` still says it reads from SQL Server, PostgreSQL and SQLite, not all eight.
