<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# ask facts
Checked against: scowl 0.1.0 (ScOWL f518cf9), 2026-12-27, Windows, SQLite; sums and counts also on PostgreSQL 18 and SQL Server 2022.

## Options
- `--ontology`, `--database`, `--connection`: as for `check`.
- `--query <SPARQL>` or `--query-file <file>`: exactly one.
- `--format csv|json`: csv unless given.
- `--most-answers <number>`: 0 is allowed.

## Output and exit codes
Answers go to standard output, the names first. CSV lines end with a carriage return and a line feed. Messages go to standard error. 0: answered, also with no answers or a shortened list. 1: the question, the files or the database cannot be used. 2: the command line is wrong, such as an unknown format.

## MCP
The tool `ask`, with `query`, required. Always comma-separated values, and at most 200 answers; then the message that there are more follows in the same text, and `isError` is false. A refused question has `isError` true. A tool that does not exist is a protocol error, not a result.

## Gotchas
- A class finds its narrower classes only when the file with `rdfs:subClassOf` is given.
- `BIND`, `ASK` and `||` are refused. `COUNT` and `SUM` work.
- A question that reads a missing file prints an absolute path: do not match all of it.
- Without `ORDER BY`, do not depend on the order of the answers.
- `--query` with full addresses in `<...>` needs no prefix, and works inside double quotes in cmd.exe and sh.
- `GROUP BY ?name` merges two things with one name. Group by the thing and its name.
- A join to something with many values, such as an order's items, adds the order once for each, and leaves out an order that has none. `DISTINCT` does not repair a `SUM`; `COUNT(DISTINCT ?order)` is right.
- `SUM` and `COUNT` of nothing are 0, `MIN` and `MAX` are empty. `AVG` of nothing is 0, also for a group.
- `SUM` of text: on SQLite, the number at the start of each text, or 0 if there is none; an error on PostgreSQL and SQL Server.
- `AVG` of 590 over 6: 98.3333333333333 on SQLite, 98.3333333333333333 on PostgreSQL, 98.333333 on SQL Server.
- `COUNT(*)` gives 1 for a group that only `OPTIONAL` keeps. `COUNT(?order)` gives 0.
- `FILTER` inside `OPTIONAL` keeps every group. After it, the groups without a match are gone.
- `HAVING (?sum < 100)` leaves out a group whose sum is printed as 0 because nothing was added. Probably a fault in ScOWL; not reported yet.
- `HAVING` takes the name after `AS` or the calculation. `ORDER BY` takes the name only.

## Recipes
ask-a-database-by-meaning, add-up-by-meaning, ask-a-database-by-meaning-from-an-agent
