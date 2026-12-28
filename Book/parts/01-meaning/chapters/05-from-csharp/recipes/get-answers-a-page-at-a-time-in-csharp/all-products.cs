// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Lists the products, and asks for them a page at a time.
// Run it with: dotnet run all-products.cs
// A first argument is the size of a page, and a second one the number of products to stop at.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.1

using System.Text.Json;
using ScOWL.Api;

int pageSize = 4;
int wantedProducts = int.MaxValue;
bool areNumbers = (args.Length < 1 || int.TryParse(args[0], out pageSize))
    && (args.Length < 2 || int.TryParse(args[1], out wantedProducts));
if (!areNumbers || pageSize < 1 || wantedProducts < 1)
{
    Console.WriteLine("Give a page size and a number of products, both 1 or more.");
    return 2;
}

ScOWLClient scowl = ScOWLClients.CreateDefault();
int shownProducts = 0;
try
{
    await foreach (string productName in ReadProductNames(scowl, pageSize))
    {
        Console.WriteLine(productName);
        shownProducts++;
        if (shownProducts == wantedProducts)
        {
            break;
        }
    }
}
catch (InvalidOperationException problem)
{
    Console.Error.WriteLine($"Stopped after {shownProducts} products. {problem.Message}");
    return 1;
}

Console.WriteLine($"Products: {shownProducts}");
return 0;

static async IAsyncEnumerable<string> ReadProductNames(ScOWLClient scowl, int pageSize)
{
    for (int offset = 0; ; offset += pageSize)
    {
        Console.WriteLine($"-- asking for {pageSize}, after the first {offset}");
        string[] page = await ReadPage(scowl, pageSize, offset);
        foreach (string productName in page)
        {
            yield return productName;
        }

        bool isLastPage = page.Length < pageSize;
        if (isLastPage)
        {
            yield break;
        }
    }
}

static async Task<string[]> ReadPage(ScOWLClient scowl, int pageSize, int offset)
{
    string question = $$"""
        PREFIX ex: <http://example.com/shop/>
        SELECT ?product ?name WHERE {
          ?product a ex:Product ; ex:name ?name
        } ORDER BY ?product LIMIT {{pageSize}} OFFSET {{offset}}
        """;
    ScOWLResult answer = await scowl.RunAsync(
    [
        "ask", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db",
        "--format", "json", "--query", question,
    ]);

    // A page that failed must not look like the last page.
    if (answer.ExitCode != 0)
    {
        throw new InvalidOperationException(answer.StandardError.TrimEnd());
    }

    using JsonDocument document = JsonDocument.Parse(answer.StandardOutput);
    return document.RootElement
        .GetProperty("results")
        .GetProperty("bindings")
        .EnumerateArray()
        .Select(binding => binding.GetProperty("name").GetProperty("value").GetString()!)
        .ToArray();
}
