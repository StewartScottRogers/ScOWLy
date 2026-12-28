<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: get-answers-as-json-in-csharp

## First review

Verdict: send back, for findings 1 to 4; the rest is minor.

By a separate agent, which did not write the recipe, 2026-12-28, at commit 6db6d71, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh` and `run.ps1`, with the program beside them, gave the printed answer in new folders. The expected outputs were worked out from the fixtures, and are right. No paragraph has more than 60 words. The cited links open.

1. Major, items 1, 5: the Problem asks for "dates as dates", and a date without a time comes out as text. A column made as `DATE` arrives with the datatype `xsd:date`, which `ReadValue` does not know: the program prints `"2026-01-31" (String)`. No case has such a column. To satisfy: in `ReadValue`, `XmlSchema + "date" => DateOnly.Parse(text, CultureInfo.InvariantCulture),`; in `Describe`, `DateOnly day => $"{day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} (DateOnly)",`; a `DATE` column in the fixture and the solution case; and in the Discussion six datatypes, `DateOnly` among them, and "six kinds".
2. Major, item 5: a true value can become `False`, with no message. An `INTEGER` column with `rr:datatype xsd:boolean` arrives as `"1"` with the datatype boolean, and `text == "true"` makes that `False`. To satisfy: `text is "true" or "1"`, and a case for it.
3. Moderate, item 5: `new Uri(text)` changes what the identifier means. `Uri` leaves out what is after `#` when it compares: `new Uri("http://e.com/s#1") == new Uri("http://e.com/s#2")` is true, and a set of the two holds one. Many ontologies name their things with `#`. It also prints `store/a%20b` as `store/a b`, which is not the identifier. To satisfy: `record Thing(string Identifier);` at the end, `return new Thing(text);`, `Thing thing => $"{thing.Identifier} (Thing)",` in `Describe`, `(Thing)` in the solution case, and in the Discussion: "The identifier of a thing has the type `uri`, and becomes a `Thing`, a record of this program. The `Uri` of .NET is not right for it: two that differ only after `#` count as equal."
4. Moderate, items 4, 5: numbers that ScOWL writes stop the program. An infinite `REAL` arrives as `INF`, and `double.Parse` throws a `FormatException`. With `rr:datatype xsd:decimal`, a small number arrives as `5E-05` and a large one as `1E+30`. `decimal.Parse` without `NumberStyles.Float` throws a `FormatException` for both, and for the second the Discussion promises an `OverflowException`. To satisfy: `decimal.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture)`, and before the line for `double`, `XmlSchema + "double" when text is "INF" => double.PositiveInfinity,` and the same for `"-INF"` with `double.NegativeInfinity`.
5. Minor, items 5, 8: the Discussion does not say that `rr:datatype` is a label that ScOWL does not check. 7.5 with `xsd:integer` arrives as `7.5`, and `long.Parse` throws a `FormatException`. `xsd:int` is left as text. To satisfy, after "or from `rr:datatype` in the ontology files.": "`scowl` does not check that label. If the value does not fit it, the program ends with an exception. A label that the program does not know, such as `xsd:int`, leaves a text."
6. Minor, item 5: "the answers to any question" has an exception. ScOWL answers `SELECT ?name ?name` with the name twice, and `ToDictionary` throws an `ArgumentException`. To satisfy: `.Distinct()` after `.Select(name => name.GetString()!)`. Tried: it gives one name and all three answers.
7. Minor, item 5: "was tried by hand for `decimal`" can say more. A whole number too large for `long` was tried here too, a text of 31 digits with `rr:datatype xsd:integer`, and throws an `OverflowException`. To satisfy: "and was tried by hand for both."

The changes to the program in findings 1 to 4 were tried together. They give the printed answer, with `(Thing)`, and `2026-01-31 (DateOnly)`, `True`, `Infinity`, `0.00005 (Decimal)` and `1E+30 (Double)`.

Checked and right: a missing value and an empty text; the exit code of a refused question; `COUNT`, `SUM` and `AVG`; a name in `SELECT` that is nowhere in the question is refused by ScOWL; bytes are left as text.

A point for ScOWL, not for this recipe: a `TIMESTAMP` with a time zone leaves `ask` changed to this computer's time, and without a zone.

Not tried: Linux, macOS, PostgreSQL, SQL Server.
