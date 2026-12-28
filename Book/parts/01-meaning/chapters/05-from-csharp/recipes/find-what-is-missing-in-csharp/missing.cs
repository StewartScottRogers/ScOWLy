// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Reports what is missing in the database. The exit code is 1 if anything is.
// Run it with: dotnet run missing.cs
// An argument is another database file.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.1

using ScOWL.Api;

string databaseFile = args.Length > 0 ? args[0] : "shop.db";

MissingCheck[] checks =
[
    new("Stores without an order", "?thing a ex:Store FILTER NOT EXISTS { ?order ex:placedBy ?thing }"),
    new("Stores without a phone number", "?thing a ex:Store OPTIONAL { ?thing ex:phone ?phone } FILTER(!BOUND(?phone) || ?phone = '')"),
    new("Orders without a total", "?thing a ex:Order FILTER NOT EXISTS { ?thing ex:total ?total }"),
    new("Orders without a known store", "?thing a ex:Order FILTER NOT EXISTS { ?thing ex:placedBy ?store . ?store a ex:Store }"),
];

ScOWLClient scowl = ScOWLClients.CreateDefault();
bool isAnythingMissing = false;
foreach (MissingCheck check in checks)
{
    string question = $$"""PREFIX ex: <http://example.com/shop/> SELECT ?thing WHERE { {{check.Condition}} } ORDER BY ?thing""";
    ScOWLResult answer = await scowl.RunAsync(
        ["ask", "--ontology", "ontology", "--database", "sqlite", "--connection", databaseFile, "--query", question]);

    // A question that failed has found nothing, and that must not read as "nothing is missing".
    if (answer.ExitCode != 0)
    {
        Console.Error.WriteLine($"{check.Title}: not checked. {answer.StandardError.TrimEnd()}");
        return 2;
    }

    string[] things = ReadThings(answer.StandardOutput);
    Console.WriteLine($"{check.Title}: {things.Length}");
    foreach (string thing in things)
    {
        Console.WriteLine($"  {thing}");
    }

    isAnythingMissing |= things.Length > 0;
}

return isAnythingMissing ? 1 : 0;

// The first line is the name of the answers. The rest are identifiers, one on each line.
static string[] ReadThings(string answers) =>
    answers
        .ReplaceLineEndings("\n")
        .Split('\n', StringSplitOptions.RemoveEmptyEntries)
        .Skip(1)
        .ToArray();

record MissingCheck(string Title, string Condition);
