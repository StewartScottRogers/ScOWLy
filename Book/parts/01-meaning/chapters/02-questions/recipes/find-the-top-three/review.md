<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-the-top-three

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed files in the working tree after commit c2556ac, not committed yet, against `scowl` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. The solution and the run scripts did not change; `run.sh` gave the expected answers in a new folder. `run.ps1` was not run again. No paragraph has more than 60 words.

Outcome of the first review: all five findings are fixed, and nothing new was found.

- The new sentences were followed to the letter, from `top.rq`. With `?kind` in `SELECT` and in `GROUP BY`, each line has its kind. With `ex:kind "part"` for both products, the answer is Helmet, Lock and Lamp.
- `?product a ex:Product` and `?other a ex:Product`, written as statements of their own, give the right answer, with and without a table of offers. The offers had prices as numbers here, and as text in the case: the question of the Solution ends with 1 for both.
- The times are those of the first review, on one computer, and the recipe says that they were tried by hand.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for finding 1; the rest is minor. The question of the Solution is right.

By a separate agent, which did not write the recipe, 2026-12-29, at commit c2556ac, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open.

1. Fixed. Moderate, items 1, 13: nothing warns about the change that a reader is likely to make first, the top three of one kind. The condition must be on `?other` as well. Tried, with exit code 0 and no message:
   - With `ex:kind "part"` on `?product` only, the answer is Helmet and Lock, each with 2 above. The Lamp is missing, because the Bicycle and the Trailer are counted.
   - With it on both, the answer is Helmet 0, Lock 0 and Lamp 2.

   To satisfy, add a paragraph: "For the top three of one kind only, put the condition on both products: `ex:kind "part"` for `?product` and for `?other`. With it on `?product` alone, products of other kinds are counted too, and no message says so." Add a case for each of the two.
2. Fixed. Minor, items 1, 5: "Put `?kind` in `GROUP BY` too" is not enough, and as written not needed. Followed to the letter from `top.rq`, the answer has no kind in it. Without `?kind` in `GROUP BY` the answer is the same, as long as it is not in `SELECT`. The case has it in both. To satisfy: "Put `?kind` in `SELECT` and in `GROUP BY` too."
3. Fixed. Minor, items 4, 5: "For a very long list, use `LIMIT`" gives no idea of where that starts, and does not say that ties are then lost. No case shows the cost. Tried by hand, `top.rq` with all prices different: 1,000 products took 0.7 seconds, 2,000 took 1.0, and 5,000 took 13. `LIMIT 3` on the 5,000 took 0.3. To satisfy: "The database compares each product with every other. Tried by hand, 1,000 products took about a second, and 5,000 took 13. For a longer list, use `LIMIT`, and look for ties yourself."
4. Fixed. Minor, items 1, 7: with your own data, the question fails when another table has `ex:price` too, such as the lines of an order. Tried: "The values of ?other come from different kinds of columns, and ScOWL cannot calculate over them together yet", exit code 1. The message does not lead to the repair. To satisfy, add: "If other things have a price too, say what you want: `?product a ex:Product` and `?other a ex:Product`." Tried: the answer is then right, with and without the other table. Add a case, or say that it was tried by hand.
5. Fixed. Minor, item 13: prices in a text column are compared as text, without a message. Tried, with `Price TEXT`: Bicycle 900, Helmet 60, Lock 60, and the Trailer of 300 is missing. `rr:datatype xsd:integer` in the ontology does not repair it. To satisfy, add: "The prices must be numbers in the database. As text, 60 comes above 300." Add a case, or say that it was tried by hand.

Checked and right:

- The Helmet and the Lock are both third, and four lines are right.
- `ORDER BY DESC(?price) LIMIT 3`, without `?name`, leaves out the Lock here too.
- Without `OPTIONAL`, the Bicycle is missing.
- Two in the first place: the next is third, and the list ends there.
- For the lowest prices, both changes were made to the letter in `top.rq`: Lamp, Helmet and Lock. The Pump, without a price, is in neither list. The last column is still called `above`.
- `HAVING (?above < 3)` gives the same answer.
- `COUNT(?other) + 1` in `SELECT` is refused with a message, so "Add one to `above`" is right to leave it to the reader.
- The three recipes in See Also have what is said of them.

Things to know, and no findings: `LIMIT 3` gives fewer than three lines when fewer than three products have a price. A product without a kind is missing from the answer for each kind.

Not tried: Linux, macOS, PostgreSQL and SQL Server.
