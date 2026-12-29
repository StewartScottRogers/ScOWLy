// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Prints the orders that came in since the last run, and writes down the number of the last one.
// Run it with: dotnet run new-orders.cs
#:package ScOWLy.ScOWL.Api@0.4.0-preview.1

using System.Globalization;
using System.Text.Json;
using ScOWL.Api;

const string lastOrderFile = "last-order.txt";

long lastOrder = File.Exists(lastOrderFile)
    ? long.Parse(await File.ReadAllTextAsync(lastOrderFile), CultureInfo.InvariantCulture)
    : 0;

string question = $$"""
    PREFIX ex: <http://example.com/shop/>
    SELECT ?number ?total WHERE {
      ?order ex:number ?number
      FILTER(?number > {{lastOrder}})
      OPTIONAL { ?order ex:total ?total }
    } ORDER BY ?number
    """;
ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(
[
    "ask", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db",
    "--format", "json", "--query", question,
]);
if (answer.ExitCode != 0)
{
    Console.Error.Write(answer.StandardError);
    return 1;
}

Order[] newOrders = ReadOrders(answer.StandardOutput);
foreach (Order order in newOrders)
{
    // Pass the order on here. This program prints it.
    Console.WriteLine($"Order {order.Number}: {order.Total ?? "no total"}");
}

// Only now, when all of them have been passed on. The last one has the highest number.
if (newOrders.Length > 0)
{
    string highestNumber = newOrders[^1].Number.ToString(CultureInfo.InvariantCulture);
    await File.WriteAllTextAsync(lastOrderFile, highestNumber);
}

Console.WriteLine($"New orders: {newOrders.Length}");
return 0;

static Order[] ReadOrders(string json)
{
    using JsonDocument document = JsonDocument.Parse(json);
    return document.RootElement
        .GetProperty("results")
        .GetProperty("bindings")
        .EnumerateArray()
        .Select(ReadOrder)
        .ToArray();
}

static Order ReadOrder(JsonElement binding)
{
    string number = binding.GetProperty("number").GetProperty("value").GetString()!;

    // An order without a total has no "total" in the answer.
    string? total = binding.TryGetProperty("total", out JsonElement found)
        ? found.GetProperty("value").GetString()
        : null;
    return new Order(long.Parse(number, CultureInfo.InvariantCulture), total);
}

record Order(long Number, string? Total);
