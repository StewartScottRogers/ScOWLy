// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Does what an agent does with scowl-mcp: looks up two words, then asks a question.
// Run it with: dotnet run ask.cs
#:package ModelContextProtocol.Core@2.4.0

using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// The ontology and the database are chosen here, when the server starts.
// The agent cannot change them.
var server = new StdioClientTransportOptions
{
    Name = "scowl-mcp",
    Command = "scowl-mcp",
    Arguments = ["--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db"],
};
await using McpClient scowl = await McpClient.CreateAsync(new StdioClientTransport(server));

// First, what do the words mean, and what are their full identifiers?
foreach (string word in new[] { "Order", "Store" })
{
    var name = new Dictionary<string, object?> { ["name"] = word };
    CallToolResult meaning = await scowl.CallToolAsync("describe", name);
    Console.WriteLine(TextOf(meaning));
}

// Then the question, written with those identifiers.
string text = await File.ReadAllTextAsync("big-orders.rq");
var question = new Dictionary<string, object?> { ["query"] = text };
CallToolResult answer = await scowl.CallToolAsync("ask", question);
Console.Write(TextOf(answer));

return answer.IsError == true ? 1 : 0;

// A result can have more than one text: warnings come after the answer, in a text of their own.
static string TextOf(CallToolResult result) =>
    string.Concat(result.Content.OfType<TextContentBlock>().Select(block => block.Text));
