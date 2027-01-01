// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Asks a question only when explain has no warning about it.
// Run it with: dotnet run ask-checked.cs
// A first argument is another question file, and a second one another database file.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.6
#:property PublishAot=false

using ScOWL.Api;

string questionFile = args.Length > 0 ? args[0] : "no-orders.rq";
string databaseFile = args.Length > 1 ? args[1] : "shop.db";
string[] question = ["--ontology", "ontology", "--database", "sqlite", "--connection", databaseFile, "--query-file", questionFile];
ScOWLClient scowl = ScOWLClients.CreateDefault();

ScOWLResult explanation = await scowl.RunAsync(["explain", .. question]);
if (explanation.ExitCode != 0)
{
    Console.Error.Write(explanation.StandardError);
    return explanation.ExitCode;
}

// With exit code 0, what is on standard error is a warning.
bool hasWarnings = explanation.StandardError.Length > 0;
if (hasWarnings)
{
    Console.WriteLine("Not asked. The question has warnings:");
    Console.Write(explanation.StandardError);
    return 2;
}

ScOWLResult answer = await scowl.RunAsync(["ask", .. question]);
Console.Write(answer.StandardOutput);
Console.Error.Write(answer.StandardError);
return answer.ExitCode;
