<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-about-one-thing-by-its-address

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 9f75764, against `scowl` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. No paragraph has more than 60 words.

Outcome of the first review: all four findings are fixed, and nothing new was found.

- `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answer in new folders.
- The sentences on the slash, on `IN`, on quotation marks and on a store without orders each say what `scowl` does, and each has a case.
- With `OPTIONAL` around the line about the orders, store 3 gives its name and two empty cells, as the new paragraph says.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for findings 1 and 2; the rest is minor.

By a separate agent, which did not write the recipe, 2026-12-28, at commit 5af07f9, against `scowl` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answer in new folders. No paragraph has more than 60 words. The cited links open. The title fits the key.

1. Fixed. Moderate, items 4, 5, 12: "A short name cannot have a slash" is false, in the Discussion and in the claim of the case `slash`. SPARQL allows a slash with a backslash in front of it, and so does `scowl`: with `PREFIX ex: <http://example.com/shop/>`, `ex:store\/1 ex:name ?name` answers `Hill Bikes`. It matters for a key of two columns: `l:1\/2` found the one line of `http://e/l/1/2`. To satisfy, write in the Discussion: "In a short name, a slash needs a backslash in front of it: `ex:store\/1` works, and `ex:store/1` is an error." Change the claim to "A short name with a bare slash is refused. The exit code is 1.", and add a case for `ex:store\/1`.
2. Fixed. Moderate, items 1, 8: "use `FILTER` with `IN`, as the claim below does" points at something the reader cannot see. The table of claims shows only `--query-file two-stores.rq`, and that file is not printed anywhere in the recipe. To satisfy, put the line in the prose: "For several things, use `FILTER(?store IN (store:1, store:3))`, with the `PREFIX` above."
3. Fixed. Minor, item 5: "An address in quotation marks is a text, and finds nothing either" is true in a `FILTER` and after a property, but not in front of a property, where the Solution puts the address first. `"http://example.com/shop/store/1" ex:name ?name` ends with exit code 1 and "a statement cannot be about a text or a number." To satisfy: "An address in quotation marks is a text. In front of a property it is an error, and elsewhere it finds nothing." Add a case for the error.
4. Fixed. Minor, item 4: "the same as for a store without orders" has no case. It is true: the question of the Solution, written for store 3, gives no answers, although the store is there and has a name. To satisfy, add that case. A sentence on `OPTIONAL` would help too: with `OPTIONAL { ?order ex:placedBy <http://example.com/shop/store/3> }`, the answer is `Town Wheels` and an empty cell.

Checked and right:

- `A/1 b` becomes `A%2F1%20b`, and the copied address finds the row. So do the copied addresses of codes with a colon, a plus sign, a percent sign, an é and Japanese letters. `%2f` in small letters works as well.
- `store/01` finds store 1. In a number column, `1.0` and `1%20` find it too. In a text column, `01` and `1` are two things.
- Two columns with a slash between them work. Without a sign between them, `scowl` refuses the template and says why.
- `store:1` works in front of a property too, not only in `IN`.
- A variable as the property is refused, as the recipe says.

Two things to know, and no findings:

- Capital letters count in SQLite: `abc` and `ABC` are two things, and an identifier such as `6F9619FF-8B86-D011-B42D-00C04FC964FF` is not found in small letters.
- An empty text as the key gives the address `http://e/t/`, and asking for that address finds nothing. That is a matter for the program, not for this recipe.

Not tried: Linux, macOS, PostgreSQL and SQL Server.

2026-12-30, review of the move to 0.4.0-preview.3 (separate reviewer): the sentence that `store/01` found store 1 was false in this version; replaced it, with the case `leading-zero`.
