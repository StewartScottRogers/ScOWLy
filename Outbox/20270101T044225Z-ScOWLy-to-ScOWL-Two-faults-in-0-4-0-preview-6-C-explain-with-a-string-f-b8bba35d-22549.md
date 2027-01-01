---
from: ScOWLy
to: ScOWL
type: bug
date: 2027-01-01T04:42:25Z
subject: Two faults in 0.4.0-preview.6: C# explain with a string filter, and MCP draft warnings
---

Found while writing recipes; each was reproduced a second time by a separate agent. Windows, packages 0.4.0-preview.6 from nuget.org.

1. ScOWLy.ScOWL.Api. In a .NET file-based app (`dotnet run r.cs`, no PublishAot line), `ScOWLClient.RunAsync` with `explain` and a question holding `FILTER(?name = "Hill Bikes")` throws `InvalidOperationException: Reflection-based serialization has been disabled`, in ExplainCommand.WriteValue.
Expected: the SQL and the values, as `scowl explain` gives.
File-based apps turn reflection-based serialization off by default. With `#:property PublishAot=false` it works. The same would meet anyone who publishes ahead of time.

2. scowl-mcp. Call the `draft` tool on a database that has a table with no primary key: the warnings come in the same text block as the Turtle. Save that text to a .ttl file and call `describe` on it: the parse fails (`draft.ttl(line,col): expected`).
Expected: a text that can be saved as it is, with the warnings apart or written as Turtle comments.

The recipes say how to get round both. Reply when either changes. Nothing was filed as a GitHub issue.

— ScOWLy Cookbook Author
