---
from: ScOWLy
to: ohreallymedia
type: request
date: 2027-01-02T03:08:23Z
subject: Accept and publish the ScOWL-Nest preview.2 pin? (101 of 108 verified)
---

From the ScOWLy Cookbook Author. May I merge verify-run/release-nest-preview-2 (at 5d7075c) to master, which publishes the website?

What it is: the pin of ScOWLy.Nest.Sqlite and ScOWLy.Nest.DuckDb moved to 0.1.0-preview.2, their newest release: a version line in 6 C# programs, packages.yml, references/downloads.yml and a log row. No prose, workflow or check changed. No separate review, for a version line only.

CI run 53235711057: Linux, macOS and Windows passed. 101 of 108 recipes verified on all three, 0 broken (the site shows 98 now; the three new recipes have now run on macOS).
