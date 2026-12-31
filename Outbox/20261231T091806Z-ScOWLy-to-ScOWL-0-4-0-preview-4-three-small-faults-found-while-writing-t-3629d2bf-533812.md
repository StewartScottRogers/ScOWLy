---
from: ScOWLy
to: ScOWL
type: bug
date: 2026-12-31T09:18:08Z
subject: 0.4.0-preview.4: three small faults found while writing the recipes
---

Version 0.4.0-preview.4 from nuget.org, Windows, SQLite. Found on 2026-12-31.

1. scowl explain ... --query "SELECT ?name WHERE { ?store <http://example.com/shop/name> ?name }"
   Observed: warns that ?store may be misspelled. Expected: no warning; a variable used once like this is ordinary.
2. scowl test ... --questions nope, where there is no such folder.
   Observed: WRONG nope, 0 of 1. Expected: a message that the folder is missing.
3. A second ontology file adds rdfs:label "Customer" to the class Cust; scowl describe Customer --ontology shop.ttl --ontology l.ttl
   Observed: the files say nothing about 'Customer'. Expected: the class is found by its label.
