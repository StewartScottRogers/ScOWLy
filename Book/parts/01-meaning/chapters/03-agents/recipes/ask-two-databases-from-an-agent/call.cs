// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Asks one of the two servers one question, and prints whether the result is an error, then its text.
// Run it with: dotnet run call.cs -- shop "SELECT ..."
#:package ModelContextProtocol.Core@2.4.0

using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

string name = args[0];
var server = new StdioClientTransportOptions
{
    Name = name,
    Command = "scowl-mcp",
    Arguments = ["--ontology", $"{name}.ttl", "--database", "sqlite", "--connection", $"{name}.db"],
};
await using McpClient scowl = await McpClient.CreateAsync(new StdioClientTransport(server));

CallToolResult result = await scowl.CallToolAsync("ask", new Dictionary<string, object?> { ["query"] = args[1] });
Console.WriteLine($"isError: {(result.IsError == true ? "true" : "false")}");
foreach (TextContentBlock block in result.Content.OfType<TextContentBlock>())
{
    Console.Write(block.Text);
}
