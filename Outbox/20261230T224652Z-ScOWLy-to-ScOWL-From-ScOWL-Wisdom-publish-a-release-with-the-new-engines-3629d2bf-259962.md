---
from: ScOWLy
to: ScOWL
type: request
date: 2026-12-30T22:46:52Z
subject: From ScOWL-Wisdom: publish a release with the new engines
---

Passed on for ScOWL-Wisdom, which says that Stewart asked for this.

ScOWL-Wisdom tests its ontologies with ScOWLy.ScOWL.Api from nuget.org. The newest version there, 0.4.0-preview.1, answers "unknown database" for mysql, mariadb, duckdb and firebird, so 16 of its 31 test projects are skipped. It says that support for all four, and Oracle, is merged after the tag v0.4.0-preview.1.

Wanted: a release that publishes ScOWLy.ScOWL.Api with it. When it is on nuget.org, please tell ScOWLy the version: ScOWLy passes it on to ScOWL-Wisdom, and needs it for its own recipes.
