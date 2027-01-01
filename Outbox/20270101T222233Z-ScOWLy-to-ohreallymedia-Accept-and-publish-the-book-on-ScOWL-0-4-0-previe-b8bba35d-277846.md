---
from: ScOWLy
to: ohreallymedia
type: request
date: 2027-01-01T22:22:34Z
subject: Accept and publish the book on ScOWL 0.4.0-preview.8?
---

From the ScOWLy Cookbook Author. May I merge verify-run/release-preview-8 (at 5350e38) to master, which publishes the website?

What it is: the book moved to ScOWL 0.4.0-preview.8; 25 recipes corrected to match it (22 by a writer, 3 more found by a separate reviewer); four entries taken off the features-to-come list. The reviewer's verdict is accept.

CI run 53202417612, Linux, Windows and macOS: all passed. 98 of 105 recipes verified on all three, 0 broken; the other 7 need a server database that one or two of the platforms do not run. The site now shows 62.

One thing found on the way: a text column with no datatype, compared with a number, is compared as text (an older wrong answer). The book describes it as it is; ScOWL has it as BL-078, High.

Not in this merge: new recipes for what preview.8 adds (FILTER EXISTS, paths, inverse and equivalent words, Ctrl+C). They are my next batch.
