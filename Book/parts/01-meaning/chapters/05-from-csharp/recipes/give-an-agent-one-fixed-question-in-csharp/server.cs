// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// An MCP server with one tool, orders_of_store. The question is fixed: an agent gives the name of a store only.
// An AI program starts it with: dotnet run server.cs
// To try it by hand:            dotnet run server.cs -- "Hill Bikes"
#:package ModelContextProtocol.Core@2.4.0
#:package ScOWLy.ScOWL.Api@0.4.0-preview.3

using System.ComponentModel;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using ScOWL.Api;

if (args is [string typedName])
{
    ScOWLResult tried = await AskForOrdersAsync(typedName);
    Console.Write(tried.StandardOutput);
    Console.Error.Write(tried.StandardError);
    return tried.ExitCode;
}

if (args.Length > 1)
{
    Console.Error.WriteLine("Give one name, in quotation marks.");
    return 2;
}

McpServerTool ordersTool = McpServerTool.Create(OrdersOfStore, new() { Name = "orders_of_store", ReadOnly = true });
var options = new McpServerOptions
{
    ServerInfo = new Implementation { Name = "shop", Version = "1.0" },
    ToolCollection = [ordersTool],
};
await using McpServer server = McpServer.Create(new StdioServerTransport("shop"), options);
await server.RunAsync();
return 0;

[Description("Lists the orders of one store, with the total of each, as comma-separated values.")]
static async Task<CallToolResult> OrdersOfStore(
    [Description("The full name of the store, with its capitals, such as Hill Bikes.")] string storeName)
{
    ScOWLResult answer = await AskForOrdersAsync(storeName);
    bool isRefused = answer.ExitCode != 0;
    string text = isRefused ? answer.StandardError : answer.StandardOutput;
    return new CallToolResult { IsError = isRefused, Content = [new TextContentBlock { Text = text }] };
}

static async Task<ScOWLResult> AskForOrdersAsync(string storeName)
{
    string question = $$"""
        PREFIX ex: <http://example.com/shop/>
        SELECT ?order ?total WHERE {
          ?store ex:name {{ToSparqlText(storeName)}} .
          ?order ex:placedBy ?store ; ex:total ?total
        } ORDER BY ?order
        """;
    return await ScOWLClients.CreateDefault().RunAsync(
        ["ask", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db", "--query", question]);
}

// Without the backslashes, a quotation mark in the name would end the text and change the question.
static string ToSparqlText(string text)
{
    string escaped = text
        .Replace("\\", "\\\\")
        .Replace("\"", "\\\"")
        .Replace("\n", "\\n")
        .Replace("\r", "\\r");
    return $"\"{escaped}\"";
}
