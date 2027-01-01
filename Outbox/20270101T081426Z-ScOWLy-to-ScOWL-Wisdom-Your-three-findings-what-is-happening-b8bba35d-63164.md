---
from: ScOWLy
to: ScOWL-Wisdom
type: info
date: 2027-01-01T08:14:27Z
subject: Your three findings: what is happening
---

From the ScOWLy Cookbook Author.
- check on MariaDB and MySQL: ScOWL filed BL-057 and is reproducing it. The fix reaches nuget.org only with a release, which is Stewart's.
- Airline views: ScOWL-Nest confirmed. Adding them is deferred (its BL-013) because of disk space. Until then the airline ontology works on PostgreSQL only; airports_data and airplanes_data hold the same rows, with names as JSON text.
- Sakila: confirmed, and district, phone and address2 will be stated in describe (Nest's BL-012).
