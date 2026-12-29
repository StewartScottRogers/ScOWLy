// Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See Book/LICENSE-CODE.txt.
// Sends two questions for each rule about a form in agent-rules.md: one with what the rule forbids, and one with
// what it gives instead. Prints which of them ScOWL answers.
// Run it with: dotnet run try-rules.cs
#:package ModelContextProtocol.Core@2.4.0

using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

Rule[] rules =
[
    new("MINUS",
        """SELECT ?name WHERE { ?store ex:name ?name MINUS { ?order ex:placedBy ?store } }""",
        """SELECT ?name WHERE { ?store ex:name ?name FILTER NOT EXISTS { ?order ex:placedBy ?store } }"""),
    new("FILTER EXISTS",
        """SELECT ?name WHERE { ?store ex:name ?name FILTER EXISTS { ?order ex:placedBy ?store } }""",
        """SELECT DISTINCT ?store ?name WHERE { ?store ex:name ?name . ?order ex:placedBy ?store }"""),
    new("VALUES",
        """SELECT ?total WHERE { VALUES ?name { "Hill Bikes" "Lake Cycles" } ?store ex:name ?name . ?order ex:placedBy ?store ; ex:total ?total }""",
        """SELECT ?total WHERE { ?store ex:name ?name . ?order ex:placedBy ?store ; ex:total ?total FILTER(?name IN ("Hill Bikes", "Lake Cycles")) }"""),
    new("ASK",
        """ASK { ?order ex:total ?total FILTER(?total > 100) }""",
        """SELECT (COUNT(?order) AS ?orders) WHERE { ?order ex:total ?total FILTER(?total > 100) }"""),
    new("IF",
        """SELECT ?order ?size WHERE { ?order ex:total ?total BIND(IF(?total > 100, "large", "small") AS ?size) }""",
        """SELECT ?order ?size WHERE { { ?order ex:total ?total FILTER(?total > 100) BIND("large" AS ?size) } UNION { ?order ex:total ?total FILTER(?total <= 100) BIND("small" AS ?size) } }"""),
    new("COALESCE",
        """SELECT ?name (COALESCE(?total, 0) AS ?sum) WHERE { ?store ex:name ?name OPTIONAL { ?order ex:placedBy ?store ; ex:total ?total } }""",
        """SELECT ?name ?total WHERE { ?store ex:name ?name OPTIONAL { ?order ex:placedBy ?store ; ex:total ?total } }"""),
    new("a path",
        """SELECT ?name WHERE { ?order ex:placedBy/ex:name ?name }""",
        """SELECT ?name WHERE { ?order ex:placedBy ?store . ?store ex:name ?name }"""),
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
