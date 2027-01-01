// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Runs explain without the PublishAot line, to show what that line is for.
// Run it with: dotnet run explain-only.cs -- no-orders.rq
#:package ScOWLy.ScOWL.Api@0.4.0-preview.6

using ScOWL.Api;

try
{
    ScOWLResult explanation = await ScOWLClients.CreateDefault().RunAsync(
        ["explain", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db", "--query-file", args[0]]);
    Console.Write(explanation.StandardOutput);
    return explanation.ExitCode;
}
catch (InvalidOperationException problem)
{
    Console.WriteLine(problem.Message);
    return 1;
}
