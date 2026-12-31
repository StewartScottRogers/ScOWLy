<div align="center">

<img src="Book/images/owl.svg" alt="ScOWLy's scowling owl" width="200">

# ScOWLy

### The ScOWL Cookbook: build an ontology, and teach your database what its data means

![Status](https://img.shields.io/badge/status-in_the_works-6B5E4D?style=for-the-badge)

[![Program](https://img.shields.io/badge/program-ScOWL-1C1A17)](https://github.com/StewartScottRogers/ScOWL)
[![.NET](https://img.shields.io/badge/.NET-10-512BD4)](https://dotnet.microsoft.com/)

</div>

---

**Status: alpha.** Recipes are written and checked on Linux, macOS and Windows, where each can run. The tools that build, check and publish the book are in place.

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

The list, with every recipe's status, is on the site: https://scowly.ohreallymedia.com/contents.html.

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
