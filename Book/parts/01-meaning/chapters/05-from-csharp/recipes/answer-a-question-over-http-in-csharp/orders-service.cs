// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Answers a question over HTTP: the orders above an amount.
// Run it with: dotnet run orders-service.cs
// With a path, such as /orders?above=100, it asks itself once, prints the answer and ends.
#:sdk Microsoft.NET.Sdk.Web
#:package ScOWLy.ScOWL.Api@0.4.0-preview.2

using System.Globalization;
using ScOWL.Api;

WebApplicationBuilder builder = WebApplication.CreateSlimBuilder();
builder.Logging.SetMinimumLevel(LogLevel.Warning);
WebApplication service = builder.Build();
service.MapGet("/orders", AnswerOrdersAsync);

if (args is [string path])
{
    return await AskOnceAsync(service, path);
}

service.Run("http://localhost:8080");
return 0;

static async Task<IResult> AnswerOrdersAsync(string? above, CancellationToken requestAborted)
{
    bool isAmount = decimal.TryParse(
        above,
        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
        CultureInfo.InvariantCulture,
        out decimal amount);
    if (!isAmount)
    {
        return Results.BadRequest();
    }

    // The amount is a number by now, so it cannot carry anything else into the question.
    string question = $$"""
        PREFIX ex: <http://example.com/shop/>
        SELECT ?name ?total WHERE {
          ?order ex:placedBy ?store ; ex:total ?total .
          ?store ex:name ?name
          FILTER(?total > {{amount.ToString(CultureInfo.InvariantCulture)}})
        } ORDER BY DESC(?total)
        """;

    ScOWLResult answer = await ScOWLClients.CreateDefault().RunAsync(
    [
        "ask", "--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db",
        "--format", "json", "--most-answers", "1000", "--query", question,
    ], cancellationToken: requestAborted);

    if (answer.ExitCode != 0)
    {
        // The message can name files and tables, so it stays here.
        Console.Error.Write(answer.StandardError);
        return Results.Text("""{"title":"The question could not be answered.","status":500}""",
            "application/problem+json", statusCode: StatusCodes.Status500InternalServerError);
    }

    return Results.Text(answer.StandardOutput, "application/sparql-results+json");
}

static async Task<int> AskOnceAsync(WebApplication service, string path)
{
    service.Urls.Add("http://127.0.0.1:0");
    await service.StartAsync();
    using HttpClient caller = new() { BaseAddress = new Uri(service.Urls.First()) };
    using HttpResponseMessage response = await caller.GetAsync(path);
    string body = await response.Content.ReadAsStringAsync();
    Console.WriteLine($"{(int)response.StatusCode} {response.Content.Headers.ContentType?.MediaType}");
    Console.WriteLine(body.TrimEnd());
    await service.StopAsync();
    return response.IsSuccessStatusCode ? 0 : 1;
}
