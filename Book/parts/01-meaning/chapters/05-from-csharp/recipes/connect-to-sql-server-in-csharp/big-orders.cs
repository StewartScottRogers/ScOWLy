// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Asks SQL Server for the big orders, with the connection string that a .NET program already has.
// Run it with: dotnet run big-orders.cs
// An argument is another question file.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.2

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

string odbcConnectionString;
try
{
    odbcConnectionString = ToOdbc(connectionString);
}
catch (NotSupportedException problem)
{
    Console.Error.WriteLine(problem.Message);
    return 2;
}
catch (ArgumentException)
{
    Console.Error.WriteLine($"The variable {ConnectionVariable} is not a connection string.");
    return 2;
}

ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(
[
    "ask", "--ontology", "ontology", "--database", "sqlserver",
    "--connection", odbcConnectionString, "--query-file", questionFile,
]);

Console.Out.Write(answer.StandardOutput);
Console.Error.Write(answer.StandardError);
return answer.ExitCode;

static string ToOdbc(string connectionString)
{
    var dotnetSettings = new DbConnectionStringBuilder { ConnectionString = connectionString };
    // Microsoft.Data.SqlClient encrypts unless the string says otherwise, and ODBC driver 17 does not.
    var odbcSettings = new DbConnectionStringBuilder(useOdbcRules: true) { ["Encrypt"] = "yes" };

    foreach (string name in dotnetSettings.Keys)
    {
        string value = dotnetSettings[name].ToString()!;
        switch (name.ToLowerInvariant().Replace(" ", ""))
        {
            case "server" or "datasource":
                odbcSettings["Server"] = value;
                break;
            case "database" or "initialcatalog":
                odbcSettings["Database"] = value;
                break;
            case "userid" or "uid" or "user":
                odbcSettings["UID"] = value;
                break;
            case "password" or "pwd":
                // Always in braces: the builder would take a password such as {ab} for one that has them already.
                odbcSettings["PWD"] = "{" + value.Replace("}", "}}") + "}";
                break;
            case "applicationname":
                odbcSettings["APP"] = value;
                break;
            case "encrypt":
                odbcSettings["Encrypt"] = ToYesOrNo(value);
                break;
            case "trustservercertificate":
                odbcSettings["TrustServerCertificate"] = ToYesOrNo(value);
                break;
            // These change how connections are kept and used, and never an answer.
            case "pooling" or "minpoolsize" or "maxpoolsize" or "multipleactiveresultsets"
                or "persistsecurityinfo" or "connecttimeout" or "connectiontimeout" or "timeout":
                break;
            default:
                throw new NotSupportedException($"This program does not know the setting '{name}'.");
        }
    }

    return odbcSettings.ConnectionString;
}

static string ToYesOrNo(string value) => value.ToLowerInvariant() switch
{
    "true" or "yes" or "mandatory" => "yes",
    "false" or "no" or "optional" => "no",
    _ => value,
};
