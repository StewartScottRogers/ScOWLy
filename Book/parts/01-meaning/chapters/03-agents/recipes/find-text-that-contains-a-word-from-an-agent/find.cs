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

// The word goes into the question between quotation marks. A backslash before each quotation
// mark in the word keeps it from ending the text. A line break is not allowed there, so it is
// written as \n.
string word = args[0].Replace("\\", "\\\\").Replace("\"", "\\\"")
    .Replace("\n", "\\n").Replace("\r", "\\r");

CallToolResult exact = await AskAsync($"FILTER(?name = \"{word}\")");
if (exact.IsError == true)
{
    Console.Write(TextOf(exact));
    return 1;
}

Console.WriteLine(HasAnswers(exact) ? "Exactly: found" : "Exactly: nothing");
if (!HasAnswers(exact))
{
    // LCASE makes the names small, so the word must be small too.
    CallToolResult inside = await AskAsync($"FILTER(CONTAINS(LCASE(?name), \"{word.ToLowerInvariant()}\"))");
    Console.Write(TextOf(inside));
    return inside.IsError == true ? 1 : 0;
}

return 0;

async Task<CallToolResult> AskAsync(string filter)
{
    string query = $$"""
        PREFIX ex: <http://example.com/shop/>
        SELECT ?name WHERE { ?product a ex:Product ; ex:name ?name {{filter}} } ORDER BY ?name
        """;
    var question = new Dictionary<string, object?> { ["query"] = query };
    return await scowl.CallToolAsync("ask", question);
}

// The first text is the answer. Its first line has the names of the columns, and each answer comes below it.
static bool HasAnswers(CallToolResult result) =>
    result.Content.OfType<TextContentBlock>().First().Text
        .Split('\n', StringSplitOptions.RemoveEmptyEntries).Length > 1;

// A result can have more than one text: warnings come after the answer, in a text of their own.
static string TextOf(CallToolResult result) =>
    string.Concat(result.Content.OfType<TextContentBlock>().Select(block => block.Text));
