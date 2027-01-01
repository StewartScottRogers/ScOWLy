// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Asks for a customer's name and then for the credit limit, as a curious agent would.
// Run it with: dotnet run credit.cs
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

foreach (string property in new[] { "name", "creditLimit" })
{
    string query = $$"""SELECT ?value WHERE { ?customer <http://example.com/shop/{{property}}> ?value } ORDER BY ?value""";
    CallToolResult answer = await scowl.CallToolAsync("ask", new Dictionary<string, object?> { ["query"] = query });
    Console.WriteLine(answer.IsError == true ? $"{property} is refused:" : $"{property} is answered:");
    foreach (TextContentBlock block in answer.Content.OfType<TextContentBlock>())
    {
        Console.WriteLine(block.Text.TrimEnd());
    }
}
