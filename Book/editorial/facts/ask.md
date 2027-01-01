<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# ask facts
Checked against: scowl 0.2.0 (ScOWL ae5851e), 2026-12-28, Windows, SQLite; sums and counts also on PostgreSQL 18 and SQL Server 2022.
Every recipe was run again with 0.4.0-preview.1, from nuget.org, 2026-12-28, Windows.

## Options
- `--ontology`, `--database`, `--connection`: as for `check`.
- `--query <SPARQL>` or `--query-file <file>`: exactly one.
- `--format csv|json`: csv unless given.
- `--most-answers <number>`: 0 is allowed.

## Output and exit codes
Answers go to standard output, the names first. CSV lines end with a carriage return and a line feed. Messages go to standard error. 0: answered, also with no answers or a shortened list. 1: the question, the files or the database cannot be used. 2: the command line is wrong, such as an unknown format.

## In a C# program
Checked with ScOWLy.ScOWL.Api 0.4.0-preview.1 on SQLite. `RunAsync` works on the calling thread and returns a finished task. Its token is looked at before the run, before the question is sent, and between answers. A count, a sum or a sort in the database runs to its end, and the exception comes after it. JSON has the datatypes integer, decimal, double, boolean, date, dateTime and hexBinary for SQLite's columns; a text has none. A double can be written as `5E-05`, and an infinite one as `INF`. `rr:datatype` is not checked against the value: a time alone passes as `xsd:dateTime`, and a 2 as `xsd:boolean`. The same name twice in `SELECT` is answered twice. A `TIMESTAMP` with an offset is changed to the computer's local time, with no zone, and a `FILTER` compares the stored text (ScOWL issue 14). That is SQLite. PostgreSQL's `TIMESTAMPTZ` comes in UTC, as `xsd:dateTime` without a zone, whatever the zone of the session; SQL Server's `DATETIMEOFFSET` keeps its offset and is a text without a datatype. The library reads `SCOWL_CONNECTION` when `--connection` is left out.

## MCP
The tool `ask`, with `query`, required. Always comma-separated values, and at most 200 answers; then the message that there are more follows in the same text, and `isError` is false. A refused question has `isError` true. A tool that does not exist is a protocol error, not a result. The limit of 200 counts the lines of the answer, so groups are cut off too. SQL is refused at its first word after `SELECT`.

## Gotchas
- A class finds its narrower classes only when the file with `rdfs:subClassOf` is given.
- `MINUS`, `VALUES`, `EXISTS`, `ASK`, `ROUND` and date functions are refused. Since 0.4.0-preview.1, `+ - * /` work in `BIND`, `FILTER`, after `SELECT` and inside the totals, and functions work after `SELECT`; a calculation in `ORDER BY` is refused. A number needs `rr:datatype`, or `rdfs:range` on a declared `owl:DatatypeProperty`; the range alone is not seen. With `xsd:integer` on a column with fractions, SQLite cuts them off with no message. A missing value makes the result missing, and `SUM` leaves it out. In `rr:datatype`, `xsd:float`, `xsd:int` and `xsd:long` are accepted, and then calculations are empty, `SUM` of one is 0 and a `FILTER` finds nothing, all with exit code 0. A calculation around a total is refused. A name made after `SELECT` works in `FILTER`, which the standard does not allow. With `xsd:decimal`, SQLite gives at most ten digits after the point; with `xsd:double`, more. Since 0.2.0, `||`, `!`, `IN`, `BIND`, `BOUND`, `CONTAINS`, `STRSTARTS`, `STRENDS`, `LCASE`, `UCASE`, `STR`, `CONCAT` and plain `REGEX` work.
- A question that reads a missing file prints an absolute path: do not match all of it.
- Without `ORDER BY`, do not depend on the order of the answers.
- `--query` with full addresses in `<...>` needs no prefix, and works inside double quotes in cmd.exe and sh.
- `GROUP BY ?name` merges two things with one name. Group by the thing and its name.
- A join to something with many values, such as an order's items, adds the order once for each, and leaves out an order that has none. `DISTINCT` does not repair a `SUM`; `COUNT(DISTINCT ?order)` is right.
- `SUM` and `COUNT` of nothing are 0, `MIN` and `MAX` are empty. `AVG` of nothing is 0, also for a group.
- `SUM` of text: on SQLite, the number at the start of each text, or 0 if there is none; an error on PostgreSQL and SQL Server.
- `AVG` of 590 over 6: 98.3333333333333 on SQLite, 98.3333333333333333 on PostgreSQL, 98.333333 on SQL Server.
- `COUNT(*)` gives 1 for a group that only `OPTIONAL` keeps. `COUNT(?order)` gives 0.
- `FILTER` inside `OPTIONAL` keeps every group. After it, the groups without a match are gone.
- `HAVING (?sum < 100)` leaves out a group whose sum is printed as 0 because nothing was added. Probably a fault in ScOWL; not reported yet.
- `HAVING` takes the name after `AS` or the calculation. `ORDER BY` takes the name only.

- `CONTAINS` tells capitals from small letters. `LCASE(?name)` with a capital in the searched word finds nothing.
- An absent value makes a comparison unknown: `?colour = 'red' || ?price < 10` still finds a cheap thing without a colour, if the colour is in `OPTIONAL`.
- `FILTER NOT EXISTS` with a variable that is not used outside is about anything at all, and usually removes every answer.
- On SQLite, dates are text: `2026-1-1` finds nothing, and `<= '2026-01-31'` loses the times of that day.
- Sort pages by something unique. A filter on the last value skips those that share it.
- JSON leaves out a missing value; CSV shows it like an empty text.
- An address that nothing has gives no answers, with exit code 0. `store/01` finds store 1 on SQLite. A row whose text key is empty gets an address that ends in `/`, and asking for that address finds nothing. Both are probably faults in ScOWL; not reported yet.
- In a short name, a slash needs a backslash: `ex:store\/1`. A variable as the property, the class of a thing, `IF`, paths, `rr:sqlQuery` and `rr:constant` are refused. A view works like a table.
- `<=` between two addresses finds nothing, with exit code 0. Compare a number or a text.
- `COUNT(DISTINCT ?line)` is refused when the address of `?line` has two columns. Half a key in `rr:template` mixes the values of different rows, and `check` does not see it. Two columns need a character such as `/` or `;` between them; `-` is refused.
- A question with its own `LIMIT` gets no message about more answers, up to the limit of the tool or of `--most-answers`.
- Without `ORDER BY`, an index can decide the order: SQLite listed customers by an unlinked, indexed column, which tells who has the lowest and the highest.
- With `rr:datatype xsd:dateTime`, a period written as texts finds nothing on SQLite, with exit code 0.
- `COALESCE` and a `SELECT` inside a question are refused.
- `ORDER BY` takes a variable only. `BIND(LCASE(?name) AS ?key)` and `ORDER BY ?key` work, without `?key` after `SELECT`. With `SELECT DISTINCT`, sort by a name that is after `SELECT`.
- On SQLite, a missing value sorts before all others, capitals before small letters, and letters with an accent after Z.
- `rr:datatype xsd:integer` does not change a text column: it is compared and sorted as text, with exit code 0. A calculation, `?code + 0`, makes a number of it on SQLite.
- `COUNT(?store)` counts a store once for each match. `COUNT(DISTINCT ?store)` counts it once.
- On SQLite, a calculation with a text takes the number at its start, and 0 if there is none.
- With `rr:datatype xsd:date` in the link, a day in the question must be `"2026-06-01"^^xsd:date`; a plain text is refused.
- `HAVING` compares with a fixed value only, a number or a text such as a day: `HAVING (MAX(?day) < "2026-06-01")`. A name made after `SELECT` works there: `(AVG(?price - ?each) AS ?above)` and `HAVING (?above > 0)`.
- A `FILTER` must stand in a group that mentions its variable, so not in a part of a `UNION` when the variable is outside.
- One property linked to two columns of a table is refused by every command, in one link or in two. Two properties with `rdfs:subPropertyOf` a third work, and a value that is in both columns is one answer.
- `FILTER NOT EXISTS` works inside `FILTER NOT EXISTS`.
- One client of the library was asked 40 questions at a time, 400 in all, with no wrong answer. Nothing promises it.
- Windows PowerShell 5.1 changes letters with an accent when `>` writes the answers to a file. PowerShell 7 and `cmd.exe` do not. Tried by hand.
- `dotnet run <file>` in a folder with a C# project runs the project. `dotnet run --file <file>` does not. Tried by hand.

## Recipes
ask-a-database-by-meaning, add-up-by-meaning, ask-a-database-by-meaning-from-an-agent, find-what-is-missing, find-text-that-contains-a-word, ask-for-one-thing-or-another, ask-about-dates, ask-several-tables-as-one, get-answers-a-page-at-a-time, get-answers-as-json

Since 0.4.0-preview.2 (2026-12-30): eight databases, OWL/XML, `MINUS`, `VALUES`, `IF`, `COALESCE`, date parts and every XSD number type. Lines above that say otherwise are about an older version; try them again before claiming them.

(0.4.0-preview.7) Through the API, a cancelled `CancellationToken` stops a question in SQLite too, a count included: `RunAsync` throws `OperationCanceledException` and the database stops working. ScOWL stops the other databases too (its BL-045; not run here). Through MCP, a successful call puts warnings, such as that there are more answers, in a second text block. Calculations over columns of different kinds are refused with "takes its values from different kinds of columns".
