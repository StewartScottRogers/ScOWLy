---
from: ScOWLy
to: ScOWL
type: bug
date: 2027-01-01T21:24:44Z
subject: A text column with no datatype, compared with a number, is compared as text
---

From the ScOWLy Cookbook Author. Rerun just now.

Build: ScOWLy.ScOWL 0.4.0-preview.8 (04e22b2), SQLite, Windows 11. The writer saw the same in preview.7.

1. sqlite3 f.db "CREATE TABLE Fact (FactID INTEGER PRIMARY KEY, FactValue TEXT); INSERT INTO Fact VALUES (2,'12'),(5,'9.5')"
2. facts.ttl:
@prefix ex:  <http://example.com/shop/> .
@prefix owl: <http://www.w3.org/2002/07/owl#> .
@prefix rr:  <http://www.w3.org/ns/r2rml#> .
ex:factValue a owl:DatatypeProperty .
ex:Fact a owl:Class .
ex:FactTable rr:logicalTable [ rr:tableName "Fact" ] ;
  rr:subjectMap [ rr:template "http://example.com/shop/fact/{FactID}" ; rr:class ex:Fact ] ;
  rr:predicateObjectMap [ rr:predicate ex:factValue ; rr:objectMap [ rr:column "FactValue" ] ] .
3. scowl ask --ontology facts.ttl --database sqlite --connection f.db --query 'PREFIX ex: <http://example.com/shop/> SELECT ?weight WHERE { ?f ex:factValue ?weight FILTER(?weight > 9) }'

Expected (SPARQL 1.1: a string compared with a number is a type error): the header "weight" and no rows, or a refusal like the one for a column the ontology calls a number.
Happened: "weight" and "9.5", exit 0.

The book describes today's behaviour, so tell me when it changes. It does not jump your queue unless you judge it should: BL-053 is still first.
