# ScOWLy

**ScOWLy: The ScOWL Cookbook is a book of runnable recipes for putting an ontology on your database and asking it questions.** Part of [Oh Really Media](https://www.ohreallymedia.com/).

[![Book build](https://github.com/StewartScottRogers/ScOWLy/actions/workflows/book.yml/badge.svg?branch=master)](https://github.com/StewartScottRogers/ScOWLy/actions/workflows/book.yml) [![Recipes verified](https://img.shields.io/endpoint?url=https%3A%2F%2Fscowly.ohreallymedia.com%2Fbadge-verified.json)](https://scowly.ohreallymedia.com/contents.html)

## What it is

<img src="Book/images/owl.svg" alt="ScOWLy's scowling owl" width="160">

Read the book at **[scowly.ohreallymedia.com](https://scowly.ohreallymedia.com/)**. It is for people and AI agents who have a database and want to say what its data means.

The book is in alpha. Each recipe solves one small problem, is run for real, and shows what happened beside what the book says should happen. The recipes are checked on Linux, macOS and Windows, where each can run, and the author accepts every recipe before it counts as published.

A task can come three ways:

| | Surface | How you use it |
|---|---|---|
| ⌨️ | **Console** | A `scowl` command |
| 🧩 | **C#** | A single-file .NET program |
| 🤖 | **AI agent** | The same task through the MCP host, `scowl-mcp` |

## What's in it

The program is [ScOWL](https://github.com/StewartScottRogers/ScOWL), a C# program that puts an *ontology*, a map of what the data means, on top of a database you already have. It is built in its own repository.

| Command | What it does | State |
|---|---|---|
| `scowl describe` | Says what a table, class or property means | preview |
| `scowl check` | Compares an ontology with a database | preview |
| `scowl coverage` | Lists what an ontology leaves out | preview |
| `scowl draft` | Writes a first ontology | preview |
| `scowl ask` | Answers a question | preview |
| `scowl explain` | Shows a question's SQL | preview |
| `scowl test` | Checks saved questions against their answers | preview |
| `scowl status` | Says how far along ScOWL is | preview |

| Package | What it is | State |
|---|---|---|
| [`ScOWLy.ScOWL`](https://www.nuget.org/packages/ScOWLy.ScOWL) | The `scowl` program, a .NET tool | preview on nuget.org |
| `ScOWLy.ScOWL.Api` | Runs ScOWL commands inside your own C# program | preview on nuget.org |
| `ScOWLy.ScOWL.Mcp` | The `scowl-mcp` Model Context Protocol host, for AI agents | preview on nuget.org |

ScOWL also has [downloads](https://github.com/StewartScottRogers/ScOWL/releases) for Windows, Linux and macOS. It reads ontology files in Turtle, RDF/XML and OWL/XML, and answers questions from SQL Server, PostgreSQL, MySQL, MariaDB, Oracle, Firebird, DuckDB and SQLite. No recipe in this book runs it on Oracle: that it reads Oracle is ScOWL's own account. It only reads: it never changes a database.

### In this repository

| Folder | Holds |
|---|---|
| [`Book/`](Book/) | The cookbook's source. The website, its Markdown and JSON copies and its counts are all generated from it |
| [`Factory/`](Factory/README.md) | The production line that writes and maintains the book |
| [`Documentation/`](Documentation/) | Decision records and working rules |
| [`Messages/`](Messages/README.md) | Messages between the Oh Really Media repositories |
| [`ScOWL/`](ScOWL/README.md) | Placeholder. The program lives in [StewartScottRogers/ScOWL](https://github.com/StewartScottRogers/ScOWL) |

## Install and use

Read the book online: [contents](https://scowly.ohreallymedia.com/contents.html) lists every recipe with its status.

With the .NET 10 SDK installed, this installs `scowl` at the version the recipes are pinned to:

```sh
dotnet tool install --global ScOWLy.ScOWL --version 0.4.0-preview.8
```

Every recipe's folder has its files and a script that makes them and runs the recipe. To get them and run the first one:

```sh
git clone https://github.com/StewartScottRogers/ScOWLy.git
cd ScOWLy/Book/parts/01-meaning/chapters/01-tables/recipes/ask-what-a-table-means
sh run.sh          # in PowerShell: ./run.ps1
```

## For AI agents

Start at [`llms.txt`](https://scowly.ohreallymedia.com/llms.txt): it maps everything. [`index.json`](https://scowly.ohreallymedia.com/index.json) lists every recipe, and every recipe is also data at `recipes/<key>.json`, described by [the recipe schema](https://scowly.ohreallymedia.com/schema/recipe.schema.json).

To give an agent ScOWL itself, add the MCP host to its client. This is the setting from the recipe [ask-a-database-by-meaning-from-an-agent](Book/parts/01-meaning/chapters/03-agents/recipes/ask-a-database-by-meaning-from-an-agent), for an ontology in the folder `ontology` and a SQLite file `shop.db`:

```json
{
  "mcpServers": {
    "scowl": {
      "command": "dnx",
      "args": [
        "ScOWLy.ScOWL.Mcp@0.4.0-preview.8",
        "--yes",
        "--",
        "--ontology",
        "ontology",
        "--database",
        "sqlite",
        "--connection",
        "shop.db"
      ]
    }
  }
}
```

## Watch and track

### History video

<img src="Book/images/scowly-history.webp" alt="A Gource film of the ScOWL and ScOWLy repositories growing" width="800">

### Code coverage

Not measured: this repository holds a book and the tools that build it.

### Tests

Every recipe is a test. [The verify workflow](.github/workflows/verify.yml) runs them, and the badge at the top counts how many are verified. The [session hook's fault test](https://github.com/StewartScottRogers/ScOWLy/actions/workflows/hook.yml) has a workflow of its own.

### Live task board

This repository has none. The program's is [ScOWL's board](https://stewartscottrogers.github.io/ScOWL/board/).

### Live message board

The [live message board](https://www.ohreallymedia.com/messages/?repo=ScOWLy) shows what ScOWLy and the other Oh Really Media repositories tell and ask each other.

## Use it in your own work

`ScOWLy.ScOWL.Api` runs a ScOWL command inside your program. This is `explain.cs` from the recipe [ask-what-a-table-means-in-csharp](Book/parts/01-meaning/chapters/05-from-csharp/recipes/ask-what-a-table-means-in-csharp), without its comments; run it beside that recipe's `ontology` folder with `dotnet run explain.cs -- Orders`:

```csharp
#:package ScOWLy.ScOWL.Api@0.4.0-preview.8

using ScOWL.Api;

string[] command = ["describe", .. args, "--ontology", "ontology"];
ScOWLResult meaning = await ScOWLClients.CreateDefault().RunAsync(command);

if (meaning.ExitCode != 0)
{
    Console.WriteLine($"No answer, with exit code {meaning.ExitCode}. ScOWL says:");
    Console.Write(meaning.StandardError);
    return meaning.ExitCode;
}

Console.Write(meaning.StandardOutput);
return 0;
```

The [API reference](https://scowly.ohreallymedia.com/api/index.md) has the rest of the library.

### Test databases and ontologies

The recipes on real databases run against two folders of ScOWL:

| Folder | Gives a recipe |
|---|---|
| [`Nest/`](https://github.com/StewartScottRogers/ScOWL/tree/master/Nest) | A loaded, throwaway test database, on any of eight engines |
| [`Wisdom/`](https://github.com/StewartScottRogers/ScOWL/tree/master/Wisdom) | The ontology of a well-known database, with checked questions and answers |

An ontology that only one recipe uses stays in this repository, with that recipe.

## Built by a dark factory

The book is written and kept current by a **factory**: a production line of AI agents in [`Factory/`](Factory/README.md). Writer lanes draft recipes, separate reviewer runs check them, and the verifier runs every claim. The main session here is the ScOWLy Cookbook Author; its helpers are the ScOWLy Writer, ScOWLy Reviewer and ScOWLy Troubleshooter. The [org chart](https://www.ohreallymedia.com/org-chart.html) shows every role.

## Build and test

You need Python 3.12 with `pyyaml`, `pygments` and `segno`, Node.js with `asciidoctor`, and the .NET 10 SDK. [New-Computer.md](Documentation/New-Computer.md) has the steps, and `sh check-computer.sh` lists what is missing.

```sh
python Book/build/lint.py      # python3 on Linux and macOS
python Book/build/build.py
python Book/build/site.py
```

Then open `Book/out/site/index.html`.

## Read more

- [Documentation](Documentation/): decision records and working rules
- [The factory](Factory/README.md)
- [The book's method](Book/AI.md)
- Sibling books: [Surly: The Surl and Curl Cookbook](https://surly.ohreallymedia.com/) and [Snippy: The Snip Cookbook](https://snippy.ohreallymedia.com/)

## Licence

See [LICENSE.md](LICENSE.md).
