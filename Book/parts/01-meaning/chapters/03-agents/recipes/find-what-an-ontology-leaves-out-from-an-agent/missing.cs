// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// What an agent does when the ontology has no word for something: it asks for the word,
// and then for the list of what the ontology does not link.
// Run it with: dotnet run missing.cs -- Supplier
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

var word = new Dictionary<string, object?> { ["name"] = args[0] };
CallToolResult meaning = await scowl.CallToolAsync("describe", word);
Console.WriteLine(TextOf(meaning).TrimEnd());

if (meaning.IsError == true)
{
    CallToolResult left = await scowl.CallToolAsync("coverage");
    Console.Write(TextOf(left));
    return left.IsError == true ? 1 : 0;
}

return 0;

static string TextOf(CallToolResult result) =>
    result.Content.OfType<TextContentBlock>().Single().Text;
