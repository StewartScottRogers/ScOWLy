// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Gives ScOWL the .NET connection string as it is, to show what happens.
// Run it with: dotnet run unchanged.cs
#:package ScOWLy.ScOWL.Api@0.4.0-preview.8

using ScOWL.Api;

string connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Shop")!;
ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(
[
    "ask", "--ontology", "ontology", "--database", "sqlserver",
    "--connection", connectionString, "--query-file", "big-orders.rq",
]);

Console.Out.Write(answer.StandardOutput);
Console.Error.Write(answer.StandardError);
return answer.ExitCode;
