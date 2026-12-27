// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// A C# file-based app: `dotnet run program.cs`. Package versions are the book's pins in
// Book/build/packages.yml; build/pin.py rewrites this line, and lint checks it matches.
#:package ScOWLy.ScOWL.Api@VERSION

using ScOWL.Api;

ScOWLResult result = await ScOWLClients.CreateDefault().RunAsync(["PROTOCOL"]);
Console.Write(result.StandardOutput);
Console.Error.Write(result.StandardError);

// Whatever the program prints and the exit code it returns are what recipe.yml checks.
return result.ExitCode;
