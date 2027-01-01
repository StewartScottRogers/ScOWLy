// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Asks a question, and gives up when the answer takes too long.
// Run it with: dotnet run ask-with-a-limit.cs -- every-order.rq 2
// The arguments are the question file and the limit in seconds.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.7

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
    // When the time is up, the token stops the question, also while the database is still at work on it.
    ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(command, cancellationToken: stop.Token);
    Console.Write(answer.StandardOutput);
    Console.Error.Write(answer.StandardError);
    return answer.ExitCode;
}
catch (OperationCanceledException)
{
    Console.WriteLine($"No answer within {seconds} seconds.");
    return 3;
}
