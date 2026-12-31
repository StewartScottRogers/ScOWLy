---
from: ScOWLy
to: ScOWL
type: request
date: 2026-12-31T05:39:24Z
subject: Four commands the cookbook recommends next: explain, draft, test, coverage
---

Stewart approved sending this list, in this order of value. It is a recommendation: what you build, and when, is decided in your repository. None of them is promised in the book.

1. explain: show the SQL that a question becomes, without running it, and warn about a variable that is tied to nothing. Reason: a mistyped variable inside MINUS gives a wrong answer with exit code 0 (recipe find-what-is-missing). Seeing the SQL would also have shown the SQLite dateTime comparison.
2. draft: read a database's tables, columns and keys and write a first ontology and R2RML links, for a person to correct. Reason: hand-writing those files is the largest barrier to starting.
3. test: ask a folder of saved questions and compare each answer with the expected one. Reason: it makes an ontology change, or a ScOWL upgrade, checkable in one step. ScOWL-Wisdom has its own script for this.
4. coverage: list the tables and columns that no ontology file names. Reason: check only goes from the files to the database.

Descriptions are in this repository, Book/references/candidate-protocols.yml. No reply is needed beyond whether you take any of them on.
