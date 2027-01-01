// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Does what an agent does with a long list: asks for one page after another until a page is short.
// Run it with: dotnet run pages.cs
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

const int PageSize = 200;   // the most that the ask tool gives
var names = new List<string>();
int pagesRead = 0;
int rowsOnPage;
do
{
    string query = $$"""
        PREFIX ex: <http://example.com/shop/>
        SELECT ?name WHERE { ?product a ex:Product ; ex:name ?name }
        ORDER BY ?product LIMIT {{PageSize}} OFFSET {{pagesRead * PageSize}}
        """;
    var question = new Dictionary<string, object?> { ["query"] = query };
    CallToolResult page = await scowl.CallToolAsync("ask", question);
    if (page.IsError == true)
    {
        Console.WriteLine(TextOf(page));
        return 1;
    }

    // The first line has the names of the columns.
    string[] rows = TextOf(page).Split('\n', StringSplitOptions.RemoveEmptyEntries)[1..];
    names.AddRange(rows);
    pagesRead++;
    rowsOnPage = rows.Length;
    Console.WriteLine($"{rowsOnPage} answers");
}
while (rowsOnPage >= PageSize);   // a line break in a value makes more lines than answers

Console.WriteLine($"{names.Count} in all, {names.Distinct().Count()} different");
return 0;

// The first text is the answer, or the error. Warnings, if there are any, come in a second one.
static string TextOf(CallToolResult result) =>
    result.Content.OfType<TextContentBlock>().First().Text;
