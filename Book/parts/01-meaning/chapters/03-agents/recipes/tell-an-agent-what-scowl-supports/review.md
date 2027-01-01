<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: tell-an-agent-what-scowl-supports

## Re-check of the Book Quality Editor's findings

Verdict: accept

By ScOWLy Reviewer, which did not write the change, 2027-01-01, on the uncommitted files in the working tree after commit d82d046, against ScOWL 0.4.0-preview.7 on Windows with SQLite: all cases pass, and lint has no findings. Finding 1 below is fixed: the comment in `try-rules.cs` now leaves out the rule about a `SELECT` inside a question.

One finding on the book-wide changes, outside this recipe: in `Book/build/machine.py`, `{status}.` writes two full stops into `llms.txt`, because the sentence in `status` already ends with one. To satisfy: `{status} The program is`.

Not tried: an AI model, Linux, macOS. The site was not built.

## The Book Quality Editor's findings

Verdict: send back, for finding 1. The rest is right.

By ScOWLy Reviewer, which did not write the change, 2027-01-01, at commit d82d046, against ScOWL 0.4.0-preview.7 on Windows with SQLite: all cases pass, and lint has no findings.

1. Minor, item 4: the editor's finding 2 is fixed in the Discussion but not in `try-rules.cs`, whose first comment still says it "Sends two questions for each rule about a form". To satisfy: "for each rule about a form, except the one about a `SELECT` inside a question".

Checked and right: the rule in `agent-rules.md` and its copy in `recipe.yml` agree. The question of the case `cut-off` was sent by hand with each text block printed apart: `isError` is false, and the warning is the second block.

Things to know, and no findings: `call.cs` joins the text blocks, so the case `cut-off` would also pass if the warning were inside the first text. That it is a second text was seen by hand only.

Not tried: an AI model, Linux, macOS.

## Move to ScOWL 0.4.0-preview.7

Verdict: accept

By ScOWLy Reviewer, which did not write the change, 2027-01-01, on the working tree, against ScOWL 0.4.0-preview.7 on Windows with SQLite: all cases pass, and lint has no findings. The program now reads every text block of a result, since warnings come in a second one.

Not tried: Linux, macOS. The programs were read for platform differences and none was found.

## Second review

Verdict: send back, for finding 6. The rest is right. The writer has since changed the rule and its pair, and added the case, in the words that the finding proposes. With that, accept.

By the same separate agent, which did not write the recipe, 2026-12-29, on the changed, uncommitted files in the working tree after commit e2c92f3, against `scowl` 0.4.0-preview.1 on Windows, with SQLite: all cases pass, the new ones included, and lint has no findings. No paragraph has more than 60 words. `run.sh` gave the expected lines in a new folder. The rules were read as an agent would, and other questions that follow them were tried with `scowl ask`. No AI model was asked.

Outcome of the first review: all five findings are fixed. One new finding, on a rule whose words the first review proposed:

6. Moderate, items 1, 5: the rule for `FILTER EXISTS` leads to a wrong number. It says "with SELECT DISTINCT", and that does not repair a count. For how many stores ordered, an agent that follows it writes `COUNT(?store)` with `?order ex:placedBy ?store` as a part of the question. On the data of the recipe the answer is 3, with no error, and two stores ordered. `SELECT DISTINCT` before the count changes nothing. `COUNT(DISTINCT ?store)` gives 2. Two stores with one name also become one line, if only `?name` is asked for. To satisfy, change the rule to: "Do not write FILTER EXISTS. Write what must exist as a part of the question, with SELECT DISTINCT, and ask for the thing itself as well as its name. To count, write COUNT(DISTINCT ...) with the thing." Put `?store` in the second question of that pair, and add a case: `SELECT (COUNT(DISTINCT ?store) AS ?stores) WHERE { ?order ex:placedBy ?store }` gives 2.

Checked and right:

- The first rule, followed to the letter: `describe` gives `Order` and `Store`, and each of them then gives its properties with their full addresses.
- The rules for `IF`, `COALESCE`, a path and `ORDER BY` lead to a question that is answered, and all nine pairs come out as printed.

Things to know, and no findings: with `DISTINCT`, a name made with `BIND` can sort the answers only if it is in them. The message says so clearly.

Not tried: an AI model, Linux, macOS, PostgreSQL and SQL Server.

## First review

Verdict: send back, for findings 1 to 3. The six pairs of the program are right.

By a separate agent, which did not write the recipe, 2026-12-29, on the uncommitted files in the working tree after commit e2c92f3, against `scowl` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. No paragraph has more than 60 words. The cited links open. The run scripts were not generated yet. `try-rules.cs` and `call.cs` were also run by hand, against `scowl-mcp` 0.4.0-preview.1. The other forms were tried with `scowl ask`, with the ontology and the database of the recipe. No AI model was asked.

1. Fixed. Serious, items 1, 5: forms that a model is very likely to write are missing from the list, and for the first two the message does not help. "For the rest there is the message, which names the word and its place" is untrue for them. All were refused:
   - `{ SELECT ... }` inside a question: "expected an IRI or a prefixed name, but found 'S'". The Discussion knows that it is refused, and the rules do not tell the agent.
   - `ORDER BY DESC(COUNT(?o))`: "expected a variable such as '?name', but found 'C'". This is the usual way to ask for the most. `ORDER BY DESC(?c)`, the name after `AS`, is answered.
   - `FILTER EXISTS`, `COALESCE`, `ROUND`, `YEAR`, and a variable as the property. These messages do name the form.

   To satisfy, add these rules, with a pair in the program for all but the first:
   - "Do not write a SELECT inside a question. Ask two questions."
   - "Do not write FILTER EXISTS. Write what must exist as a part of the question, with SELECT DISTINCT."
   - "Do not write COALESCE. Write OPTIONAL, and read an empty place as missing."

   Replace the last rule with: "Do not write a function or a calculation in ORDER BY. Give it a name, with AS after SELECT or with BIND, and sort by the name." Give it a second pair, with `COUNT`. Replace the sentence on the message with: "For the rest there is the message. It gives the place, and often the word."
2. Fixed. Moderate, items 1, 5: the first rule leads nowhere with this ontology. "Call describe first, and use only the words that it gives" fails here: `describe` gives `Order` and `Store`, and `describe Order` gives no property, so `placedBy`, `total` and `name` are never named. Tried with an ontology file that has `rdfs:domain ex:Order` for `placedBy` and `total`: `describe Order` then lists both, with their addresses. To satisfy, change the rule to: "Call describe without a name for the classes, then with the name of each class that you need. Use only the words that it gives, with their full addresses." Add `ontology/meaning.ttl` with `rdfs:domain` for each property, a case with `describe Order`, and the sentence: "`describe` lists the properties of a class only if the ontology has `rdfs:domain` for them."
3. Fixed. Moderate, item 1: the rule for `IF` is not enough by itself. "For a word for a group, write UNION with BIND" does not say that each part needs its own condition. Followed without one, each order is in the answer twice, as large and as small, with no error. To satisfy: "Do not write IF. To give each thing a word, such as large or small, write one part for each word, with its own FILTER and BIND, and put UNION between the parts. No two parts may fit the same thing."
4. Fixed. Minor, items 5, 6: the program does not read `agent-rules.md`, and its first comment says "for each rule" although it has six of the nine. A changed rule is not tested. "`refused, instead: answered` means that the rule is right" says more than the test does: any error counts as refused, a spelling mistake too. To satisfy: "The program does not read `agent-rules.md`. When you change a rule, change its two questions as well." Then: "`refused, instead: answered` means that ScOWL refuses the one and takes the other." In the Solution, write "test the forms in it with a program", and in the comment, "for each rule about a form".
5. Fixed. Minor, item 4: "It ends with exit code 1 if a rule is wrong" has no case. It is right: with an allowed question in place of the one with `MINUS`, the program printed `MINUS: answered, instead: answered` and ended with 1. To satisfy, add a case, or say that it was tried by hand.

Checked and right:

- The two questions of each of the six pairs mean the same on this data. `MINUS` and `FILTER NOT EXISTS` share `?store`, and the two sizes meet at 100 without a gap.
- `IN` works with addresses as well as with texts, and `COUNT` gives 0 where `ASK` would say no.
- The messages for `MINUS`, `VALUES`, `ASK` and `IF` name the word and its place.
- Without a database, every line is `refused, instead: refused`, and the exit code is 1.
- These need no rule, because they are answered: `NOT IN`, `REGEX` with "i", `COUNT(*)`, `HAVING (COUNT(?o) > 1)`, `SELECT *` and `!BOUND`.
- The C# reads well: guard clauses are not needed, nesting is one level, and the booleans are questions.
- The linked recipes have what is said of them.

Not tried: an AI model, Linux, macOS, PostgreSQL and SQL Server.

## Move to ScOWL 0.4.0-preview.8

Verdict: accept, with minor findings, fixed by the reviewer

By the ScOWLy Reviewer, which did not write the change, 2027-01-01, against ScOWL 0.4.0-preview.8 on Windows, with SQLite: all cases pass. Linux and macOS were not tried.

1. Minor, item 4, fixed: paths with `^` and `|` were said to be answered, with no case. The case `exists-and-paths` now asks for `/`, `^` and `|`.
2. Minor, item 13, fixed: nothing pointed to a recipe on paths. <<ask-about-a-table-that-points-to-itself>> is added.
