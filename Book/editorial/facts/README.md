<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Fact sheets

One file per command (`status.md`, ...): what a recipe writer needs to know about that `scowl` command, probed once and kept here, so the next writer reads half a page instead of probing again. They are notes for writers, not book text, and no recipe cites them.

A sheet is true for the build named at its top. When verify breaks a recipe after the program changes, check its sheet first; whoever fixes the recipe fixes the sheet.

## Format

```
# <command> facts
Checked against: scowl <version> (ScOWL <commit>), <date>, <platform>.

## Options
Option: what it does here; default.

## Output and exit codes
What goes to standard output and standard error, and each exit code that recipes check.

## MCP
The scowl-mcp tool for this command, its argument names, and what the answer holds.

## Gotchas
Things that cost a writer a probe: ordering, platform differences, quirks kept on purpose.

## Recipes
Keys of the recipes that rely on this sheet.
```
