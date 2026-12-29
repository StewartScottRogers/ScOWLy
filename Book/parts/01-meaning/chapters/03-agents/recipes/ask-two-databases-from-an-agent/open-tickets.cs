// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Does what an agent does with two databases: asks the shop for the big customers, and the help desk
// for the open tickets of those.
// Run it with: dotnet run open-tickets.cs
#:package ModelContextProtocol.Core@2.4.0

using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

await using McpClient shop = await StartServerAsync("shop");
await using McpClient helpdesk = await StartServerAsync("helpdesk");

string bigCustomers = await AskAsync(shop, """
    PREFIX ex: <http://example.com/shop/>
    SELECT DISTINCT ?store ?name WHERE {
      ?order ex:placedBy ?store ; ex:total ?total .
      ?store ex:name ?name
      FILTER(?total > 100)
    } ORDER BY ?store
    """);
Console.WriteLine(bigCustomers);

if (bigCustomers.Contains("there are more answers"))
{
    Console.Error.WriteLine("There are more than 200 big customers. Start with the open tickets.");
    return 1;
}

// Each line starts with the address of a store. The first line has the names of the columns.
IEnumerable<string> addresses = bigCustomers
    .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Skip(1)
    .Select(line => $"<{line.Split(',')[0]}>");

string openTickets = await AskAsync(helpdesk, $$"""
    PREFIX ex: <http://example.com/shop/>
    SELECT ?store ?subject WHERE {
      ?ticket ex:askedBy ?store ; ex:subject ?subject ; ex:state "open"
      FILTER(?store IN ({{string.Join(", ", addresses)}}))
    } ORDER BY ?store ?subject
    """);
Console.Write(openTickets);
return 0;

// Each server has the ontology file and the database of the same name.
static Task<McpClient> StartServerAsync(string name)
{
    var server = new StdioClientTransportOptions
    {
        Name = name,
        Command = "scowl-mcp",
        Arguments = ["--ontology", $"{name}.ttl", "--database", "sqlite", "--connection", $"{name}.db"],
    };
    return McpClient.CreateAsync(new StdioClientTransport(server));
}

static async Task<string> AskAsync(McpClient server, string query)
{
    CallToolResult result = await server.CallToolAsync("ask", new Dictionary<string, object?> { ["query"] = query });
    string text = result.Content.OfType<TextContentBlock>().Single().Text;
    return result.IsError == true ? throw new InvalidOperationException(text) : text;
}
