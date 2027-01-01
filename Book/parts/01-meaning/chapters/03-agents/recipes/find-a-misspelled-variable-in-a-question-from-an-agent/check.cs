// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// What an agent does before it trusts an answer: it asks, then has the same question explained,
// and passes the warnings on.
// Run it with: dotnet run check.cs -- no-orders.rq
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

var question = new Dictionary<string, object?> { ["query"] = File.ReadAllText(args[0]) };

CallToolResult answer = await scowl.CallToolAsync("ask", question);
Console.Write(TextOf(answer));

CallToolResult explanation = await scowl.CallToolAsync("explain", question);
// The warnings stand after the SQL, in the same text, and the result is no error.
string[] warnings = TextOf(explanation)
    .Split('\n')
    .Where(line => line.StartsWith("scowl explain: warning:"))
    .Select(line => line.TrimEnd())
    .ToArray();

Console.WriteLine($"warnings: {warnings.Length}");
foreach (string warning in warnings)
{
    Console.WriteLine(warning);
}

return answer.IsError == true || explanation.IsError == true ? 1 : 0;

static string TextOf(CallToolResult result) =>
    result.Content.OfType<TextContentBlock>().Single().Text;
