<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: get-only-what-is-new-in-csharp

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed files in the working tree after commit 3ab15dd, not committed yet, against ScOWLy.ScOWL.Api 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, the new ones included, and lint has no findings. `run.sh` in Git Bash and `run.ps1` in PowerShell 7, once each in new folders, gave the expected answers. No paragraph has more than 60 words.

Outcome of the first review: all four findings are fixed, and nothing new was found.

- The first finding is fixed in another way than proposed: an order without a total is printed as `Order 13: no total`. That reads better than an empty place, and is not taken for an empty text.
- No order without a total was lost. Tried with one as the first, as the last and as the only new order: each is given once, and its number is written down.
- A total that is filled in later is not given again. The paragraph on orders that change says so.
- The number of a removed last row was given out again, and that order was lost, as the text now says.
- An empty `last-order.txt` ends in an exception. With 10 written into it by hand, the next run gave the orders from 11.
- Two copies at once were tried in the first review, with the program as it was then. The code that reads and writes the number has not changed.

Not tried: an order stored late by a second writer, a very large first run, Linux, macOS, PostgreSQL, SQL Server and Windows PowerShell 5.1.

## First review

Verdict: send back, for finding 1: the program can lose an order, and the text does not say so. The rest is minor.

By a separate agent, which did not write the recipe, 2026-12-29, on the uncommitted files in the working tree after commit e2c92f3, against ScOWLy.ScOWL.Api 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. There were no run scripts yet, so the setup was typed and the program run with `dotnet run --file` in new folders, in Git Bash. No paragraph has more than 60 words. The cited links open.

1. Fixed. Serious, items 1, 5: an order without a total is lost, with exit code 0 and no message. Tried: order 12 without a total gives "New orders: 0". After order 13, with a total, the file says 13. When 12 then gets its total, it is never given. The Problem says "each one once".

   To satisfy, change the program, so that the order is given with an empty total. This was tried, and gives `Order 10: ` between its neighbours:
   - in the question, `?order ex:number ?number` and then `OPTIONAL { ?order ex:total ?total }`;
   - in `ValueOf`, `binding.TryGetProperty(variable, out JsonElement value) ? value.GetProperty("value").GetString()! : ""`. With the first change alone, the program ends in a `KeyNotFoundException`.

   Add to the Discussion: "An order without a total is given too, with an empty place. Without `OPTIONAL` it would be left out, and lost as soon as a later one is passed on. Do the same for every other property that can be missing." Add an order without a total to the case `two-more`, with a lower number than the last one.
2. Fixed. Minor, items 1, 5: on SQLite, a number can be given out twice. The table of the recipe has `INTEGER PRIMARY KEY`. Tried: the last order, 11, is removed after it was passed on; the next new order gets 11 again and is never given. The text names the condition, but nobody would expect their own table to break it. To satisfy, add: "In SQLite, a table without `AUTOINCREMENT` gives the number of a removed last row to the next one, and that order is lost." Add a case, or say that it was tried by hand.
3. Fixed. Minor, item 1: nothing is said of a damaged `last-order.txt`. If it is empty or has no number in it, every run ends in a `FormatException` with a stack trace, and gives nothing until somebody repairs it. No order is lost. To satisfy, add to "To start again from the beginning, remove the file": "If the file is empty or damaged, the program ends in an exception. Write the number of the last order that you passed on into it." A line end after the number does no harm.
4. Fixed. Minor, item 1: the Problem says "every hour", and the program looks for its files in the folder where it is started. `last-order.txt` is one of them: with full paths for the database and the ontology only, a start from another folder would give every order again. To satisfy, add: "The program looks for `last-order.txt`, `ontology` and `shop.db` in the folder where it is started, so set that folder in the program that runs it every hour. Do not let two copies run at once: both give the same orders." Tried: two copies at once gave all orders twice, and one ended in an exception. A start from another folder, unchanged, ends with exit code 1.

Checked and right:

- Stopped after the first of three orders, by an exception put in by hand, the program has written no number, so the next run gives them again.
- In a text column, after 8 and 9, order 10 is never given, with exit code 0 and no message.
- A question that fails leaves the file as it was.
- `9` is read as below `10` in the column with numbers.
- The recipes that are linked have what is said of them.

Not tried: an order stored late by a second writer, as the text says itself, a very large first run, Linux, macOS, PostgreSQL and SQL Server.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

The sentence on a text column was false with preview.8, and now has the cases `text-numbers` and `text-refused`. No findings.
