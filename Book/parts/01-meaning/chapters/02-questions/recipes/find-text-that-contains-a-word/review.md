<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-text-that-contains-a-word

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e on Windows, with SQLite: 16 of 16 cases pass, and lint has no findings. The changed outputs were worked out from the fixtures again, and are right. `run.sh` and `run.ps1` gave the printed answer. No paragraph has more than 60 words. All questions gave the same answers on a throwaway PostgreSQL database with the same rows.

No findings.

Not tried in this review: Linux, macOS and SQL Server.

Outcome of the first review: findings 1 and 2 are fixed, with the cases `regex-start` and `regex-end`. The dollar sign, which the first review did not try, works as the text says.

## First review

Accepted, with minor findings.

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e on Windows, with SQLite: 14 of 14 cases pass, and lint has no findings. Each expected output was also worked out from `shop.sql`, and is right. `run.sh` and `run.ps1` gave the printed answer. The questions of all cases were also run on a throwaway PostgreSQL database with the same rows, and gave the same answers. Capitals with accents were tried on SQLite: `café` finds `CAFÉ`. A percent sign is an ordinary character too.

Two minor findings are open:

1. Minor, item 5: "`scowl` takes only a plain text there" is not true. `REGEX(?name, '^Bicycle', 'i')` works, and the message for a refused pattern says that `^` before the text and `$` after it are allowed. To satisfy: "`scowl` takes only a plain text there, with `^` before it for the beginning or `$` after it for the end." Add a case for `^`. `$` was not tried, only read in the message.
2. Minor, item 5: in `LIKE`, an underscore stands for any one character, not only a letter. To satisfy: "it stands for any one character", and the same in the claim of the case `underscore`.

Not tried: Linux, macOS and SQL Server.
