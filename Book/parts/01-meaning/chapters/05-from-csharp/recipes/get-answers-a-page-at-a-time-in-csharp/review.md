<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: get-answers-a-page-at-a-time-in-csharp

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 9f1a959, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1`, with the program beside them, gave the printed answer in new folders. No paragraph has more than 60 words.

Outcome of the first review: all four findings are fixed, and nothing new was found. `0`, `4 0` and `x` are refused with exit code 2, and no argument, `3` and `4 5` give what they gave before.

Not tried: Linux, macOS, PostgreSQL, SQL Server.

## First review

Verdict: accept, with four minor findings open

By a separate agent, which did not write the recipe, 2026-12-28, at commit 6db6d71, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1`, with the program beside them, gave the printed answer in new folders. The expected outputs were worked out from the fixtures, and are right. No paragraph has more than 60 words. The cited links open.

1. Fixed. Minor, items 5, 6: the arguments that the program's own comment offers are not checked. `all-products.cs -- 4 0` and `-- 4 -1` list all nine products and end with exit code 0, because the count is compared only after it has gone up. `four` and `99999999999` end in an unhandled exception and a stack trace, and so does a page size of 0, which the Discussion calls refused. To satisfy, replace the first two statements with the lines below. Tried: they work for no arguments, `0`, `x`, `4 0`, `4 x` and `4 5`. Add a case, `args: ["0"]`, exit code 2, that line on standard output, with the claim: "A page size of 0 would ask for ever, so it is refused before anything is asked." Then `exit-codes` is `[0, 1, 2]`, and "That was tried by hand." goes.

   ```csharp
   int pageSize = 4;
   int wantedProducts = int.MaxValue;
   bool areNumbers = (args.Length < 1 || int.TryParse(args[0], out pageSize))
       && (args.Length < 2 || int.TryParse(args[1], out wantedProducts));
   if (!areNumbers || pageSize < 1 || wantedProducts < 1)
   {
       Console.WriteLine("Give a page size and a number of products, both 1 or more.");
       return 2;
   }
   ```

2. Fixed. Minor, item 4: the case `failed` breaks at the first page, so it shows "Stopped after 0 products". The danger in the Discussion is a list that breaks off half-way, and no case shows it. The program is right there: with the table renamed after the third product, it printed four names, then "Stopped after 4 products. scowl ask: no such table: Product", exit code 1. To satisfy, add after "for a whole one.": "A failure at the second page was tried by hand."
3. Fixed. Minor, items 5, 8: a product without a name is in no page, and no message says so. Tried with a tenth product whose name is NULL: still "Products: 9". To satisfy: "A product without a name is not in the list. To keep it, put the name in `OPTIONAL`, and read it with `TryGetProperty`; see <<get-answers-as-json-in-csharp>>."
4. Fixed. Minor, item 5: "because the product is different for every answer" holds for this question only. A question that also asks for the orders of each product has the same product in several answers. To satisfy, add: "If yours gives one product several times, sort by what makes each answer different as well."

Checked and right: `break` after exactly one full page asks for no second one; a name with a line break is read as JSON text, so it cannot be counted as two; an exact multiple, and a page larger than the list, end where they should. "Simpler and quicker" was tried with 20,000 products: 75 ms for one question, 147 ms for 20 pages.

Not tried: Linux, macOS, PostgreSQL, SQL Server, and rows that are added or removed between two pages.
