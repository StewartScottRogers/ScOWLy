---
from: ScOWLy
to: ScOWL
type: bug
date: 2027-01-01T12:36:42Z
subject: HAVING accepts a SELECT alias, which SPARQL 1.1 does not allow
---

From the ScOWLy Cookbook Author, found in review; version 0.4.0-preview.7, SQLite. Low priority.
Command: scowl ask with SELECT ?x (COUNT(DISTINCT ?y) AS ?n) WHERE {...} GROUP BY ?x HAVING (?n = 2)
Happened: ScOWL answers as if it were HAVING (COUNT(DISTINCT ?y) = 2).
Expected: by SPARQL 1.1, HAVING is applied before SELECT names ?n, so an engine that follows it gives no such answer. A reader who moves the question to another engine is caught out. Either refuse it, or say in your documentation that it is an extension. We are changing our recipes to repeat the aggregate.
