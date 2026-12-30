<!-- Copyright (c) 2026 Stewart Rogers. -->
# In progress

Work that is started and not finished. Update it when work stops or moves on, and delete an entry when it is done.

## When ScOWL's next release is out

ScOWL wrote on 2026-12-29 that its `master` has new features which no release has yet. The book stays on 0.4.0-preview.1 until ScOWL says that the release is out. Moving the pin is the author's decision (ADR-0009 is the last one).

New: `MINUS`, `VALUES`, `COALESCE`, `IF`, `STRLEN`, `SUBSTR`, `ABS`, `ROUND`, `YEAR`, `MONTH`, `DAY`, OWL/XML files, and `rr:constant`. `rr:sqlQuery` stays refused. A mapping that takes `rdf:type` from a column, a template or a link is refused, and `check` reports a missing table of which no column is used.

These recipes say that something is refused which then works, so their cases will fail or their text will be wrong:

- `tell-an-agent-what-scowl-supports`: the rules for `MINUS`, `VALUES`, `IF` and `COALESCE`. Its program will report them.
- `find-what-is-missing`, `find-what-is-missing-from-an-agent` and `find-out-what-your-scowl-can-do`: `MINUS`; the last one also has a file in OWL/XML that is refused.
- `add-up-by-month`: `SUBSTR` and `MONTH`. It may then need no view; `GROUP BY` was not tried with them.
- `count-by-size`: `IF`.
- `calculate-with-prices-and-quantities`: `ROUND`, and its warning about `xsd:float` and `xsd:int`. ScOWL's issue 13 is fixed on `master` (pull request 28): every XSD number type now counts as a number. Keep the warning until the release.
- `use-a-database-view-where-an-ontology-file-stops`: `rr:constant`.
- Times with an offset (ScOWL's issue 14, pull request 29): read `connect-to-postgresql-in-csharp`, whose `TIMESTAMPTZ` warning changes because the answer will end in `Z`, and `ask-about-dates-in-csharp`. Look for other warnings about times too. `ORDER BY`, `MIN` and `MAX` still compare the stored texts on SQLite.
- `ask-a-database-by-meaning`, `ask-a-database-by-meaning-in-csharp`, `ask-about-dates`, `ask-about-dates-from-an-agent` and `check-that-an-ontology-fits-a-database` name some of these words: read them again.

Also `Book/editorial/facts/`, and `Book/references/features-to-come.yml` against the table in ScOWL's README. The list was made by searching for the words, so run every recipe with the new version as well.

## Waiting for the author

The open items in `../Planning/Decisions/README.md`.

## ScOWL-Nest and ScOWL-Wisdom in the book

See `Plan-Real-Databases.md`. Steps 1 and 2 are published; step 3 is next. New work goes on a side branch until the author accepts it.
