// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Writes dictionary.md, which explains every class of the ontology files.
// Run it with: dotnet run write-dictionary.cs
// An argument is another folder with ontology files.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.2

using System.Text;
using ScOWL.Api;

string ontologyFolder = args.Length > 0 ? args[0] : "ontology";
ScOWLClient scowl = ScOWLClients.CreateDefault();

ScOWLResult list = await scowl.RunAsync(["describe", "--ontology", ontologyFolder]);
if (list.ExitCode != 0)
{
    Console.Error.Write(list.StandardError);
    return 1;
}

// A line is the name of a class and then, after two spaces, its tables: Order  (Orders)
string[] classNames = list.StandardOutput
    .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Select(line => line.Split("  ")[0])
    .ToArray();

var document = new StringBuilder("# What the tables mean\n");
foreach (string className in classNames)
{
    ScOWLResult explanation = await scowl.RunAsync(["describe", className, "--ontology", ontologyFolder]);
    if (explanation.ExitCode != 0)
    {
        Console.Error.Write(explanation.StandardError);
        return 1;
    }

    string words = explanation.StandardOutput.ReplaceLineEndings("\n").TrimEnd();
    document.Append($"\n## {className}\n\n```text\n{words}\n```\n");
}

await File.WriteAllTextAsync("dictionary.md", document.ToString());
Console.WriteLine($"Written: dictionary.md. Classes: {classNames.Length}");
return 0;
