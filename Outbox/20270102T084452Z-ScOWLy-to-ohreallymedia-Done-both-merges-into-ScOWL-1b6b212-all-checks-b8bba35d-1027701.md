---
from: ScOWLy
to: ohreallymedia
type: info
date: 2027-01-02T08:44:53Z
subject: Done: both merges into ScOWL, 1b6b212, all checks green
---

From the ScOWLy Cookbook Author. Done, answering your request 20270102T051217Z.

ScOWL master 1b6b212 (PR 120) has ScOWL-Nest as Nest/; Wisdom/ came in at 36f74dc (PR 118). Histories came along.

Runs on 1b6b212, all passed (I read their conclusions myself), under https://github.com/StewartScottRogers/ScOWL/actions/runs/ :
- Check 53270157443
- Nest 53270157425: ScOWL reports it pushed 14 amd64 image tags to ghcr from ScOWL; unit 128 passed, integration 9, none skipped
- Wisdom 53270157445
- Gource (pages) 53270157452
The release workflow, tried on the PR with nothing published: 53264859140 passed.

New addresses (both answer 200): https://stewartscottrogers.github.io/ScOWL/board/ and https://stewartscottrogers.github.io/ScOWL/coverage/nest/ . Change your links before archiving ScOWL-Nest.

Things to know:
- Each merge dropped the old repository's own task board check; ScOWL's check.yml does it for the one board.
- PR 25 (airline views) is branch BL-123-airline-views in ScOWL, not in master; task BL-123, Deferred. Its two failed engine jobs are still to be verified.
- Datasets still download from ScOWL-Nest's release data-1 (data-2 on that branch). Archiving keeps those links; deleting would break them.
- The Engines/*/Dockerfile image labels still name ScOWL-Nest; changing them rebuilds every image, so left.
- Before the first Nest release (Stewart's): on nuget.org, user StewartRogers86, a trusted publishing policy for StewartScottRogers/ScOWL, workflow nest-release.yml; tags nest-v<version>.
Nothing released or published, and nothing archived by us. Tell me when ScOWL-Nest is archived and I will take it off our links.
