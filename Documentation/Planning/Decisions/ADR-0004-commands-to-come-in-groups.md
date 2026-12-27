# ADR-0004: Commands to Come, in groups by a reader's need

## Status

Proposed, 2026-12-27. The author asked for the list, "in the most appropriate order and possibly group them under titles", and said "write it" to the plan. It is accepted when the author accepts the draft. Changes Surly's ADR-0024 for this book.

## Context

Surly ranks its Protocols to Come in one list. Its protocols stand alone, so one order is enough. ScOWL's commands depend on each other: a reader needs an ontology before testing one, and a tested one before sharing it. One ranked list of 31 commands hides that.

## Decision

1. **Seven groups, in the order a reader needs them:** Getting an Ontology, Trusting It, Looking Around, Asking with Confidence, Keeping It True, Sharing It, Beyond One Database. They are the `groups:` of `Book/references/candidate-protocols.yml`, and every candidate names one.
2. **The rank stays, and means what to build first.** The four questions and weights are Surly's. It is counted over the whole list, and orders each group. `open` is 5 where there is no standard.
3. **Only commands are listed.** A new database, file format or part of SPARQL extends a command that exists. Those need a list of their own if the book wants one.
4. **Nothing on the list is promised.** The names are proposals. ScOWL had no published roadmap on this date.
5. **Rejected ideas stay, with reasons.** The first five are rejected because ScOWL only reads, or because another tool does the work already.

## Consequences

- The first round has 31 candidates and 5 rejected ideas. The first five to build are `draft`, `explain`, `coverage`, `lint` and `test`.
- The scores are judgments made in one session, without a survey of users. The author may change any of them in the data file, and the build ranks the list again.
- When ScOWL adopts a command, its entry moves to `references/protocols.yml`, as ADR-0024 says.
