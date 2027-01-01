// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Calls one tool of scowl-mcp and prints whether it is an error, then its text.
// Run it with: dotnet run call.cs -- describe Store
#:package ModelContextProtocol.Core@2.4.0

using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

var server = new StdioClientTransportOptions
{
    Name = "scowl-mcp",
    Command = "scowl-mcp",
    Arguments = ["--ontology", "ontology", "--database", "sqlite"],
    // A connection in this variable would open the database, so the server does not get it.
    EnvironmentVariables = new Dictionary<string, string?> { ["SCOWL_CONNECTION"] = null },
};
await using McpClient scowl = await McpClient.CreateAsync(new StdioClientTransport(server));

// Each tool takes one text: describe calls it name, and ask calls it query.
string toolName = args[0];
var toolArguments = new Dictionary<string, object?>();
if (args.Length > 1)
{
    toolArguments[toolName == "ask" ? "query" : "name"] = args[1];
}

CallToolResult result = await scowl.CallToolAsync(toolName, toolArguments);
Console.WriteLine($"isError: {(result.IsError == true ? "true" : "false")}");
foreach (TextContentBlock block in result.Content.OfType<TextContentBlock>())
{
    Console.Write(block.Text);
}
