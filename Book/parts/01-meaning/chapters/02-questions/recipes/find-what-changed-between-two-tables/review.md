<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-what-changed-between-two-tables

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-29, on commit e2c92f3, against `scowl` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. `run.sh` gave the expected answers in a new folder. `run.ps1` was not run again. No paragraph has more than 60 words.

Outcome of the first review: all five findings are fixed, and nothing new was found.

- The two parts for a lost and a first price were added to `changes.rq` from the words of the Discussion. The lock is then given with its old price, and the bell with its new one.
- A lamp that is gone and had no price in the old table is given, with both places empty.
- That capitals and spaces make two products, and that 60 comes above 100 as text, is what the first review saw. The recipe says that they were tried by hand.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for findings 1 and 2; the rest is minor. The question of the Solution is right for its own data, where every product has a price.

By a separate agent, which did not write the recipe, 2026-12-29, at commit ad401a6, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. The cited links open.

1. Fixed. Moderate, items 1, 4, 5: "One kind of change is in none of the three parts" is false. There are four, all with exit code 0 and no message. Tried with `changes.rq` and empty prices:
   - a product in both tables that lost its price (the one the recipe names);
   - a product in both tables that got its first price;
   - a product that is gone, and had no price in the old table;
   - a new product that has no price yet.

   So "The second gives the products with no code in the new table, and the third those with no code in the old one" is not true either: those two parts also ask for a price.

   To satisfy, change parts two and three of `changes.rq`: `?product ex:oldCode ?code OPTIONAL { ?product ex:oldPrice ?old } FILTER NOT EXISTS ...`, and the same with `newCode` and `newPrice`. Tried: both products are then found, with empty places, and those with a price are found as before. Then write: "Two kinds of change are in none of the three parts: a product in both tables that lost its price, and one that got its first." Add a case for the first price and one for a gone or new product without a price.

   The two that remain can be two more parts of the same question, in place of "a question of its own". Tried, and right: `{ ?product ex:oldCode ?code ; ex:newCode ?code ; ex:oldPrice ?old FILTER NOT EXISTS { ?product ex:newPrice ?none } BIND("price removed" AS ?change) }`, and the reverse for "price added".
2. Fixed. Moderate, items 5, 6: "Calculations need `rr:datatype` in the link, as here" leads to wrong differences for prices with cents. Here it is `xsd:integer`. Tried with a `NUMERIC` column: from 8.50 to 8.99 gives `more` 0, and from 9.90 to 10.10 gives 1, with exit code 0 and no message. With `xsd:decimal`, they are 0.49 and 0.2. `changes.rq` itself is right with both. To satisfy, add: "For prices with cents, write `xsd:decimal` in both links. With `xsd:integer`, a rise from 8.50 to 8.99 is given as 0." Add a case, or say that it was tried by hand.
3. Fixed. Minor, items 1, 13: the codes must be written the same in both tables, and the recipe says this of the addresses only. Tried: `Bell` and `bell`, and `lock` with and without a space after it, are each given as gone and as new. To satisfy, add after the paragraph on `old/{Code}`: "The same happens to a code that is written in another way: `Bell` and `bell` are two products, and so are `lock` with and without a space after it." Add a case, or say that it was tried by hand.
4. Fixed. Minor, item 13: prices in text columns are compared as text, without a message, and `rr:datatype` does not repair it. Tried, with `Price TEXT` in both tables: `10` and `10.0` are given as changed. `up.rq` gives the product that went from 100 to 60, and not the one that went from 60 to 100. To satisfy, add: "The prices must be numbers in the database. As text, 60 comes above 100." Add a case, or say that it was tried by hand.
5. Fixed. Minor, item 14: the paragraph "One kind of change" has 66 words. To satisfy, split it when finding 1 is repaired.

Checked and right:

- The bell, with the same price in both tables, is not given.
- With `old/{Code}` and `new/{Code}`, all are gone and all are new, with exit code 0.
- `(?new - ?old AS ?more)` with `FILTER(?new > ?old)` gives only the helmet.
- The question for a removed price, written from the words of the Discussion, finds the lock.
- A code with a space and a slash in it is compared correctly.
- 5,000 products in each table took about a second without a key on `Code`, and less with one.
- <<join-answers-from-two-databases-in-csharp>> and the three recipes in See Also have what is said of them.

Things to know, and no finding: a code that is twice in one table is compared with each of its lines, so a price that is in both tables can still be given as changed.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

The refusal and the view repair have the cases `text-prices-refused`, `tag-views` and `tag-rise`. No findings.
