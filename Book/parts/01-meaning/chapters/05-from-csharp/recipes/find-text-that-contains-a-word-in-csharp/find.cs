// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Finds the products whose name contains the word that a person typed.
// Run it with: dotnet run find.cs -- Bicycle
#:package ScOWLy.ScOWL.Api@0.4.0-preview.7

using ScOWL.Api;

if (args is not [string typedWord] || string.IsNullOrWhiteSpace(typedWord))
{
    Console.WriteLine("Give one word to look for.");
    return 2;
}

// LCASE makes the names small, so the word must be small too.
string word = ToSparqlText(typedWord.ToLowerInvariant());
string question = $$"""
    PREFIX ex: <http://example.com/shop/>
    SELECT ?name WHERE {
      ?product a ex:Product ; ex:name ?name
      FILTER(CONTAINS(LCASE(?name), {{word}}))
    } ORDER BY ?name
    """;

ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(
    ["ask", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db", "--query", question]);

Console.Write(answer.StandardOutput);
Console.Error.Write(answer.StandardError);
return answer.ExitCode;

// The word goes into the question between quotation marks. Without the backslashes, a quotation
// mark in it would end the text, and what follows would become part of the question.
static string ToSparqlText(string text)
{
    string escaped = text
        .Replace("\\", "\\\\")
        .Replace("\"", "\\\"")
        .Replace("\n", "\\n")
        .Replace("\r", "\\r");
    return $"\"{escaped}\"";
}
