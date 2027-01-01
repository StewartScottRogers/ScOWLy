<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: give-an-agent-one-fixed-question-in-csharp

## Move to ScOWL 0.4.0-preview.7

Verdict: accept

By ScOWLy Reviewer, which did not write the change, 2027-01-01, on the working tree, against ScOWL 0.4.0-preview.7 on Windows with SQLite: all cases pass, and lint has no findings. The program now reads every text block of a result, since warnings come in a second one.

Not tried: Linux, macOS. The programs were read for platform differences and none was found.

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed files in the working tree after commit e2c92f3, not committed yet, against ScOWLy.ScOWL.Api 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. `run.sh` gave the expected answers in a new folder. `run.ps1` was not run again. No paragraph has more than 60 words.

Outcome of the first review: all four findings are fixed, and nothing new was found.

- With `run`, `--file` and the full path, and full paths in the program, the server answers when it is started in a folder that has a C# project.
- The name in `added-condition` is now one that works without the backslashes, as tried in the first review. The recipe's server takes it as a name.
- An unused function was added, and the program run once by hand: the warning came then, and not when the server was started with `--file` afterwards.
- `dotnet run server.cs -- Hill Bikes` ends with a message and exit code 2.

`ToSparqlText` and the tool did not change, so the names of the first review were not tried again.

Not tried: Linux, macOS, PostgreSQL, SQL Server, a real AI program, and the .NET 10 SDK.

## First review

Verdict: send back, for finding 1. The safety claim held against everything that was tried.

By a separate agent, which did not write the recipe, 2026-12-29, on the files in the working tree after commit e2c92f3, not committed yet, against ScOWLy.ScOWL.Api 0.4.0-preview.1 on Windows, with SQLite and the .NET SDK 11.0.101: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open.

1. Fixed. Moderate, items 1, 5: with the settings as the Discussion gives them, the server does not start if the AI program starts it in a folder that has a C# project. `dotnet run` then runs that project, and gives it the path of `server.cs` as an argument. Tried, with full paths everywhere: the other project ran, and no server answered. An AI program is often started in the folder of a project. To satisfy, write that the arguments are `run`, `--file` and the full path of `server.cs`. Tried: it then works in that folder.
2. Fixed. Minor, items 4, 12: the name in the case `added-condition` could not do what the claim says. With `ToSparqlText` taken out, it is refused, because of its closing brace. It does not ask for every order. To satisfy, use a name that works without the backslashes, such as `Hill Bikes" . ?s ex:name "Lake Cycles" . ?o ex:placedBy ?s ; ex:total ?t FILTER(?t > 100) #`. Tried without them: it gives the orders of Hill Bikes when Lake Cycles has an order over 100, and nothing with `> 200`. So the agent learns about another store. The recipe's server finds no store of that name. The claim is then: "A name that tries to add a condition about another store is taken as a name, and no store has it."
3. Fixed. Minor, items 1, 5: "Standard output belongs to the protocol" leaves out `dotnet run` itself. After a change to `server.cs`, the first start prints the compiler's warnings to standard output, before the first message. Tried with an unused function; the second start is clean. To satisfy, add: "After each change, run it once by hand with a name. The compiler's warnings go to standard output too, and only the first time."
4. Fixed. Minor, item 1: a name of two words without quotation marks, `dotnet run server.cs -- Hill Bikes`, starts the server, which waits and says nothing. To satisfy, end with a message on standard error and an exit code when there is more than one argument.

Tried against the safety claim, through the protocol, on one running server:

- 43 names were put in the database, each with one order, and asked for. Each gave its own order and nothing else, so each reaches the database exactly as it was sent. They had quotation marks after none, one, two and three backslashes; backslashes at the end; `\u0022`, `\U00000022`, `\u005c` and `\u000a` as text; line feed, carriage return, tab, form feed, vertical tab, backspace, escape and the null character; U+0085, U+2028, U+2029, U+200B and U+FEFF; three quotation marks; `@en` and `^^`; braces; and 150,000 characters of quotation marks and backslashes.
- Five million characters, an empty name and a space give no orders.
- Half of a surrogate pair is an error of the protocol, and the server goes on.
- No argument, `null`, a number, a list, an object, true, and `StoreName` with a capital are errors. An extra argument called `query` is ignored.
- The tool `ask` does not exist here, and neither do lists of resources and prompts.
- Without `ToSparqlText`, a name does add a condition of its own, as the Discussion says.

Checked and right:

- From another folder, the relative paths fail with a message, and full paths work.
- A store with 301 orders gives all of them.
- The recipes that are linked have what is said of them.
- The C# reads well: short functions, names that say what they hold, and comments that say why.

Things to know, and no findings: two stores with the same name give their orders in one list. On Windows, a path in the program needs `/` or two backslashes.

Not tried: Linux, macOS, PostgreSQL, SQL Server, a real AI program, and the .NET 10 SDK.
