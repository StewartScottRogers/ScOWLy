<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: compare-each-with-the-average

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed, uncommitted files in the working tree after commit e2c92f3, against `scowl` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. No paragraph has more than 60 words. `run.sh`, twice in one folder, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7 gave the expected answers in new folders.

Outcome of the first review: all four findings are fixed, and nothing new was found.

- The times are those of the first review, on one computer, and the recipe says that they were tried by hand. The two questions that replace the slow one are cases, and give the same product.
- With `xsd:decimal`, the product at exactly the average is not in the answer, and a case shows it. That `xsd:double` can let it in was tried in the first review; no case shows it.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for finding 1; the rest is minor. The question of the Solution is right.

By a separate agent, which did not write the recipe, 2026-12-29, on the uncommitted files in the working tree after commit e2c92f3, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. No paragraph has more than 60 words. The cited links open. The run scripts were not generated yet. The solution's question gave the expected answer in PowerShell 7 and Windows PowerShell 5.1.

1. Fixed. Moderate, items 4, 5: "For many thousands, ask for the average first" puts the limit too high, and no case or number shows the cost. Tried by hand with `above-average.rq` and `LIMIT 1`: 1,000 products took 0.9 seconds, and 5,000 took 16. To satisfy: "The database pairs each product with every other. Tried by hand, 1,000 products took about a second, and 5,000 took 16. For a longer list, ask for the average first, in a question of its own, and put the number into a second one." Add a case for each of the two questions. Tried: `SELECT (AVG(?p) AS ?average)` gives 240, and `FILTER(?price > 240)` then gives the Bicycle.
2. Fixed. Minor, item 5: "The prices must be numbers in the database, and the link needs `rr:datatype`" is half untrue here. With `Price TEXT` and `xsd:integer`, the answer was right: Bicycle, 900, 240, 660. Without `rr:datatype` the question is refused, with exit code 1. To satisfy: "The link needs `rr:datatype`. Without it, the question is refused, with exit code 1." Add a case for the refusal.
3. Fixed. Minor, items 4, 7: no case has prices with cents, and the reader is not told why `xsd:double` is wrong. Tried with 59.45, 58.91, 59.99, 59.00 and 59.90, whose average is exactly 59.45: with `xsd:double`, the product of 59.45 is in the answer, 2.8E-15 above the average. In 40 such tables this happened 8 times with `xsd:double`, and never with `xsd:decimal`. To satisfy: "For prices with cents, write `xsd:decimal` there. With `xsd:double`, a price that equals the average can come out a hair above it." Add a case with these five prices and `xsd:decimal`: the answer has 59.99 and 59.90 only.
4. Fixed. Minor, item 4: no case shows that the prices of something else get into the average. Tried with two offers of 5,000 and 6,000: without `a ex:Product` for `?any`, the answer is empty, with exit code 0; with it, it is right. The sentence is right. To satisfy, add these two as cases.

Checked and right:

- `<` for `>` gives those below, and the Pump is not among them.
- `ex:kind ?kind` for both, typed into `above-average.rq` and nothing else changed, gives the Lamp. `ex:kind "part"` for both does too, and on `?product` alone the answer is empty.
- `HAVING (?price > AVG(?each))` is refused, and so is `HAVING (?price > ?average)`.
- A price of 0 pulls the average down. Averages with a fraction are right: 241.25.
- When all prices are the same, nothing is above the average.
- The recipes in See Also have what is said of them, and <<find-what-changed-between-two-tables>> has `xsd:decimal`.

Things to know, and no findings: a product without a kind is missing from the comparison by kind, and does not count in its average.

Not tried: Linux, macOS, PostgreSQL and SQL Server.
