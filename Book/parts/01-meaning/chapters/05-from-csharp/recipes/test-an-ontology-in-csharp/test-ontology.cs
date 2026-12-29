// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Asks questions whose answers are known, and says which ones are answered otherwise.
// Run it with: dotnet run test-ontology.cs
// An argument is another folder with questions.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.1

using ScOWL.Api;

string folder = args.Length > 0 ? args[0] : "known";
string[] questionFiles = Directory
    .GetFiles(folder, "*.rq")
    .Order(StringComparer.Ordinal)
    .ToArray();
if (questionFiles.Length == 0)
{
    Console.Error.WriteLine($"There are no questions in {folder}.");
    return 2;
}

string[] answersWithoutQuestion = Directory
    .GetFiles(folder, "*.csv")
    .Where(knownFile => !File.Exists(Path.ChangeExtension(knownFile, ".rq")))
    .Select(knownFile => Path.GetFileName(knownFile))
    .Order(StringComparer.Ordinal)
    .ToArray();
if (answersWithoutQuestion.Length > 0)
{
    Console.Error.WriteLine($"There is no question for {string.Join(", ", answersWithoutQuestion)}.");
    return 2;
}

int rightAnswers = 0;
foreach (string questionFile in questionFiles)
{
    string[] problems = await FindProblemsAsync(questionFile);
    bool isRight = problems.Length == 0;
    rightAnswers += isRight ? 1 : 0;

    Console.WriteLine($"{(isRight ? "right" : "WRONG")}: {Path.GetFileNameWithoutExtension(questionFile)}");
    foreach (string problem in problems)
    {
        Console.WriteLine($"  {problem}");
    }
}

Console.WriteLine($"{rightAnswers} of {questionFiles.Length} questions have the known answers.");
return rightAnswers == questionFiles.Length ? 0 : 1;

static async Task<string[]> FindProblemsAsync(string questionFile)
{
    string knownFile = Path.ChangeExtension(questionFile, ".csv");
    if (!File.Exists(knownFile))
    {
        return [$"There is no file {Path.GetFileName(knownFile)} with the known answers."];
    }

    ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(
        ["ask", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db", "--query-file", questionFile]);
    if (answer.ExitCode != 0)
    {
        return [answer.StandardError.Trim()];
    }

    string[] knownLines = ToLines(await File.ReadAllTextAsync(knownFile));
    string[] answeredLines = ToLines(answer.StandardOutput);
    if (knownLines.SequenceEqual(answeredLines))
    {
        return [];
    }

    string[] differences =
    [
        .. knownLines.Except(answeredLines).Select(line => $"known, but not answered: {line}"),
        .. answeredLines.Except(knownLines).Select(line => $"answered, but not known: {line}"),
    ];
    return differences.Length > 0 ? differences : ["The same lines, in another order or another number of times."];
}

// Line ends differ between computers, and say nothing about the answers. Only the last one goes,
// because an empty line can be an answer without a value.
static string[] ToLines(string text)
{
    string sameLineEnds = text.ReplaceLineEndings("\n");
    string withoutLastEnd = sameLineEnds.EndsWith('\n') ? sameLineEnds[..^1] : sameLineEnds;
    return withoutLastEnd.Split('\n');
}
