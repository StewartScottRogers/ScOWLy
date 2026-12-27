// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Calls one tool of scowl-mcp and prints whether it is an error, then its text.
// Run it with: dotnet run call.cs -- describe Store
// Without a tool, it lists the tools.
#:package ModelContextProtocol.Core@2.4.0

using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

await using McpClient scowl = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "scowl-mcp",
    Command = "scowl-mcp",
    Arguments = ["--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db"],
}));

if (args.Length == 0)
{
    foreach (McpClientTool tool in await scowl.ListToolsAsync())
    {
        Console.WriteLine(tool.Name);
    }

    return;
}

// Each tool takes one text: describe calls it name, and ask calls it query.
string toolName = args[0];
var toolArguments = new Dictionary<string, object?>();
if (args.Length > 1)
{
    toolArguments[toolName == "ask" ? "query" : "name"] = args[1];
}

CallToolResult result = await scowl.CallToolAsync(toolName, toolArguments);
Console.WriteLine($"isError: {(result.IsError == true ? "true" : "false")}");
Console.Write(result.Content.OfType<TextContentBlock>().Single().Text);
