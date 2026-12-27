# Templates

To add a recipe: copy `recipe-template/` to `parts/<part>/chapters/<chapter>/recipes/<key>/`, rename every `KEY` to the key (the folder name), fill `recipe.yml` (one case per claim the Discussion will make; exactly one with `role: solution`), write the four sections in `recipe.adoc`, then run lint, verify and build (see `../build/README.md`). The build refuses a recipe whose `key` differs from its folder name, and lint refuses one whose Discussion claims are not cases.

| Template | For a recipe whose subject is | Cases |
| --- | --- | --- |
| `recipe-template/` | `scowl` on the console | `run:`, a shell line |
| `recipe-template-csharp/` | ScOWL's .NET API, `ScOWLy.ScOWL.Api` (Surly's ADR-0008) | `program:`, a C# file-based app beside `recipe.yml`, run with `dotnet run` |
| `recipe-template-mcp/` | `scowl-mcp`, driven by an AI agent (Surly's ADR-0008) | `program:`, a C# file-based app on the official MCP SDK that starts the host from PATH and calls its tools |

The C# and MCP templates cannot run yet: the C# one waits for `ScOWLy.ScOWL.Api` on nuget.org. `scowl-mcp` now has the tools `describe` and `ask`, but it has not been tried with the official MCP SDK (ADR-0002).

For a C# recipe, also: rename `program.cs` to what it does (`fetch.cs`), list every public type it uses in `api-types` and explain each in the Discussion, put it in a chapter of its own inside its tier, and run `python3 build/pin.py <package> <version>` rather than typing a version: the `VERSION` placeholders become the book's pins.

For an MCP recipe: start from `program.cs`, which starts `scowl-mcp` by name over stdio with `StdioClientTransport`. Take each tool's argument names from its input schema (`build/tools.py scowl-mcp`), list every tool the programs call in `mcp-tools` and explain each in the Discussion, pin `ModelContextProtocol.Core` with `build/pin.py` like any package, and put it in a chapter of MCP recipes inside its part. The build writes `mcp.json`, a client configuration for the host, beside `run.sh` and `run.ps1`.
