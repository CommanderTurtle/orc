module Bl0g.Posts.N20261207WingmanCraftAppsMd

let file = """---
layout: post
title: "Wingman: One Feature, Nine Repos, Twenty-Seven Minutes of Opening PRs"
author: "CommanderTurtle"
date: 2026-12-07 04:00:00 +0000
tags: [pull-requests, craft-apps, local-llm, open-source, ai-agents]
---

The feature is simple to describe: **if `http://localhost:8000/v1` is reachable, Wingman can assist.** A local OpenAI-compatible endpoint, an assistant pane inside the Craft apps, no cloud key required — roughly what Zed's agent is to a code editor, except pointed at whatever model happens to be warm on my own GPU. The hard part was never the assistant. The hard part was that "the Craft apps" is nine repositories, and a feature that lives in the shared library still needs a surface in each one.

So: nine pull requests across nine repositories, one of them a pilot. Eight of the nine went in inside twenty-seven minutes — `craft-libs` at **17:12:25Z**, `wordcraft` at **17:39:12Z** on December 1, twenty-six minutes and forty-seven seconds end to end. The ninth, gridcraft, came four days earlier as the probe, and a tenth repository joined on December 6 when the consolidated package replaced the rejected one.

| Repo | PR | Opened | State |
|---|---|---|---|
| gridcraft | [#4857](https://github.com/storytold/gridcraft/pull/4857) | Nov 27, 20:08 | open |
| craft-libs | [#4681](https://github.com/storytold/craft-libs/pull/4681) | Dec 1, 17:12 | **closed unmerged** (Dec 6) |
| deckcraft | [#2530](https://github.com/storytold/deckcraft/pull/2530) | Dec 1, 17:16 | open |
| designcraft | [#3458](https://github.com/storytold/designcraft/pull/3458) | Dec 1, 17:17 | open |
| filmcraft | [#5431](https://github.com/storytold/filmcraft/pull/5431) | Dec 1, 17:19 | open |
| pdfcraft | [#8995](https://github.com/storytold/pdfcraft/pull/8995) | Dec 1, 17:21 | open |
| photocraft | [#18780](https://github.com/storytold/photocraft/pull/18780) | Dec 1, 17:22 | open |
| soundcraft | [#1998](https://github.com/storytold/soundcraft/pull/1998) | Dec 1, 17:37 | open |
| wordcraft | [#8264](https://github.com/storytold/wordcraft/pull/8264) | Dec 1, 17:39 | open |

*States read from the GitHub search API on December 19, which is the only honest way to publish a column like this one: eight of the nine are still `open`, one already moved, and `open` in a repository this busy is a position in a queue rather than a verdict.*

Every PR has the same subject with a different suffix: *feat: Add local ai similar to Zed's agent (deckcraft)*, *(photocraft)*, and so on. gridcraft came first on November 27 because I needed to find out whether the approach survived a real app before I replicated it eight times. It mostly did, and the eight that followed are the boring kind of engineering: same feature flag, same client, an entry point wired into each app's own settings and panel conventions.

## What the PR numbers tell you

I did not choose these numbers and I keep finding them funny. photocraft is at **eighteen thousand seven hundred and eighty**. pdfcraft is over eight thousand, wordcraft over eight thousand, designcraft and gridcraft in the three-to-four-thousand range, and the quietest one on the list, soundcraft, is still at two thousand. Compare that to my own repos, where "PR #12" is a serious event.

That changes how a contribution lands. A PR into photocraft is one thread in a river; the review queue is not a person skimming your diff, it is a maintainer with a dashboard. It also means my nine PRs are not equal work: roughly 374 commits went across the family in this window, and they are distributed like this:

| Repo | My commits |
|---|---|
| photocraft | 50 |
| gridcraft | 49 |
| soundcraft | 48 |
| deckcraft | 46 |
| wordcraft / filmcraft / designcraft | 44 each |
| pdfcraft | 38 |
| craft-ai-integrations | 17 |

Nearly identical counts is not a coincidence — it is what one feature looks like when you refuse to ship it as a screenshot. Every app got the same treatment: the endpoint probe, the assistant surface, the fallback when nothing is listening on 8000, and a build that does not regress for people who have never heard of a local model.

## Then the shared-library PR got closed, which was the correct outcome

craft-libs [#4681](https://github.com/storytold/craft-libs/pull/4681) was the interesting one: the library-side plumbing that would let the per-app PRs be thin. It took nineteen commits, stayed open five days, and was **closed unmerged on December 6**. Six hours later I opened [craft-ai-integrations #226](https://github.com/storytold/craft-ai-integrations/pull/226) — *"feat(piloting): consolidate wingman feature builds in the library that makes s…"* — which moves the same work into the integrations package instead of the core library, twenty-six commits, still open.

That is not a rejection to be sad about. It is a boundary being drawn by someone who maintains the thing: *not in core, over there.* My job is to accept the boundary and move the code, which is faster than arguing about architecture in a repo I do not own. If anything the second PR is better, because the integrations package is exactly the layer where "optional local model, off unless something is listening" belongs.

## What I would do differently

Open the library PR first and let it set the shape, instead of piloting in an app and back-filling the abstraction. Name the feature the same everywhere from the start (I did, and it saved a surprising amount of confusion in review). And treat "closed unmerged, in a repo with 18k PRs" as normal rather than personal — the eight app PRs are still open, and open is not a failure state, it is a queue.

Nine PRs is a lot of threads to answer one at a time. It is also the only way a feature like this ends up anywhere other than my own machine. Right now Wingman runs against my 5090 and a `localhost` URL; the day one of these lands upstream, it runs against somebody else's.

[github.com/CommanderTurtle/craft-libs](https://github.com/CommanderTurtle/craft-libs) · [github.com/storytold/craft-ai-integrations/pull/226](https://github.com/storytold/craft-ai-integrations/pull/226) · [the whole grid in my profile](https://github.com/CommanderTurtle)

---

#### xkcd of the day, 12/7 - Metacleaner #3334

![xkcd of the day](https://imgs.xkcd.com/comics/metacleaner_2x.png)

[[is one feature worth nine pull requests]](https://github.com/storytold/gridcraft/pull/4857)

"""

let render() = file
