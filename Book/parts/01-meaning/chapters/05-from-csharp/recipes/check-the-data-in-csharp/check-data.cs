// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Asks every question in the folder checks. Each one looks for a mistake, so no answers is good.
// Run it with: dotnet run check-data.cs
// An argument is another folder with checks.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.1

using System.Text.Json;
using ScOWL.Api;

const int shownAnswers = 3;

string folder = args.Length > 0 ? args[0] : "checks";
string[] checkFiles = Directory.Exists(folder)
    ? Directory.GetFiles(folder, "*.rq").Order(StringComparer.Ordinal).ToArray()
    : [];
if (checkFiles.Length == 0)
{
    Console.Error.WriteLine($"There are no checks in {folder}.");
    return 2;
}

int worstExitCode = 0;
foreach (string checkFile in checkFiles)
{
    worstExitCode = Math.Max(worstExitCode, await CheckAsync(checkFile));
}

return worstExitCode;

static async Task<int> CheckAsync(string checkFile)
{
    string name = Path.GetFileNameWithoutExtension(checkFile);
    ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(
    [
        "ask", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db",
        "--format", "json", "--query-file", checkFile,
    ]);
    if (answer.ExitCode != 0)
    {
        Console.WriteLine($"NOT ASKED: {name}");
        Console.Error.Write(answer.StandardError);
        return 2;
    }

    string[] found = ReadAnswers(answer.StandardOutput);
    if (found.Length == 0)
    {
        Console.WriteLine($"good: {name}");
        return 0;
    }

    Console.WriteLine($"WRONG: {name}, {found.Length} found");
    foreach (string line in found.Take(shownAnswers))
    {
        Console.WriteLine($"  {line}");
    }

    return 1;
}

// One line for each answer, with its values side by side.
static string[] ReadAnswers(string json)
{
    using JsonDocument document = JsonDocument.Parse(json);
    return document.RootElement
        .GetProperty("results")
        .GetProperty("bindings")
        .EnumerateArray()
        .Select(ToLine)
        .ToArray();
}

static string ToLine(JsonElement binding) =>
    string.Join(", ", binding.EnumerateObject().Select(variable => variable.Value.GetProperty("value").GetString()));
