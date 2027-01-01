<!-- Copyright (c) 2026 Stewart Rogers. -->
# ScOWLy Cookbook Author: job notes

## 2026-12-31

From the how-to guide pages of Diátaxis (https://diataxis.fr/how-to-guides/), read through search results only:

- A how-to guide serves a reader who already has a goal, and guides what they do. Explanation belongs elsewhere, linked.
- Real tasks fork. A recipe should say where the reader has to judge, which here is the "when this recipe is the wrong choice" paragraph.

Nothing on testing the code in documentation was found. Our own method (every claim is a case) is the guide.

From our own work: on this date `Documentation/Working/In-Progress.md` still named a branch as waiting after it was merged, and a finished step as next.

## Proposals

- Bring `In-Progress.md` up to date in the same push that publishes or finishes something. Approved; now in `Documentation/Working/Working-Rules.md`.

## 2027-01-01, moving the book to ScOWL 0.4.0-preview.8

From our own work:

- A re-pin's list of broken recipes is not the whole list. A reviewer found three that the release made false with no failing case. Brief the reviewer to search the unchanged recipes against the release notes.
- A second push to a `verify-run/` branch cancels the run in progress, macOS included. On a release branch, push once the review is in when time allows.
- Only branches with `release` in the name run macOS (ADR-0011). Say which platforms a run covers after checking its jobs.
