// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// An agent's side of the conversation, as a C# file-based app: `dotnet run program.cs`.
// It starts scowl-mcp from PATH over standard input and output with the official MCP SDK,
// calls its tools as an agent would, and prints what the recipe's claims check.
#:package ModelContextProtocol.Core@VERSION

using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

var server = new StdioClientTransportOptions
{
    Name = "scowl-mcp",
    Command = "scowl-mcp",
    Arguments = ["--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db"],
};
await using McpClient scowl = await McpClient.CreateAsync(new StdioClientTransport(server));

CallToolResult answer = await scowl.CallToolAsync("TOOL", new Dictionary<string, object?>());
foreach (TextContentBlock block in answer.Content.OfType<TextContentBlock>())
{
    Console.WriteLine(block.Text);
}

// What the program prints and the exit code it returns are what recipe.yml checks.
return answer.IsError == true ? 1 : 0;
