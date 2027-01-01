<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-a-database-by-meaning-in-csharp

## Second review

Verdict: accept, with one minor finding open

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 1184cde, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1` gave the printed answer in new folders. No paragraph has more than 60 words.

Outcome of the first review: all six findings are fixed. The new sentences agree with what was tried in the first review, and the two new cases are right.

7. Open. Minor, item 5: "A very small or very large number can arrive as `5E-05`" gives a very small number as the example of a large one. To satisfy: "A very small number can arrive as `5E-05`, and a very large one as `1E+20`. `NumberStyles.Float` allows both."

Not tried: Linux, macOS, PostgreSQL, SQL Server, a program with a window.

## First review

Verdict: send back

By a separate agent, which did not write the recipe, 2026-12-28, at commit 6adb1d3, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1` gave the printed answer in new folders. The solution also ran with .NET SDK 10.0.405. The expected outputs were worked out from the fixtures, and are right. No paragraph has more than 60 words. The three cited links open.

1. Fixed. Major, items 1, 5: the program stops with an unhandled exception on ordinary small numbers. `ask` writes some fractions with an exponent: 0.00005 arrives as `5E-05`, and 1e20 as `1E+20`. `decimal.Parse` with a culture and no style refuses an exponent: `System.FormatException: The input string '5E-05' was not in a correct format.` The comment above it, "always with a point", is not true either: `250` has none. To satisfy, in `big-orders.cs`:

   ```csharp
   // Numbers arrive as text, with a point for a fraction, and a very small one as 5E-05.
   decimal total = decimal.Parse(ValueOf(binding, "total"), NumberStyles.Float, CultureInfo.InvariantCulture);
   ```

   Add to the Discussion: "A very small or very large number can arrive as `5E-05`, which `NumberStyles.Float` allows." Add at the end of `recipe.yml` a `run:` case, `sqlite3 shop.db "INSERT INTO Orders VALUES (14, 3, 0.00005)"` (exit 0, prints nothing), and then a case with the fixture `small-orders.rq`, which is `big-orders.rq` with `FILTER(?total < 1)`, and `args: ["small-orders.rq"]`. It prints `Town Wheels: 0.00005` and `Orders: 1`, exit code 0. Tried: it fails now, and is right with the change. On a computer with a decimal comma it prints `0,00005`.
2. Fixed. Minor, items 4, 5: `finished.cs` runs `status`, which opens no file and no database. It does not prove the sentence for a question, which is the one that matters. The sentence is true: `ask` over 250,000 orders kept the caller for 1006 ms and was complete when it returned, and inside `Task.Run` the caller had control back after 13 ms. To satisfy, run the question in `finished.cs`:

   ```csharp
   Task<ScOWLResult> run = scowl.RunAsync(
       ["ask", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db", "--query-file", "big-orders.rq"]);
   Console.WriteLine($"Finished before await: {run.IsCompleted}");
   Console.WriteLine($"Exit code: {(await run).ExitCode}");
   ```

   It prints `Finished before await: True` and `Exit code: 0`. The second line shows that the question was really answered.
3. Fixed. Minor, items 4, 5: the paragraph on `JsonSerializer` states what it does, and the last paragraph says that it was not tried. It is true, and was tried in this review with SDK 10.0.405 and 11.0.101: `JsonSerializer.Deserialize` into a record throws `InvalidOperationException`, "Reflection-based serialization has been disabled for this application". With `#:property JsonSerializerIsReflectionEnabledByDefault=true` it works, with a warning when it is built. With `#:property PublishAot=false` it works without one. To satisfy: "`JsonDocument` works in a program of one file. `JsonSerializer` with your own type throws an exception there, because such a program is built without reflection for it. The line `#:property PublishAot=false` at the top brings it back." End with "This recipe was run on SQLite only. `JsonSerializer` was tried by hand."
4. Fixed. Minor, item 4: three more statements have no case. All are true, tried by hand: `SCOWL_CONNECTION` without `--connection`, set outside or by the program itself; a decimal comma (with German settings and no invariant culture, `250.5` is read as 2505, with no error); and `Task.Run`. To satisfy, add to the last paragraph: "`SCOWL_CONNECTION`, a computer with a decimal comma, and `Task.Run` were tried by hand, the last without a window."
5. Fixed. Minor, item 5: "Both are always there in this question" hides what happens to the rest. An order without a total, or whose store has no name, is left out with no message. With `OPTIONAL`, the program as it is throws `KeyNotFoundException`. To satisfy: "A value that is missing in the database has no entry. This question leaves out an order without a total, or whose store has no name, so both entries are always there. With `OPTIONAL` one can be absent, and `GetProperty` throws an exception: use `TryGetProperty`; see <<get-answers-as-json>>."
6. Fixed. Minor, item 10: "`results`, `bindings` has one entry for each answer" does not read as a sentence. To satisfy: "Inside `results`, the list `bindings` has one entry for each answer, and each value is a text under `value`."

Checked and right: no exception for `MINUS`, a missing database, a missing question file, a folder in place of one, or a wrong option; the list is not cut short (250,000 answers arrived); 8 questions at once, each in its own `Task.Run`.

Not tried: Linux, macOS, PostgreSQL, SQL Server, a program with a window.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

`REPLACE` takes the place of `FILTER EXISTS` as the refused form. No findings.
