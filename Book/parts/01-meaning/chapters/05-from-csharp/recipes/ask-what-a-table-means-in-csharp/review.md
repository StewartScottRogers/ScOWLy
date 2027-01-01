<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: ask-what-a-table-means-in-csharp

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, at commit 1184cde, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows: all cases pass, and lint has no findings. `run.sh` and `run.ps1` gave the printed answer in new folders. No paragraph has more than 60 words.

Outcome of the first review: both findings are fixed, and nothing new was found. A word with one hyphen, such as `-h`, was tried too: it is read as a name, so the new sentence, which speaks of `--`, is right.

Not tried: Linux, macOS, ontology files in RDF/XML.

## First review

Verdict: accept, with two minor findings open

By a separate agent, which did not write the recipe, 2026-12-28, at commit 6adb1d3, against `ScOWLy.ScOWL.Api` 0.4.0-preview.1 on Windows: all cases pass, and lint has no findings. `run.sh` and `run.ps1` gave the printed answer in new folders. The expected outputs were worked out from the fixtures, and are right: Company is listed with the table Store because a store is a company. No paragraph has more than 60 words. The two cited links open.

1. Fixed. Minor, items 5, 6: `.. args` also lets options through, and the recipe does not say so. `--help` ends with exit code 2 and `unknown option '--help'`. `--ontology` with another folder makes ScOWL read that folder as well as `ontology`. A single `--ontology` takes the program's own `--ontology` as the name of a file, and ends with exit code 1 and a puzzling message. Nothing can be changed this way, but a program that passes on what a person typed lets them name files to read. To satisfy, after "`.. args` puts what was typed after `describe`.": "A word that starts with `--` is read as an option, so refuse one if the name comes from a person." Add a case, `args: ["--help"]`, exit code 2, standard output:

   ```
   No answer, with exit code 2. ScOWL says:
   scowl describe: unknown option '--help'. It takes --ontology.
   ```

2. Fixed. Minor, item 5: "That is a mistake in a program, and not something to show to a person who uses it" does not fit the program above it, which gets exit code 2 from what a person typed, and shows it. To satisfy: "Exit code 2 means that the command line is wrong, here because of two names. In a program that passes one name, it is a mistake in the program, and not something to show to the person who uses it."

Checked and right: capitals do not matter (`store` finds Store); an empty name gives exit code 1 and a message; a missing folder gives exit code 1 and a message, and throws nothing.

Not tried: Linux, macOS, ontology files in RDF/XML.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept, with minor findings, fixed by the reviewer

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

1. Minor, item 14, fixed: the paragraph on `describe` is split.
