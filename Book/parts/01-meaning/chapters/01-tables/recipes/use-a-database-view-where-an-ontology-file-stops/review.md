<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: use-a-database-view-where-an-ontology-file-stops

## First review

Verdict: send back, for findings 1 and 2; the rest is minor.

By a separate agent, which did not write the recipe, 2026-12-28, at commit 5af07f9, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.53.2: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and `run.sh` gave them again in the same folder. No paragraph has more than 60 words. The cited links open. The title fits the key.

1. Moderate, items 1, 5: "When you change the number in the view, change the sentence too" leads the reader into a silent failure. `shop.sql` has `CREATE VIEW IF NOT EXISTS`, which leaves a view that is there as it is. Tried: `> 200` changed to `> 100` in `shop.sql`, and the file run again. The exit code is 0, there is no message, and Lake Cycles, with 200, stays `small`. To satisfy, write the view in `shop.sql` as

   ```sql
   DROP VIEW IF EXISTS StoreFacts;
   CREATE VIEW StoreFacts AS
   ```

   Tried: Lake Cycles is then `large`. Or keep the file, and add to the Discussion: "`CREATE VIEW IF NOT EXISTS` leaves an old view as it is, and says nothing. To change the view, run `DROP VIEW StoreFacts` first."
2. Moderate, item 5: "The word has a meaning now that nobody can see in the database" is false. The rule is in the database, in the text of the view: `sqlite3 shop.db ".schema StoreFacts"` prints `CASE WHEN SUM(Total) > 200 THEN 'large'`. To satisfy: "An answer says `large`, and not what that means. The rule is in the text of the view, and `ontology/meaning.ttl` says it in words: large is more than 200." The last sentence of the paragraph can stay.
3. Minor, items 3, 13: the paragraph on doing without a view names only the sum. The Problem starts with "a value that is the same for all", and a question can do that too: `SELECT ?name ("NL" AS ?country)` gave `NL` for each store. The word for a group does need the view here, because `scowl` answers "ScOWL does not support IF yet." To satisfy, add: "A fixed value can be in the question too: `("NL" AS ?country)`.", with a case.
4. Minor, item 4: "so other files can say more about the same store" has no case. It is true: with a file that links `Store` and `Orders` beside `facts.ttl`, a question took the size from the view and the total of each order from the table. To satisfy, add a case with such a file, and a question for `ex:size` and `ex:total` together.
5. Minor, item 9: R2RML is not spelled out. Other recipes write "the RDB to RDF Mapping Language (R2RML)". To satisfy, do the same here.

Checked and right:

- SQLite gives no type for `Country`, `Bought` and `Size`. That does no harm: `=`, `>`, `ORDER BY`, `SUM`, `AVG`, `MAX`, `COUNT` and `GROUP BY` were right with them. `Bought` is a whole number in the JSON output, and it is compared as a number.
- Two files that both link a name, with the same names in both, give each name once, and `COUNT` and `SUM` are not doubled.
- A store without orders has 0 and `small`. In a view without `COALESCE`, a store without orders is missing from the answers, so the recipe is right to use it.
- `rr:object`, `rr:termType` and a template without a column are refused as well, so none of them is another way to a fixed value.
- `scowl check` finds a wrong name of a column in a view.

One thing to know, and no finding: `?bought * 2` is refused until the column has an `rr:datatype`. That is so for a column of a table too, and the recipe on prices, in See Also, has it.

Not tried: Linux, macOS, PostgreSQL, SQL Server, and the right to read a view there.
