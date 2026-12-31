// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Prints the orders of one month.
// Run it with: dotnet run orders-of-month.cs -- 2026-01
#:package ScOWLy.ScOWL.Api@0.4.0-preview.5

using System.Globalization;
using System.Text.Json;
using ScOWL.Api;

string typedMonth = args.Length > 0 ? args[0] : "";
bool isMonth = DateOnly.TryParseExact(
    typedMonth, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly firstDay);
if (!isMonth || firstDay.Year == DateOnly.MaxValue.Year)
{
    Console.WriteLine("Give a month, such as 2026-01.");
    return 2;
}

DateOnly firstDayAfter = firstDay.AddMonths(1);
string question = $$"""
    PREFIX ex: <http://example.com/shop/>
    SELECT ?when WHERE {
      ?order ex:placedAt ?when
      FILTER(?when >= "{{ToQuestionDate(firstDay)}}" && ?when < "{{ToQuestionDate(firstDayAfter)}}")
    } ORDER BY ?when
    """;

ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(
[
    "ask", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db",
    "--format", "json", "--query", question,
]);

if (answer.ExitCode != 0)
{
    Console.Error.Write(answer.StandardError);
    return answer.ExitCode;
}

DateTimeOffset[] moments = ReadMoments(answer.StandardOutput);
foreach (DateTimeOffset moment in moments)
{
    Console.WriteLine(moment.ToString("d MMMM yyyy, HH:mm", CultureInfo.InvariantCulture));
}

Console.WriteLine($"Orders: {moments.Length}");
return 0;

// Without the invariant culture, a computer set to another calendar writes another year.
static string ToQuestionDate(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

static DateTimeOffset[] ReadMoments(string json)
{
    using JsonDocument document = JsonDocument.Parse(json);
    return document.RootElement
        .GetProperty("results")
        .GetProperty("bindings")
        .EnumerateArray()
        .Select(binding => binding.GetProperty("when").GetProperty("value").GetString()!)
        .Select(text => DateTimeOffset.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal))
        .ToArray();
}
