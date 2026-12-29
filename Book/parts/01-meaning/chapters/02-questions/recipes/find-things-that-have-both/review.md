<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-things-that-have-both

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 19292aa, against `scowl` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words.

Outcome of the first review: all three findings are fixed, and nothing new was found.

- The new cases are right: no answers with a third product and the old number, and one Hill Bikes in place of two without `?store`.
- The `FILTER` with `&&` is written out in the Discussion.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: accept, with three minor findings open

By a separate agent, which did not write the recipe, 2026-12-28, at commit b4ddcc9, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.53.2: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open. The title fits the key.

1. Fixed. Minor, item 4: two sentences have no case, and do not say that they were tried by hand. Both are true.
   - "`?store` is in the answers so that two stores with the same name stay two." Tried: with a second Hill Bikes that bought both, there are two answers for that name, and one without `?store`.
   - "When the list changes, change the number too." Tried on the shop of the recipe: with `"Lamp"` added to the list and the number still 2, there are no answers, though both stores bought all three. The exit code is 0, and there is no message.

   To satisfy, add a case for each, or write that they were tried by hand. For the second, say what happens: "With the old number, the answers are wrong, and there is no message."
2. Fixed. Minor, item 8: "so `&&` finds nothing" is about a question that the reader has not seen. The Solution has no `&&`, and the claims show only the name of a file. To satisfy, write it out: "so `FILTER(?product = "Helmet" && ?product = "Bell")` finds nothing, without a message."
3. Fixed. Minor, item 12: `exit-codes: [0, 1]`, but no case ends with 1. The list goes to agents. In all recipes but the three new ones on questions, it is the same as the exit codes of the cases. To satisfy, write `[0]`, or add a case that ends with 1.

Checked and right:

- The question and the count gave the same stores, 68 on 9,000 lines and 100 on 30,000, in 2 to 6 seconds.
- `COUNT(DISTINCT ?product)` is needed, as the recipe says. With `COUNT(?product)`, a store with two helmets and no bell is in the answers, and the first Hill Bikes, with three such lines, is not.
- One line with `ex:product "Helmet" ; ex:product "Bell"` finds nothing either.
- An order without a store does no harm.
- One name for the order leaves out Lake Cycles, which bought the two in different orders.

Two things to know, and no findings: a store without a name is left out, because the question asks for the name. And `helmet` is not `Helmet`.

Not tried: Linux, macOS, PostgreSQL and SQL Server.
