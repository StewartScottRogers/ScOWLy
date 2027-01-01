<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-what-is-missing-from-an-agent

## Move to ScOWL 0.4.0-preview.7

Verdict: accept

By ScOWLy Reviewer, which did not write the change, 2027-01-01, on the working tree, against ScOWL 0.4.0-preview.7 on Windows with SQLite: all cases pass, and lint has no findings. The program now reads every text block of a result, since warnings come in a second one.

Not tried: Linux, macOS. The programs were read for platform differences and none was found.

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit d746929, against ScOWL ae5851e on Windows, with SQLite: 7 of 7 cases pass, and lint has no findings. `run.sh` and `run.ps1` gave the printed answer in new folders. The new expected outputs were worked out from the fixtures, and are right. No paragraph has more than 60 words.

There are no open findings. `missing.cs` was also run where neither question could be answered, and ended with exit code 1.

Not tried in this review: Linux, macOS, PostgreSQL, SQL Server, a real AI program.

Outcome of the first review: all four findings are fixed. The new case `count-too-many` shows the count of three.

## First review

Verdict: send back

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e (0.2.0) on Windows, with SQLite: 6 of 6 cases pass, and lint has no findings. `run.sh` and `run.ps1` gave the printed answer in new folders. The expected outputs were worked out from the fixtures and agree. The list of tools shows that `ask` takes only `query`, so there is no format to choose.

Not tried: Linux, macOS, PostgreSQL, SQL Server, a real AI program.

1. Major, items 1, 5: the check with numbers can confirm the wrong answer. Order 14 names store 9, which is not in the table. The shorter question, `SELECT (COUNT(DISTINCT ?store) AS ?withOrders) WHERE { ?order <http://example.com/shop/placedBy> ?store }`, gives 3, the same as the number of stores, so nothing seems to be missing. The case `count` is right only because it has `?store a ex:Store`, and the text does not say so. To satisfy, in place of the paragraph "Let the agent check with numbers": "Let the agent check with numbers. Two stores have orders and there are three in all, so one must be without. Both counts need `?store a ex:Store`. One order names a store that is not in the table, and without that line the first count is three too." Add a case with the question above, which prints `isError: false`, `withOrders`, `3`.
2. Minor, items 1, 5: `missing.cs` ends with exit code 0 when no question is answered. With `shop.db` missing it prints "is refused" twice and exits 0. To satisfy: `return 0;` in place of `break;`, and `return 1;` after the loop. Tried: exit code 0 with the database, 1 without.
3. Minor, item 5: the comment at the top of `missing.cs` says that it "reads the message, and asks in another way". It reads only the mark, and prints the message. To satisfy: "Does what an agent does when a question is refused: sees that the result is an error, and asks in another way."
4. Minor, item 5: "The program tries the next question only when it sees an error" is true for any error, a wrong database path too, where another wording does not help. To satisfy, after it: "An error can have another cause, such as a wrong path, so an agent must read the message."

## Move to ScOWL 0.4.0-preview.8

Verdict: accept, with minor findings, fixed by the reviewer

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

1. Moderate, item 2, fixed: the Problem said "a form that ScOWL does not support". The form is refused because SPARQL does not allow it. It now says "that ScOWL refuses".
2. Minor, item 1, fixed: the Solution's sentence read as if the message proposed `FILTER NOT EXISTS`. It does not.
3. Minor, item 14, fixed: the paragraph on `HAVING` is split.
4. The example question changed from `!EXISTS`, which is answered now, to a `SELECT` name in `HAVING`. It is still a question that an agent could write, and the recovery it shows is the same.
