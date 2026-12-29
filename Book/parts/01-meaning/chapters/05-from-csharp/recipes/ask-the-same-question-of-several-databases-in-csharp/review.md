<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-the-same-question-of-several-databases-in-csharp

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed files in the working tree after commit 6c69af7, not committed yet, against ScOWLy.ScOWL.Api 0.4.0-preview.1 and `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, the new ones included, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and then in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words.

Outcome of the first review: all four findings are fixed, and nothing new was found.

- "orders with a total: 1" for south is right, and says what is counted.
- The case with north only shows a total without the other branch, exit code 0, and fractions rounded to two digits.
- Tried again on the changed program: an empty database file is named, and there is no total. A branch without orders gives 0. A copy left in the folder is counted as one more branch. Without any orders, the average is "none".

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for findings 1 and 2.

By a separate agent, which did not write the recipe, 2026-12-29, on the files in the working tree after commit 6c69af7, not committed yet, against ScOWLy.ScOWL.Api 0.4.0-preview.1 and `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and then in PowerShell 7, gave the expected answers in new folders beside a copy of `ask-branches.cs`, and again in the same folders. No paragraph has more than 60 words. The cited links open.

1. Fixed. Moderate, items 1, 5: the recipe warns of a total that lacks a branch, and prints one when the file of a branch is not there. Tried, with `north.db` only: "All: 4 orders, 400, average 100", exit code 0, and no message. A copy that was left in the folder is added too. Tried: with `north copy.db`, the 400 of north are in the total twice.

   To satisfy, add after that paragraph: "The program cannot know that a file is missing. The total is then too low, with exit code 0. A copy left in the folder is counted as one more branch. If your branches are always the same, put their names in the program in place of the search." Add a case for a folder that has only the north database.
2. Fixed. Moderate, items 5, 6: "south: 1 orders" is wrong as it reads. South has two orders, and one has no total. `COUNT(?total)` counts the orders with a total, which is right for the average, but neither the output nor the Discussion says so. "The average of all orders is 120" has the same fault.

   To satisfy, add: "`orders` counts only the orders that have a total. South has two, and one of them has none. The average is of those with a total." In the paragraph on the average, write "the average of all orders with a total is 120".
3. Fixed. Minor, item 1: sums with fractions are printed with the small errors of SQLite. Tried, with orders of 0.1, 0.2, -50 and the text `1,200` in a third branch: "-48.70000000000000284217094304", and "All: 9 orders, 551.29999999999999715782905696". To satisfy, write `{sales.Sum:0.##}` and `{sum:0.##}` in the program. Tried: -48.7 and 551.3, and the example does not change. Add a case with 0.1 and 0.2.
4. Fixed. Minor, items 1, 4: "give it an ontology of its own" is not enough, because the program gives every branch the folder `ontology`. No case shows it. To satisfy, add: "The program must then choose the folder for each branch. That was not tried here." With `scowl ask`, a table `Sales` with other columns and its own ontology answered the same question.

Checked and right:

- An empty file, a file that is no database, and a database locked by another program are each named on standard error. The others are still given, there is no total, and the exit code is 1.
- A branch with a table and no orders gives 0 orders and 0, and the average does not change. With no orders at all, the average is "none".
- The average of the averages is 150 here, as the recipe says.
- Credit notes, totals under 0, are taken off the sum.
- The C# reads clearly.
- What is said of the linked recipes is true.

Things to know, and no findings: a folder that does not exist ends the program with an exception. On Windows, `WEST.DB` is found too. A total stored as the text `1,200` counts as 1 on SQLite, without a message, as in every recipe with a sum.

Not tried: Linux, macOS, PostgreSQL and SQL Server.
