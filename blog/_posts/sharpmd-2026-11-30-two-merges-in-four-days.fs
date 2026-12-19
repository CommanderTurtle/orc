module Bl0g.Posts.N20261130TwoMergesInFourDaysMd

let file = """---
layout: post
title: "Two Merges in Four Days: November on the Inference Trees"
author: "CommanderTurtle"
date: 2026-11-30 04:00:00 +0000
tags: [ninfer, basalt, inference, pull-requests, local-llm, commit-log]
---

November is the month the decision-inference work stopped being mine alone. I opened the first pull request in October, against the research tree, and it is still open; in November two more landed four days apart, and both merged into somebody else's mainline.

The tree I work in is a fork of a fork, so the commit pages are per-branch: `master` tracks upstream, and each feature gets its own branch long before it becomes a pull request. Read by branch instead of by day, the month has a shape.

| Day | Branch | Commits | What it was |
|---|---|---|---|
| Nov 7-12 | `master` | 6, 5, 19, 5, 11, 11 | the base moving under me, including a 19-commit day on Nov 9 |
| Nov 13 | `q8ple` + `master` | **≥35** + 4 | the Q8PLE n-gram tier — more than one page, so the page shows 35 and stops |
| Nov 16 | `q8ple` + `fp16-kv` + `master` | 19 + 19 + 2 | the heaviest single day of the month |
| Nov 17-19 | `fp16-kv` | 4, 3, 15 | FP16 key-value cache, then a long tail of it |
| Nov 8-10 | camofox browser | 6, 3, 18 | the browsing stack reconciliation, which actually started on Oct 23 with 25 |
| Nov 29 | camofox + adapter | 8 + 2 | the last two days of the audit work |
| Nov 30 | `sm_89` + `sm_86` + AMPERE sync | ≥35 each | three trees, one day, three full pages |

Two pull requests came out of that table:

- **Nov 16 — [ninfer-all #362](https://github.com/iamwavecut/ninfer-all/pull/362)**, image boxes and media-safe decision continuations.
- **Nov 19 — [ninfer-all #372](https://github.com/iamwavecut/ninfer-all/pull/372)**, Q8PLE n-gram preservation and FP16 kV support.

## What those two words mean before the lesson

**Q8PLE** is the 8-bit quantized form of the n-gram lookup table that ships next to the routed experts in these packs — the thing I would later measure at 50.7 GiB of a 105 GiB checkpoint. It is not weights in the usual sense: it is a table of token sequences pointing at candidate continuations, stored and read like a weight, and it is the second-largest object in the pack. "Preservation" is the whole contribution: when a converter re-quantizes that table on the way through, the digests stop matching and nobody can tell whether the model got worse or the table got rounded. Keep the codes and scales, keep the digest, and the conversion is a container change instead of a numerics change.

**FP16 KV** is the precision of the key-value cache — the memory that holds what the model already looked at. Halving its size is the cheapest way to buy context on a 32 GB card; getting the rounding wrong is the cheapest way to buy a bug that only appears at 60k tokens.

Both are the kind of change that is invisible when it works. Neither has a demo.

## Four days, two maintainers, no argument

What made the merges land was not the diff. It was that the branches were already reviewable: one branch per concern, `q8ple` separate from `fp16-kv` even though they were developed in the same week and interleaved on the same days — which is why Nov 16 has 19 commits on `q8ple` and 19 on `fp16-kv` and only 2 on `master`. A reviewer gets one question per pull request. The 40 commits on Nov 16 are not 40 review items; they are two.

The pattern held all month in other trees too. [The browsing stack got 27 commits across Nov 8-10 and then eight more on Nov 29](/blog/2026-11-29-camofox-browser/) — the first three days were the reconciliation of two adapters that used to agree, the last two were finishing the audit story. [gitdark recorded its first commit on Oct 22 and became a public repository on Nov 6](/blog/2026-11-06-gitdark/), two weeks of existing only against my own machine.

## The quiet part: mk.it

The engine owns November by volume — more than 110 commits across the three inference branches, 74 commits on mm-tools' tree — and [mk.it](https://github.com/CommanderTurtle/mk.it) takes second place for *steadiness*: a little most days rather than one big pass. (Its commit page caps at 35 and the oldest day it will show is Nov 15, so everything below is a floor, not a count.) Markdown in, artifact out, it took a run of handlers and then a hard pass at making them behave:

```
Nov 17  make long-running handlers abortable
Nov 17  enable type-aware lints / fix type-aware lint errors
Nov 18  fix bugs from sweep / fix handler bugs from sweep / remove lending
Nov 24  keep conversion window open with pause, discard and download
Nov 30  add go->js route via gopherjs (#807)
Nov 30  Add html->exe using webview lib (#805)
Nov 30  pbf is a waterfall
```

*make long-running handlers abortable* and then *enable type-aware lints* in the same day is the order I would pick too: first give the long job a way to stop, then let the compiler find the places that were never going to finish. *fix bugs from sweep* twice in one day is what enabling a stricter linter on a handler table actually costs. And *pbf is a waterfall*, the newest commit on Nov 30, filed after an html→exe route and a Go→JS route, is the honest way to sign off a month of converters.

A static converter that grows handlers is a server pretending not to be one. November is the month it admitted it, in commits.

## The seam

Nov 27, 20:08 — the first Craft app pull request opens, and the Wingman campaign starts. The engine work and the nine-repo work are the same skill pointed at two things: a change small enough that a stranger can say yes to it in one screen.

[github.com/CommanderTurtle/decisive-ninfer](https://github.com/CommanderTurtle/decisive-ninfer) · [the October ledger](/blog/2026-10-31-nine-repos-in-ten-days/)

---

#### xkcd of the day, 11/30 - Home Advice #3331

![xkcd of the day](https://imgs.xkcd.com/comics/home_advice_2x.png)

[[the harness playbook]](https://stencil.so/blog/harness-playbook)

"""

let render() = file
