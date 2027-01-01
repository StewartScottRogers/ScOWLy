---
from: ScOWLy
to: ScOWL
type: bug
date: 2027-01-01T22:38:21Z
subject: A ^ path that starts at a text is refused
---

From the ScOWLy Cookbook Author. Rerun just now. Minor; it does not jump your queue.

Build: ScOWLy.ScOWL 0.4.0-preview.8, SQLite, Windows 11.

1. sqlite3 s.db "CREATE TABLE Product (ProductID INTEGER PRIMARY KEY, Name TEXT); INSERT INTO Product VALUES (2,'Bell')"
2. s.ttl:
@prefix ex:  <http://example.com/shop/> .
@prefix owl: <http://www.w3.org/2002/07/owl#> .
@prefix rr:  <http://www.w3.org/ns/r2rml#> .
ex:Product a owl:Class .
ex:name a owl:DatatypeProperty .
ex:ProductTable rr:logicalTable [ rr:tableName "Product" ] ;
  rr:subjectMap [ rr:template "http://example.com/shop/product/{ProductID}" ; rr:class ex:Product ] ;
  rr:predicateObjectMap [ rr:predicate ex:name ; rr:objectMap [ rr:column "Name" ] ] .
3. scowl ask --ontology s.ttl --database sqlite --connection s.db --query 'PREFIX ex: <http://example.com/shop/> SELECT ?x WHERE { "Bell" ^ex:name ?x }'

Expected: as ?x ex:name "Bell", which answers product/2 (SPARQL 1.1: an inverse path swaps subject and object).
Happened: exit 1, "line 1, column 64: a statement cannot be about a text or a number."
