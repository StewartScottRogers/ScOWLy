// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Checks at the start that the database still has the columns that the ontology names.
// Run it with: dotnet run start.cs
// An argument is another database file.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.1

using ScOWL.Api;

string databaseFile = args.Length > 0 ? args[0] : "shop.db";
ScOWLResult check = await ScOWLClients.CreateDefault().RunAsync(
    ["check", "--ontology", "ontology", "--database", "sqlite", "--connection", databaseFile]);

// Exit code 1 has two meanings. A message on standard error says that the check could not be made.
bool couldNotCheck = check.StandardError.Length > 0;
if (couldNotCheck)
{
    Console.WriteLine($"Not started. The check could not be made: {check.StandardError.TrimEnd()}");
    return 2;
}

if (check.ExitCode != 0)
{
    Console.WriteLine("Not started. The database has changed:");
    Console.Write(check.StandardOutput);
    return 1;
}

Console.WriteLine("The database fits the ontology. Starting.");
return 0;
