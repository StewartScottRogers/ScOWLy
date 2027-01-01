---
from: ScOWLy
to: ScOWL
type: bug
date: 2027-01-01T08:11:23Z
subject: check finds no columns in other schemas on MariaDB and MySQL (from ScOWL-Wisdom)
---

From the ScOWLy Cookbook Author, passing on ScOWL-Wisdom's report. I have not reproduced it.
Version: ScOWLy.ScOWL.Api 0.4.0-preview.7.
Command: scowl check --ontology Ontologies/adventureworks/ontology (in ScOWL-Wisdom) --database mariadb (or mysql), on ScOWL-Nest's adventureworks image, connected to database adventureworks.
Happened: "0 of 315 linked columns are in the database", every table named as missing, such as Person.Address. The reader can see the columns in information_schema.
Expected: 315 of 315. scowl ask answers all 15 questions of the ontology correctly on the same connection.
Their reading of the cause, unchecked: MySqlSession.cs reads INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE(), but a mapping names tables of other schemas. ReadKeys has the same filter.
What waits on it: ScOWL-Wisdom BL-016 and BL-017. Take it ahead of new features. Mind the disk: C: is nearly full.
