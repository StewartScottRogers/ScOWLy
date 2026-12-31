// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Shows that a token alone does not end a count that the database has begun.
// Run it with: dotnet run token-only.cs
#:package ScOWLy.ScOWL.Api@0.4.0-preview.3

using System.Diagnostics;
using ScOWL.Api;

ScOWLClient scowl = ScOWLClients.CreateDefault();
string[] options = ["--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db"];

// The first question takes longer than the next ones, because the program is still starting up.
await scowl.RunAsync(["ask", .. options, "--query-file", "every-order.rq"]);

TimeSpan limit = TimeSpan.FromMilliseconds(100);
Stopwatch clock = Stopwatch.StartNew();
using CancellationTokenSource stop = new(limit);
try
{
    await scowl.RunAsync(["ask", .. options, "--query-file", "some-triples.rq"], cancellationToken: stop.Token);
    Console.WriteLine("Answered.");
}
catch (OperationCanceledException)
{
    Console.WriteLine($"Cancelled, after more than five times the limit: {clock.Elapsed > 5 * limit}");
}
