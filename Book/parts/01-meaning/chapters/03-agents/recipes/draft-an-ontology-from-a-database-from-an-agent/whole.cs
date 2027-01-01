// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Saves everything that the draft tool sent, warnings and all, then asks the server to use it.
// Run it with: dotnet run whole.cs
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

CallToolResult draft = await scowl.CallToolAsync("draft");
Directory.CreateDirectory("ontology");
File.WriteAllText("ontology/draft.ttl", TextOf(draft));

CallToolResult result = await scowl.CallToolAsync("describe");
Console.WriteLine($"isError: {(result.IsError == true ? "true" : "false")}");
Console.Write(TextOf(result));

static string TextOf(CallToolResult result) =>
    result.Content.OfType<TextContentBlock>().Single().Text;
