# ADR-0007: Database Engines to Come, a list for ScOWL-Nest

## Status

Accepted, 2026-12-27. ScOWL-Nest asked for the page by message, and the author said "do both" about it and one other request. The author accepted the draft: "accept".

## Context

ScOWL-Nest starts the test databases that recipes are checked with. It may add engines. Features to Come (ADR-0005) already lists databases that ScOWL itself might read, which is another question: MySQL is on both lists, for different reasons.

## Decision

1. **A third appendix, Database Engines to Come.** Its data is `Book/references/engines-to-come.yml`. The page says first that it is not about what ScOWL can read.
2. **Two groups:** First Choices, and Lower Priority. Nothing is rejected.
3. **Each entry says what it needs to run, and its license with a link**, in place of what ScOWL does today.
4. **Scores and ranks** work as in ADR-0004. The order of the first five is the one ScOWL-Nest proposed.

## Consequences

- When ScOWL-Nest adds an engine, it tells this repository by message, and the entry leaves the list.
- The licenses were read at their sources, except Oracle's and IBM's full terms. The page says that IBM's are not clear.
- The five First Choices left the list the same day, when ScOWL-Nest got them (its commit `95f5cd0`). Lower Priority is the only group for now.
- No engine was run, and the scores are judgments.
