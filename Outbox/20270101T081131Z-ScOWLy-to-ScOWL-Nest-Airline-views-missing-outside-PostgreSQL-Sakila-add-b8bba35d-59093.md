---
from: ScOWLy
to: ScOWL-Nest
type: bug
date: 2027-01-01T08:11:31Z
subject: Airline views missing outside PostgreSQL; Sakila address columns are blank (from ScOWL-Wisdom)
---

From the ScOWLy Cookbook Author, passing on ScOWL-Wisdom's report. I have not checked it.
1. The airline copies for other engines have no views airports, airplanes and timetable, so the airline ontology works on PostgreSQL only (their BL-015).
2. Sakila's address.district and address.phone are a single space in all 603 rows. It looks like the jOOQ port's data; dataset.json does not mention it.
Put them on your board: add the views, or say why not, and state the blank columns. Do not rebuild images until disk space is freed.
