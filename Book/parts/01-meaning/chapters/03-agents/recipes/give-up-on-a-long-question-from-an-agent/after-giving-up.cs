// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Gives up a long question, and then asks the same server a short one.
// Run it with: dotnet run after-giving-up.cs -- cancel
// The argument says how to give up: cancel stops the call, and wait only stops waiting for it.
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

var longQuestion = new Dictionary<string, object?> { ["query"] = File.ReadAllText("every-triple.rq") };
var shortQuestion = new Dictionary<string, object?> { ["query"] = File.ReadAllText("every-order.rq") };

// The first call of a server is slow to start. Make one before the clock runs.
await scowl.CallToolAsync("ask", shortQuestion);

using CancellationTokenSource stop = new(TimeSpan.FromSeconds(2));
if (args is ["wait"])
{
    // The limit is on the waiting only. The server is not told anything.
    try
    {
        await scowl.CallToolAsync("ask", longQuestion).AsTask().WaitAsync(stop.Token);
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("Stopped waiting.");
    }
}
else
{
    try
    {
        await scowl.CallToolAsync("ask", longQuestion, cancellationToken: stop.Token);
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("Cancelled.");
    }
}

using CancellationTokenSource next = new(TimeSpan.FromSeconds(10));
try
{
    CallToolResult result = await scowl.CallToolAsync("ask", shortQuestion, cancellationToken: next.Token);
    Console.Write(result.Content.OfType<TextContentBlock>().First().Text);
}
catch (OperationCanceledException)
{
    Console.WriteLine("The next question got no answer within 10 seconds.");
}
