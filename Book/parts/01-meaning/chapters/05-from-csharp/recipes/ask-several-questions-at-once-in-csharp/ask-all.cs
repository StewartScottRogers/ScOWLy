// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Asks every question in the folder questions at the same time, and prints the answers in the order of the files.
// Run it with: dotnet run ask-all.cs
#:package ScOWLy.ScOWL.Api@0.4.0-preview.5

using ScOWL.Api;

string[] questionFiles = Directory
    .GetFiles("questions", "*.rq")
    .Order(StringComparer.Ordinal)
    .ToArray();

ScOWLClient scowl = ScOWLClients.CreateDefault();
IEnumerable<Task<ScOWLResult>> runs = questionFiles.Select(file => Task.Run(() => AskAsync(scowl, file)));
ScOWLResult[] answers = await Task.WhenAll(runs);

foreach ((string file, ScOWLResult answer) in questionFiles.Zip(answers))
{
    Console.WriteLine(Path.GetFileName(file));
    Console.Write(answer.StandardOutput);
    Console.Error.Write(answer.StandardError);
}

bool isAllAnswered = answers.All(answer => answer.ExitCode == 0);
return isAllAnswered ? 0 : 1;

static Task<ScOWLResult> AskAsync(ScOWLClient scowl, string questionFile) => scowl.RunAsync(
    ["ask", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db", "--query-file", questionFile]);
