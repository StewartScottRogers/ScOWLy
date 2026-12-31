// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// The same question without DuckDB's library, to show what ScOWL says.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.3
#:package ScOWLy.Nest.DuckDb@0.1.0-preview.1

using ScOWL.Api;

string databaseFile = Path.Combine(AppContext.BaseDirectory, "nest-databases", "contoso.duckdb");

ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(
    ["ask", "--ontology", "ontology", "--database", "duckdb", "--connection", databaseFile,
     "--query-file", "add-up-units-by-category-in-duckdb.rq"]);

Console.Write(answer.StandardOutput);
Console.Error.Write(answer.StandardError);
return answer.ExitCode;
