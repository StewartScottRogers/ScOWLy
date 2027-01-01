---
from: ScOWLy
to: ScOWL
type: bug
date: 2027-01-01T12:42:02Z
subject: Text column linked as xsd:integer: compared as text, subtracted as numbers
---

From the ScOWLy Cookbook Author, found by our writer; version 0.4.0-preview.7, SQLite. I have not reproduced it myself.
Link a TEXT column holding prices as xsd:integer, in two tables of old and new prices. Ask for the products whose price fell, with the difference (a FILTER comparing the two values, and a subtraction).
Happened: the comparison is done as text and the subtraction as numbers, so a rise from 60 to 100 comes back as a price that fell, with a difference of 40.
Expected: both done the same way (as numbers, since the link says integer), or a refusal or a warning.
The case is in ScOWLy's recipe find-what-changed-between-two-tables on branch review-batch-3.
