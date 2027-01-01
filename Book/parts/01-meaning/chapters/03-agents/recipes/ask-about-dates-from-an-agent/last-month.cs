// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Does what an agent does with "the orders of last month": looks up how dates are written, works out the
// first day of that month and of the next, and asks for what lies between.
// Run it with: dotnet run last-month.cs -- 2026-02-10    (the day to count from; today if you leave it out)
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

CallToolResult meaning = await scowl.CallToolAsync("describe", new Dictionary<string, object?> { ["name"] = "placedAt" });
Console.WriteLine(TextOf(meaning));

DateOnly today = args.Length > 0 ? DateOnly.ParseExact(args[0], "O") : DateOnly.FromDateTime(DateTime.Today);
DateOnly thisMonth = new(today.Year, today.Month, 1);
DateOnly lastMonth = thisMonth.AddMonths(-1);
Console.WriteLine($"From {lastMonth:O}, and before {thisMonth:O}:");

// The format "O" writes the year first, with the zeros, as the database does.
string query = $$"""
    PREFIX ex: <http://example.com/shop/>
    SELECT ?order ?when WHERE {
      ?order ex:placedAt ?when
      FILTER(?when >= "{{lastMonth:O}}" && ?when < "{{thisMonth:O}}")
    } ORDER BY ?when
    """;
CallToolResult answer = await scowl.CallToolAsync("ask", new Dictionary<string, object?> { ["query"] = query });
Console.Write(TextOf(answer));

return answer.IsError == true ? 1 : 0;

// A result can have more than one text: warnings come after the answer, in a text of their own.
static string TextOf(CallToolResult result) =>
    string.Concat(result.Content.OfType<TextContentBlock>().Select(block => block.Text));
