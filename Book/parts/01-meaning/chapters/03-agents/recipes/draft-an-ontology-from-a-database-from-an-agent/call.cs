// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Calls one tool of scowl-mcp and prints whether it is an error, then each of its texts.
// Run it with: dotnet run call.cs -- draft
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

var toolArguments = new Dictionary<string, object?>();
if (args.Length > 1)
{
    // Each tool here takes one text, under its own name.
    toolArguments[args[0] == "draft" ? "base" : "name"] = args[1];
}

CallToolResult result = await scowl.CallToolAsync(args[0], toolArguments);
Console.WriteLine($"isError: {(result.IsError == true ? "true" : "false")}");
string[] texts = result.Content.OfType<TextContentBlock>().Select(block => block.Text.TrimEnd()).ToArray();
Console.WriteLine(string.Join("\n--- next text ---\n", texts));
