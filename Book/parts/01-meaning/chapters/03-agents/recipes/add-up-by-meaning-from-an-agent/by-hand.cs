// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Does what an agent should not do: asks for every order, and adds up the lines it gets.
// Run it with: dotnet run by-hand.cs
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

const string EveryTotal = "SELECT ?total WHERE { ?order <http://example.com/shop/total> ?total }";
var question = new Dictionary<string, object?> { ["query"] = EveryTotal };
CallToolResult answer = await scowl.CallToolAsync("ask", question);

// The first text is the answer, and its first line is the name, which is not a number.
int[] totals = answer.Content.OfType<TextContentBlock>().First().Text
    .Split('\n', StringSplitOptions.TrimEntries)
    .Where(line => int.TryParse(line, out _))
    .Select(int.Parse)
    .ToArray();

Console.WriteLine($"isError: {(answer.IsError == true ? "true" : "false")}");
Console.WriteLine($"{totals.Length} orders, {totals.Sum()} in all");
Console.WriteLine($"texts in the result: {answer.Content.OfType<TextContentBlock>().Count()}");
