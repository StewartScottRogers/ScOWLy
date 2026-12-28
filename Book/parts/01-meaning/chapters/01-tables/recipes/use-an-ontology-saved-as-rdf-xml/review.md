<!-- Copyright (c) 2026 Stewart Rogers. Prose CC BY-ND 4.0. -->
# Review: use-an-ontology-saved-as-rdf-xml

## Second review

Verdict: accept

By the same separate agent, which did not write the recipe, 2026-12-28, against ScOWL 0.2.0 (ae5851e) on Windows, with SQLite: 10 of 10 cases pass, and lint has no findings. The changed text and the new expected outputs are right, and no paragraph is over 60 words.

`run.sh`, twice in one folder, gave the printed answer.

One minor finding is open:

1. Minor, items 4, 5: "Many have a number sign before the last word" is a claim about other people's files, with no case and no source. To satisfy: "It can have a number sign before the last word." The case `other-address` shows that.

Not tried in this review: Linux, macOS, PostgreSQL, SQL Server.

Outcome of the first review: finding 1 is fixed, with the cases `xml-in-a-folder` and `folder-inside`. Finding 2 is fixed, with the case `other-address`.

## First review

Sent back.

By a separate agent, which did not write the recipe, 2026-12-28, against ScOWL 0.2.0 (ae5851e) on Windows, with SQLite: 7 of 7 cases pass, and lint has no findings. `run.sh`, twice in one folder, and `run.ps1` gave the printed answer. Each expected output was worked out from `shop.sql` and is right. No paragraph is over 60 words.

1. Major, items 1, 5: "`scowl` reads every file in the folder" is untrue, and "is refused" is true only for a file that is named itself. In a folder, a file with another ending is skipped with no message. With `company.xml` in the Solution's folder, `scowl describe Store --ontology ontology` ended with exit code 0 and "The ontology files give no description of it." The Solution tells the reader to use a folder, so this is what they would meet. To satisfy: "`scowl` reads every `.ttl`, `.rdf` and `.owl` file in the folder, and in the folders inside it, as one ontology." And: "The same text in a file that ends in `.xml` is refused if you name the file. In a folder it is skipped, and no message says so. Rename it to end in `.owl`." Add a case for the folder.
2. Medium, items 1, 8: a given file often has `#` in its names, and the page does not say how to find the right address for `tables.ttl`. With `xml:base="http://example.com/shop"` and `rdf:about="#Store"`, the Solution's question ended with exit code 1, and `scowl describe Store` listed two classes called Store. To satisfy, after the paragraph on `xml:base`: "To see the addresses in a file that you were given, run `scowl describe Store` on it, and copy the address between the angle brackets. If the whole folder shows `Store` twice, the two files do not use the same address." Add a case.

Tried by hand: a text file in the folder (skipped), a folder inside the folder (read), an ending in capitals (read), and an OWL/XML file beside the others (the whole question ends with exit code 1).

Not tried: Linux, macOS, PostgreSQL, SQL Server, and a real ontology from an editor such as Protégé.

After the verdict, the writer made the changes that the open findings ask for. Nothing else changed.
