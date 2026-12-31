# Review: find-what-one-flight-earned

Copyright (c) 2026 Stewart Rogers.

Verdict: `accept`, with minor findings the reviewer fixed.

Fixed:

1. "Three months of made-up flights and bookings": the bookings cover three months, but flights are scheduled from October 2025 to January 2026.
2. "Earned" and `?income` could be read as money received. The Discussion now says the sum is of trip prices, and the new case `no-payments` shows there is no table of payments or refunds (items 4 and 5).
3. "They link each word to a table or a view" covered all three ontology files; only `tables.ttl` links (item 4).
4. RDB and RDF were not spelled out (item 9).
5. Long Discussion paragraphs were split (item 14).

Checked against the image: flight `PG0218` of 1 October 2025 has status Arrived; its 257 trips are on 257 tickets, with 257 boarding passes and seats, and no price of zero. No trip in the data is on a cancelled flight. The sizes match `docker image ls`, and three starts took 3 to 5 seconds.

Open: `verified.yml` predates `no-payments`; run `build/verify.py` without `--no-write`.
