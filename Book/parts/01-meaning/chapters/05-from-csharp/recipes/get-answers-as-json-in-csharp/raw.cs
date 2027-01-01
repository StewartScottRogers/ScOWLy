// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Prints the JSON of the answers as it arrives.
// Run it with: dotnet run raw.cs -- stores.rq
#:package ScOWLy.ScOWL.Api@0.4.0-preview.7

using ScOWL.Api;

ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(
[
    "ask", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db",
    "--format", "json", "--query-file", args[0],
]);

Console.Write(answer.StandardOutput);
Console.Error.Write(answer.StandardError);
return answer.ExitCode;
