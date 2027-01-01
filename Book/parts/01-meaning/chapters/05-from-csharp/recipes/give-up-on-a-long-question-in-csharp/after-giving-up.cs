// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Shows that a question that is given up no longer takes the processor.
// Run it with: dotnet run after-giving-up.cs
#:package ScOWLy.ScOWL.Api@0.4.0-preview.7

using System.Diagnostics;
using ScOWL.Api;

ScOWLClient scowl = ScOWLClients.CreateDefault();
string[] options = ["--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db"];

// The first question of a program is slow to start. Ask one before the clock runs, so that the limit
// ends a question that the database already has.
await scowl.RunAsync(["ask", .. options, "--query-file", "every-order.rq"]);

using CancellationTokenSource stop = new(TimeSpan.FromSeconds(1));
try
{
    await scowl.RunAsync(["ask", .. options, "--query-file", "every-triple.rq"], cancellationToken: stop.Token);
    Console.WriteLine("Answered.");
}
catch (OperationCanceledException)
{
    Console.WriteLine("Cancelled.");
}

// A database that went on would use about two seconds of processor time in these two seconds.
TimeSpan before = Process.GetCurrentProcess().TotalProcessorTime;
await Task.Delay(TimeSpan.FromSeconds(2));
TimeSpan used = Process.GetCurrentProcess().TotalProcessorTime - before;
Console.WriteLine($"Still at work: {used > TimeSpan.FromSeconds(1)}");

ScOWLResult next = await scowl.RunAsync(["ask", .. options, "--query-file", "every-order.rq"]);
Console.Write(next.StandardOutput);
