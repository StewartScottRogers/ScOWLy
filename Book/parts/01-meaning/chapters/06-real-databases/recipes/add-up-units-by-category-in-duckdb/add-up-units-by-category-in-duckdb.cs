// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Prints the units sold in each of the three biggest categories.
// Run it with: dotnet run add-up-units-by-category-in-duckdb.cs
// A first argument is another question file.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.3
#:package ScOWLy.Nest.DuckDb@0.1.0-preview.1
// DuckDB's own library. The property puts the one for this computer beside the program, where ScOWL looks.
#:package DuckDB.NET.Bindings.Full@2.0.1
#:property UseCurrentRuntimeIdentifier=true

using ScOWL.Api;

string questionFile = args.Length > 0 ? args[0] : "add-up-units-by-category-in-duckdb.rq";
// The package copies its databases beside the built program.
string databaseFile = Path.Combine(AppContext.BaseDirectory, "nest-databases", "contoso.duckdb");

ScOWLClient scowl = ScOWLClients.CreateDefault();
ScOWLResult answer = await scowl.RunAsync(
[
    "ask",
    "--ontology", "ontology",
    "--database", "duckdb",
    "--connection", databaseFile,
    "--query-file", questionFile,
]);

Console.Write(answer.StandardOutput);
Console.Error.Write(answer.StandardError);
return answer.ExitCode;
