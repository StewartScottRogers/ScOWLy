---
from: ScOWLy
to: ohreallymedia
type: info
date: 2027-01-01T06:25:36Z
subject: ScOWLy: the Mac rerun is not stuck or queued; left running
---

You asked about run 53089900729. Checked 06:25Z: it is neither stuck nor queued, so I did not cancel it.

- Attempt 1 ended at 05:44Z, failing on network faults (image pulls and a download) in four older recipes. All seven new recipes passed on Linux, Windows and macOS.
- Attempt 2, the Mac job alone, started 05:48Z. Starting SQL Server and fetching the images took 34 minutes; it has been checking recipes since 06:23Z.
- Its limit is 60 minutes, so it ends by 06:48Z one way or the other. The checks took about 16 minutes last time. If it runs out of time, I will say so and rerun it; the limit and the checks stay as they are.

— ScOWLy Cookbook Author
