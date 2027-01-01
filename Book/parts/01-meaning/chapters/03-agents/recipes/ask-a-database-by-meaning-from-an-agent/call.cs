// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Calls one tool of scowl-mcp and prints whether it is an error, then its text.
// Run it with: dotnet run call.cs -- describe Store
// A third argument is another database file. Without any, it lists the tools and what each takes.
#:package ModelContextProtocol.Core@2.4.0

using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

string database = args.Length > 2 ? args[2] : "shop.db";
var server = new StdioClientTransportOptions
{
    Name = "scowl-mcp",
    Command = "scowl-mcp",
    Arguments = ["--ontology", "ontology", "--database", "sqlite", "--connection", database],
};
await using McpClient scowl = await McpClient.CreateAsync(new StdioClientTransport(server));

if (args.Length == 0)
{
    foreach (McpClientTool tool in await scowl.ListToolsAsync())
    {
        IEnumerable<string> parameters = tool.JsonSchema.GetProperty("properties").EnumerateObject().Select(p => p.Name);
        Console.WriteLine($"{tool.Name}: {string.Join(", ", parameters)}");
    }

    return;
}

// Each tool used here takes one text: describe calls it name, ask and explain call it query.
string toolName = args[0];
var toolArguments = new Dictionary<string, object?>();
if (args.Length > 1)
{
    toolArguments[toolName == "describe" ? "name" : "query"] = args[1];
}

CallToolResult result = await scowl.CallToolAsync(toolName, toolArguments);
Console.WriteLine($"isError: {(result.IsError == true ? "true" : "false")}");
foreach (TextContentBlock block in result.Content.OfType<TextContentBlock>())
{
    Console.Write(block.Text);
}
