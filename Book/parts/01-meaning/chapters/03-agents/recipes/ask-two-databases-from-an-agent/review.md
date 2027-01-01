<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-two-databases-from-an-agent

## Move to ScOWL 0.4.0-preview.7

Verdict: accept, with minor findings, fixed

By ScOWLy Reviewer, which did not write the change, 2027-01-01, on the working tree, against ScOWL 0.4.0-preview.7 on Windows with SQLite: all cases pass, and lint has no findings. The program now reads every text block of a result, since warnings come in a second one. It looks for the message in the second text, and the Discussion now says so (fixed by the reviewer).

Not tried: Linux, macOS. The programs were read for platform differences and none was found.

## Second review

Verdict: accept, with one minor finding for the author to repair.

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed files in the working tree after commit e2c92f3, not committed yet, against `scowl-mcp` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. `run.sh` gave the expected answers in a new folder. `run.ps1` was not run again.

Outcome of the first review: all six findings are fixed. One is new:

1. Minor, item 14: the paragraph that begins "If one of the files makes another address" has 66 words, and 60 is the limit. To satisfy, start a new paragraph at "`describe` does not show the addresses."

Checked and right:

- The recipe says that the numbers must be the same, and a case shows Hill Bikes with the ticket of Town Wheels.
- With 250 more big customers, the program names the reason and ends with exit code 1.
- A word that both servers know gets an answer from the wrong one, as tried in the first review, and the recipe says so.
- The questions with `ex:placedBy` and `ex:askedBy` are those of the cases, and show how the addresses begin.
- `mcp.json` has the name `scowl`, as the recipe now says.

Not tried: Linux, macOS, PostgreSQL, SQL Server, a real AI program, and the .NET 10 SDK.

## First review

Verdict: send back, for finding 1. The program of the Solution is right for its data.

By a separate agent, which did not write the recipe, 2026-12-29, on the files in the working tree after commit e2c92f3, not committed yet, against `scowl-mcp` 0.4.0-preview.1 on Windows, with SQLite and the .NET SDK 11.0.101: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open.

1. Fixed. Serious, items 1, 5, 13: nothing says that the numbers must mean the same store in both databases. The advice to compare how two addresses begin makes it look safe when it is not. Tried with a help desk that numbers its customers in its own way: the addresses begin alike, and Hill Bikes gets the ticket of Town Wheels, with no message. To satisfy, add: "The numbers must really be the same. If the help desk numbers its customers in its own way, the addresses look right, and a store gets the ticket of another. Compare one store that you know in both." <<join-answers-from-two-databases-in-csharp>> says the same. Add a case, or say that it was tried by hand.
2. Fixed. Moderate, items 4, 5: "a longer list loses the rest" is not what the program does. Tried with 250 big customers: it ends with an exception, `expected an IRI in angle brackets, but found '<'`, because it takes the message after the 200th answer for an address. The recipe does not mention that message, which is how an agent can know. To satisfy, add: "A message after the last answer says so, and it is not marked as an error." Then let the program stop with a clear message when that line is there, or say that it is made for a short list.
3. Fixed. Minor, items 4, 5: "A question to the wrong one is an error" is true only if the question has a word that the server does not know. Tried with `ex:name` linked in both files: the help desk answers with its own names, and there is no error. To satisfy: "A question with a word that the server does not know is an error, and the message names the word. A word that both know gets an answer from the wrong one."
4. Fixed. Minor, item 5: "the name of the server is all that tells them apart" is not so. `describe` without a name lists `Order` and `Store` in the shop, and `Ticket` in the help desk. To satisfy: "so the names of the tools do not tell them apart. The name of the server does, and so does the list that `describe` gives."
5. Fixed. Minor, item 1: "Let the agent ask each server for one store" fails to the letter. The help desk has no class `ex:Store`, and asking for one is an error. The cases use `ex:placedBy` and `ex:askedBy`. To satisfy: "Let the agent ask the shop for one `?store` that an order is `ex:placedBy`, and the help desk for one that a ticket is `ex:askedBy`."
6. Fixed. Minor, item 1: the server in `mcp.json` is called `scowl`, and the text says to call it `shop`. To satisfy: "`mcp.json` has the first, under the name `scowl`: change that to `shop`."

Checked and right:

- Hill Bikes and Lake Cycles have an order over 100, and only Hill Bikes has an open ticket. The ticket of Town Wheels, with an order of 80, is left out.
- With another `rr:template` in `helpdesk.ttl`, the second list is empty, and it is no error.
- `describe` does not show how the addresses of stores begin.
- Without big customers, `IN ()` is accepted, and both lists are empty.
- The recipes that are linked have what is said of them.
- The C# reads well: the two questions stand in the order in which they are asked, and the comments say why.

Not tried: Linux, macOS, PostgreSQL, SQL Server, a real AI program, and the .NET 10 SDK.
