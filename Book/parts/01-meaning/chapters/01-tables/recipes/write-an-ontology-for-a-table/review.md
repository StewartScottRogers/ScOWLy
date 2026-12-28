<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: write-an-ontology-for-a-table

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, against ScOWL 0.2.0 (ae5851e) on Windows, with SQLite: 11 of 11 cases pass, and lint has no findings. The changed text and the new expected outputs are right, and no paragraph is over 60 words.

No findings are open.

Not tried in this review: Linux, macOS, PostgreSQL, SQL Server.

Outcome of the first review: finding 1 is fixed, with the cases `spelled-check` and `spelled-ask`. Finding 2 is fixed in the text. Finding 3 is fixed: `missing-dot` expects `dot.ttl(6,1)`.

## First review

Accepted, with findings.

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL 0.2.0 (ae5851e) on Windows, with SQLite: 9 of 9 cases pass, and lint has no findings. `run.sh`, twice in one folder, and `run.ps1` gave the printed answer. Each expected output was worked out from `shop.sql` and is right. No paragraph is over 60 words.

Three minor findings are open:

1. Minor, items 1, 5: the check compares tables and columns, not your words. With `ex:nmae` in `tables.ttl`, it still said 3 of 3, `scowl describe Cust` still showed `name`, and a question about `ex:name` ended with exit code 1. A reader who writes these files by hand will meet this. To satisfy, after the paragraph on `scowl check`: "The check does not compare the words in the two files. If one says `ex:name` and the other `ex:nmae`, it finds nothing wrong, but a question about `ex:name` ends with exit code 1."
2. Minor, item 5: the line in the message is where the next statement starts only if there is one. After the last statement, it is the end of the file. To satisfy: "The message has the name of the file and a line: where the next statement starts, or the end of the file."
3. Minor, item 4: the case `missing-dot` claims that the message has the line, but tests only the name of the file. To satisfy: `stderr-contains: "dot.ttl(6,1)"`.

Tried by hand: a missing full stop after a middle statement, the last one and a prefix; a wrong table and a wrong column in the template (both reported, with exit code 1); a misspelled class; and the shared identifier with the class and the year in the question.

Not tried: Linux, macOS, PostgreSQL, SQL Server.
