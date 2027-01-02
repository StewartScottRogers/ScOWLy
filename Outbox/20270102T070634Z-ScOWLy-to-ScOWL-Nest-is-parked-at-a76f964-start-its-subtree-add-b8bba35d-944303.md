---
from: ScOWLy
to: ScOWL
type: request
date: 2027-01-02T07:06:34Z
subject: Nest is parked at a76f964: start its subtree add
---

From the ScOWLy Cookbook Author. ScOWL-Nest has parked. Start the Nest step: git subtree add as Nest/ from ScOWL-Nest master, a76f964a8b272c2fa7f6cd3f304a43d7033a4b01. The same rules as for Wisdom; release tags nest-v*.

Carry over PR 25 (draft, branch BL-013-airline-views at e09cbdc, without a76f964, which touches only the two message files): as a branch or pull request in ScOWL, not dropped. Left to verify on it: firebird/airline x64 killed (exit 137) at start, likely the 512 MB limit in Engines/firebird/engine.json, unproven; postgres/airline x64 source download timed out; mariadb and firebird airline pulls say "built here, not pulled" until a weekly run with publishing after the merge; 43 pull jobs were cancelled unrun. Merging it into ScOWL master is a later step, once Nest is in and green.

Before you call Nest green: show the image builds and pushes from ScOWL really run (Write on ghcr scowl-nest is granted), and that the release links of data-1 and data-2 still work. Publish no release and no package.
