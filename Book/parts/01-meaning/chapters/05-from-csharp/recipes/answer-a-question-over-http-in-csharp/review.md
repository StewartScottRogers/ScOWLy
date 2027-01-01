<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: answer-a-question-over-http-in-csharp

## Move to ScOWL 0.4.0-preview.7

Verdict: accept

By ScOWLy Reviewer, which did not write the change, 2027-01-01, on the working tree, against ScOWL 0.4.0-preview.7 on Windows with SQLite: all cases pass, and lint has no findings. The paragraph about requestAborted now says that the token stops the question. That is proved on SQLite by give-up-on-a-long-question-in-csharp; a real caller going away was not tried.

Not tried: Linux, macOS. The programs were read for platform differences and none was found.

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 886b674, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1, gave the printed answer in new folders. The new link opens. No paragraph has more than 60 words.

Outcome of the first review: all four findings are fixed, and nothing new was found.

The amounts were tried again on the running service, with `ASPNETCORE_ENVIRONMENT=Development`. `1,5`, `1,000`, an empty text, two numbers, `1e5`, `NaN`, `0x10`, `(1)`, `5-`, a space before the number, a number too large and a piece of a question: each gives 400 with an empty body, so no trace goes out. 100, 249.5, .5, -5 and `%2B100`, which is a plus sign and 100, are answered rightly. 200 requests at once were all answered rightly.

Not tried: Linux, macOS, PostgreSQL, SQL Server, a real browser, and Ctrl+C.

## First review

Verdict: send back, for findings 1 and 2; the rest is minor.

By a separate agent, which did not write the recipe, 2026-12-28, at commit 7587542, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1`, with the program beside them, gave the printed answer in new folders. The expected outputs were worked out from the fixtures, and are right. No paragraph has more than 60 words. The cited links open. The title fits the key.

1. Fixed. Major, items 4, 5: some text that is not one plain number is accepted, and gives a wrong answer with status 200. The Discussion says that ASP.NET Core "refuses anything else with status 400". Tried on the running service:
   - `above=1,5` is read as 15, because commas are dropped. A caller who writes a fraction with a comma is not told.
   - `above=100&above=200` is read as 100200, and the list is empty.
   - `above=` is read as 0, and every order is listed.

   Nothing gets into the question this way, so it is a wrong answer and not a hole. A second effect of the same binding: with `ASPNETCORE_ENVIRONMENT=Development`, `above=x` sends the caller a stack trace with the folders of the computer.

   To satisfy, read the text in the method:

   ```csharp
   static async Task<IResult> AnswerOrdersAsync(string? above, CancellationToken requestAborted)
   {
       if (!decimal.TryParse(above, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
           CultureInfo.InvariantCulture, out decimal amount))
       {
           return Results.BadRequest();
       }
   ```

   and use `amount` in the question. Tried with Development set: all three, text, `1e5` and `NaN` give 400 with an empty body, and 100, 249.5 and -5 answer as before. Add cases for the comma, the empty text and the number given twice. In the Discussion: "`MapGet` ties the path to `AnswerOrdersAsync`, and ASP.NET Core hands it the text of `above`; see <<minimal-api-binding>>. `decimal.TryParse` takes a sign, digits and a point. Anything else is refused with status 400." And: "A `decimal` in place of the `string` looks shorter, but it reads `1,5` as 15 and an empty text as 0."
2. Fixed. Moderate, items 1, 13: the Problem names a web page first, and a web page from another address cannot read the answer in a browser. The service sends no `Access-Control-Allow-Origin` header, also when the request has an `Origin`. Nothing says so. To satisfy, add: "A browser lets a web page read the answer only when the page comes from the same address as the service. For a page from elsewhere, the service must allow that address." Cite Microsoft's page on cross-origin requests in ASP.NET Core for how. Also say in the paragraph on `localhost` that a phone or another computer cannot reach the service until the address in `service.Run` is changed.
3. Fixed. Minor, item 9: JSON and HTTP are never spelled out. To satisfy: "as JavaScript Object Notation (JSON)" in the Solution, and Hypertext Transfer Protocol (HTTP) once.
4. Fixed. Minor, `Book/build/verify.py`: the comment "the fixtures are not there" is not right. The folder of the program has the recipe's generated fixtures. What it lacks is what `setup:` made, such as `shop.db`, and the fixtures of the one case. This matters: a program started there would read the good ontology files in the case `broken`. To satisfy: "# .NET starts a web program in the folder of its file. What setup and the case made is in root." The code itself is right: it changes only web programs, and works with `--no-build` and with a space in the path.

Checked and right:

- Started from another folder, the service finds its database and ontology files. It listens on 127.0.0.1 and ::1 only, also with `ASPNETCORE_URLS` set to every address, and a call to the computer's network address is refused.
- 200 requests at once, twice, and 1,000 at once: every answer was right. 200 took about 7 s.
- When the caller left during a question over 3 million orders, the work ended and nothing was logged.
- A missing database gives status 500 with the printed body, which is valid JSON and has the right media type. The message is only on the service's standard error, and no empty database is made.
- Another path gives 404, and POST gives 405. `1e5`, `NaN`, `0x10`, `(100)` and a number too large give 400. Negative and very small numbers work.
- `--most-answers`: `scowl` says on standard error that there are more, with exit code 0, as the recipe says.

One thing to know, and no finding: in Git Bash on Windows, the shown command with `/orders` alone fails, because Git Bash turns `/orders` into a Windows path. The command of the Solution is not affected.

Not tried: Linux, macOS, PostgreSQL, SQL Server, a real browser, and Ctrl+C. The services started for this review were ended by their process ids.
