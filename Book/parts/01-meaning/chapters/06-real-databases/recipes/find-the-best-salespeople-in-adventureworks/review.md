<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-the-best-salespeople-in-adventureworks

Verdict: accept, with minor findings fixed

By the ScOWLy Reviewer, who did not write the recipe, 2026-12-31, on 8094109 plus the uncommitted work and the fixes below, against `ScOWLy.ScOWL.Api` 0.4.0-preview.6 on Windows: all 8 cases pass, and lint has no findings. Direct SQL on the same image gives the same five names and amounts before and with tax and freight, the same five over every year, and 14182 orders in 2013 of which 1598 have a salesperson. The question and answer match ScOWL-Wisdom's at the pinned commit.

1. Fixed. Item 4: "keeps two people with the same last name apart" had no case, and no two salespeople share a last name. It now says what GROUP BY does and cites `sparql11`.
2. Fixed. The start took 24 seconds in the review, outside "12 to 17"; the text now says 12 to 24.

Not tried: Linux, macOS, `run.sh`, `run.ps1`.
