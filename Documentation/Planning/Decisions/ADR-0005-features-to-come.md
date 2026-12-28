# ADR-0005: Features to Come, a second list beside Commands to Come

## Status

Accepted, 2026-12-27. The author asked for it: "creat the "Features to Come" page and lets work it ou the sam eway we did for commands". The author accepted the draft: "accept".

## Context

ADR-0004 lists commands only. Most of what ScOWL lacks is not a command: another database, another file format, or a part of SPARQL that `ask` refuses. They had no place.

## Decision

1. **A second appendix, Features to Come**, in the book and on the contents page. Its data is `Book/references/features-to-come.yml`. A new command still goes in `candidate-protocols.yml`.
2. **Nine groups, in the order ScOWL does its work:** Getting ScOWL, Connecting to a Database, Reading Ontology Files, Linking Tables, Understanding More of an Ontology, Asking Richer Questions, Reading the Answers, Working Safely, Working with AI Agents. Commands to Come follows a reader's needs. A feature extends a step that exists, so the steps are the better order here.
3. **Each entry says what ScOWL does today**, tried with the pinned program or read in its README or source. A re-pin checks these lines again.
4. **Scores, ranks and rejected ideas** work as in ADR-0004, and one piece of code builds both lists.

## Consequences

- The first round has 43 candidates and 5 rejected ideas. The first five to build are a package to install, text matching, PostgreSQL, "either, or", and parts of a date.
- PostgreSQL left the list the same day, when the book moved to ScOWL `f518cf9`, which answers from it.
- The scores are judgments made in one session, without a survey of users.
- Trying each feature first took some off the list, because ScOWL has them: narrower properties, and counting without repeats.
