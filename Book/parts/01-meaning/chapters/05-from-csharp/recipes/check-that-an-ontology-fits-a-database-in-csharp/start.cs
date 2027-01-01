// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Checks at the start that the database still has the columns that the ontology names.
// Run it with: dotnet run start.cs
// A first argument is another database file, and a second one another ontology folder.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.8

using ScOWL.Api;

string databaseFile = args.Length > 0 ? args[0] : "shop.db";
string ontologyFolder = args.Length > 1 ? args[1] : "ontology";
ScOWLResult check = await ScOWLClients.CreateDefault().RunAsync(
    ["check", "--ontology", ontologyFolder, "--database", "sqlite", "--connection", databaseFile]);

// Exit code 1 can mean two things. A message on standard error says that the check could not be made.
bool couldNotCheck = check.StandardError.Length > 0;
if (couldNotCheck)
{
    Console.WriteLine($"Not started. The check could not be made: {check.StandardError.TrimEnd()}");
    return 2;
}

// Files that link no table pass the check, because there was nothing to look for.
bool nothingWasChecked = check.StandardOutput.StartsWith("0 of 0 ", StringComparison.Ordinal);
if (nothingWasChecked)
{
    Console.WriteLine("Not started. The ontology files link no table.");
    return 2;
}

if (check.ExitCode != 0)
{
    Console.WriteLine("Not started. The database does not fit:");
    Console.Write(check.StandardOutput);
    return 1;
}

Console.WriteLine("The database fits the ontology. Starting.");
return 0;
