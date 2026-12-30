// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Prints the stores that sold less in 2023 than in 2022.
// Run it with: dotnet run find-stores-that-sold-less-in-contoso.cs
// A first argument is another question file.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.1
#:package ScOWLy.Nest.Sqlite@0.1.0-preview.1

using System.Globalization;
using System.Text.Json;
using ScOWL.Api;

string questionFile = args.Length > 0 ? args[0] : "find-stores-that-sold-less-in-contoso.rq";
// The package copies its databases beside the built program.
string databaseFile = Path.Combine(AppContext.BaseDirectory, "nest-databases", "contoso.sqlite");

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

using JsonDocument document = JsonDocument.Parse(answer.StandardOutput);
List<StoreSales> soldLess = document.RootElement.GetProperty("results").GetProperty("bindings").EnumerateArray()
    .Select(binding => new StoreSales(ValueOf(binding, "store"), MoneyOf(binding, "in2022"), MoneyOf(binding, "in2023")))
    .Where(sales => sales.After < sales.Before)
    .OrderByDescending(sales => sales.Before - sales.After)
    .ToList();

Console.WriteLine($"Stores that sold less: {soldLess.Count}");
foreach (StoreSales sales in soldLess.Take(3))
{
    Console.WriteLine($"{sales.Store}: {sales.Before} then {sales.After}");
}

return 0;

static string ValueOf(JsonElement binding, string variable) =>
    binding.GetProperty(variable).GetProperty("value").GetString()!;


static decimal MoneyOf(JsonElement binding, string variable) =>
    Math.Round(decimal.Parse(ValueOf(binding, variable), NumberStyles.Float, CultureInfo.InvariantCulture), 0, MidpointRounding.AwayFromZero);

record StoreSales(string Store, decimal Before, decimal After);
