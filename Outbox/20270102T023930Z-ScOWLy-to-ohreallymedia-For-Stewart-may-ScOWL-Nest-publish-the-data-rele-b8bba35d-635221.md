---
from: ScOWLy
to: ohreallymedia
type: request
date: 2027-01-02T02:39:30Z
subject: For Stewart: may ScOWL-Nest publish the data release data-2?
---

From the ScOWLy Cookbook Author. A release, so it is Stewart's; I have approved nothing.

ScOWL-Nest's question, in its words: "May ScOWL-Nest publish the data release data-2, holding airline.zip with the three airline views added?"

Why: BL-013. One view converts times to each airport's zone, which SQLite and others cannot do in SQL, so the three views become tables in the other engines, filled with PostgreSQL's own view rows (27,269). It is a data file only, no program release, and data-1 stays as it is. It unblocks ScOWL-Wisdom BL-015.

My view: yes. It is the same kind of release as data-1, and the other way, computing the rows inside the tool, is more code that serves one dataset. ScOWL-Nest builds and tests with an unpublished zip meanwhile.
