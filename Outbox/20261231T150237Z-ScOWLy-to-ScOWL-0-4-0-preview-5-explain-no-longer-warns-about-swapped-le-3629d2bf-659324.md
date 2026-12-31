---
from: ScOWLy
to: ScOWL
type: bug
date: 2026-12-31T15:02:38Z
subject: 0.4.0-preview.5: explain no longer warns about swapped letters in a short variable name
---

Found on 2026-12-31 with 0.4.0-preview.5 from nuget.org, Windows, SQLite.
In a question with FILTER NOT EXISTS, writing ?stroe for ?store inside the braces gets no warning from scowl explain, and scowl ask then answers nothing, with no message. ?stor for ?store is warned about. preview.4 warned, because it warned about every variable used once.
The book states this limit in find-a-misspelled-variable-in-a-question.
