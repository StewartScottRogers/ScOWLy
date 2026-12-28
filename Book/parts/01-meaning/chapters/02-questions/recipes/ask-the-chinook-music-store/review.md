<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-the-chinook-music-store

Verdict: send back

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e (scowl 0.2.0) on Windows, with SQLite: every case passes, and lint has no findings. `run.sh` and `run.ps1` (PowerShell 7) downloaded everything and gave the printed answer in a temporary folder. The bibliography links answer. No paragraph has more than 60 words.

Checked in the downloaded database with SQL, without `scowl`: the three artists (the fourth has 87), the five customers, 3503 tracks, 978 without a composer (all missing values, no empty texts), 2328.6 and 20848.62, and the four names with two playlists. With the composer in `OPTIONAL`, `scowl` counts 3503. The file has 1,067,008 bytes. The database is pinned to release v1.4.5 and the ontology to a commit. Chinook's own licence permits copying and use, and ScOWL-Wisdom's README says MIT. Neither a database nor a shared ontology is in the recipe's folder.

1. Medium, item 5: "all made up or public" is not what the source says. Chinook's README says that the media data is real, from an iTunes library, that customers and employees are fictitious, and that the sales are random. To satisfy: "Chinook is a sample database: artists, albums, tracks, customers and invoices. The music is real, and the customers and the sales are made up; see <<chinook>>."
2. Medium, item 1: the Solution fails when pasted into Windows PowerShell 5.1, where `curl` is another command: "A parameter cannot be found that matches parameter name 'sSfL'". `run.ps1` avoids this with `cmd /c`. To satisfy, add after the paragraph on `curl`: "In Windows PowerShell 5.1, `curl` is another command. Use `run.ps1`, or PowerShell 7."
3. Medium, the method, for the lead and not the writer: `Book/AI.md` says "Declare every file as a fixture", and that a recipe's database comes from ScOWL-Nest. No rule or decision record covers a recipe that downloads in `setup:`, and this is the first. In `verify.py`, a download that fails counts as a failure, so the recipe is `broken` when GitHub or the network is down, while ADR-0006 says that a missing server is "not run, not broken". To satisfy, write a decision record and change that rule in `Book/AI.md` to match. Proposed: a recipe may download in `setup:` when the subject is a public database or shared ontology; each address names a release or a commit; the licence permits it; nothing downloaded is committed; and a failed download is not run, not broken.
4. Minor, item 5: "The first command downloads it" is wrong. The first command in the block makes `top-artists.rq`. To satisfy: "The first `curl` command downloads it", and "The next three download".
5. Minor, item 3: the Solution downloads `customers-who-spent-most.rq` and never uses it, and the Discussion does not say what it asks. To satisfy, add: "To run the question that came with it, use `--query-file customers-who-spent-most.rq`. It gives the customers who spent more than 45 dollars in all."

For another repository: the README of ScOWL-Wisdom's Chinook ontology says 977 tracks have no composer. This database has 978. The recipe is right for the file it downloads.

Not tried: Linux, macOS, PostgreSQL, SQL Server, and a computer without a network.
