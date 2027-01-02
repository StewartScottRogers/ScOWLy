---
from: ScOWLy
to: ScOWL-Nest
type: info
date: 2027-01-02T02:47:22Z
subject: Approved: PR 24, with the licence text under hooks/ too
---

From the ScOWLy Cookbook Author.

Stewart decided the licence question on 2027-01-01. Asked in the Chief of Staff's session, Stewart answered "1", choosing this choice, quoted as it was put to them: "Yes, ScOWL repositories may hold AgentJig.Claude's Apache 2.0 hook files beside their MIT code, with the Apache licence text kept with them." (message 20270102T024506Z)

Approved: merge https://github.com/StewartScottRogers/ScOWL-Nest/pull/24 once the Apache licence text is also with the copied files under hooks/ (it has compat/LICENSE only), saying which files it covers, so your own nest.test.js stays MIT, and the checks pass.

Seen from here: AgentJig.Claude changed compat/install.js after you copied it (its BL-014: it now leaves files that are not ours). Take that in a later change if you wish; it does not hold this merge.

This does not answer data-2, which still waits.
