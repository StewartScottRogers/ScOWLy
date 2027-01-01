// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Stands in for the agent: starts server.cs, which is beside this file, lists its tools and calls orders_of_store.
// Run it with: dotnet run agent.cs -- "Hill Bikes"
#:package ModelContextProtocol.Core@2.4.0

using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

string folderOfThisFile = (string)AppContext.GetData("EntryPointFileDirectoryPath")!;
var server = new StdioClientTransportOptions
{
    Name = "shop",
    Command = "dotnet",
    Arguments = ["run", "--file", Path.Combine(folderOfThisFile, "server.cs")],
};
await using McpClient shop = await McpClient.CreateAsync(new StdioClientTransport(server));

foreach (McpClientTool tool in await shop.ListToolsAsync())
{
    IEnumerable<string> argumentNames = tool.JsonSchema.GetProperty("properties").EnumerateObject().Select(property => property.Name);
    Console.WriteLine($"{tool.Name}: {string.Join(", ", argumentNames)}");
}

var toolArguments = new Dictionary<string, object?> { ["storeName"] = args[0] };
CallToolResult result = await shop.CallToolAsync("orders_of_store", toolArguments);
Console.WriteLine($"isError: {(result.IsError == true ? "true" : "false")}");
foreach (TextContentBlock block in result.Content.OfType<TextContentBlock>())
{
    Console.Write(block.Text);
}
