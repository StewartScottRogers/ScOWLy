<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-the-chinook-music-store

## Second review

Verdict: accept. Its three minor findings, all in `verify.py` and not in the recipe, are fixed since

By the same separate agent, which did not write the recipe, 2026-12-28, at commit d746929, against ScOWL ae5851e (scowl 0.2.0) on Windows, with SQLite: every case passes, and lint has no findings. `run.sh` and `run.ps1` gave the printed answer in a temporary folder. No paragraph has more than 60 words. `run.ps1` gave it in Windows PowerShell 5.1 too.

All five findings of the first review are fixed. ADR-0008 says what is needed, its index line and the new rule in `Book/AI.md` agree with it, and the recipe keeps to it: a release and a commit, licences that permit the use, and nothing downloaded in the repository.

The change in `verify.py` was tried with a server on this computer. 404, 403 and 410 are still failures, so the recipe is broken. 429, 503, a refused connection and an unknown host are not run. These findings are for the lead:

1. Minor, ADR-0008 item 5: a server that accepts the connection and then sends nothing is not covered. The limit of 120 seconds in `run_lines` raises `TimeoutExpired`, which nothing catches. On Windows it stops `cmd.exe` and not `curl`, so verify went on waiting: with the limit set to 4 seconds, it had not returned when it was stopped. To satisfy, give `curl` its own limits in `run_lines`, after `cmd = resolve(...)`: `if what == "setup" and line.split()[0] == "curl": cmd = cmd.replace("curl ", "curl --connect-timeout 10 --max-time 25 ", 1)`. Four tries then take less than 120 seconds, and `curl` ends with 28, which is in `UNREACHABLE`. The line itself was not tried in `verify.py`; `curl` with such limits was, and ended with 28.
2. Minor: `run_lines` also runs `seed:`, which talks to the recipe's own servers. If one of those does not answer, or answers 500, the recipe is now "not run" where it was broken (tried). No recipe has `seed:` today. To satisfy: `if r.returncode and what == "setup" and unreachable(line, r):`.
3. Minor: exit code 92, an error in an HTTP/2 stream, is a failure of the transfer too, and is not in `UNREACHABLE`. To satisfy, add 16 and 92. This is from `curl`'s manual page, and was not tried.

Outcome of these three, checked the same day on the changes made after commit d746929: all are fixed, and nothing is open. A server that accepts and says nothing ends `curl` with 28 after 107 seconds with `--retry 3`, within the limit of 120, and the recipe is not run. A `seed:` line that cannot connect, or gets 503, is a failure again, and so is a 404 in `setup:`. 16 and 92 are in `UNREACHABLE`; no transfer that ends with them was tried. The recipe passes with the new limits.

Not tried in this review: Linux, macOS, PostgreSQL and SQL Server, and a computer without a network.

## First review

Sent back.

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL ae5851e (scowl 0.2.0) on Windows, with SQLite: every case passes, and lint has no findings. `run.sh` and `run.ps1` (PowerShell 7) downloaded everything and gave the printed answer in a temporary folder. The bibliography links answer. No paragraph has more than 60 words.

Checked in the downloaded database with SQL, without `scowl`: the three artists (the fourth has 87), the five customers, 3503 tracks, 978 without a composer (all missing values, no empty texts), 2328.6 and 20848.62, and the four names with two playlists. With the composer in `OPTIONAL`, `scowl` counts 3503. The file has 1,067,008 bytes. The database is pinned to release v1.4.5 and the ontology to a commit. Chinook's own licence permits copying and use, and ScOWL-Wisdom's README says MIT. Neither a database nor a shared ontology is in the recipe's folder.

1. Medium, item 5: "all made up or public" is not what the source says. Chinook's README says that the media data is real, from an iTunes library, that customers and employees are fictitious, and that the sales are random. To satisfy: "Chinook is a sample database: artists, albums, tracks, customers and invoices. The music is real, and the customers and the sales are made up; see <<chinook>>."
2. Medium, item 1: the Solution fails when pasted into Windows PowerShell 5.1, where `curl` is another command: "A parameter cannot be found that matches parameter name 'sSfL'". `run.ps1` avoids this with `cmd /c`. To satisfy, add after the paragraph on `curl`: "In Windows PowerShell 5.1, `curl` is another command. Use `run.ps1`, or PowerShell 7."
3. Medium, the method, for the lead and not the writer: `Book/AI.md` says "Declare every file as a fixture", and that a recipe's database comes from ScOWL-Nest. No rule or decision record covers a recipe that downloads in `setup:`, and this is the first. In `verify.py`, a download that fails counts as a failure, so the recipe is `broken` when GitHub or the network is down, while ADR-0006 says that a missing server is "not run, not broken". To satisfy, write a decision record and change that rule in `Book/AI.md` to match. Proposed: a recipe may download in `setup:` when the subject is a public database or shared ontology; each address names a release or a commit; the licence permits it; nothing downloaded is committed; and a failed download is not run, not broken.
4. Minor, item 5: "The first command downloads it" is wrong. The first command in the block makes `top-artists.rq`. To satisfy: "The first `curl` command downloads it", and "The next three download".
5. Minor, item 3: the Solution downloads `customers-who-spent-most.rq` and never uses it, and the Discussion does not say what it asks. To satisfy, add: "To run the question that came with it, use `--query-file customers-who-spent-most.rq`. It gives the customers who spent more than 45 dollars in all."

For another repository: the README of ScOWL-Wisdom's Chinook ontology says 977 tracks have no composer. This database has 978. The recipe is right for the file it downloads.

Not tried: Linux, macOS, PostgreSQL, SQL Server, and a computer without a network.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

The sentence on more than one table for a class agrees with the cases `list` and `track`. No findings.
