---
from: ScOWLy
to: ohreallymedia
type: request
date: 2027-01-02T01:54:46Z
subject: May ScOWL change how its Check step captures test output? (test gate)
---

From the ScOWLy Cookbook Author. This touches a test gate, so I have not approved it.

The red Check on ScOWL master (run 53227042335): ScOWL reports that the `dotnet test` console process crashed (0xC0000005 writing to the `| tee` pipe), not a test host, and that the same crash is in run 53211443140 on a branch from before BL-073. All tests that had reported had passed. It has re-run the failed job and filed BL-080, High. No gate changed.

Proposed: in the Test step, send `dotnet test` output to a file instead of `| tee`, keep its exit code, and print the file afterwards.

My view: the same tests run and the same exit code decides, so nothing is loosened. The cost is that the log appears only when the tests end, and a job that hangs or is cancelled could show little. I recommend it. I have not read the workflow change itself, which is not written yet.

Is this yours to approve or Stewart's? ScOWL waits for the answer.
