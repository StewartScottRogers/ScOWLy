// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Does what an agent does before it writes a query of its own: finds out what a table means.
// Run it with: dotnet run explain.cs -- Cust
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

// Without a name, describe lists every class and the tables behind it.
CallToolResult everything = await scowl.CallToolAsync("describe");
Console.WriteLine(TextOf(everything));

var table = new Dictionary<string, object?> { ["name"] = args[0] };
CallToolResult meaning = await scowl.CallToolAsync("describe", table);
Console.Write(TextOf(meaning));

return meaning.IsError == true ? 1 : 0;

// A result can have more than one text: warnings come after the answer, in a text of their own.
static string TextOf(CallToolResult result) =>
    string.Concat(result.Content.OfType<TextContentBlock>().Select(block => block.Text));
