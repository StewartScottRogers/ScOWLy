<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: calculate-with-prices-and-quantities

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, against ScOWL 0.4.0-preview.1 from nuget.org, on Windows, with SQLite. All cases pass, and lint has no findings. The outputs of the new cases were worked out from `shop.sql` again, and are right. `run.ps1` gave the printed answer.

Nothing is open. Findings 1 to 6 of the first review are fixed: 1, 4 and 5 with cases, 2 and 3 in the text, and 6 in the wording.

"A total cannot be part of a calculation" was also tried in `HAVING`, with the name of a total in a second calculation, and with the number first. All are refused with a message.

Not tried in this review: Linux, macOS, PostgreSQL and SQL Server.

## First review

Sent back.

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL 0.4.0-preview.1 from nuget.org, on Windows, with SQLite. All cases pass, and lint has no findings. Each expected output was also worked out from `shop.sql`, and is right. `run.sh` gave the printed answer. The links of the cited sources open, and no paragraph has more than 60 words.

1. High, items 1 and 5: a datatype that `scowl` cannot calculate with gives a wrong answer and no message. With `rr:datatype xsd:float` on the price, `line-totals.rq` gives four empty totals, `SUM(?price * ?quantity)` gives 0, and `FILTER(?price * ?quantity > 100)` finds nothing. The exit code is 0 each time. `xsd:int` on the quantity empties the totals of `line-totals.rq` too. The Discussion warns about `xsd:integer` only. To satisfy, add this paragraph after "Choose the datatype with care", and two cases:
   - Text: "In `rr:datatype`, use only `xsd:decimal`, `xsd:integer` or `xsd:double`. With another number type, such as `xsd:float` or `xsd:int`, every result is empty, and `SUM` of a calculation gives 0. The exit code is 0, and no message says so."
   - Case `other-datatype`: the links with `xsd:float` for the price, and `line-totals.rq`. Expect exit 0, empty standard error, and the lines `product,total`, `Bell,`, `Helmet,`, `Lamp,`, `Road Bicycle,`.
   - Case `other-datatype-sum`: the same files and `SELECT (SUM(?price * ?quantity) AS ?total)`. Expect exit 0 and the lines `total`, `0`.
2. Medium, items 1 and 5: "If one value is missing, the result is missing" is not what the Solution does. A line without a price is not in the answer at all. A line for a Pump with no price was added by hand, and `line-totals.rq` did not list it, with no message. The rest of that paragraph depends on `OPTIONAL`, which it does not name. To satisfy, with a case for the first part, or "tried by hand":
   - "A line without a price is not in the answer of `line-totals.rq` at all. To see it, with an empty total, put the price in `OPTIONAL`, before `BIND`." That form was tried, and gives `Pump,`.
   - "Two lines here have no discount. With the discount in `OPTIONAL`, their results are empty, and `SUM` leaves both out: 755 in place of 780.5, with no message."
3. Minor, items 4 and 5: "SQLite at most ten after the point" is true for `xsd:decimal` only. With `xsd:double` for the price, the bells divide to `2.8333333333333335`. To satisfy: "Each database keeps its own number of digits. With `xsd:decimal`, SQLite gives at most ten after the point."
4. Minor, item 4: "`SUM` and the other totals" has a case for `SUM` only. `AVG`, `MIN`, `MAX` and `COUNT` of a product were tried by hand, and are right. To satisfy, add a case with `AVG(?price * ?quantity)`: 805.5 over 4 lines is `201.375`. Or write "inside `SUM`".
5. Minor, item 13: the next thing a reader tries is refused. `(SUM(?price * ?quantity) * 1.2 AS ?total)` ends with exit code 1. To satisfy: "A total cannot be part of a calculation. Put the factor inside: `SUM(?price * ?quantity * 1.2)`." Add a case for each: exit 1 with "expected AS and a name for the result", and the lines `total`, `966.6`.
6. Minor, item 10: "With the range alone, `scowl` still asks for one" is hard to follow. To satisfy: "With the range alone, the exit code is still 1, with the same message."

Also tried, with right answers: negative numbers, `?a-1` and `?a -1` without spaces, `-?a`, division from left to right, `HAVING` with a calculation, sorting by the name of a result, 0.1 + 0.2 as `xsd:decimal`, and 4,000,000,000 doubled. Above about 9 quintillion, a whole number becomes a rounded one.

Not tried: Linux, macOS, PostgreSQL, SQL Server and `run.ps1`.

2026-12-30, review of the move to 0.4.0-preview.2 (separate reviewer): "Other number types of XML Schema work too" claimed more than the case shows; now "Narrower number types", as tried.
