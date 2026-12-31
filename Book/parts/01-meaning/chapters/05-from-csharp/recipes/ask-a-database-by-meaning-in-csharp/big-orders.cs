// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Asks for the big orders, and reads the answers into a type of its own.
// Run it with: dotnet run big-orders.cs
// A first argument is another question file, and a second one another database file.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.4

using System.Globalization;
using System.Text.Json;
using ScOWL.Api;

string questionFile = args.Length > 0 ? args[0] : "big-orders.rq";
string databaseFile = args.Length > 1 ? args[1] : "shop.db";

ScOWLClient scowl = ScOWLClients.CreateDefault();
ScOWLResult answer = await scowl.RunAsync(
[
    "ask",
    "--ontology", "ontology",
    "--database", "sqlite",
    "--connection", databaseFile,
    "--format", "json",
    "--query-file", questionFile,
]);

if (answer.ExitCode != 0)
{
    Console.Error.Write(answer.StandardError);
    return answer.ExitCode;
}

BigOrder[] bigOrders = ReadBigOrders(answer.StandardOutput);
foreach (BigOrder order in bigOrders)
{
    Console.WriteLine($"{order.StoreName}: {order.Total}");
}

Console.WriteLine($"Orders: {bigOrders.Length}");
return 0;

static BigOrder[] ReadBigOrders(string json)
{
    using JsonDocument document = JsonDocument.Parse(json);
    return document.RootElement
        .GetProperty("results")
        .GetProperty("bindings")
        .EnumerateArray()
        .Select(ReadBigOrder)
        .ToArray();
}

static BigOrder ReadBigOrder(JsonElement binding)
{
    string storeName = ValueOf(binding, "name");
    // Numbers arrive as text, with a point for a fraction, and a very small one as 5E-05.
    decimal total = decimal.Parse(ValueOf(binding, "total"), NumberStyles.Float, CultureInfo.InvariantCulture);
    return new BigOrder(storeName, total);
}

static string ValueOf(JsonElement binding, string variable) =>
    binding.GetProperty(variable).GetProperty("value").GetString()!;

record BigOrder(string StoreName, decimal Total);
