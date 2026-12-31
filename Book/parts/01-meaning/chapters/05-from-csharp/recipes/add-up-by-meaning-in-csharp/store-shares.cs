// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Prints what the orders of each store come to, and its share of everything.
// Run it with: dotnet run store-shares.cs
// An argument is another database file.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.3

using System.Globalization;
using System.Text.Json;
using ScOWL.Api;

string databaseFile = args.Length > 0 ? args[0] : "shop.db";
ScOWLResult storeAnswer = await Ask(databaseFile, "store-totals.rq");
ScOWLResult everythingAnswer = await Ask(databaseFile, "everything.rq");
foreach (ScOWLResult answer in new[] { storeAnswer, everythingAnswer })
{
    if (answer.ExitCode != 0)
    {
        Console.Error.Write(answer.StandardError);
        return answer.ExitCode;
    }
}

StoreTotal[] stores = ReadAnswers(storeAnswer)
    .Select(ReadStoreTotal)
    .ToArray();
decimal everything = NumberOf(ReadAnswers(everythingAnswer).Single(), "sum");
foreach (StoreTotal store in stores)
{
    Print($"{store.Name}: {store.Sum}, {PercentOf(store.Sum, everything):F1} percent, orders: {store.OrderCount}");
}

// Orders that name no store, or one that is not in the table or has no name, are in no line above.
decimal rest = everything - stores.Sum(store => store.Sum);
Print($"Other orders: {rest}, {PercentOf(rest, everything):F1} percent");
Print($"Everything: {everything}");
return 0;

static async Task<ScOWLResult> Ask(string databaseFile, string questionFile) =>
    await ScOWLClients.CreateDefault().RunAsync(
    [
        "ask", "--ontology", "ontology", "--database", "sqlite", "--connection", databaseFile,
        "--format", "json", "--query-file", questionFile,
    ]);

static JsonElement[] ReadAnswers(ScOWLResult answer)
{
    using JsonDocument document = JsonDocument.Parse(answer.StandardOutput);
    return document.RootElement
        .GetProperty("results")
        .GetProperty("bindings")
        .EnumerateArray()
        .Select(binding => binding.Clone())
        .ToArray();
}

static StoreTotal ReadStoreTotal(JsonElement binding) =>
    new(TextOf(binding, "name"), NumberOf(binding, "sum"), NumberOf(binding, "count"));

static decimal NumberOf(JsonElement binding, string variable) =>
    decimal.Parse(TextOf(binding, variable), NumberStyles.Float, CultureInfo.InvariantCulture);

static string TextOf(JsonElement binding, string variable) =>
    binding.GetProperty(variable).GetProperty("value").GetString()!;

// If everything comes to 0, as it does with no orders at all, dividing by it would throw an exception.
static decimal PercentOf(decimal part, decimal everything) => everything == 0 ? 0 : 100 * part / everything;

// The same on every computer: with a point, and never with a comma.
static void Print(FormattableString line) => Console.WriteLine(line.ToString(CultureInfo.InvariantCulture));

record StoreTotal(string Name, decimal Sum, decimal OrderCount);
