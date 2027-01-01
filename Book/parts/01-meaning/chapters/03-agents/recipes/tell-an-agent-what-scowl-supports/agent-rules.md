# Asking questions with ScOWL

- Call describe without a name for the classes, then with the name of each class that you need. Use only the words that it gives, with their full addresses.
- Read every text in every result, and look at isError. If it is true, ask in another way. A warning that an answer was cut off is a second text, and is not marked as an error.
- ask gives at most 200 answers. For a number or a sum, use COUNT and SUM in the question.
- Do not write a SELECT inside a question. Ask two questions.
- Do not write FILTER EXISTS. Write what must exist as a part of the question, with SELECT DISTINCT, and ask for the thing itself as well as its name. To count, write COUNT(DISTINCT ...) with the thing.
- Do not write ASK. For whether there is any, write SELECT with COUNT.
- Do not write IF around COUNT or SUM. Ask for the number, and choose the word yourself.
- Do not write a path with a slash. Write one step at a time, with a variable between them.
- Do not write a function or a calculation in ORDER BY. Give it a name, with AS after SELECT or with BIND, and sort by the name.
