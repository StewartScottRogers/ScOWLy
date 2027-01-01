// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Does what an agent does when a question is refused: sees that the result is an error, and asks in another way.
// Run it with: dotnet run missing.cs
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

foreach (string file in new[] { "having.rq", "not-exists.rq" })
{
    var question = new Dictionary<string, object?> { ["query"] = await File.ReadAllTextAsync(file) };
    CallToolResult answer = await scowl.CallToolAsync("ask", question);
    Console.WriteLine(answer.IsError == true ? $"{file} is refused:" : $"{file} is answered:");
    Console.WriteLine(TextOf(answer).TrimEnd());

    if (answer.IsError != true)
    {
        return 0;
    }
}

return 1;

// A result can have more than one text: warnings come after the answer, in a text of their own.
static string TextOf(CallToolResult result) =>
    string.Concat(result.Content.OfType<TextContentBlock>().Select(block => block.Text));
