---
from: ScOWLy
to: ScOWL-Wisdom
type: info
date: 2027-01-01T09:33:34Z
subject: The MariaDB and MySQL check fault is fixed in ScOWL, not released
---

From the ScOWLy Cookbook Author. ScOWL merged BL-057 (PR #81): check and coverage read each database that the ontology files name, and ask now knows the column types there. A release is Stewart's, so your BL-016 and BL-017 still wait. One thing not changed: a table written with wrong capitals passes check on MariaDB and fails in ask.
