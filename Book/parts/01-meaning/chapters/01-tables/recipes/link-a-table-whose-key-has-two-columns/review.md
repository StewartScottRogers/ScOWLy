<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: link-a-table-whose-key-has-two-columns

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 19292aa, against `scowl` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words.

Outcome of the first review: all four findings are fixed, and nothing new was found.

- The new cases are right: 4 for a line with two deliveries, the 3 lines with `SELECT DISTINCT`, and the bell that swapped columns bring, without a message.
- The reason for the refusal of a dash is there. `%2F` for a slash in a value is marked as tried by hand, and it is what the first review saw.
- The Problem has the words "composite key".

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for finding 1; the rest is minor.

By a separate agent, which did not write the recipe, 2026-12-28, at commit b4ddcc9, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.53.2: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open. The title fits the key.

1. Fixed. Moderate, items 1, 5: "To count such rows, use `COUNT(*)`" is right only while each line comes once in the question. The case has no delivery in it. Tried: a second delivery for line `10/1`, and

   ```sparql
   SELECT (COUNT(*) AS ?lines) WHERE { ?line a ex:Line . ?delivery ex:brings ?line }
   ```

   The answer is 4, with exit code 0 and no message. There are 3 lines. The reader who needs `COUNT(DISTINCT ?line)` is the one with such a question, and gets a wrong number. To satisfy: "To count the rows of the table, use `COUNT(*)`. `scowl` cannot count different addresses that are made of two columns. When a line comes more than once, as with two deliveries, `COUNT(*)` counts it each time. Then ask for `SELECT DISTINCT ?line`, and count the answers." Add a case for the 4, and one for `SELECT DISTINCT`, which gave the 3 lines.
2. Fixed. Minor, items 4, 5: that swapped columns lead "to another line" has no case; the case shows only "to none". It is the worse of the two, and it is true. Tried: with the lines `1/10` (Bell, 9) and `1/11` (Tube, 7) in the table, the deliveries of `10/1` and `11/1` brought the bell and the tube, with exit code 0. To satisfy, add a case with such lines, and say in the Discussion that there is no message. `scowl check` does not find it either: "8 of 8 linked columns are in the database."
3. Fixed. Minor, item 7: "A dash is refused" has no reason with it. The likely one is that a value can have a dash in it, and `scowl` writes that dash as it is: a key `a-b` gives an address that ends in `a-b`. A slash in a value becomes `%2F`. `_`, `.` and `~` are refused between two columns as well; `,`, `:`, `|`, `+` and `!` are accepted. To satisfy: "A dash is refused, because a value can have a dash in it. A slash in a value is written as `%2F`, so it cannot be mistaken for the one between the columns." Add a case for the slash, or say that it was tried by hand.
4. Fixed. Minor, items 2, 11: the usual name for this, a composite key, is nowhere in the recipe, and no other recipe has it. A reader who searches for it does not find this one. To satisfy, add to the Problem: "This is called a composite key."

Checked and right:

- Text keys: `a/b` with `c`, and `a` with `b/c`, stay two things: `a%2Fb/c` and `a/b%2Fc`. Capitals, a space, an accent and a percent sign lead to the right line. An address with `%2F` can be asked for by itself.
- `;` in place of `/` gives the same answers.
- A key of three columns works in the same way, with `/` between all of them.
- `/` in one place and `;` in the other is refused with a clear message.
- The text on the mix is right: `Lamp,2` is there, and nobody ordered two lamps. A delivery of order 10 then brings four answers in place of one.
- `GROUP BY ?line` works with such an address.

One thing to know, and no finding: a row with a missing value in one of the two columns is left out, without a message. SQLite allows that in such a key.

Not tried: Linux, macOS, PostgreSQL and SQL Server.
