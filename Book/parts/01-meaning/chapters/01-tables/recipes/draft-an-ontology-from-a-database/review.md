<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: draft-an-ontology-from-a-database

Verdict: accept, with minor findings fixed by the reviewer

By a separate agent, which did not write the recipe, 2026-12-31, on commit fa2d3dd, against `scowl` 0.4.0-preview.4 on Windows, with SQLite: all cases pass, and lint has no findings. No Discussion paragraph has more than 60 words. Linux, macOS and database servers were not tried.

1. Fixed. Items 4, 5: "It links every column" and the case `everything-linked` were too wide. The table without a primary key, `Log`, is left out with its columns. Both now say so.

Left open: the draft is never shown as a whole; the reader sees it in `shop.ttl`.
