// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// What an agent does with a database that has no ontology files: it asks for a draft,
// saves it, and asks a question with the draft's words.
// Run it with: dotnet run draft.cs -- ask phones.rq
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
if (draft.IsError == true)
{
    Console.Write(TextOf(draft));
    return 1;
}

// The first text is the Turtle. Warnings, if there are any, come in a second one.
foreach (TextContentBlock warnings in draft.Content.OfType<TextContentBlock>().Skip(1))
{
    Console.WriteLine(warnings.Text.TrimEnd());
}

// The tool writes no file. The agent does, and the server reads the folder again at the next call.
Directory.CreateDirectory("ontology");
File.WriteAllText("ontology/draft.ttl", TextOf(draft));

var toolArguments = new Dictionary<string, object?>();
if (args[0] == "ask")
{
    toolArguments["query"] = File.ReadAllText(args[1]);
}
else
{
    toolArguments["name"] = args[1];
}

CallToolResult answer = await scowl.CallToolAsync(args[0], toolArguments);
Console.Write(TextOf(answer));
return answer.IsError == true ? 1 : 0;

static string TextOf(CallToolResult result) =>
    result.Content.OfType<TextContentBlock>().First().Text;
