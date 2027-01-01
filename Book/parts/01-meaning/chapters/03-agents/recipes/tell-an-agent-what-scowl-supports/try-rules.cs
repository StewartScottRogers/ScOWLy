// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Sends two questions for each rule about a form in agent-rules.md, except the one about a SELECT inside a
// question, which has no other form: one with what the rule forbids, and one with
// what it gives instead. Prints which of them ScOWL answers.
// Run it with: dotnet run try-rules.cs
#:package ModelContextProtocol.Core@2.4.0

using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

Rule[] rules =
[
    new("a SELECT name in HAVING",
        """SELECT ?store (COUNT(?order) AS ?orders) WHERE { ?order ex:placedBy ?store } GROUP BY ?store HAVING(?orders > 1)""",
        """SELECT ?store (COUNT(?order) AS ?orders) WHERE { ?order ex:placedBy ?store } GROUP BY ?store HAVING(COUNT(?order) > 1)"""),
    new("ASK",
        """ASK { ?order ex:total ?total FILTER(?total > 100) }""",
        """SELECT (COUNT(?order) AS ?orders) WHERE { ?order ex:total ?total FILTER(?total > 100) }"""),
    new("IF around a sum",
        """SELECT ?store (IF(SUM(?total) > 200, "large", "small") AS ?size) WHERE { ?order ex:placedBy ?store ; ex:total ?total } GROUP BY ?store""",
        """SELECT ?store (SUM(?total) AS ?sum) WHERE { ?order ex:placedBy ?store ; ex:total ?total } GROUP BY ?store"""),
    new("a repeated path",
        """SELECT ?store WHERE { ?order ex:placedBy+ ?store }""",
        """SELECT ?store WHERE { ?order ex:placedBy ?store }"""),
    new("a function in ORDER BY",
        """SELECT ?name WHERE { ?store ex:name ?name } ORDER BY LCASE(?name)""",
        """SELECT ?name WHERE { ?store ex:name ?name BIND(LCASE(?name) AS ?key) } ORDER BY ?key"""),
    new("a count in ORDER BY",
        """SELECT ?store WHERE { ?order ex:placedBy ?store } GROUP BY ?store ORDER BY DESC(COUNT(?order))""",
        """SELECT ?store (COUNT(?order) AS ?orders) WHERE { ?order ex:placedBy ?store } GROUP BY ?store ORDER BY DESC(?orders)"""),
];

var server = new StdioClientTransportOptions
{
    Name = "scowl-mcp",
    Command = "scowl-mcp",
    Arguments = ["--ontology", "ontology", "--database", "sqlite", "--connection", "shop.db"],
};
await using McpClient scowl = await McpClient.CreateAsync(new StdioClientTransport(server));

bool isEveryRuleRight = true;
foreach (Rule rule in rules)
{
    bool isForbiddenAnswered = await IsAnsweredAsync(rule.Forbidden);
    bool isInsteadAnswered = await IsAnsweredAsync(rule.Instead);
    isEveryRuleRight &= !isForbiddenAnswered && isInsteadAnswered;
    Console.WriteLine($"{rule.Name}: {ToWord(isForbiddenAnswered)}, instead: {ToWord(isInsteadAnswered)}");
}

return isEveryRuleRight ? 0 : 1;

static string ToWord(bool isAnswered) => isAnswered ? "answered" : "refused";

async Task<bool> IsAnsweredAsync(string question)
{
    string query = $"PREFIX ex: <http://example.com/shop/> {question}";
    CallToolResult result = await scowl.CallToolAsync("ask", new Dictionary<string, object?> { ["query"] = query });
    return result.IsError != true;
}

record Rule(string Name, string Forbidden, string Instead);
