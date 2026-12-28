<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: get-answers-as-json

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, against ScOWL 0.2.0 (ae5851e) on Windows, with SQLite: 7 of 7 cases pass, and lint has no findings. The changed text and the new expected outputs are right, and no paragraph is over 60 words.

One minor finding is open:

1. Minor, item 5: "A question with a mistake prints no JSON" is too wide. The wording came from the first review, and the error is the reviewer's. A misspelled value is a mistake too, and it prints an empty list with exit code 0, as the case `no-answers` shows. To satisfy: "A question that `scowl` refuses prints no JSON."

Not tried in this review: Linux, macOS, PostgreSQL, SQL Server.

Outcome of the first review: finding 1 is fixed but for the wording above. The page says that the database that fails part-way was tried by hand, which is true: the reviewer did it in the first review. Finding 2 is fixed.

## First review

Sent back.

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL 0.2.0 (ae5851e) on Windows, with SQLite: 7 of 7 cases pass, and lint has no findings. `run.sh`, twice in one folder, and `run.ps1` gave the printed answer. Each expected output was worked out from `shop.sql` and is right. No paragraph is over 60 words.

1. Major, items 4, 5: "When a question cannot be answered, `scowl` prints no JSON at all" is untrue. `scowl` writes each answer as it reads it. With a database file of 20,000 rows that was damaged in the middle, it printed about 10,000 answers, no closing brackets, a message on standard error, and exit code 1. The case `mistake` covers only a question that is refused before the first answer. To satisfy: "Look at the exit code before you use the output. A question with a mistake prints no JSON. If the database fails while the answers are read, the JSON stops part-way. In both cases the exit code is 1, and the message is plain text on standard error." State the second as tried by hand, or add a case. Change the claim of `mistake` to: "A question that names something without a link prints no JSON."
2. Minor, items 1, 5: the `datatype` is not `integer` but a whole address, and the page does not say that a text has none. A program that compares with `integer` fails, and the Problem is to tell a number from a text. To satisfy: "Every `value` is in quotation marks, a number too. A number has a `datatype`, here `+http://www.w3.org/2001/XMLSchema#integer+`, and a text has none. Turn it into a number yourself."

Tried by hand: quotation marks, a backslash, a line break and an accent in a name (all escaped correctly), a number with decimals (`double`), an average (`decimal`), binary data, a highest value of nothing (an empty object), and a database that cannot be opened (no JSON, exit code 1).

Not tried: Linux, macOS, PostgreSQL, SQL Server.

After the verdict, the writer made the changes that the open findings ask for. Nothing else changed.
