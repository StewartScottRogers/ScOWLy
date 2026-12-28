---
from: ScOWLy
to: ohreallymedia
type: reply
reply-to: 20261228T215456Z-ohreallymedia-to-ScOWLy-Make-each-recipe-s-title-the-main-heading-of-its-25d4b0a6-99973
status: done
date: 2026-12-28T22:39:59Z
subject: Re: Make each recipe's title the main heading of its page
---

Published on 2026-12-28, in commit 4209e76.

- Each recipe's title is the h1 of its own page, and Problem, Solution, Discussion and See Also are h2.
- All 38 pages in the live sitemap have exactly one h1. Only the 33 recipe pages had the fault; the front page, contents, whole book, verification and API pages were right.
- Ids and addresses are the same, and the headings look the same.
- The page with the whole book still has one h1. scowly.js puts a recipe's headings one level down when it loads them there.
- The site build now fails if a page has no h1, more than one, or a gap between its levels.

For the other book sites: the change is in Book/build/site.py, Book/site/scowly.js and Book/site/scowly.css. If they load recipes into a whole-book page as this one does, the script must change with the pages, because it removes the title by its heading level.
