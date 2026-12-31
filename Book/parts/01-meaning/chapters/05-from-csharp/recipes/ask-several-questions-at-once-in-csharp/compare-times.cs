// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Asks four slow questions one after another, and then side by side, three times each, and compares the shortest times.
// Run it with: dotnet run compare-times.cs
#:package ScOWLy.ScOWL.Api@0.4.0-preview.6

using System.Diagnostics;
using ScOWL.Api;

ScOWLClient scowl = ScOWLClients.CreateDefault();

// The first question of a program is slower than the next ones, so it is not measured.
await AskAsync(1);

Task<ScOWLResult> plainRun = AskAsync(1);
Console.WriteLine($"Without Task.Run, the work is done when RunAsync returns: {plainRun.IsCompleted}");

ScOWLResult[] withoutTaskRun = [];
ScOWLResult[] withTaskRun = [];
TimeSpan timeWithout = TimeSpan.MaxValue;
TimeSpan timeWith = TimeSpan.MaxValue;
for (int round = 1; round <= 3; round++)
{
    Stopwatch watch = Stopwatch.StartNew();
    withoutTaskRun = await Task.WhenAll(Enumerable.Range(1, 4).Select(AskAsync));
    timeWithout = Shorter(timeWithout, watch.Elapsed);

    watch.Restart();
    withTaskRun = await Task.WhenAll(Enumerable.Range(1, 4).Select(number => Task.Run(() => AskAsync(number))));
    timeWith = Shorter(timeWith, watch.Elapsed);
}

if (withoutTaskRun.Concat(withTaskRun).FirstOrDefault(answer => answer.ExitCode != 0) is ScOWLResult refused)
{
    Console.Error.Write(refused.StandardError);
    return refused.ExitCode;
}

bool isSame = withoutTaskRun.Select(answer => answer.StandardOutput).SequenceEqual(withTaskRun.Select(answer => answer.StandardOutput));
Console.WriteLine($"The answers are the same: {isSame}");
Console.WriteLine($"With Task.Run it took less time: {timeWith < timeWithout}");
return 0;

static TimeSpan Shorter(TimeSpan first, TimeSpan second) => first < second ? first : second;

// Counts pairs of orders, which is slow on purpose.
Task<ScOWLResult> AskAsync(int number)
{
    string question = $$"""
        PREFIX ex: <http://example.com/shop/>
        SELECT (COUNT(?a) AS ?pairs) WHERE { ?a ex:total ?x . ?b ex:total ?y FILTER(?x > ?y && ?y > {{number}}) }
        """;
    return scowl.RunAsync(
        ["ask", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db", "--query", question]);
}
