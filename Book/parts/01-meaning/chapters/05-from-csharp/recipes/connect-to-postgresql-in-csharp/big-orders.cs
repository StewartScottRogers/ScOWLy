// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Asks PostgreSQL for the big orders, with the connection string that a .NET program already has.
// Run it with: dotnet run big-orders.cs
// An argument is another question file.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.1

using System.Data.Common;
using ScOWL.Api;

const string ConnectionVariable = "ConnectionStrings__Shop";

string questionFile = args.Length > 0 ? args[0] : "big-orders.rq";
string? connectionString = Environment.GetEnvironmentVariable(ConnectionVariable);
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine($"Set the variable {ConnectionVariable} to the connection string.");
    return 2;
}

ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(
[
    "ask", "--ontology", "ontology", "--database", "postgresql",
    "--connection", WithoutPoolSettings(connectionString), "--query-file", questionFile,
]);

Console.Out.Write(answer.StandardOutput);
Console.Error.Write(answer.StandardError);
return answer.ExitCode;

static string WithoutPoolSettings(string connectionString)
{
    // ScOWL refuses a setting that it does not know. These change how connections are reused, and never an answer.
    string[] poolSettings =
    [
        "Pooling", "Minimum Pool Size", "Maximum Pool Size",
        "Connection Idle Lifetime", "Connection Pruning Interval", "Connection Lifetime",
    ];

    var settings = new DbConnectionStringBuilder { ConnectionString = connectionString };
    foreach (string poolSetting in poolSettings)
    {
        settings.Remove(poolSetting);
    }

    return settings.ConnectionString;
}
