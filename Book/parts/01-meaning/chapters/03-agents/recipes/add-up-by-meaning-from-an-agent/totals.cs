// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Does what an agent should do when it is asked for totals: lets the database add up, and passes the answer on.
// Run it with: dotnet run totals.cs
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

var question = new Dictionary<string, object?> { ["query"] = await File.ReadAllTextAsync("totals.rq") };
CallToolResult answer = await scowl.CallToolAsync("ask", question);
foreach (TextContentBlock block in answer.Content.OfType<TextContentBlock>())
{
    Console.Write(block.Text);
}

return answer.IsError == true ? 1 : 0;
