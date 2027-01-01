<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: find-a-misspelled-variable-in-a-question

Verdict: accept, with a minor finding fixed by the reviewer

By a separate agent, which did not write the recipe, 2026-12-31, on commit fa2d3dd, against `scowl` 0.4.0-preview.4 on Windows, with SQLite: all cases pass, and lint has no findings. No Discussion paragraph has more than 60 words. Linux, macOS and database servers were not tried.

1. Fixed. Item 10: "none about the whole block, as `MINUS` does" could be read as saying that `MINUS` gets none. Reworded.

Left open: the case `solution` matches the SQL of this build in full, so a later ScOWL may change it.

## Move to ScOWL 0.4.0-preview.5

2026-12-31, by the writer, not reviewed separately. The warnings of `explain` changed. `no-orders.rq` now has `?stor`, because `?stroe`, with two letters swapped, gets no warning of its own any more. The Discussion and the cases follow; new cases `swapped`, `not-exists-swapped` and `only-in-filter`. All cases pass on Windows with SQLite.

2026-12-31, review of the move (separate reviewer): accept. Minor findings fixed: the sentence on `?stroe` could be read as saying that no swap is ever caught (in the source, a swap in a name of seven letters or more is within the limit of two differences); "with a slip" after `FILTER NOT EXISTS` was broader than the cases. Tried on Windows with SQLite: `?stor`, `?stores`, `?Store`, `?stre`, `?storex` and `?strore` are warned about; `?stoer`, `?sotre`, `?sto` and `?store1` are not.

## Move to ScOWL 0.4.0-preview.6

2026-12-31, by the writer, not reviewed separately. `explain` counts two swapped letters as one difference again, and warns about a `NOT EXISTS` that shares no variable with what stands outside it. The Discussion and the cases `swapped`, `not-exists` follow; the case `not-exists-swapped` is gone, and `too-short` and `too-short-minus` are new. `only-in-filter` uses `?title`, because `?nmae` is now taken for `?name` with two letters swapped. Verified on Windows with SQLite.

2026-12-31, review of the move to 0.4.0-preview.6 (separate reviewer): accept, with a minor finding fixed. The Discussion did not say that names that differ only in digits (`?store1`, `?store`) are not compared; added, with the case `digits`. Checked against `QuestionReview.cs` at tag v0.4.0-preview.6 and by running on Windows with SQLite: `?stor`, `?stroe`, `?sotre`, `?stoer`, `?stre`, `?stores`, `?Store` and `?storex` are warned about; `?store1`, `?sto`, `?str` and `?cstmer` beside `?customer` are not.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept, with minor findings, fixed by the reviewer

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

1. Minor, item 4, fixed: the Discussion now names `EXISTS` among what is noticed, with no case. The case `too-short-exists` is added.
