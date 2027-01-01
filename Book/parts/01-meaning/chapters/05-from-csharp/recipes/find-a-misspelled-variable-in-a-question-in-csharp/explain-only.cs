// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Prints the SQL that a question becomes, without asking it.
// Run it with: dotnet run explain-only.cs -- no-orders.rq
#:package ScOWLy.ScOWL.Api@0.4.0-preview.8

using ScOWL.Api;

ScOWLResult explanation = await ScOWLClients.CreateDefault().RunAsync(
    ["explain", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db", "--query-file", args[0]]);
Console.Write(explanation.StandardOutput);
Console.Error.Write(explanation.StandardError);
return explanation.ExitCode;
