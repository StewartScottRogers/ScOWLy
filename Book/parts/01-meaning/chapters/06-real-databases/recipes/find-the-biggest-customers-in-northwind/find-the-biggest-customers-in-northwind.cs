// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Prints the three customers who have bought the most.
// Run it with: dotnet run find-the-biggest-customers-in-northwind.cs
// A first argument is another question file.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.8
#:package ScOWLy.Nest.Sqlite@0.1.0-preview.1

using System.Globalization;
using System.Text.Json;
using ScOWL.Api;

string questionFile = args.Length > 0 ? args[0] : "find-the-biggest-customers-in-northwind.rq";
// The package copies its databases beside the built program.
string databaseFile = Path.Combine(AppContext.BaseDirectory, "nest-databases", "northwind.sqlite");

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
foreach (JsonElement binding in document.RootElement.GetProperty("results").GetProperty("bindings").EnumerateArray())
{
    Console.WriteLine($"{ValueOf(binding, "customer")}: {MoneyOf(binding, "spent")}");
}

return 0;

static string ValueOf(JsonElement binding, string variable) =>
    binding.GetProperty(variable).GetProperty("value").GetString()!;


static decimal MoneyOf(JsonElement binding, string variable) =>
    Math.Round(decimal.Parse(ValueOf(binding, variable), NumberStyles.Float, CultureInfo.InvariantCulture), 0, MidpointRounding.AwayFromZero);
