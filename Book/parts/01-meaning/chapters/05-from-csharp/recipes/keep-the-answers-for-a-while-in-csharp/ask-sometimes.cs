// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Prints the answers to a question, from the database or, if they are young enough, from a file.
// Run it with: dotnet run ask-sometimes.cs
// An argument is the number of minutes that the answers may be old. Without one, it is 10.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.7

using System.Globalization;
using ScOWL.Api;

const string questionFile = "sums.rq";
const string ontologyFolder = "ontology";
const string answersFile = "answers.csv";

double minutes = args.Length > 0 ? double.Parse(args[0], CultureInfo.InvariantCulture) : 10;
if (AreAnswersUsable(TimeSpan.FromMinutes(minutes)))
{
    Console.Error.WriteLine("From the file");
    Console.Write(await File.ReadAllTextAsync(answersFile));
    return 0;
}

ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(
[
    "ask", "--ontology", ontologyFolder, "--database", "sqlite", "--connection", "shop.db",
    "--query-file", questionFile,
]);
if (answer.ExitCode != 0)
{
    Console.Error.Write(answer.StandardError);
    return 1;
}

// Another copy of this program may be writing too, so each has a new file of its own.
string newAnswersFile = $"answers.{Environment.ProcessId}.new";
await File.WriteAllTextAsync(newAnswersFile, answer.StandardOutput);
File.Move(newAnswersFile, answersFile, overwrite: true);

Console.Error.WriteLine("From the database");
Console.Write(answer.StandardOutput);
return 0;

static bool AreAnswersUsable(TimeSpan longestAge)
{
    if (!File.Exists(answersFile))
    {
        return false;
    }

    DateTime answeredAt = File.GetLastWriteTimeUtc(answersFile);
    TimeSpan age = DateTime.UtcNow - answeredAt;
    bool areYoung = age >= TimeSpan.Zero && age < longestAge;
    bool areSourcesOlder = Directory.GetFiles(ontologyFolder, "*", SearchOption.AllDirectories)
        .Append(questionFile)
        .All(file => File.GetLastWriteTimeUtc(file) < answeredAt);
    return areYoung && areSourcesOlder;
}
