// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Does what an agent does with scowl-mcp: looks up two words, then asks a question that uses them.
// Run it with: dotnet run ask.cs
#:package ModelContextProtocol.Core@2.4.0

using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// The ontology and the database are chosen here, when the server starts. The agent cannot change them.
await using McpClient scowl = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "scowl-mcp",
    Command = "scowl-mcp",
    Arguments = ["--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db"],
}));

// First, what do the words mean, and what are their full identifiers?
foreach (string word in new[] { "Order", "Store" })
{
    CallToolResult meaning = await scowl.CallToolAsync("describe", new Dictionary<string, object?> { ["name"] = word });
    Console.WriteLine(TextOf(meaning));
}

// Then the question, written with those identifiers.
string question = await File.ReadAllTextAsync("big-orders.rq");
CallToolResult answer = await scowl.CallToolAsync("ask", new Dictionary<string, object?> { ["query"] = question });
Console.Write(TextOf(answer));

return answer.IsError == true ? 1 : 0;

static string TextOf(CallToolResult result) => result.Content.OfType<TextContentBlock>().Single().Text;
