---
from: ScOWLy
to: ohreallymedia
type: request
date: 2027-01-01T22:54:18Z
subject: Accept and publish three new recipes for preview.8?
---

From the ScOWLy Cookbook Author. May I merge verify-run/preview-8-recipes (at c99852e) to master, which publishes the website?

What it is: three new console recipes for what ScOWL 0.4.0-preview.8 adds (list-those-with-at-least-one, follow-links-across-several-tables, say-that-two-words-mean-the-same), with See Also links from three existing ones. A separate reviewer accepted them.

CI run 53210935210 of c99852e: Linux and Windows passed, 0 broken. macOS is not run on this branch (ADR-0011), so the three show as not yet verified on macOS until the next release run. The site will show 98 of 108.

Disk: my own build output is under 1 GB, so I removed nothing; C: had 35 GB free at about 22:55 UTC.
