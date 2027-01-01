# Review: lay-out-an-ontology-like-a-finished-one

Reviewed 2026-12-31 by a separate reviewer, against `Book/REVIEW.md` and the rules that do not bend. The layout claims were checked against ScOWL-Wisdom at commit `9e36cfbcdbe4fed55d87e9f441d3ab78c7d7ae5b`.

## Verdict

accept, with minor findings, fixed in this folder.

## Findings fixed

1. "DVD" was not spelled out on first use (item 9).
2. "Runs any `scowl` command" had no case, and the program adds `--database` to every command but `describe`. "Any" is gone (items 4, 5).
3. "The layout is two folders": each Wisdom folder also has `README.md` and `database.txt`. Now "the layout that matters here" (item 5).
4. "Takes each answer from plain SQL": Wisdom's `AGENTS.md` allows plain SQL or the raw data. Both are now named (item 5).
5. The claim of `draft-is-not-finished` said no class has an `rdfs:comment`; the pattern shows only that `film_actor` has none. The claim now says that (item 12).

## Checked against the pinned commit

* `films.ttl` and `rentals.ttl` name no table or column; only `tables.ttl` does.
* Every class in both files has a label and a comment. No case says so; it is read from the pinned files.
* `film_category` adds `sk:inCategory` to the film and makes no class.
* `Actor`, `Customer` and `StaffMember` are each a kind of `sk:Person`, which has no table.
* Questions are `.rq` files with `.csv` answers; the answers are not taken from `scowl`.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

Only the list that `describe` gives, which now names more tables. The prose stays true. No findings.
