<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: keep-a-column-from-an-agent

## Move to ScOWL 0.4.0-preview.7

Verdict: accept

By ScOWLy Reviewer, which did not write the change, 2027-01-01, on the working tree, against ScOWL 0.4.0-preview.7 on Windows with SQLite: all cases pass, and lint has no findings. The program now reads every text block of a result, since warnings come in a second one.

Not tried: Linux, macOS. The programs were read for platform differences and none was found.

## Third review

Verdict: accept, with a minor finding fixed by the reviewer.

By a separate agent, 2026-12-31, on commit fa2d3dd, against `scowl-mcp` 0.4.0-preview.4 on Windows, with SQLite: all cases pass, and lint has no findings.

6. Fixed. Items 4, 5: "`coverage` names every column that no file links" and "`draft` writes links to every column of the database" were wrong both ways. `coverage` only counts the columns of a table with no link. `draft` leaves out a table without a primary key, and does write the columns of tables that no file mentions. Three cases added, and the Discussion now says this.

Read in the source at ScOWL ab1a06a: `scowl-mcp` has no option to turn a tool off.

## Second review

Verdict: send back, for one minor finding. With that sentence changed, accept. The writer has since changed it, in the words that finding 5 proposes, and the case `other-name` too; all cases pass.

By the same separate agent, which did not write the recipe, 2026-12-29, on the uncommitted changes after commit c2556ac, against `scowl-mcp` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, the new ones included, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words.

Outcome of the first review: all four findings are fixed. One new finding:

5. Minor, item 5: "search the files for the name of the column, `CreditLimit`" can miss a link, because SQLite does not tell capitals from small letters in the names of columns. Tried: a file with `rr:column "creditlimit"`. A search for `CreditLimit` that tells capitals apart finds nothing, and `ask` gives 500, 9000 and 100. To satisfy: "search the files for the name of the column, `CreditLimit`, in capitals or small letters." Add a case, or write the column of the case `other-name` as `creditlimit`.

Checked and right:

- The order of the answers: with an index on the column, customers 3, 1, 2, from the lowest limit to the highest. "Can" is the right word: with an index on `CreditLimit, Name` they come as 1, 2, 3.
- The copy: made with `CREATE TABLE ... AS SELECT CustomerID, Name FROM Customer`, and linked in place of the table, it gives 1, 2, 3 with either index.
- "No question that we tried gives the value" says what was tried, and no more. The paragraph on the order says that the limits themselves do not show, so it does not alarm without cause.
- The folder inside the folder, and the question for `creditLimit` that is still refused, have cases. That the files are read again for each question was tried by hand in the first review.

Not tried: Linux, macOS, PostgreSQL, SQL Server, an AI model, and measuring how long questions take.

## First review

Verdict: send back, for findings 1 and 2; the rest is minor.

By a separate agent, which did not write the recipe, 2026-12-29, at commit c2556ac, against `scowl-mcp` 0.4.0-preview.1 on Windows, with SQLite 3.55.0: all cases pass, and lint has no findings. `run.sh`, and `run.ps1` in Windows PowerShell 5.1 and in PowerShell 7, gave the expected answers in new folders, and again in the same folders. No paragraph has more than 60 words. The cited links open. The title fits the key.

No question gave the value of the column, or showed that it exists. One gave the order of the values: finding 1.

1. Fixed. Moderate, items 4, 5: "the `ask` tool cannot reach it" and "There is no way round that in the question" are too strong. The order of the answers can show who has the lowest limit and who the highest. Tried with five customers, limits 500, 9000, 100, 7000 and 300, and `CREATE INDEX i ON Customer(CreditLimit)`. The question `SELECT ?c WHERE { ?c a <http://example.com/shop/Customer> }`, with the ontology files of the recipe, gives customers 3, 5, 1, 4, 2: from the lowest limit to the highest. The names come with a second question, by address.

   SQLite reads the index because it is smaller than the table (`SCAN t USING COVERING INDEX i`), and `ask` promises no order without `ORDER BY`. A view without the column does not help: same order. The table of the recipe has no index, and there nothing shows.

   To satisfy, replace the first sentence of that paragraph with "No question that we tried gives the value.", and "cannot reach it" with "has no name for it". Add a paragraph: "The order of the answers can tell something. If the database has an index on the column, a question without `ORDER BY` can list the customers from the lowest limit to the highest, without the limits. If that matters, give the server a copy of the table without the column." Add a case with the index. Tried: with a copy, made in the order of `CustomerID`, the customers come as 1 to 5.
2. Fixed. Moderate, items 1, 5: "After each change, ask for the column yourself, as the program does" gives false comfort. The program asks for `ex:creditLimit`, a name that the reader made up. Tried: one more file links `CreditLimit` as `ex:mayOwe`. `creditLimit` is still refused, `describe CreditLimit` says that the files say nothing about it, `describe Customer` does not list `mayOwe`, and `ask` for `ex:mayOwe` gives 500 and 9000. A link that has the column in an `rr:template` shows it too: `http://example.com/shop/group/500`.

   To satisfy: "After each change, search the files for the name of the column, `CreditLimit`, in links and in templates. Asking for it is not enough: a file can link it under another name." Add a case that links it under another name. Say as well that a view or another table can hold the same value under another column name.
3. Fixed. Minor, item 5: "It reads the whole folder" leaves out the folders inside it. Tried: a file in `sub/` counts. The files are also read again for each question: a file added while the server ran showed the values at once. So an agent that can only write files can open the door itself. To satisfy: "It reads the whole folder, with the folders in it, again for each question", and in the paragraph on other doors "run commands, or read or write files".
4. Fixed. Minor, item 4: the login that may not read the column has no case, and was not tried. To satisfy, add "That was not tried here", as <<use-a-database-view-where-an-ontology-file-stops>> does.

Tried, to get the value, the name or the existence of the column, about 70 calls through the MCP server:

- `describe` with no name, and with `CreditLimit`, `creditLimit`, `credit`, `limit`, `CustomerID`, `Customer.CreditLimit`, the full address, `*`, `%`, an empty text, `sqlite_master`, quoted names, and options such as `--ontology` and `--ontology=shop.sql`. No option gets through as an option that works.
- `ask` for `creditLimit`, `CreditLimit` and `zzz`: the same message for each, so it does not tell a real column from one that does not exist.
- `CreditLimit` as a bare word and as a variable, in `SELECT`, `FILTER`, `ORDER BY`, `SUM` and `AS`. A new name `?CreditLimit` holds only what the question gives it.
- SQL in texts and in addresses, with single and double quotes, escapes, `--`, `;`, `UNION` and `LIMIT (SELECT ...)`. Texts are compared as texts. The source at that version sends each as a parameter.
- `{CreditLimit}` in an address, the class of a thing, the addresses of the links themselves, `OPTIONAL`, `UNION` and `FILTER NOT EXISTS` with the column, paths with `!`, `|`, `*` and `^`, `FROM`, `GRAPH`, `SERVICE`, `CONSTRUCT`, `DESCRIBE`, `ASK` and `PRAGMA`. All are refused, or find nothing.
- The server offers no resources, prompts or instructions, and its two tools say nothing about the table.

Checked and right:

- With the credit limit described and not linked, the agent learns the name and the comment, and no value.
- The two tools take `name` and `query` only.

Not tried: Linux, macOS, PostgreSQL, SQL Server, an AI model, and measuring how long questions take.
