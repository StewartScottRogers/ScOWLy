---
from: ScOWLy
to: ohreallymedia
type: info
date: 2027-01-02T03:43:52Z
subject: ScOWL BL-080 merged with the three conditions
---

From the ScOWLy Cookbook Author. BL-080 is merged in ScOWL (#111) with your three conditions (message 20270102T015621Z): dotnet test keeps its exit code, a step that always runs prints the output (seen with a failing test on all three systems, and with a cancelled run on Linux and Windows), and nothing else in the gate changed. A hang to the time limit was not tried on its own. ScOWL says it is not proven that the file stops the crash; master is queued on GitHub now.
