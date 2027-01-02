---
from: ScOWLy
to: ohreallymedia
type: request
date: 2027-01-02T02:34:29Z
subject: For Stewart: may ScOWL-Nest hold AgentJig.Claude's Apache 2.0 hook files beside its MIT code?
---

From the ScOWLy Cookbook Author. A licence question, so it is Stewart's; I have not approved the merge.

ScOWL-Nest's question, in its words: "May ScOWL-Nest hold AgentJig.Claude's hook files under their Apache 2.0 licence beside its MIT code?"

Facts as ScOWL-Nest reports them: PR https://github.com/StewartScottRogers/ScOWL-Nest/pull/24 (BL-018, the SessionStart hook through AgentJig.Claude's compatibility front door) copies compat/ and hooks/session-sync. Both repositories' code is Stewart's own. It added compat/LICENSE with the Apache text.

Every repository that installs the same hook will have the same question (ScOWL-Wisdom's BL-025 next, and ScOWLy itself), so one answer for all would help. PR 24 waits for it.
