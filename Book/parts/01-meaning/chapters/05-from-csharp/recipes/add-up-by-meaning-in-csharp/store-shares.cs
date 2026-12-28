// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Prints what the orders of each store come to, and its share of everything.
// Run it with: dotnet run store-shares.cs
// An argument is another database file.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.1

using System.Globalization;
using System.Text.Json;
using ScOWL.Api;

string databaseFile = args.Length > 0 ? args[0] : "shop.db";
ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(
[
    "ask", "--ontology", "ontology", "--database", "sqlite", "--connection", databaseFile,
    "--format", "json", "--query-file", "store-totals.rq",
]);

if (answer.ExitCode != 0)
{
    Console.Error.Write(answer.StandardError);
    return answer.ExitCode;
}

StoreTotal[] stores = ReadStoreTotals(answer.StandardOutput);
decimal everything = stores.Sum(store => store.Sum);
foreach (StoreTotal store in stores)
{
    // With no orders at all, everything is 0, and dividing by it would throw an exception.
    decimal share = everything == 0 ? 0 : store.Sum / everything;
    string percent = (100 * share).ToString("F1", CultureInfo.InvariantCulture);
    Console.WriteLine($"{store.Name}: {store.Sum}, {percent} percent, orders: {store.OrderCount}");
}

Console.WriteLine($"Everything: {everything}");
return 0;

static StoreTotal[] ReadStoreTotals(string json)
{
    using JsonDocument document = JsonDocument.Parse(json);
    return document.RootElement
        .GetProperty("results")
        .GetProperty("bindings")
        .EnumerateArray()
        .Select(ReadStoreTotal)
        .ToArray();
}

static StoreTotal ReadStoreTotal(JsonElement binding) => new(
    ValueOf(binding, "name"),
    decimal.Parse(ValueOf(binding, "sum"), NumberStyles.Float, CultureInfo.InvariantCulture),
    int.Parse(ValueOf(binding, "count"), CultureInfo.InvariantCulture));

static string ValueOf(JsonElement binding, string variable) =>
    binding.GetProperty(variable).GetProperty("value").GetString()!;

record StoreTotal(string Name, decimal Sum, int OrderCount);
