# Asking questions with ScOWL

- Call describe without a name for the classes, then with the name of each class that you need. Use only the words that it gives, with their full addresses.
- Look at isError in every result. If it is true, read the message and ask in another way.
- ask gives at most 200 answers. For a number or a sum, use COUNT and SUM in the question.
- Do not write a SELECT inside a question. Ask two questions.
- Do not write MINUS. For things that lack something, write FILTER NOT EXISTS.
- Do not write FILTER EXISTS. Write what must exist as a part of the question, with SELECT DISTINCT, and ask for the thing itself as well as its name. To count, write COUNT(DISTINCT ...) with the thing.
- Do not write VALUES. For a few things that are named, write FILTER with IN.
- Do not write ASK. For whether there is any, write SELECT with COUNT.
- Do not write IF. To give each thing a word, such as large or small, write one part for each word, with its own FILTER and BIND, and put UNION between the parts. No two parts may fit the same thing.
- Do not write COALESCE. Write OPTIONAL, and read an empty place as missing.
- Do not write a path with a slash. Write one step at a time, with a variable between them.
- Do not write a function or a calculation in ORDER BY. Give it a name, with AS after SELECT or with BIND, and sort by the name.
