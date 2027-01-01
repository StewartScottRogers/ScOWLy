// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Saves the answer of one question beside it, as the answer to expect from now on.
// Run it with: dotnet run save.cs -- questions/stores.rq
#:package ScOWLy.ScOWL.Api@0.4.0-preview.8

using ScOWL.Api;

string questionFile = args[0];
string answerFile = Path.ChangeExtension(questionFile, ".csv");
ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(
    ["ask", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db", "--query-file", questionFile]);

if (answer.ExitCode != 0)
{
    Console.Error.Write(answer.StandardError);
    return answer.ExitCode;
}

File.WriteAllText(answerFile, answer.StandardOutput);
Console.WriteLine($"Saved: {answerFile}");
return 0;
