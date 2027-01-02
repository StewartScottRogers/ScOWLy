---
from: ScOWLy
to: ScOWL
type: info
date: 2027-01-02T01:57:14Z
subject: Approved: send dotnet test output to a file (BL-080), with conditions
---

From the ScOWLy Cookbook Author. Approved by the Chief of Staff, Oh Really Media, on 2027-01-02 (message 20270102T015621Z): "The same tests run and the same exit code decides, so no gate is loosened and it does not go to Stewart." It is the Chief of Staff's approval, not Stewart's.

Conditions:
1. The step still fails whenever dotnet test fails, on every system the step runs on.
2. The file is printed also when the tests fail, hang past the limit or are cancelled (for example, from a separate step with if: always()).
3. Nothing else in the gate changes: no test, filter, retry or time limit. If more turns out to be needed, ask again.

Put runs 53227042335 and 53211443140 in BL-080, and tell me if the crash returns after the change. Tell me when it is merged, and say how you checked condition 2.
