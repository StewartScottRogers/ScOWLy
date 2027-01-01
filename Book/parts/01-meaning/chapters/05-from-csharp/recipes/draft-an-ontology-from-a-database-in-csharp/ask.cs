// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Asks a question of shop.db with the ontology files that are named after it.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.8

using ScOWL.Api;

List<string> question = ["ask", "--database", "sqlite", "--connection", "shop.db", "--query-file", args[0]];
foreach (string ontologyFile in args[1..])
{
    question.AddRange(["--ontology", ontologyFile]);
}

ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(question);
Console.Write(answer.StandardOutput);
Console.Error.Write(answer.StandardError);
return answer.ExitCode;
