<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: join-answers-from-two-databases-in-csharp

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 886b674, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1, gave the printed answer in new folders. No paragraph has more than 60 words.

Outcome of the first review: all seven findings are fixed, and nothing new was found. The old key is nowhere in the committed files.

Tried again: a store without a name, a ticket without a customer number, and an order with a `NULL` total give what the recipe says. With the shop missing, the help desk missing, or both, the message names each one, nothing goes to standard output, and the exit code is 1.

Not tried: Linux, macOS, and databases of different kinds, which the recipe says it did not try either.

## First review

Verdict: send back, for findings 1, 2 and 3; the rest is minor.

By a separate agent, which did not write the recipe, 2026-12-28, at commit 7587542, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1`, with the program beside them, gave the printed answer in new folders, and `run.ps1` again in Windows PowerShell 5.1. The expected outputs were worked out from the fixtures, and are right. No paragraph has more than 60 words. The cited links open.

1. Fixed. Moderate, items 2, 11: the key does not fit the title. The title, "Joining Answers from Two Databases in C#", is the reader's task. The key says "ask two databases the same way", which is another task, and not what the program does: it asks two different questions. The other keys in the book say what their titles say. A key never changes once published, so this is the time. To satisfy: rename it to `join-answers-from-two-databases-in-csharp`, in the folder, `recipe.yml`, the anchor and `plan.yml`, and generate the rest again.
2. Fixed. Moderate, items 4, 5: "Do not give it the other file: `scowl` would then look for tables that this database does not have" is not true for these questions. With both table files given, each question gave the same right answer from its own database, with exit code 0. `scowl` misses a table only when the question needs it: a question about `ex:state` to the shop then ends with "no such table: tickets". `scowl check` does list the missing columns. To satisfy: "The other file is not needed. With it, a question about tickets to the shop's database ends in 'no such table', and `scowl check` reports columns that are missing."
3. Fixed. Moderate, item 5: "Not in the shop" can be false, and some tickets are not printed at all.
   - A store whose `Name` is `NULL` is left out by `ex:name ?name`. Its orders disappear, and its ticket is printed as "Not in the shop", although the store is there.
   - An open ticket whose `customer_no` is `NULL` has no address, and is in neither list.

   Both were tried, with exit code 0 and no message. To satisfy, add: "A missing value makes no answer. A store without a name is left out, and its tickets are then listed as not in the shop. A ticket without a customer number is not listed at all." Add a case for each, or say that it was tried by hand.
4. Fixed. Minor, item 5: "The numbers must really be the same" needs one more thing: they must be written the same. With a text column, `002` makes `.../store/002`, and a 1 with a space before it makes `.../store/%201`, and neither joins. A number column with 2.0 does join. To satisfy, add: "They must be written the same too: `002` in a text column makes another address than `2`."
5. Fixed. Minor, items 1, 13: the example is two SQLite files, and one SQL statement does reach both, with `ATTACH`. Tried: it gives the same numbers for the three stores. To satisfy, say when not to use the recipe: "If one SQL statement can reach both, as with `ATTACH` in SQLite, that is shorter. This recipe is for when none can."
6. Fixed. Minor, item 1: when one database cannot be asked, the message is "scowl ask: unable to open database file", without saying which of the two. To satisfy, name it:

   ```csharp
   Console.Error.WriteLine($"The shop, exit code {storeAnswer.ExitCode}: {storeAnswer.StandardError.Trim()}");
   Console.Error.WriteLine($"The help desk, exit code {ticketAnswer.ExitCode}: {ticketAnswer.StandardError.Trim()}");
   ```

   Tried: the text that the case `one-fails` looks for is still there.
7. Fixed. Minor, item 9: JSON is never spelled out. To satisfy: "the answers come as JavaScript Object Notation (JSON)".

Checked and right:

- The join. Both `rr:template` lines make the same address, and with another address nothing joins and nothing is an error.
- The agreement. `meaning/shop.ttl` only writes it down in a comment, as the recipe says. The question about the stores gives the same answer without that file, so `scowl` does not enforce the agreement.
- `ToDictionary` throws an `ArgumentException` when an address comes twice; tried with a question that groups by ticket too.
- An address that needs escaping: `a/b c` in a text column becomes `a%2Fb%20c`, and does not stop the program.
- Two stores with the same name stay two lines. A store whose only order has a `NULL` total has the sum 0. No open tickets at all gives 0 for every store.
- Both databases missing: both messages, nothing on standard output, exit code 1. A help desk without the table: "no such table: tickets", exit code 1.
- 29,904 stores: all were printed, so no limit cut the list.

Not tried: Linux, macOS, and databases of different kinds, which the recipe says it did not try either.
