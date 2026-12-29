<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-who-has-everything

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed, uncommitted files in the working tree after commit e2c92f3, against `scowl` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. No paragraph has more than 60 words. `run.sh`, twice in one folder, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7 gave the expected answers in new folders.

Outcome of the first review: all three findings are fixed, and nothing new was found.

- The new sentences were followed to the letter. `CREATE INDEX SaleByStore ON Sale (StoreID, ProductID)`, on the 200 stores, 200 parts and 40,000 sales, brought `everything.rq` and `lacking.rq` from 26 seconds to 0.5 each.
- With `?part` in the answer and its name in `OPTIONAL`, the Lock without a name is in the list for Lake Cycles, with an empty name.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for finding 1; the rest is minor. The question of the Solution is right.

By a separate agent, which did not write the recipe, 2026-12-29, on the uncommitted files in the working tree after commit e2c92f3, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. No paragraph has more than 60 words. The cited links open. The run scripts were not generated yet. The solution's question gave the expected answer in PowerShell 7 and Windows PowerShell 5.1.

1. Fixed. Moderate, items 1, 4: "With many of both, that takes time" gives no idea of where that starts, and leaves out the repair. Tried by hand with 200 stores, 200 parts and 40,000 sales: `everything.rq` and `lacking.rq` took 26 seconds each. With an index on the two columns of the sales, each took under a second. The counting question took 0.3 seconds without one. To satisfy: "The database looks at each part for each store. Tried by hand, 200 stores, 200 parts and 40,000 sales took 26 seconds. With an index on both columns, `CREATE INDEX SaleByStore ON Sale (StoreID, ProductID)`, they took less than one. Counting was fast without it."
2. Fixed. Minor, item 4: "With another name in either place, the question asks something else, and no message says so" has no case. It is right. Tried in `everything.rq`, with exit code 0: with `?other` for the inner `?store`, all four stores are in the answer; with `?thing` for the inner `?part`, Hill Bikes, Lake Cycles and Town Wheels are. To satisfy, add these two as cases.
3. Fixed. Minor, items 1, 5: a part or a store without a name drops out of the list of what is lacking, and no message says so. Tried: with no name for the Lock, Lake Cycles is not in the list, as if it had everything. To satisfy, add: "The list asks for names. If a part can lack one, ask for `?part` as well, and put its name in `OPTIONAL`." Add a case, or say that it was tried by hand.

Checked and right:

- The Bicycle makes no difference. For every product and not only the parts, `?part a ex:Product` works in the same place.
- A store that never bought anything is in the list once for each part.
- Counting gives the same store, and without `DISTINCT` Town Wheels passes.
- With a kind that no product has, every store is in the answer. A class that no file links is refused instead, with a message.
- Sales without a store or without a product, and a product without a kind, do not change the answer.
- The three recipes in See Also have what is said of them.

Things to know, and no findings: two stores with one name give two equal lines.

Not tried: Linux, macOS, PostgreSQL and SQL Server.
