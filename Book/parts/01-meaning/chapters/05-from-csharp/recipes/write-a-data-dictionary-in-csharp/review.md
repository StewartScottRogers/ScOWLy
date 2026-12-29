<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: write-a-data-dictionary-in-csharp

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed files in the working tree after commit 3ab15dd, not committed yet, against ScOWLy.ScOWL.Api 0.4.0-preview.1 on Windows: all cases pass, the new ones included, and lint has no findings. `run.sh` in Git Bash and `run.ps1` in PowerShell 7, once each in new folders, gave the expected answers. No paragraph has more than 60 words.

Outcome of the first review: the finding is fixed, and nothing new was found.

- The new cases show a property `store` under the heading of the class `Store`, and two classes with one label. A table with the name of another class was tried in the first review.

Not tried: ontologies with `owl:imports`, RDF/XML files, how GitHub shows the document, Linux, macOS and Windows PowerShell 5.1.

## First review

Verdict: send back, for one minor finding. The program does what the Problem asks.

By a separate agent, which did not write the recipe, 2026-12-29, on the uncommitted files in the working tree after commit e2c92f3, against ScOWLy.ScOWL.Api 0.4.0-preview.1 and `scowl` 0.4.0-preview.1 on Windows: all cases pass, and lint has no findings. There were no run scripts yet, so the program was run with `dotnet run --file` in a new folder, in Git Bash. It was also run on three ontologies of ScOWL-Wisdom. No paragraph has more than 60 words.

1. Fixed. Minor, items 4, 5: a part of the document can explain more than its class, and the text speaks only of two classes with one label. `describe` does not mind capitals, and it knows properties and tables too. So the class `Product` of Northwind has the property `product` of an order line under its heading as well, with "The ontology files give no description of it." This is common: of the seven ontologies of ScOWL-Wisdom that were looked at, five have such a class, such as `Genre` in Chinook and `City` in Wide World Importers. It also spoils "Look for that sentence, and you know what is still to be written", because the sentence is then about a property.

   To satisfy, replace the paragraph "Two classes with one label" by: "`describe` explains everything that has the name, and capitals do not matter. A property `store`, or a table `Store` of another class, comes under the heading of the class `Store` too. Two classes with one label get the same heading and the same words twice, so give each a label of its own." Add a case with a class `Store` and a declared property `store`, and one with two classes of one label.

Checked and right:

- Two classes with one label: the same heading and the same words, twice.
- A label of several words, a class with two tables (`OrderA, OrderB`) and a class with no table are all read rightly.
- A label with two spaces in it is not understood. The program says so, ends with exit code 1, and writes nothing.
- An empty folder and a missing one end with exit code 1. A document from an earlier run stays as it was.
- A narrower class lists the properties of the wider one.
- `placedBy` is missing from the document, as the text says.
- Northwind has 11 classes, AdventureWorks 44 and Chinook 10, and each document has that many headings.
- The recipes that are linked have what is said of them.

Things to know, and no findings: a label with signs such as `*` or `<b>` is not changed for Markdown in the heading.

Not tried: ontologies with `owl:imports` (the ones at hand have none), RDF/XML files, how GitHub shows the document, Linux and macOS.
