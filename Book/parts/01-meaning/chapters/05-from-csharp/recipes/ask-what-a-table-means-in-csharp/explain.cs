// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Says what a class, a table or a property means. Without a name, it lists every class.
// Run it with: dotnet run explain.cs -- Orders
#:package ScOWLy.ScOWL.Api@0.4.0-preview.8

using ScOWL.Api;

string[] command = ["describe", .. args, "--ontology", "ontology"];
ScOWLResult meaning = await ScOWLClients.CreateDefault().RunAsync(command);

if (meaning.ExitCode != 0)
{
    Console.WriteLine($"No answer, with exit code {meaning.ExitCode}. ScOWL says:");
    Console.Write(meaning.StandardError);
    return meaning.ExitCode;
}

Console.Write(meaning.StandardOutput);
return 0;
