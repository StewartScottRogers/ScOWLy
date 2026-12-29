// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Asks the database of each branch the same question, and adds up the answers.
// Run it with: dotnet run ask-branches.cs
// An argument is another folder with databases.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.1

using System.Globalization;
using System.Text.Json;
using ScOWL.Api;

string branchFolder = args.Length > 0 ? args[0] : "branches";
string[] databases = Directory.GetFiles(branchFolder, "*.db").Order(StringComparer.Ordinal).ToArray();
if (databases.Length == 0)
{
    Console.Error.WriteLine($"No databases in {branchFolder}");
    return 1;
}

ScOWLClient scowl = ScOWLClients.CreateDefault();
var allSales = new List<Sales>();
foreach (string database in databases)
{
    string branch = Path.GetFileNameWithoutExtension(database);
    ScOWLResult answer = await scowl.RunAsync(
    [
        "ask", "--ontology", "ontology", "--database", "sqlite", "--connection", database,
        "--format", "json", "--query-file", "sales.rq",
    ]);
    if (answer.ExitCode != 0)
    {
        Console.Error.WriteLine($"{branch}: {answer.StandardError.Trim()}");
        continue;
    }

    Sales sales = ReadSales(answer.StandardOutput);
    allSales.Add(sales);
    Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{branch}: {sales.Sum:0.##}, orders with a total: {sales.Orders}"));
}

// A total that lacks a branch would look like any other number.
if (allSales.Count < databases.Length)
{
    return 1;
}

int orders = allSales.Sum(sales => sales.Orders);
decimal sum = allSales.Sum(sales => sales.Sum);
string average = orders > 0 ? (sum / orders).ToString("0.##", CultureInfo.InvariantCulture) : "none";
Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"All: {sum:0.##}, orders with a total: {orders}, average: {average}"));
return 0;

static Sales ReadSales(string json)
{
    using JsonDocument document = JsonDocument.Parse(json);
    JsonElement binding = document.RootElement.GetProperty("results").GetProperty("bindings")[0];
    return new Sales(
        int.Parse(ValueOf(binding, "orders"), CultureInfo.InvariantCulture),
        decimal.Parse(ValueOf(binding, "sum"), CultureInfo.InvariantCulture));
}

static string ValueOf(JsonElement binding, string variable) =>
    binding.GetProperty(variable).GetProperty("value").GetString()!;

record Sales(int Orders, decimal Sum);
