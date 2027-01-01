<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: give-up-on-a-long-question-from-an-agent

## Second review

Verdict: accept

By ScOWLy Reviewer, 2027-01-01, at commit aa2b7d3, against `scowl` and `scowl-mcp` 0.4.0-preview.7 on Windows with SQLite: lint has no findings; this recipe, `give-up-on-a-long-question-in-csharp`, `link-a-table-whose-key-has-two-columns` and `use-a-database-view-where-an-ontology-file-stops` verify; and no `scowl-mcp` was left afterwards.

Findings 2, 3 and 4 below are fixed, and so are the three on commit bc144ad: `slash-written` now uses the link with a slash and expects `line/A%2F1/1`, so `link-a-table-whose-key-has-two-columns` is no longer sent back.

Finding 1 is reported as filed with ScOWL as a bug; the reviewer did not check the filing. The recipe does not say that a server whose client is gone keeps counting on SQLite. It claims nothing false, so this does not hold it back.

Not tried: Linux, macOS.

## First review

Verdict: accept

By ScOWLy Reviewer, which did not write the recipe, 2027-01-01, at commit 942fb44, against `scowl-mcp` 0.4.0-preview.7 on Windows with SQLite: all cases pass, and lint has no findings. Items 1 to 14 were applied. The findings are minor and are not fixed here; the reviewer changed nothing else.

1. Items 1 and 5. A server whose client goes away without cancelling keeps counting. Tried: `scowl-mcp` was sent the long count and its standard input was closed 3 seconds later; it was still running 30 seconds after that. On Windows, ending `ask-with-a-limit.cs` by force in the middle of the count also left `scowl-mcp` at work, with a full processor, until it was ended by hand. The recipe claims nothing else, but a reader who wants the database to stop needs to know. To satisfy: one sentence, with a case or "tried by hand", and a fault filed against `scowl-mcp`.
2. Items 1 and 13. The Solution is for the author of the program that calls the tool. A reader with a ready-made agent learns this only from the last paragraph. To satisfy: say in the Solution sentence that it is for an agent that you write.
3. Item 5. The Problem says "the database to stop". SQLite alone was run, and the C# twin advises a limit on the database server too. To satisfy: the same advice here.
4. Item 13. The C# twin's See Also does not link back to this recipe.

Checked and right: 27 thousand million; the case `long-list` counts exactly 200 answers before the message; `cancel` and `wait` are a pair, so `cancel-stops-the-question` would fail if cancelling did not stop the count. After the three runs that end normally (`wait`, `cancel`, and the limit of 2 seconds), no `scowl-mcp` was left. On a time-out, `verify.py` ends the whole process tree.

Timing: the limits against a slow machine are wide (2 seconds against a count that takes minutes, 10 seconds for a count of 3,000, 20 for the answers in time). No case is expected to flake.

Not tried: Linux, macOS, PostgreSQL, SQL Server, and an AI model. That no process is left on Linux and macOS was not tried.

## The same pass: commit bc144ad, cases added to six older recipes

All six pass on Windows with SQLite. Five are in order. `link-a-table-whose-key-has-two-columns` is to be sent back:

- The claim of `slash-written` is false. It says the address "has one slash between the columns", but the case uses `semicolon.ttl`, and expects `line/A%2F1;1`: a semicolon is between the columns. To satisfy: a link with `{OrderID}/{LineNumber}` for this case, expecting `line/A%2F1/1`, which is what the Discussion says.
- `slash-in-value` claims that a slash is written as `%2F`, but it only inserts a row, and would pass if that were false. To satisfy: "For the next claim, a line has a slash in its order number."

Minor, in `use-a-database-view-where-an-ontology-file-stops`: "SUM alone is answered in the same question" is unclear. "The same question without IF is answered" says it.
