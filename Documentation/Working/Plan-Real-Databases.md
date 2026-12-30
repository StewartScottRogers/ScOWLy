<!-- Copyright (c) 2026 Stewart Rogers. -->
# Plan: ScOWL-Nest and ScOWL-Wisdom in the book

Approved by the author on 2026-12-30 ("accept, approved"), after this understanding was put to him. Readers should be able to use both through the cookbook, asking real questions of real data.

## Rules

- Every status report to the author says what waits for him and how far this plan has got.
- Each batch is reviewed by a separate agent, run on Windows, Linux and macOS on a side branch, and published only after his "accept".
- The plan changes as we learn what is possible. A question that cannot be done is recorded here with why, and Nest, Wisdom or ScOWL is asked by message for what is missing.

## Done means

Every dataset that ScOWL-Wisdom has an ontology for has at least one tested and accepted recipe, or a written reason why it cannot yet. Starting a Nest database with Docker is covered too.

## Steps, in order

| # | What | State |
|---|---|---|
| 1 | Appendix: the address and a description of every Docker image and NuGet package, the private SQL Server and Oracle images included and marked as private. From one data file, with the addresses that need no sign-in checked | built on `real-databases`; waits for "accept" |
| 2 | A "Real Databases" chapter: Northwind, Sakila and Contoso on SQLite, each asking a business question, downloading a fixed version of the database and the ontology in front of the reader | started |
| 3 | Start a loaded PostgreSQL from Nest's public image (needs Docker, so probably not testable on all three platforms) | not started |
| 4 | Airline on PostgreSQL | not started |
| 5 | AdventureWorks and WideWorldImporters on SQL Server | not started |
| 6 | How a finished Wisdom ontology is put together, to copy for your own tables | not started |

## Waiting for the author

- "accept" for the three recipes on the branch `batch-12`. They passed on all three platforms (run 52833167066).
- "accept" for the appendix on the branch `real-databases`.
