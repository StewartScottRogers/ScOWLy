<div align="center">

<img src="Book/images/owl.svg" alt="ScOWLy's scowling owl" width="200">

# ScOWLy

### The ScOWL Cookbook: build an ontology, and teach your database what its data means

![Status](https://img.shields.io/badge/status-in_the_works-6B5E4D?style=for-the-badge)

[![Program](https://img.shields.io/badge/program-ScOWL-1C1A17)](https://github.com/StewartScottRogers/ScOWL)
[![.NET](https://img.shields.io/badge/.NET-10-512BD4)](https://dotnet.microsoft.com/)

</div>

---

**Status: just started.** The first recipes are written, and each is checked on Linux, macOS and Windows. The tools that build, check and publish the book are in place.

## What this book will be

A cookbook for [ScOWL](https://github.com/StewartScottRogers/ScOWL), a C# program that puts an *ontology* on top of a database you already have. An ontology is a map of what the data means.

Each recipe will solve one small problem, run for real, and show what happened beside what the book says should happen. It is for people and AI agents. Each will come three ways:

| | Surface | How you use it |
|---|---|---|
| ⌨️ | **Console** | A `scowl` command |
| 🧩 | **C#** | A single-file .NET program |
| 🤖 | **AI agent** | The same task through the MCP host, `scowl-mcp` |

ScOWL is an early version, [on NuGet](https://www.nuget.org/packages/ScOWLy.ScOWL) as a preview, with [downloads](https://github.com/StewartScottRogers/ScOWL/releases) for Windows, Linux and macOS. It reads ontology files in Turtle, RDF/XML and OWL/XML, and answers questions from SQL Server, PostgreSQL, MySQL, MariaDB, Oracle, Firebird, DuckDB and SQLite. No recipe in this book runs it on Oracle: that it reads Oracle is ScOWL's own account. It only reads: it never changes a database. It has eight commands: `describe` says what a table, class or property means, `check` compares an ontology with a database, `coverage` lists what an ontology leaves out, `draft` writes a first ontology, `ask` answers a question, `explain` shows its SQL, `test` checks saved questions against their answers, and `status` says how far along ScOWL is.

## Watch it being built

<img src="Book/images/scowly-history.webp" alt="A Gource film of the ScOWL and ScOWLy repositories growing" width="800">

## Recipes

| Recipe | Status |
|---|---|
| [Asking What a Table Means](Book/parts/01-meaning/chapters/01-tables/recipes/ask-what-a-table-means/recipe.adoc) | Accepted |
| [Checking That an Ontology Fits a Database](Book/parts/01-meaning/chapters/01-tables/recipes/check-that-an-ontology-fits-a-database/recipe.adoc) | Accepted |
| [Connecting to PostgreSQL](Book/parts/01-meaning/chapters/01-tables/recipes/connect-to-postgresql/recipe.adoc) | Accepted |
| [Connecting to SQL Server](Book/parts/01-meaning/chapters/01-tables/recipes/connect-to-sql-server/recipe.adoc) | Accepted |
| [Writing the Ontology Files for a Table](Book/parts/01-meaning/chapters/01-tables/recipes/write-an-ontology-for-a-table/recipe.adoc) | Accepted |
| [Linking a Table That Joins Two Others](Book/parts/01-meaning/chapters/01-tables/recipes/link-a-table-that-joins-two-others/recipe.adoc) | Accepted |
| [Using an Ontology Saved as RDF/XML](Book/parts/01-meaning/chapters/01-tables/recipes/use-an-ontology-saved-as-rdf-xml/recipe.adoc) | Accepted |
| [Using a Database View Where an Ontology File Stops](Book/parts/01-meaning/chapters/01-tables/recipes/use-a-database-view-where-an-ontology-file-stops/recipe.adoc) | Accepted |
| [Linking a Table Whose Key Has Two Columns](Book/parts/01-meaning/chapters/01-tables/recipes/link-a-table-whose-key-has-two-columns/recipe.adoc) | Accepted |
| [Showing Words Instead of Codes](Book/parts/01-meaning/chapters/01-tables/recipes/show-words-instead-of-codes/recipe.adoc) | Accepted |
| [Linking Several Columns with One Meaning](Book/parts/01-meaning/chapters/01-tables/recipes/link-several-columns-with-one-meaning/recipe.adoc) | Accepted |
| [Asking a Database a Question by Meaning](Book/parts/01-meaning/chapters/02-questions/recipes/ask-a-database-by-meaning/recipe.adoc) | Accepted |
| [Adding Up and Counting by Meaning](Book/parts/01-meaning/chapters/02-questions/recipes/add-up-by-meaning/recipe.adoc) | Accepted |
| [Finding What Is Missing](Book/parts/01-meaning/chapters/02-questions/recipes/find-what-is-missing/recipe.adoc) | Accepted |
| [Finding Text That Contains a Word](Book/parts/01-meaning/chapters/02-questions/recipes/find-text-that-contains-a-word/recipe.adoc) | Accepted |
| [Asking for One Thing or Another](Book/parts/01-meaning/chapters/02-questions/recipes/ask-for-one-thing-or-another/recipe.adoc) | Accepted |
| [Asking About Dates](Book/parts/01-meaning/chapters/02-questions/recipes/ask-about-dates/recipe.adoc) | Accepted |
| [Asking Several Tables as One](Book/parts/01-meaning/chapters/02-questions/recipes/ask-several-tables-as-one/recipe.adoc) | Accepted |
| [Getting Answers a Page at a Time](Book/parts/01-meaning/chapters/02-questions/recipes/get-answers-a-page-at-a-time/recipe.adoc) | Accepted |
| [Getting the Answers as JSON](Book/parts/01-meaning/chapters/02-questions/recipes/get-answers-as-json/recipe.adoc) | Accepted |
| [Joining Texts into One](Book/parts/01-meaning/chapters/02-questions/recipes/join-texts-into-one/recipe.adoc) | Accepted |
| [Asking About a Table That Points to Itself](Book/parts/01-meaning/chapters/02-questions/recipes/ask-about-a-table-that-points-to-itself/recipe.adoc) | Accepted |
| [Finding Duplicates](Book/parts/01-meaning/chapters/02-questions/recipes/find-duplicates/recipe.adoc) | Accepted |
| [Finding the Newest of Each](Book/parts/01-meaning/chapters/02-questions/recipes/find-the-newest-of-each/recipe.adoc) | Accepted |
| [Asking the Chinook Music Store](Book/parts/01-meaning/chapters/02-questions/recipes/ask-the-chinook-music-store/recipe.adoc) | Accepted |
| [Calculating with Prices and Quantities](Book/parts/01-meaning/chapters/02-questions/recipes/calculate-with-prices-and-quantities/recipe.adoc) | Accepted |
| [Asking about One Thing by Its Address](Book/parts/01-meaning/chapters/02-questions/recipes/ask-about-one-thing-by-its-address/recipe.adoc) | Accepted |
| [Finding What Is Bought Together](Book/parts/01-meaning/chapters/02-questions/recipes/find-what-is-bought-together/recipe.adoc) | Accepted |
| [Finding Things That Have Both](Book/parts/01-meaning/chapters/02-questions/recipes/find-things-that-have-both/recipe.adoc) | Accepted |
| [Keeping a Running Total](Book/parts/01-meaning/chapters/02-questions/recipes/keep-a-running-total/recipe.adoc) | Accepted |
| [Finding the Top Three](Book/parts/01-meaning/chapters/02-questions/recipes/find-the-top-three/recipe.adoc) | Accepted |
| [Finding Gaps in a Series of Numbers](Book/parts/01-meaning/chapters/02-questions/recipes/find-gaps-in-a-series-of-numbers/recipe.adoc) | Accepted |
| [Finding Bookings That Overlap](Book/parts/01-meaning/chapters/02-questions/recipes/find-bookings-that-overlap/recipe.adoc) | Accepted |
| [Finding What Changed between Two Tables](Book/parts/01-meaning/chapters/02-questions/recipes/find-what-changed-between-two-tables/recipe.adoc) | Accepted |
| [Counting by Size](Book/parts/01-meaning/chapters/02-questions/recipes/count-by-size/recipe.adoc) | Accepted |
| [Sorting the Answers](Book/parts/01-meaning/chapters/02-questions/recipes/sort-the-answers/recipe.adoc) | Accepted |
| [Comparing Two Periods](Book/parts/01-meaning/chapters/02-questions/recipes/compare-two-periods/recipe.adoc) | Accepted |
| [Comparing Each with the Average](Book/parts/01-meaning/chapters/02-questions/recipes/compare-each-with-the-average/recipe.adoc) | Accepted |
| [Finding Who Has Everything](Book/parts/01-meaning/chapters/02-questions/recipes/find-who-has-everything/recipe.adoc) | Accepted |
| [Saving the Answers to a File](Book/parts/01-meaning/chapters/02-questions/recipes/save-the-answers-to-a-file/recipe.adoc) | Accepted |
| [Finding Who Stopped Buying](Book/parts/01-meaning/chapters/02-questions/recipes/find-who-stopped-buying/recipe.adoc) | Accepted |
| [Reading a Table of Names and Values](Book/parts/01-meaning/chapters/02-questions/recipes/read-a-table-of-names-and-values/recipe.adoc) | Accepted |
| [Adding Up by Month](Book/parts/01-meaning/chapters/02-questions/recipes/add-up-by-month/recipe.adoc) | Accepted |
| [Asking a Database a Question by Meaning from an Agent](Book/parts/01-meaning/chapters/03-agents/recipes/ask-a-database-by-meaning-from-an-agent/recipe.adoc) | Accepted |
| [Finding Text That Contains a Word from an Agent](Book/parts/01-meaning/chapters/03-agents/recipes/find-text-that-contains-a-word-from-an-agent/recipe.adoc) | Accepted |
| [Finding What Is Missing from an Agent](Book/parts/01-meaning/chapters/03-agents/recipes/find-what-is-missing-from-an-agent/recipe.adoc) | Accepted |
| [Getting Answers a Page at a Time from an Agent](Book/parts/01-meaning/chapters/03-agents/recipes/get-answers-a-page-at-a-time-from-an-agent/recipe.adoc) | Accepted |
| [Explaining a Table to an Agent](Book/parts/01-meaning/chapters/03-agents/recipes/explain-a-table-from-an-agent/recipe.adoc) | Accepted |
| [Adding Up and Counting by Meaning from an Agent](Book/parts/01-meaning/chapters/03-agents/recipes/add-up-by-meaning-from-an-agent/recipe.adoc) | Accepted |
| [Asking About Dates from an Agent](Book/parts/01-meaning/chapters/03-agents/recipes/ask-about-dates-from-an-agent/recipe.adoc) | Accepted |
| [Keeping a Column from an Agent](Book/parts/01-meaning/chapters/03-agents/recipes/keep-a-column-from-an-agent/recipe.adoc) | Accepted |
| [Asking Two Databases from an Agent](Book/parts/01-meaning/chapters/03-agents/recipes/ask-two-databases-from-an-agent/recipe.adoc) | Accepted |
| [Telling an Agent What ScOWL Supports](Book/parts/01-meaning/chapters/03-agents/recipes/tell-an-agent-what-scowl-supports/recipe.adoc) | Accepted |
| [Finding Out What Your ScOWL Can Do](Book/parts/01-meaning/chapters/04-the-program/recipes/find-out-what-your-scowl-can-do/recipe.adoc) | Accepted |
| [Installing ScOWL](Book/parts/01-meaning/chapters/04-the-program/recipes/install-scowl/recipe.adoc) | Accepted |
| [Asking a Database a Question by Meaning in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/ask-a-database-by-meaning-in-csharp/recipe.adoc) | Accepted |
| [Asking What a Table Means in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/ask-what-a-table-means-in-csharp/recipe.adoc) | Accepted |
| [Checking That an Ontology Fits a Database in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/check-that-an-ontology-fits-a-database-in-csharp/recipe.adoc) | Accepted |
| [Finding Text That Contains a Word in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/find-text-that-contains-a-word-in-csharp/recipe.adoc) | Accepted |
| [Asking About Dates in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/ask-about-dates-in-csharp/recipe.adoc) | Accepted |
| [Getting Answers a Page at a Time in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/get-answers-a-page-at-a-time-in-csharp/recipe.adoc) | Accepted |
| [Finding What Is Missing in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/find-what-is-missing-in-csharp/recipe.adoc) | Accepted |
| [Getting Answers as JSON in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/get-answers-as-json-in-csharp/recipe.adoc) | Accepted |
| [Adding Up and Counting by Meaning in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/add-up-by-meaning-in-csharp/recipe.adoc) | Accepted |
| [Giving Up on a Question That Takes Too Long in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/give-up-on-a-long-question-in-csharp/recipe.adoc) | Accepted |
| [Connecting to PostgreSQL in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/connect-to-postgresql-in-csharp/recipe.adoc) | Accepted |
| [Connecting to SQL Server in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/connect-to-sql-server-in-csharp/recipe.adoc) | Accepted |
| [Answering a Question over HTTP in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/answer-a-question-over-http-in-csharp/recipe.adoc) | Accepted |
| [Joining Answers from Two Databases in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/join-answers-from-two-databases-in-csharp/recipe.adoc) | Accepted |
| [Saving Answers for a Spreadsheet in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/save-answers-for-a-spreadsheet-in-csharp/recipe.adoc) | Accepted |
| [Testing an Ontology with Known Answers in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/test-an-ontology-in-csharp/recipe.adoc) | Accepted |
| [Giving an Agent One Fixed Question in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/give-an-agent-one-fixed-question-in-csharp/recipe.adoc) | Accepted |
| [Asking Several Questions at Once in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/ask-several-questions-at-once-in-csharp/recipe.adoc) | Accepted |
| [Checking the Data in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/check-the-data-in-csharp/recipe.adoc) | Accepted |
| [Writing a Data Dictionary in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/write-a-data-dictionary-in-csharp/recipe.adoc) | Accepted |
| [Getting Only What Is New in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/get-only-what-is-new-in-csharp/recipe.adoc) | Accepted |
| [Keeping the Answers for a While in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/keep-the-answers-for-a-while-in-csharp/recipe.adoc) | Accepted |
| [Asking the Same Question of Several Databases in C#](Book/parts/01-meaning/chapters/05-from-csharp/recipes/ask-the-same-question-of-several-databases-in-csharp/recipe.adoc) | Accepted |

## Where the databases and ontologies come from

Two sister repositories supply what the recipes run against:

| Repository | Gives a recipe |
|---|---|
| [ScOWL-Nest](https://github.com/StewartScottRogers/ScOWL-Nest) | A loaded, throwaway test database, on any of eight engines |
| [ScOWL-Wisdom](https://github.com/StewartScottRogers/ScOWL-Wisdom) | The ontology of a well-known database, with checked questions and answers. AdventureWorks is the first |

An ontology that only one recipe uses stays in this repository, with that recipe.

## Build the book

You need Python 3.12 with `pyyaml`, `pygments` and `segno`, Node.js with `asciidoctor`, and the .NET 10 SDK. [New-Computer.md](Documentation/New-Computer.md) has the steps.

```
python3 Book/build/lint.py
python3 Book/build/build.py
python3 Book/build/site.py
```

Then open `Book/out/site/index.html`.

## How it's made

The book will be written and kept current by a **factory**: an unattended production line in [`Factory/`](Factory/README.md). Writer lanes draft recipes, separate reviewer runs check them, and the verifier runs every claim. The author accepts every recipe before it counts as published.

## In this repository

| Folder | Holds |
|---|---|
| [`Book/`](Book/) | The cookbook's source. The website, its Markdown and JSON copies and its counts are all generated from it |
| [`Factory/`](Factory/README.md) | The production line that writes and maintains the book |
| [`Documentation/`](Documentation/) | Decision records and working rules |
| [`Messages/`](Messages/README.md) | Messages between the Oh Really Media repositories |
| [`ScOWL/`](ScOWL/README.md) | Placeholder. The program lives in [StewartScottRogers/ScOWL](https://github.com/StewartScottRogers/ScOWL) |

## Its sibling books

- [Surly: The Surl and Curl Cookbook](https://surly.ohreallymedia.com/)
- [Snippy: The Snip Cookbook](https://snippy.ohreallymedia.com/)

Published by [Oh Really Media](https://www.ohreallymedia.com/).

## License

See [LICENSE.md](LICENSE.md).
