// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Asks a question, and gives up when the answer takes too long.
// Run it with: dotnet run ask-with-a-limit.cs -- every-order.rq 2
// The arguments are the question file and the limit in seconds.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.5

using ScOWL.Api;

if (args is not [string questionFile, string typedSeconds] || !int.TryParse(typedSeconds, out int seconds) || seconds is < 1 or > 86_400)
{
    Console.WriteLine("Give a question file and a number of seconds, at most a day.");
    return 2;
}

TimeSpan limit = TimeSpan.FromSeconds(seconds);
string[] command =
    ["ask", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db", "--query-file", questionFile];

using CancellationTokenSource stop = new(limit);
try
{
    // Given to RunAsync, the token ends a long list between two answers. Given to WaitAsync, it ends the
    // waiting when the database itself is still at work, which RunAsync does not notice.
    ScOWLResult answer = await Task
        .Run(() => ScOWLClients.CreateDefault().RunAsync(command, cancellationToken: stop.Token))
        .WaitAsync(stop.Token);
    Console.Write(answer.StandardOutput);
    Console.Error.Write(answer.StandardError);
    return answer.ExitCode;
}
catch (OperationCanceledException)
{
    Console.WriteLine($"No answer within {seconds} seconds.");
    return 3;
}
