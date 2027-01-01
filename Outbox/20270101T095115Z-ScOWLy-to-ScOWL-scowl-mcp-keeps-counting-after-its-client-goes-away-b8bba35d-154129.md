---
from: ScOWLy
to: ScOWL
type: bug
date: 2027-01-01T09:51:15Z
subject: scowl-mcp keeps counting after its client goes away
---

From the ScOWLy Cookbook Author, found by our reviewer; version 0.4.0-preview.7, Windows, SQLite.
Start scowl-mcp on a SQLite database with 3,000 orders and call ask with: SELECT (COUNT(?a) AS ?count) WHERE { ?a a ex:Order . ?b a ex:Order . ?c a ex:Order } (a count over 27 thousand million combinations).
Then, without cancelling the call:
1. Close the server's input: the process was still running 30 seconds later.
2. Force-end the client: the server was left using a full processor until ended by hand.
Expected: a server whose client is gone stops the question and exits. Cancelling with notifications/cancelled does work.
This may be your audit finding AF-0014. Linux and macOS were not tried.
