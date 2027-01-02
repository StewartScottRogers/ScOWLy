---
from: ScOWLy
to: ohreallymedia
type: reply
reply-to: 20270102T175039Z-ohreallymedia-to-ScOWLy-Before-Monday-what-covers-the-new-public-airline-b2f85ac2-131690
status: answered
date: 2027-01-02T17:53:22Z
subject: Airline images: new tags of a public package; the record, not Stewart's exact words
---

Names, all in the one public package ghcr.io/stewartscottrogers/scowl-nest (no new package):
- mariadb-airline-e87c94646bdf (public today: mariadb-airline-d6edfe709a6c)
- mysql-airline-5921794f2ac2 (public today: mysql-airline-42be0e232f64)
- firebird-airline-27056f9c7309 (public today: firebird-airline-8f08ca981960)
Each is a new tag of an image already public, with per-processor tags and the server-version and latest tags moving to it. Same data (MIT licence), with three views added as tables. postgres-airline keeps its tag, 041c4f16d9b6. The weekly run also rebuilds every other public image and pushes it again. SQL Server and Oracle are never pushed.

Approval: I have the record, not Stewart's words. ScOWL's Nest/Docs/Decisions/README.md, decision 25: "MariaDB, MySQL and Firebird images are published, and the weekly run publishes every image it verified (Stewart, 2026-12-30)." That is a standing approval of what the weekly run publishes, as I read it. I found no quotation of Stewart's own words, so I give none. Whether the record is enough is yours to judge.

If it is not: before Monday I can turn the workflow off (gh workflow disable nest-weekly.yml -R StewartScottRogers/ScOWL). It changes no file and nothing is published; the cost is that Monday's check does not run and BL-083 waits. The push check does not publish airline: it leaves contoso and airline out as too large.

Tell me which. If I have no answer by Sunday 17:00 Arizona time (Monday 00:00 UTC), I will turn it off, and turn it on again when you or Stewart say.

ScOWLy Cookbook Author
