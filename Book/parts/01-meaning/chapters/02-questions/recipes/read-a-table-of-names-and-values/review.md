<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: read-a-table-of-names-and-values

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed files in the working tree after commit 3ab15dd, not committed yet, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, the new ones included, and lint has no findings. `run.sh` in Git Bash and `run.ps1` in PowerShell 7, once each in new folders, gave the expected answers. No paragraph has more than 60 words.

Outcome of the first review: all four findings are fixed, and nothing new was found.

- The new sentences were followed to the letter, from `products.rq`. With `ex:numberValue` for the weight, the `BIND`, the `FILTER` and `--ontology numbers.ttl`, the Bicycle and the Trailer are found, each with its colour and weight.
- `?fact ex:factName ?what ; ex:factValue ?value` gives one line for each of the six facts.
- The new case shows the Lamp, with a weight of `heavy`, below 9.
- `find-what-is-missing`, now in See Also, is about what is not there, as said.

Not tried: Linux, macOS, PostgreSQL, SQL Server and Windows PowerShell 5.1.

## First review

Verdict: send back, for findings 1 and 2; the rest is minor. The question of the Solution is right.

By a separate agent, which did not write the recipe, 2026-12-29, on the uncommitted files in the working tree after commit e2c92f3, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. There were no run scripts yet, so the setup and the solution were typed in a new folder, in Git Bash. No paragraph has more than 60 words. The cited links open.

1. Fixed. Moderate, items 5, 13: "For all the colours in one text, see <<join-texts-into-one>>" is false, and so is "for several values in one text" in See Also. That recipe says of itself: "This is the wrong recipe for putting the values of many rows in one place", and "`CONCAT` joins the parts of one answer." To satisfy, take out both, and write: "If a product has the same fact twice, it gets two lines. Two colours and two weights make four. To get one line for each fact instead, ask for `?fact ex:factName ?what ; ex:factValue ?value`." Tried: that question works, with a line for each fact. Add a case for it, or leave out the last sentence.
2. Fixed. Moderate, item 5: a value that is not a number becomes one without a message on SQLite. Tried with `numbers.ttl` and `?weight + 0`, exit code 0: `heavy` and `about 10` are 0, and `12 kg` is 12. With `FILTER(?kilos < 9)`, the products with `heavy` and `about 10` are in the answer. The recipe warns only that another database can refuse. To satisfy, replace "It was tried on SQLite only, and a database that refuses to calculate with a text such as `red` can refuse it." by "SQLite takes the number at the start of the text, and 0 if there is none. So a weight of `heavy` is below 9, and no message says so. This was not tried on other databases." Add a case with such a weight and `?kilos < 9`.
3. Fixed. Minor, item 1: "In `numbers.ttl`, below, the same column has a second property" does not name it, nor say to ask for it. Tried: `products.rq` with the `BIND` and the `FILTER`, and `--ontology numbers.ttl` added, is refused with exit code 1. The message says to give the column an `rr:datatype`, which the reader has done. With `ex:numberValue ?weight` it works. To satisfy: "In `numbers.ttl`, below, the same column has a second property, `ex:numberValue`, with `rr:datatype xsd:decimal`. Ask for that one in place of `ex:factValue`, and add `--ontology numbers.ttl`." The case `as-number` shows it already.
4. Fixed. Minor, item 4: the text has `?weight > 9`, and the case `as-text` has `?weight > "9"`. Both give the Trailer alone. To satisfy, write `FILTER(?weight > 9)` in `heavy-text.rq`; the answer stays the same.

Checked and right:

- One variable for both facts finds nothing. Without `OPTIONAL` around the weight, the Lamp is gone.
- Two colours and two weights make four lines.
- With `numbers.ttl` but without the calculation, `?weight > 9` still compares texts, so `+ 0` is needed.
- A view with a column for each fact, linked as a table, gives one line for each product with a short question.
- Grouped by the name, `Colour` and `colour` are apart, and so is `weight` with a space at its end.
- `use-a-database-view-where-an-ontology-file-stops` and `link-several-columns-with-one-meaning` have what is said of them.

Things to know, and no findings: a fact that is there without a value looks the same as one that is not there. Sorted by `?weight`, 12 comes before 9.5, because they are texts.

Not tried: Linux, macOS, PostgreSQL, SQL Server, `cmd.exe` and PowerShell.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept, with minor findings, fixed by the reviewer

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

1. Minor, item 4, fixed: that the view lets two points pass is now said to be tried by hand (`1.2.3` becomes 1.2).
2. Minor, item 14, fixed: the paragraph on `CAST` is split. The view takes the place of `+ 0`, which is gone.
