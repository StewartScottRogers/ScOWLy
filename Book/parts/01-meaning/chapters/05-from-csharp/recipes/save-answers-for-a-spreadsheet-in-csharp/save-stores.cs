// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Saves the answers to a question as a file that a spreadsheet program opens without changing the texts.
// Run it with: dotnet run save-stores.cs
// An argument is another question file.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.3

using System.Globalization;
using System.Text;
using System.Text.Json;
using ScOWL.Api;

const string SpreadsheetFile = "stores.csv";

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

using JsonDocument document = JsonDocument.Parse(answer.StandardOutput);
string[] names = document.RootElement
    .GetProperty("head")
    .GetProperty("vars")
    .EnumerateArray()
    .Select(name => name.GetString()!)
    .ToArray();
string[] rows = document.RootElement
    .GetProperty("results")
    .GetProperty("bindings")
    .EnumerateArray()
    .Select(binding => string.Join(',', names.Select(name => ToCell(binding, name))))
    .ToArray();

string header = string.Join(',', names);
string contents = string.Concat(rows.Prepend(header).Select(line => line + "\r\n"));
// The mark at the start of the file tells Excel that the letters are in UTF-8.
var utf8WithMark = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
try
{
    await File.WriteAllTextAsync(SpreadsheetFile, contents, utf8WithMark);
}
catch (IOException problem)
{
    Console.Error.WriteLine($"{SpreadsheetFile} was not written. Is it open in Excel? {problem.Message}");
    return 1;
}

Console.WriteLine($"Saved {rows.Length} answers in {SpreadsheetFile}.");
return 0;

static string ToCell(JsonElement binding, string name)
{
    bool isMissing = !binding.TryGetProperty(name, out JsonElement cell);
    if (isMissing)
    {
        return "";
    }

    string value = cell.GetProperty("value").GetString()!;
    // The datatype is only what the ontology file says, so a formula can have one too.
    bool isNumberOrDate = cell.TryGetProperty("datatype", out _) && LooksLikeNumberOrDate(value);
    // A spreadsheet runs =1+1 as a formula and makes 42 of 0042. A tab in front keeps both as they are.
    bool couldBeChanged = value.Length > 0 && !char.IsLetter(value[0]) && !isNumberOrDate;
    return Quote(couldBeChanged ? "\t" + value : value);
}

static bool LooksLikeNumberOrDate(string value)
{
    bool startsWithDigit = value.Length > 0 && char.IsAsciiDigit(value[0]);
    return startsWithDigit || double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out _);
}

static string Quote(string value)
{
    bool needsQuotes = value.IndexOfAny([',', '"', '\t', '\r', '\n']) >= 0;
    return needsQuotes ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
}
