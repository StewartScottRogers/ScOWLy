// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Runs a scowl command on the Sakila database. By default it asks the saved question and compares the answer.
// Run it with: dotnet run lay-out-an-ontology-like-a-finished-one.cs
// Other arguments are another command and its options.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.5
#:package ScOWLy.Nest.Sqlite@0.1.0-preview.1

using ScOWL.Api;

List<string> command = args.Length > 0 ? [.. args] : ["test", "--ontology", "ontology", "--questions", "questions"];

// describe reads only the ontology files. The other commands here open the database.
if (command[0] != "describe")
{
    // The package copies its databases beside the built program.
    string databaseFile = Path.Combine(AppContext.BaseDirectory, "nest-databases", "sakila.sqlite");
    command.AddRange(["--database", "sqlite", "--connection", databaseFile]);
}

ScOWLClient scowl = ScOWLClients.CreateDefault();
ScOWLResult result = await scowl.RunAsync([.. command]);

Console.Write(result.StandardOutput);
Console.Error.Write(result.StandardError);
return result.ExitCode;
