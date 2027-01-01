// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Lists the tables and columns that no link in the ontology files uses.
// Run it with: dotnet run left-out.cs
// The arguments are a database file, an ontology folder, and the name of one table.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.7

using ScOWL.Api;

string databaseFile = args.Length > 0 ? args[0] : "shop.db";
string ontologyFolder = args.Length > 1 ? args[1] : "ontology";
string[] oneTable = args.Length > 2 ? [args[2]] : [];
ScOWLResult coverage = await ScOWLClients.CreateDefault().RunAsync(
    ["coverage", .. oneTable, "--ontology", ontologyFolder, "--database", "sqlite", "--connection", databaseFile]);

if (coverage.ExitCode != 0)
{
    Console.Error.Write(coverage.StandardError);
    return 2;
}

Console.Write(coverage.StandardOutput);

// The last line is the count. Every line before it names something that is left out.
string[] lines = coverage.StandardOutput.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
bool nothingToLookAt = lines[^1].StartsWith("0 of 0 ", StringComparison.Ordinal);
if (nothingToLookAt)
{
    Console.Error.WriteLine("The database has no tables.");
    return 2;
}

bool somethingIsLeftOut = lines.Length > 1;
return somethingIsLeftOut ? 1 : 0;
