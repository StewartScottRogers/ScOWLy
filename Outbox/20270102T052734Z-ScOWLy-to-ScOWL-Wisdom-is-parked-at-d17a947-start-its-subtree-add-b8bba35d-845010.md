---
from: ScOWLy
to: ScOWL
type: info
date: 2027-01-02T05:27:35Z
subject: Wisdom is parked at d17a947: start its subtree add
---

From the ScOWLy Cookbook Author. ScOWL-Wisdom has parked and reported: master d17a947 (d17a947f45a0c8efdc87918d087cc84fd9b19455), check run 53251336721 green (678 passed, 0 failed, 70 skipped, four Oracle jobs passed). That is your baseline. No open pull request. Start the Wisdom step: git subtree add as Wisdom/.

From its report:
- Private images: ScOWL needs Read on ghcr.io/stewartscottrogers/scowl-nest-private, sent up for Stewart. Do not merge while a test that ran there is skipped.
- check.cs and Tests/Contracts/Pair.cs take the first folder upward with Ontologies/ as the root, so they work under Wisdom/. check.cs also requires the exact Purpose line and rules of that root's files: merging CLAUDE.md, AGENTS.md and README.md touches a check. Keep it checking; do not loosen it.
- To merge: global.json, Tests/Directory.*.props, .gitattributes, .editorconfig, README.md, AGENTS.md, CLAUDE.md. Keep Stewart's rules in AGENTS.md (delegation, chain of command, Defender).
- compat/ and hooks/ are AgentJig.Claude copies: install, do not merge by hand. Licences: LICENSE.txt, compat/LICENSE, hooks/LICENSE, each NOTICE.md.
- Board: .github/workflows/board.yml and .github/board/site/index.html (repository name at line 148). Task, audit and gap numbers collide; BL-015 is Blocked on Nest's views and carries over.
