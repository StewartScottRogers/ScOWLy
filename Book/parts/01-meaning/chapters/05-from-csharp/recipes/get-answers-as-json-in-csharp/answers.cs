// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Reads any answers into C# values, and prints each with its type.
// Run it with: dotnet run answers.cs
// An argument is another question file.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.7

using System.Globalization;
using System.Text.Json;
using ScOWL.Api;

const string XmlSchema = "http://www.w3.org/2001/XMLSchema#";

string questionFile = args.Length > 0 ? args[0] : "stores.rq";
ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(
[
    "ask", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db",
    "--format", "json", "--query-file", questionFile,
]);

if (answer.ExitCode != 0)
{
    Console.Error.Write(answer.StandardError);
    return answer.ExitCode;
}

List<Dictionary<string, object?>> rows = ReadRows(answer.StandardOutput);
foreach (Dictionary<string, object?> row in rows)
{
    foreach ((string name, object? value) in row)
    {
        Console.WriteLine($"{name}: {Describe(value)}");
    }

    Console.WriteLine();
}

Console.WriteLine($"Answers: {rows.Count}");
return 0;

static List<Dictionary<string, object?>> ReadRows(string json)
{
    using JsonDocument document = JsonDocument.Parse(json);
    string[] names = document.RootElement
        .GetProperty("head")
        .GetProperty("vars")
        .EnumerateArray()
        .Select(name => name.GetString()!)
        .Distinct()
        .ToArray();

    return document.RootElement
        .GetProperty("results")
        .GetProperty("bindings")
        .EnumerateArray()
        .Select(binding => names.ToDictionary(name => name, name => ReadValue(binding, name)))
        .ToList();
}

static object? ReadValue(JsonElement binding, string name)
{
    // A value that is missing in the database is not in the answer at all.
    if (!binding.TryGetProperty(name, out JsonElement cell))
    {
        return null;
    }

    string text = cell.GetProperty("value").GetString()!;
    bool isThing = cell.GetProperty("type").GetString() == "uri";
    if (isThing)
    {
        return new Thing(text);
    }

    string datatype = cell.TryGetProperty("datatype", out JsonElement address) ? address.GetString()! : "";
    return datatype switch
    {
        XmlSchema + "integer" => long.Parse(text, CultureInfo.InvariantCulture),
        XmlSchema + "decimal" => decimal.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture),
        XmlSchema + "double" when text is "INF" => double.PositiveInfinity,
        XmlSchema + "double" when text is "-INF" => double.NegativeInfinity,
        XmlSchema + "double" => double.Parse(text, CultureInfo.InvariantCulture),
        XmlSchema + "boolean" when text is "true" or "1" => true,
        XmlSchema + "boolean" when text is "false" or "0" => false,
        XmlSchema + "date" => DateOnly.Parse(text, CultureInfo.InvariantCulture),
        XmlSchema + "dateTime" => DateTime.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
        _ => text,
    };
}

static string Describe(object? value) => value switch
{
    null => "nothing",
    string text => $"\"{text}\" (String)",
    Thing thing => $"{thing.Identifier} (Thing)",
    DateOnly day => $"{day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} (DateOnly)",
    DateTime moment => $"{moment.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)} (DateTime)",
    _ => $"{Convert.ToString(value, CultureInfo.InvariantCulture)} ({value.GetType().Name})",
};

record Thing(string Identifier);
