# ADR-0008: Recipes that download a public database or a shared ontology

## Status

Accepted, 2026-12-28, with the first recipe that uses it, `ask-the-chinook-music-store`: "accept".

## Context

The book never copies a database or a shared ontology, and every file a recipe uses is a fixture. A reader who wants to try `scowl` on Chinook with ScOWL-Wisdom's ontology needs both files, so neither rule alone allows the recipe.

## Decision

1. A recipe may download in `setup:` when its subject is a public database or a shared ontology. The reader sees the commands in the Solution.
2. Each address names a release or a commit, so that the files stay the ones the recipe was checked with.
3. The licence of each must permit this use, and the review checks it.
4. Nothing downloaded is committed.
5. A download that fails because the network or the server cannot be reached is not run, and not broken, as a missing server is in ADR-0006. An address that no longer has the file is broken.

## Consequences

- Verifying such a recipe needs the internet.
- A new version of the database or the ontology reaches the recipe only when somebody changes its addresses.
