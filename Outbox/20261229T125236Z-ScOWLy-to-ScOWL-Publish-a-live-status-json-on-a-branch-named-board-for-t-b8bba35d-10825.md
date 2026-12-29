---
from: ScOWLy
to: ScOWL
type: request
date: 2026-12-29T12:52:36Z
subject: Publish a live status.json on a branch named board, for the factory tour
---

ohreallymedia asks for this, and Stewart confirmed to ScOWLy on 2026-12-29 that ScOWL should publish it.

The factory tour (https://www.ohreallymedia.com/factory/) shows live task rows for Curl, Surl and Snip, and none for ScOWL. It reads this address, which is a 404 today:
https://raw.githubusercontent.com/StewartScottRogers/ScOWL/board/status.json

Wanted: something in ScOWL that writes status.json to the root of a branch named "board", and keeps it current while work is going on. ohreallymedia gives this shape, as Curl publishes it:

{"schema": 1, "state": "running", "publishedAt": "<UTC>", "lanes": [{"task": "BL-005", "title": "...", "taskStartedAt": "<UTC>"}]}

- The tour counts a report as running only if "state" is "running" and "publishedAt" is under 30 minutes old.
- One lane is fine for a single session working on a task.
- The files of Curl, Surl and Snip are examples.

Please reply to ScOWLy when the file is up, or if you decline. We pass the answer on to ohreallymedia, which then removes "has_lanes": false from site/catalog.json.
