<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-a-database-by-meaning-from-an-agent

## Move to ScOWL 0.4.0-preview.7

Verdict: accept, with minor findings, fixed

By ScOWLy Reviewer, which did not write the change, 2027-01-01, on the working tree, against ScOWL 0.4.0-preview.7 on Windows with SQLite: all cases pass, and lint has no findings. The program now reads every text block of a result, since warnings come in a second one. The Discussion put the message after the last answer; it now says a second text (fixed by the reviewer).

Not tried: Linux, macOS. The programs were read for platform differences and none was found.

## Review of the move to ScOWL f518cf9

Verdict: accept

By a separate agent, which did not write the change, 2026-12-27, against ScOWL f518cf9 on Windows, with SQLite: 14 of 14 cases pass, and lint has no findings. `scowl-mcp` was also sent messages directly, at f518cf9 and at ebfcbc8, with one more ontology file that declares a property, `price`, and links it to no table.

Not tried: Linux, macOS, `run.sh`, `run.ps1`, a PostgreSQL server, a real AI program, and the .NET 10 SDK (this computer has 11.0.101).

1. Major, items 4, 5, fixed with the wording below. The same reviewer, whose first verdict was revise, confirmed it; 14 of 14 cases pass again. An unchanged sentence was false for one of the two tools. "Each result says whether it is an error. A class that the ontology does not have is one, and so is a property that no file links to a table." At ebfcbc8, `describe` with `price` was an error. At f518cf9 it is not: `isError` is false, and the text says `In the database: not linked to a column`. Only `ask` still gives an error. To satisfy: "Each result says whether it is an error. A name that the ontology does not have is one, and so is a question with a property that no file links to a table." The cases `unknown-class` and `unknown-word` prove that wording.

## Review before the move

Verdict: accept

Second review, by the same separate agent, which did not write the recipe, 2026-12-27, against ScOWL ebfcbc8 on Windows: 13 of 13 cases pass, and lint has no findings. All eight findings of the first review are fixed. The changed text was checked against the program, and `run.sh`, with `ask.cs` beside it, gave the printed answer in a new folder. `ask` was tried with five wrong database paths, and each gave an error. The variable `SCOWL_CONNECTION` worked in place of `--connection`.

Not tried: `run.ps1`, Linux, macOS, SQL Server, a real AI program reading `mcp.json`, and the .NET 10 SDK that the text names (this computer has 11.0.101).

1. Minor, item 12, open: the case `wrong-database-ask` accepts any error, so it would also pass if `ask` failed for another reason. To satisfy: `stdout-matches: '^isError: true\n.*unable to open database file'`.
2. Minor, missing for the reader, open: "set the variable `SCOWL_CONNECTION`" does not say where. The server must receive it, and an AI program may not pass on all of its own variables. That was not tested here. Without the variable, `ask` gives an error, "--connection is missing", so the reader does find out. To satisfy: "set the variable `SCOWL_CONNECTION` where the server can read it".

## First review

Sent back, with 8 of 8 cases passing.

1. Major, item 4: the advice to use `COUNT` and `SUM` had no case. Fixed, with the case `count-and-add`, over all 256 answers.
2. Major, item 4: "no tool takes them, so the agent cannot choose another database" had no case. Fixed: the case `tools` now prints what each tool takes.
3. Minor, items 4, 5: "the agent can look it up" was too wide, because `describe` does not look up properties. Fixed: the text now says to list the classes and look up the right one.
4. Minor, item 4: no case for `describe` with the name of a table. Fixed, with the case `table-name`.
5. Minor, item 4: no case for a wrong question with the right words. Fixed, with the case `wrong-question` and a pointer to <<ask-a-database-by-meaning>>.
6. Minor: the text did not say that the server starts with a wrong path. Fixed for the database, with the cases `wrong-database-describe` and `wrong-database-ask`.
7. Minor: the text did not say how to keep a password out of the settings file. Fixed, citing <<scowl-readme>>; the new wording has finding 2 above.
8. Minor, item 9: SDK was not spelled out. Fixed.

After the verdict, the writer made the two changes that the open minor findings of the second review ask for. Nothing else changed.

## Move to ScOWL 0.4.0-preview.5

2026-12-31, by the writer, not reviewed separately. `explain` no longer warns about `?stroe`, so the cases `wrong-question` and `explain-warns` and the paragraph on `explain` now use `?stor`. All cases pass on Windows with SQLite.

2026-12-31, review of the move (separate reviewer): accept. Minor finding fixed: the case `explain-warns` did not check that the warnings name each other, and the paragraph on `explain` was reworded.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

The sentence on a column in brackets agrees with the output of `describe`. No findings.
