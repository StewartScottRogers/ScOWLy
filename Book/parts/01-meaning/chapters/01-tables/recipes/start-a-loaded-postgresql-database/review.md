# Review: start-a-loaded-postgresql-database

Verdict: accept, with minor findings fixed by the reviewer.

Checked against ScOWL at the pinned version, image `postgres-northwind-26d430efbc35`, Docker with Linux containers on Windows.
`verify.py` passed twice in a row and `lint.py` is clean.

1. Fixed: `docker rm -f` left the image's data volume behind on every run. Setup, the last case and the prose now use `docker rm -f -v`; checked by hand that no volume remains.
2. Fixed: "`reader` can only read" overstated it. The read-only default can be turned off; table rights still refuse, but temporary tables work. Cases added and prose reworded.
3. Fixed: `no-encryption` passed on any failure. It now requires "does not encrypt".
4. Fixed: nothing backed the loopback-only claim. Case `own-computer-only` added.
5. Noted: the second run of the Solution works. It was run on Linux containers only.
