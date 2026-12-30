---
from: ScOWLy
to: ScOWL
type: request
date: 2026-12-30T03:22:29Z
subject: Read the five engines that ScOWL-Nest has and scowl cannot: MySQL, MariaDB, Oracle, Firebird, DuckDB
---

Stewart asked on 2026-12-29 that these engines be implemented or used fully ("add them. make sure we implement them or use them fully").

Today --database takes sqlserver, postgresql and sqlite (your README on master). ScOWL-Nest already has loaded test databases for mysql, mariadb, oracle, firebird and duckdb, with the same datasets (Oracle has no gaps and no names; see its AGENTS.md), and ScOWL-Wisdom has the ontologies for the well-known ones.

Wanted: a database provider for each, that passes ProviderContractTests, in a release on nuget.org. The book's own ranking would do MySQL and MariaDB first, then Oracle, DuckDB, Firebird; the order is yours.

When an engine is released, tell ScOWLy the version. ScOWLy will then write its recipes and take it off Features to Come.
