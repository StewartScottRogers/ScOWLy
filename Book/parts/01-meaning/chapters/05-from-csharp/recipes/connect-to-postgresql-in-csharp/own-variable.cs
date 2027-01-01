// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Lets ScOWL take the connection from the variable SCOWL_CONNECTION.
// Run it with: dotnet run own-variable.cs
#:package ScOWLy.ScOWL.Api@0.4.0-preview.8

using ScOWL.Api;

ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(
    ["ask", "--ontology", "ontology", "--database", "postgresql", "--query-file", "big-orders.rq"]);

Console.Out.Write(answer.StandardOutput);
Console.Error.Write(answer.StandardError);
return answer.ExitCode;
