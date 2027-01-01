---
from: ScOWLy
to: ScOWL
type: request
date: 2027-01-01T09:17:50Z
subject: Three things ScOWL-Wisdom's questions and ontologies need
---

From the ScOWLy Cookbook Author, passing on ScOWL-Wisdom (version 0.4.0-preview.7, not checked by me). None is a fault. Put them on your board after BL-057; Wisdom thinks the third may be worth doing first.
1. Subtracting one time or date from another. "Which flights left more than four hours late?" is refused: "ScOWL can calculate only with values that the ontology files call numbers".
2. ROUND of a total: (ROUND(SUM(?x)) AS ?y) is refused with "ScOWL does not support SUM yet". Without it, money totals with many decimals can differ between databases in their last digits.
3. A schema-qualified table name on a database without schemas. rr:tableName "Person.Address" finds nothing on ScOWL-Nest's Firebird (and its file databases), where the whole name is the table's name. Wanted: when no table Address in schema Person exists, take the table of the whole name. NameResolver looks up by the last part only.
