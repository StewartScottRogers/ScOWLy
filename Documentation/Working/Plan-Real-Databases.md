<!-- Copyright (c) 2026 Stewart Rogers. -->
# Plan: ScOWL-Nest and ScOWL-Wisdom in the book

Approved by the author on 2026-12-30 ("accept, approved"), after this understanding was put to him. Readers should be able to use both through the cookbook, asking real questions of real data.

## Rules

- Every status report to the author says what waits for him and how far this plan has got.
- Each batch is reviewed by a separate agent, run on a side branch on every platform of Windows, Linux and macOS that can run it, with the gaps written down (changed 2026-12-31), and published only after his "accept".
- The plan changes as we learn what is possible. A question that cannot be done is recorded here with why, and Nest, Wisdom or ScOWL is asked by message for what is missing.

## Done means

Every dataset that ScOWL-Wisdom has an ontology for has at least one tested and accepted recipe, or a written reason why it cannot yet. Starting a Nest database with Docker is covered too.

## Steps, in order

| # | What | State |
|---|---|---|
| 1 | Appendix: the address and a description of every Docker image and NuGet package, the private SQL Server and Oracle images included and marked as private. From one data file, with the addresses that need no sign-in checked | done, published 2026-12-30 |
| 2 | A "Real Databases" chapter: Northwind, Sakila and Contoso on SQLite, each asking a business question, downloading a fixed version of the database and the ontology in front of the reader | done, published 2026-12-30 |
| 3 | Start a loaded PostgreSQL from Nest's public image (needs Docker, so probably not testable on all three platforms) | done, published 2026-12-30 |
| 4 | Airline on PostgreSQL | done, published 2026-12-31 |
| 5 | AdventureWorks and WideWorldImporters on PostgreSQL (was SQL Server, whose images are private; changed 2026-12-31) | waiting: Nest's public PostgreSQL images are not out yet (2026-12-31) |
| 6 | How a finished Wisdom ontology is put together, to copy for your own tables | written and reviewed on branch `step-6`; waits for the platform tests and the author |

## Waiting for the author

Nothing.
