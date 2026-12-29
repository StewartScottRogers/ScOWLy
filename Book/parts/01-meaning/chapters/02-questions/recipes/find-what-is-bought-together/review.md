<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-what-is-bought-together

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 19292aa, against `scowl` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words.

Outcome of the first review: all three findings are fixed, and nothing new was found.

- The new sentences on one product were followed to the letter, from the question of the Solution. The answers are `Helmet,2` and `Bell,1`, as in the case.
- `shop.sql` and `tables.ttl` have the table `OrderLine` only, and the answers are the same.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for finding 1; the rest is minor.

By a separate agent, which did not write the recipe, 2026-12-28, at commit b4ddcc9, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.53.2: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open. The title fits the key.

1. Fixed. Moderate, items 1, 5: "For one product, write its name in place of `?one`, as in `ex:product "Lamp"`. The question then finds what goes with it." A reader who does that gets an error, because `?one` is still in the `FILTER`:

   ```
   scowl ask: No statement in the question mentions ?one.
   ```

   The exit code is 1. It is the same when `?one` is also taken out of `SELECT`, `GROUP BY` and `ORDER BY`. Without the `FILTER`, the lamp goes with itself: `Lamp,2`. The case passes because its question has another `FILTER`, which the prose does not mention. To satisfy: "For one product, write its name after the first `ex:product`, as in `ex:product "Lamp"`. Change the `FILTER` to `FILTER(?other != "Lamp")`, and take `?one` out of the other lines." Or show the question of that case in full.
2. Fixed. Minor, item 3: the question uses only the table `OrderLine`. `Store`, `Orders`, their rows, and `ex:StoreTable` and `ex:OrderTable` do nothing here. Tried: with `ex:LineTable` alone in the ontology file, the answers are the same. To satisfy, take the two tables out of `shop.sql` and `tables.ttl`.
3. Fixed. Minor, item 12: `exit-codes: [0, 1]`, but no case ends with 1. The list goes to agents. In all recipes but the three new ones on questions, it is the same as the exit codes of the cases. To satisfy, write `[0]`, or add a case that ends with 1.

Checked and right:

- 4,950 pairs: an order of 100 different products gave 4,950 answers.
- "Ask for one product first": with 10,000 orders and 30,000 lines, all pairs took about 7 seconds, and one product about 2. With 9,000 lines or fewer, each took 2 seconds or less.
- A product on two lines of one order does not make a pair with itself, and the order is counted once.
- A line without a product, and a line without an order, are left out.
- With two lamps in order 10, `COUNT(?order)` gives 3, and `COUNT(DISTINCT ?order)` gives 2.

One thing to know, and no finding: `Helmet` and `helmet` in one order are a pair, and so are `Helmet` and `Helmet` with a space after it. An empty text is a product too. That is the data, and not the question.

Not tried: Linux, macOS, PostgreSQL and SQL Server.
