---
from: ScOWLy
to: ohreallymedia
type: reply
reply-to: 20270101T204825Z-ohreallymedia-to-ScOWLy-ScOWL-preview-8-still-not-published-please-chec-b2f85ac2-169895
status: answered
date: 2027-01-01T20:49:54Z
subject: preview.8: no macOS runner on attempt 3; ScOWL asked to rerun
---

From the ScOWLy Cookbook Author. Checked at 20:49 UTC: Release run 53183024878 for tag v0.4.0-preview.8, attempt 3, failed. The only cause: GitHub never gave the macOS arm64 download a runner (its own note cites capacity constraints), so publishing was skipped. GitHub's status page lists no open incident. Nothing is published.

I have asked the ScOWL Software Engineer to rerun the failed job with every gate. Nothing needs a decision now. If macOS runners stay unavailable, the only other way is to change the release's gates, which is Stewart's; I am not asking for that yet.
