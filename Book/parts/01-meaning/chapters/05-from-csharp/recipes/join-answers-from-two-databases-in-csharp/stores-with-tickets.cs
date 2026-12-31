// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Prints what each store bought, from the shop's database, and its open tickets, from the help desk's.
// Run it with: dotnet run stores-with-tickets.cs
// An argument is another file for the help desk's database.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.4

using System.Globalization;
using System.Text.Json;
using ScOWL.Api;

string helpdeskDatabase = args.Length > 0 ? args[0] : "helpdesk.db";

ScOWLResult storeAnswer = await AskAsync("shop-tables.ttl", "shop.db", "store-totals.rq");
ScOWLResult ticketAnswer = await AskAsync("helpdesk-tables.ttl", helpdeskDatabase, "open-tickets.rq");
if (storeAnswer.ExitCode != 0 || ticketAnswer.ExitCode != 0)
{
    Console.Error.WriteLine($"The shop, exit code {storeAnswer.ExitCode}: {storeAnswer.StandardError.Trim()}");
    Console.Error.WriteLine($"The help desk, exit code {ticketAnswer.ExitCode}: {ticketAnswer.StandardError.Trim()}");
    return 1;
}

StoreTotal[] storeTotals = ReadRows(storeAnswer.StandardOutput)
    .Select(row => new StoreTotal(row["store"], row["name"], ToNumber(row["bought"])))
    .ToArray();
// Both databases give a store the same address, so the address joins them.
Dictionary<string, decimal> openTicketsByStore = ReadRows(ticketAnswer.StandardOutput)
    .ToDictionary(row => row["store"], row => ToNumber(row["open"]));

foreach (StoreTotal store in storeTotals)
{
    decimal openTickets = openTicketsByStore.GetValueOrDefault(store.Address);
    Console.WriteLine($"{store.Name}: bought {store.Bought}, open tickets {openTickets}");
}

IEnumerable<string> unknownStores = openTicketsByStore.Keys
    .Except(storeTotals.Select(store => store.Address))
    .Order(StringComparer.Ordinal);
foreach (string address in unknownStores)
{
    Console.WriteLine($"Not in the shop: {address}, open tickets {openTicketsByStore[address]}");
}

return 0;

static Task<ScOWLResult> AskAsync(string tableFile, string database, string questionFile) =>
    ScOWLClients.CreateDefault().RunAsync(
    [
        "ask", "--ontology", "meaning", "--ontology", tableFile,
        "--database", "sqlite", "--connection", database,
        "--format", "json", "--query-file", questionFile,
    ]);

static Dictionary<string, string>[] ReadRows(string json)
{
    using JsonDocument document = JsonDocument.Parse(json);
    return document.RootElement
        .GetProperty("results")
        .GetProperty("bindings")
        .EnumerateArray()
        .Select(binding => binding
            .EnumerateObject()
            .ToDictionary(cell => cell.Name, cell => cell.Value.GetProperty("value").GetString()!))
        .ToArray();
}

static decimal ToNumber(string text) => decimal.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);

record StoreTotal(string Address, string Name, decimal Bought);
