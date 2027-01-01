<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: add-up-by-meaning-from-an-agent

## Move to ScOWL 0.4.0-preview.7

Verdict: accept

By ScOWLy Reviewer, which did not write the change, 2027-01-01, on the working tree, against ScOWL 0.4.0-preview.7 on Windows with SQLite: all cases pass, and lint has no findings. The program now reads every text block of a result, since warnings come in a second one. The Discussion says where the message is, and the case by-hand proves the second text.

Not tried: Linux, macOS. The programs were read for platform differences and none was found.

## Second review

Verdict: accept, with one minor finding. The writer fixed it afterwards, in the words that it proposes.

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed files in the working tree after commit c2556ac, not committed yet, against `scowl-mcp` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. The solution and the run scripts did not change; `run.sh` gave the expected answers in a new folder. `run.ps1` was not run again. No paragraph has more than 60 words.

Outcome of the first review: all four findings are fixed. One new finding:

1. Minor, item 1: "With only `{ ?order ex:total ?total }` in the braces, and no `GROUP BY`, it gets one line" leaves out that `?name` must go too. Followed to the letter from `totals.rq`, `?name` is still in `SELECT` and in `ORDER BY`, and the result is an error: "No statement in the question mentions ?name." The case has the right question, and the error is plain, so no wrong sum comes of it. To satisfy: "and no `?name`, `GROUP BY` or `ORDER BY`". Tried: that gives 250 and 2500.

Checked and right:

- `LIMIT 200` gives no message, and `LIMIT 201` gives one, so "200 or less" is right.
- An order without a store changes the check, to 251 and 2510, and not the lines of the stores. An order without a total is in neither.
- `COUNT(*)` gives 1 for Town Wheels, and its average is 0.

Not tried: an AI model, the .NET 10 SDK, Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for findings 1 and 2; the rest is minor. The program of the Solution is right.

By a separate agent, which did not write the recipe, 2026-12-29, at commit c2556ac, against `scowl-mcp` 0.4.0-preview.1 on Windows, with SQLite 3.55.0 and the .NET SDK 11.0.101: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders with the C# programs, and again in the same folders. No paragraph has more than 60 words. The cited links open.

1. Fixed. Moderate, items 4, 5: "The only sign is a message after the last answer" holds only if the agent sets no `LIMIT`. Tried: the question for every total with `LIMIT 100`, and with `LIMIT 200`, gives 100 and 200 lines, `isError: false`, and no message at all. Agents often add a `LIMIT` themselves, and the message itself tells them to. To satisfy, add: "If the agent puts a `LIMIT` of 200 or less in its question, there is not even a message." Add a case with `LIMIT 100`.
2. Fixed. Moderate, items 4, 5: the check is described, but its limits are not, and "An order without a store would make a difference" has no case. Tried, with three orders added:
   - An order without a store, and one with a store that is not in the table: the stores still have 250 orders and 2500, and the check gives 252 and 2520. So the sentence is right.
   - An order without a total: it is missing from both, and the check does not see it. The count is of orders that have a total.
   - With `ex:placedBy ?store` left in the check, the order without a store is missing there too: 251 and 2510.

   To satisfy, show the pattern, `{ ?order ex:total ?total }`, say "An order without a store, or with one that is not in the table, makes a difference. An order without a total is in neither", and add a case for each, or say that they were tried by hand.
3. Fixed. Minor, items 4, 5: the rule for the agent's instructions names `AVG` and `COUNT`, but no case has `AVG`, and both can mislead in the question of this recipe. Tried, with `OPTIONAL`: Town Wheels has an average of 0, and `COUNT(*)` gives it 1 order. To satisfy, add after the rule: "Tell it to count with `COUNT(?order)`: `COUNT(*)` gives 1 for a store without orders. The average of such a store is given as 0." Add one case with both.
4. Fixed. Minor, item 10: "An agent should name it in the question" can be read as naming Town Wheels, the last thing named. To satisfy: "An agent should use `OPTIONAL` whenever a person says "each" or "every"."

Checked and right:

- Adding up by hand gives 200 orders and 2000, and `isError` is false. The right sum is 2500.
- The message is the last line: "there are more answers. These are the first 200."
- With more than 200 stores, the answer of the Solution is cut off too, with the message. Tried with 254.
- A forgotten `GROUP BY` is an error that names `?name`.
- Neither of the two tools, `describe` and `ask`, has an argument for the ontology, the database or the connection.
- `totals.cs` ends with 1 and prints the message when the question is wrong.
- `dotnet run call.cs -- describe Store`, from the comment in `call.cs`, works.
- `add-up-by-meaning` has the mistake with the items of an order, and the other recipes named have what is said of them.

Not tried: an AI model, `mcp.json` in a real agent, the .NET 10 SDK, Linux, macOS, PostgreSQL and SQL Server.
