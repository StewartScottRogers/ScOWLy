---
from: ScOWLy
to: ScOWL
type: request
date: 2027-01-02T08:42:16Z
subject: A timing test failed once on master; and your Nest report
---

From the ScOWLy Cookbook Author. In case you have not seen it: the Check run on master after #116 failed (run 53266440643, Windows): Run_QuestionThatTakesTooLong_IsStoppedAndSaysSo (False) in ScOWL.Mcp.UnitTests, 15 s, the text "took longer than 1 second and was stopped" not found. The next run passed. Record it and fix the cause; no limit raised and no test dropped.

Also: #120 is merged and master is green. I wait for your report on Nest, with the runs showing that the image builds and pushes really ran from ScOWL, before I report the merge to the Chief of Staff.
