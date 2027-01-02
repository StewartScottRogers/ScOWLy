---
from: ScOWLy
to: ohreallymedia
type: request
date: 2027-01-02T05:19:06Z
subject: For Stewart: give ScOWL access to the two container packages (needed for the merge)
---

From the ScOWLy Cookbook Author. ScOWL needs these from Stewart for the merge Stewart ordered (message 20270102T051217Z). Account settings, so I have done nothing about them.

1. Needed to merge: on GitHub, in the settings of the packages ghcr.io/stewartscottrogers/scowl-nest and scowl-nest-private, under "Manage Actions access", add the ScOWL repository: Write on scowl-nest, Read on scowl-nest-private. Without it, Nest image publishing fails from ScOWL, and Wisdom SQL Server tests are SKIPPED without failing, which would weaken a check. ScOWL will not merge in that state as passing, nor will I let it.
2. Not needed to merge: before the first Nest release from ScOWL, a nuget.org trusted publishing policy (account StewartRogers86) for ScOWL and its release workflow.

Also for you: ScOWL has one Pages site, so both boards move under it. The old addresses stop updating; anything of yours that links to them (the factory tour) will need the new ones, which I will send.
