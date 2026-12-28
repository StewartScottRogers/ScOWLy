// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Does what an agent does with a word that a person typed: looks for it exactly, then inside every name.
// Run it with: dotnet run find.cs -- Bicycle
#:package ModelContextProtocol.Core@2.4.0

using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

var server = new StdioClientTransportOptions
{
    Name = "scowl-mcp",
    Command = "scowl-mcp",
    Arguments = ["--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db"],
};
await using McpClient scowl = await McpClient.CreateAsync(new StdioClientTransport(server));

// The word goes into the question between quotation marks, so its own must not end it there.
string word = args[0].Replace("\\", "\\\\").Replace("\"", "\\\"");

CallToolResult exact = await AskAsync($"FILTER(?name = \"{word}\")");
Console.WriteLine($"Exactly: {RowsOf(exact).Length} found");

if (exact.IsError != true && RowsOf(exact).Length == 0)
{
    // LCASE makes the names small, so the word must be small too.
    CallToolResult inside = await AskAsync($"FILTER(CONTAINS(LCASE(?name), \"{word.ToLowerInvariant()}\"))");
    Console.WriteLine($"Inside a name: {RowsOf(inside).Length} found");
    Console.Write(TextOf(inside));
}

async Task<CallToolResult> AskAsync(string filter)
{
    string query = $$"""
        PREFIX ex: <http://example.com/shop/>
        SELECT ?name WHERE { ?product a ex:Product ; ex:name ?name {{filter}} } ORDER BY ?name
        """;
    var question = new Dictionary<string, object?> { ["query"] = query };
    return await scowl.CallToolAsync("ask", question);
}

// The first line has the names of the columns.
static string[] RowsOf(CallToolResult result) =>
    TextOf(result).Split('\n', StringSplitOptions.RemoveEmptyEntries)[1..];

static string TextOf(CallToolResult result) =>
    result.Content.OfType<TextContentBlock>().Single().Text;
