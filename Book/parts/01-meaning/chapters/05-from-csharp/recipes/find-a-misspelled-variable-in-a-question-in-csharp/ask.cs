// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Asks the question without looking at it first.
#:package ScOWLy.ScOWL.Api@0.4.0-preview.7

using ScOWL.Api;

ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(
    ["ask", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db", "--query-file", "no-orders.rq"]);
Console.Write(answer.StandardOutput);
Console.Error.Write(answer.StandardError);
return answer.ExitCode;
