// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Prints the three films that were rented most.
// Run it with: dotnet run find-the-most-rented-films-in-sakila.cs
// A first argument is another question file.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.5
#:package ScOWLy.Nest.Sqlite@0.1.0-preview.1

using System.Globalization;
using System.Text.Json;
using ScOWL.Api;

string questionFile = args.Length > 0 ? args[0] : "find-the-most-rented-films-in-sakila.rq";
// The package copies its databases beside the built program.
string databaseFile = Path.Combine(AppContext.BaseDirectory, "nest-databases", "sakila.sqlite");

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
    Console.WriteLine($"{ValueOf(binding, "title")}: {ValueOf(binding, "rentals")}");
}

return 0;

static string ValueOf(JsonElement binding, string variable) =>
    binding.GetProperty(variable).GetProperty("value").GetString()!;
