// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Does what an agent does with a limit: calls the ask tool, and gives up when the answer takes too long.
// Run it with: dotnet run ask-with-a-limit.cs -- every-triple.rq 2
// The arguments are the question file and the limit in seconds.
#:package ModelContextProtocol.Core@2.4.0

using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

if (args is not [string questionFile, string typedSeconds] || !int.TryParse(typedSeconds, out int seconds) || seconds is < 1 or > 86_400)
{
    Console.WriteLine("Give a question file and a number of seconds, at most a day.");
    return 2;
}

var server = new StdioClientTransportOptions
{
    Name = "scowl-mcp",
    Command = "scowl-mcp",
    Arguments = ["--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db"],
};
await using McpClient scowl = await McpClient.CreateAsync(new StdioClientTransport(server));

var question = new Dictionary<string, object?> { ["query"] = File.ReadAllText(questionFile) };
using CancellationTokenSource stop = new(TimeSpan.FromSeconds(seconds));
try
{
    // When the time is up, the client tells the server to stop this call.
    CallToolResult result = await scowl.CallToolAsync("ask", question, cancellationToken: stop.Token);
    foreach (TextContentBlock block in result.Content.OfType<TextContentBlock>())
    {
        Console.Write(block.Text);
    }

    return result.IsError == true ? 1 : 0;
}
catch (OperationCanceledException)
{
    Console.WriteLine($"No answer within {seconds} seconds.");
    return 3;
}
