<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: explain-a-table-from-an-agent

## Move to ScOWL 0.4.0-preview.7

Verdict: accept

By ScOWLy Reviewer, which did not write the change, 2027-01-01, on the working tree, against ScOWL 0.4.0-preview.7 on Windows with SQLite: all cases pass, and lint has no findings. The program now reads every text block of a result, since warnings come in a second one.

Not tried: Linux, macOS. The programs were read for platform differences and none was found.

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit d746929, against ScOWL ae5851e on Windows: 8 of 8 cases pass, and lint has no findings. `run.sh` and `run.ps1` gave the printed answer in new folders. The new expected outputs were worked out from the fixtures, and are right. No paragraph has more than 60 words.

There are no open findings. With `SCOWL_CONNECTION` naming a real SQLite file that has the table `Cust`, `call.cs` now gives the error "--connection is missing", where it gave the customer's name before. The page shows the variable beside the command of the case `variable`.

Not tried in this review: Linux, macOS, PostgreSQL, SQL Server, a real AI program.

Outcome of the first review: all three findings are fixed. That `--database` is required is marked as tried by hand, which it was, in the first review.

## First review

Verdict: send back

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e (0.2.0) on Windows: 6 of 6 cases pass, and lint has no findings. `run.sh` and `run.ps1` gave the printed answer in new folders. The expected outputs were worked out from the fixtures and agree. `explain.cs` with an unknown table prints the message and ends with exit code 1.

Not tried: Linux, macOS, PostgreSQL, SQL Server, a real AI program.

1. Major, items 1, 5: "There is no `--connection` here, so the agent learns about the data and sees none of it" is false when the variable `SCOWL_CONNECTION` is set. The server gets the variables of the program that starts it. With the variable naming a SQLite file that has the table `Cust`, `call.cs`, unchanged, answered `ask` with the customer's name. The recipe's reason is to keep the database from the agent, and other recipes tell the reader to set this variable. To satisfy, in `explain.cs` and `call.cs`, after `Arguments`:

   ```csharp
   // A connection in this variable would open the database, so the server does not get it.
   EnvironmentVariables = new Dictionary<string, string?> { ["SCOWL_CONNECTION"] = null },
   ```

   Tried in `call.cs`: `ask` then gives the error "--connection is missing". Add to the Discussion: "The variable `SCOWL_CONNECTION` is a connection too. The program takes it away from the server. With a real agent, see that it is not set where the server starts." Add a case: the question of the case `ask`, with `env: {SCOWL_CONNECTION: nothere.db}` and the same expected output as `ask`. Without the change, the output is `scowl ask: unable to open database file`.
2. Minor, item 4: "`--database` must be there all the same, or the server does not start" has no case. It is true: the server ends with exit code 2 and prints its usage. The kind is not checked at the start: with `oracle`, `describe` still answered. To satisfy: add "That was tried by hand.", since the exit code of a C# program that fails this way may differ between platforms.
3. Minor, items 1, 5: "look up the table, and then each property" does not give every column. The key, `CustID`, is in no answer, and `describe` with `CustID` is an error, so an agent that writes a join must guess it. To satisfy: "The key column, `CustID`, is in no answer. Tell the agent its name if it has to join tables." Add a case: `describe` with `CustID` prints `isError: true` and `scowl describe: The ontology files say nothing about 'CustID'.`
