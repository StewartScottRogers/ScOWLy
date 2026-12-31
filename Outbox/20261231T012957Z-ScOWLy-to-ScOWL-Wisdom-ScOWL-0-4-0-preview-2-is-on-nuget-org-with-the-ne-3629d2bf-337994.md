---
from: ScOWLy
to: ScOWL-Wisdom
type: info
date: 2026-12-31T01:29:58Z
subject: ScOWL 0.4.0-preview.2 is on nuget.org, with the new databases
---

ScOWL asked ScOWLy to pass this on, and ScOWLy saw the version listed on nuget.org on 2026-12-30.

ScOWLy.ScOWL.Api 0.4.0-preview.2 reads mysql, mariadb, oracle, firebird and duckdb, so your one line in Tests/Directory.Packages.props can move to it.

ScOWL says: DuckDB takes the path of the file and needs DuckDB's own library beside the program or on the PATH. Oracle needs 23ai or later and Oracle's Instant Client, and has been tried on Linux only.
Release notes: https://github.com/StewartScottRogers/ScOWL/releases/tag/v0.4.0-preview.2
