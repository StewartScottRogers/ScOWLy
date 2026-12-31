// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Prints the trips sold on one flight, and what they cost together, in each fare class.
// Run it with: dotnet run find-what-one-flight-earned.cs -- <port of the server>
// A second argument is another question file.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.4

using ScOWL.Api;

string port = args[0];
string questionFile = args.Length > 1 ? args[1] : "find-what-one-flight-earned.rq";
// The password of the test image is public. The database in it is called demo.
string connection = $"Host=localhost;Port={port};Database=demo;Username=reader;Password=Nest-Read-1";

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
