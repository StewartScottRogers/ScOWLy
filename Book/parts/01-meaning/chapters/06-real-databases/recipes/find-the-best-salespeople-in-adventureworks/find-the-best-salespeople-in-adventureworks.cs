// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Prints the five salespeople who sold most in one year.
// Run it with: dotnet run find-the-best-salespeople-in-adventureworks.cs -- <port of the server>
// A second argument is another question file.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.7

using ScOWL.Api;

string port = args[0];
string questionFile = args.Length > 1 ? args[1] : "find-the-best-salespeople-in-adventureworks.rq";
// The password of the test image is public. The database in it is called adventureworks.
string connection = $"Host=localhost;Port={port};Database=adventureworks;Username=reader;Password=Nest-Read-1";

ScOWLClient scowl = ScOWLClients.CreateDefault();
ScOWLResult answer = await scowl.RunAsync(
[
    "ask",
    "--ontology", "ontology",
    "--database", "postgresql",
    "--connection", connection,
    "--query-file", questionFile,
]);

if (answer.ExitCode != 0)
{
    Console.Error.Write(answer.StandardError);
    return answer.ExitCode;
}

Console.Write(answer.StandardOutput);
return 0;
