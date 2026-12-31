// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Shows that RunAsync has done its work when it returns.
// Run it with: dotnet run finished.cs
#:package ScOWLy.ScOWL.Api@0.4.0-preview.6

using ScOWL.Api;

ScOWLClient scowl = ScOWLClients.CreateDefault();
Task<ScOWLResult> run = scowl.RunAsync(
    ["ask", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db", "--query-file", "big-orders.rq"]);
Console.WriteLine($"Finished before await: {run.IsCompleted}");
Console.WriteLine($"Exit code: {(await run).ExitCode}");
