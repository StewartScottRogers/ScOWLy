<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-text-that-contains-a-word-in-csharp

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 1184cde, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1` gave the printed answer in new folders. No paragraph has more than 60 words.

Outcome of the first review: all five findings are fixed, and nothing new was found. The program has not changed. The case `backslash` is now printed as a command that can be typed as it stands.

Not tried: Linux, macOS, PostgreSQL, SQL Server.

## First review

Verdict: accept, with five minor findings open

By a separate agent, which did not write the recipe, 2026-12-28, at commit 6adb1d3, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1` gave the printed answer in new folders. The expected outputs were worked out from the fixtures, and are right. No paragraph has more than 60 words. The two cited links open.

`ToSparqlText` was also tried by hand with 38 words against products made for them: a backslash, a quotation mark, both together, line breaks, a tab, a control character, `\u0022`, `%`, `_`, braces, an emoji, `--foo` and `--ontology`. None gave an error or changed the question, and each found what it should, apart from the letters in finding 3. No fault was found in the code.

1. Fixed. Minor, item 4: the Discussion says that a line break is written as `\n`, and no case shows it. To satisfy, add a case, `args: ["Bicycle\nLamp"]`, exit code 0, standard output `name`, with the claim: "A line break in the word gives no error. The word here is Bicycle, a line break, and Lamp; this table shows the line break as a space." Tried: it passes. A product named `Two`, line break, `Lines` was found too.
2. Fixed. Minor, item 8: the case `backslash` is printed as `dotnet run find.cs -- "Bicycle\"`. In `sh` the last quotation mark is then part of the word, and the command waits for more. To satisfy: `args: ["Bicycle\\Lamp"]`, claim "A backslash in the word gives no error." It prints `name`, exit code 0. It still tests the escaping: without it, ScOWL says "this backslash starts no known escape".
3. Fixed. Minor, items 4, 5: "whatever the capitals" holds for English, and for most other letters: `école` finds `École`, and `ÉCLAIR` is found by `éclair`. It does not hold for all. `istanbul` does not find `İstanbul`, `STRASSE` does not find `Straße`, and `οδος` does not find `ΟΔΟΣ`. To satisfy, after "`ToLowerInvariant` does that in the same way on every computer.": "Letters such as É work too. A few do not: `istanbul` does not find İstanbul. Both were tried by hand."
4. Fixed. Minor, item 5: the Discussion says nothing of a question that cannot be answered, though the program handles it. Without `shop.db`, it prints `scowl ask: unable to open database file` on standard error and ends with exit code 1. To satisfy, after "No answers is not an error ...": "If the question cannot be answered, the message goes to standard error and the exit code is 1, so the two are not mixed up. That was tried by hand, without the database file."
5. Fixed. Minor, items 5, 8: two things in the program are not explained. Two words without quotation marks are refused as an empty one is, and `$$"""` with `{{word}}` is new to many readers. To satisfy: "An empty word is in every name. The program refuses it, and two words that are not in quotation marks, and ends with exit code 2 before it asks." And: "The question has braces of its own, so its text starts with `$$`, and the word goes in with two braces."

Checked and right: without the backslashes, `26"` is an error, and the word in the case `smuggled` lists all five products; `DELETE WHERE` is refused with "ScOWL only reads. It cannot change data.", and the agent recipe that the last paragraph names has a case for each of these three.

Not tried: Linux, macOS, PostgreSQL, SQL Server.
