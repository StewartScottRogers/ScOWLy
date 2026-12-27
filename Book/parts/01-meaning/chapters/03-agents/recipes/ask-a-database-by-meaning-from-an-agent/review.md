<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-a-database-by-meaning-from-an-agent

Verdict: revise

Reviewed by a separate agent, which did not write the recipe, 2026-12-27, against ScOWL ebfcbc8 on Windows: 8 of 8 cases pass, and lint has no findings. `run.sh`, with `ask.cs` beside it, gave the printed answer in a new folder, and again when run a second time from another folder. The Discussion was checked against the server's source and with about 30 more calls. They covered other questions and names, wrong and missing options, and the command and options of `mcp.json`, as they are and with full paths from another folder.

No sentence was found to be plainly false. The recipe is sent back because it gives advice and makes a promise that no case checks (findings 1 and 2).

Not tried: `run.ps1`, Linux, macOS, SQL Server, a real AI program reading `mcp.json`, and the .NET 10 SDK that the text names (this computer has 11.0.101).

1. Major, item 4: "Ask it to count and add in the question, with `COUNT` and `SUM`" has no case. It is the recipe's only protection against a total made from part of the data. It is true: on the question with 256 answers, `COUNT` gave 256 and `SUM` gave 31360, with no message. To satisfy: add a case that counts and adds over those 256 answers.
2. Major, item 4: "no tool takes them, so the agent cannot choose another database" has no case. The `tools` case prints only the names of the tools. It is true: `describe` takes only `name`, `ask` takes only `query`, and a `connection` argument sent to `ask` was ignored. To satisfy: have `call.cs` print each tool's parameters, and make the claim "The server has two tools: describe, which takes a name, and ask, which takes a query. Neither takes a database."
3. Minor, items 4, 5: "The message names the word, so the agent can look it up and try again" is too wide. `describe` does not look up properties: `describe total` is an error, "say nothing about 'total'", although `total` is a property of `Order`. To satisfy: "The message names the word. The agent can then list the classes, look up the right one, and try again."
4. Minor, item 4: `describe` with the name of a table has no case. `describe Orders` works, and gives the class `Order`. To satisfy: add that case.
5. Minor, item 4: "An agent can get the words right and still write the wrong question" has no case. It is true: with `?stroe` written once for `?store`, a question for totals over 200 also gave 250 for two stores that have no such order, and it was not an error. To satisfy: add that question as a case, or point to <<ask-a-database-by-meaning>>, which has one.
6. Minor, missing for the reader: the server does not test its options when it starts. With a wrong `--connection`, it starts, `describe` works, and each valid `ask` is an error, "unable to open database file". With a wrong `--ontology`, every `describe` is an error. A reader who edits the paths in `mcp.json` will meet this. To satisfy: "The server starts even if a path is wrong. With a wrong database path, `describe` works and `ask` gives an error, so try both tools first", with a case.
7. Minor, missing for the reader: a connection string for SQL Server can hold a password, and the text puts it in a settings file. The server also reads the variable `SCOWL_CONNECTION`, which worked here. To satisfy: "To keep a password out of that file, leave out `--connection` and set the variable `SCOWL_CONNECTION`; see <<scowl-readme>>."
8. Minor, item 9: SDK is not spelled out. To satisfy: "the .NET 10 software development kit (SDK)".
