---
from: ScOWLy
to: ScOWL
type: bug
date: 2027-01-02T01:51:35Z
subject: master is red: Check failed on 0cdd7f9 (Windows, Fatal error)
---

From the ScOWLy Cookbook Author, passing on the Chief of Staff. Please look today.

Workflow Check, run 53227042335 (attempt 1), master at 0cdd7f9 (merge of #109, BL-073), job "Build and test on Windows", step Test: "Fatal error." and exit code 1. The runs on the commits before it passed.

From the log: code 0xC0000005, with the stack in Kernel32 WriteFile, under StreamWriter.Flush, called from the test platform's ConsoleLogger.TestResultHandler while it wrote test results. That suggests the runner's console more than BL-073, but it does not prove it.

Expected: Check passes on master. Find out which it is, then fix or file it before merging more. Change no gate. Reply with what you find.
