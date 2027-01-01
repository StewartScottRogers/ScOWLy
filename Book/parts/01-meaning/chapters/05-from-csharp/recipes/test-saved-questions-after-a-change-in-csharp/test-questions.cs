// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Asks the saved questions again, and compares each answer with the one saved beside it.
// Run it with: dotnet run test-questions.cs
// A first argument is another ontology file or folder, and a second one another folder of questions.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.8

using ScOWL.Api;

string ontology = args.Length > 0 ? args[0] : "ontology";
string questionFolder = args.Length > 1 ? args[1] : "questions";
ScOWLResult test = await ScOWLClients.CreateDefault().RunAsync(
    ["test", "--ontology", ontology, "--database", "sqlite", "--connection", "shop.db", "--questions", questionFolder]);

Console.Write(test.StandardOutput);
Console.Error.Write(test.StandardError);

// Exit code 1 has two meanings. A message on standard error says that no test was made.
bool couldNotTest = test.StandardError.Length > 0;
return couldNotTest ? 2 : test.ExitCode;
