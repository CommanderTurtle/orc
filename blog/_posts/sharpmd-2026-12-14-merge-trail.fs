module Bl0g.Posts.N20261214MergeTrailMd

let file = """---
layout: post
title: "Ten Merges, Seventeen Upstreams, and the First One Was a File Manager"
author: "CommanderTurtle"
date: 2026-12-14 04:00:00 +0000
tags: [pull-requests, ninfer, basalt, omafile, omarchy, open-source, c++]
---

I opened **29 pull requests across 19 repositories** this quarter, **27 of them against the 17 I do not own**, and **10 of those got merged** — 12 in total, counting the two I merged into my own forks. Every number here comes off the GitHub search API as I write this on December 19: pull requests I created since October 1, split by whether the repository is mine, and "merged" meaning somebody else's mainline now carries my commit. The ratio is the least interesting thing in that table. What I keep is the first merge — the first time somebody else put my code into a mainline, ever — was not the C++ inference engine. It was a file-manager quality-of-life PR about network shares.

## What actually merged

| Upstream | PR | Opened | Merged | Turnaround |
|---|---|---|---|---|
| chr0nzz/omarchy-omafile | [#52](https://github.com/chr0nzz/omarchy-omafile/pull/52) — network share support: direct delete, instant listings, sensible terminals | Oct 24 | **Oct 25** | ~28 h |
| chr0nzz/omarchy-omafile | [#53](https://github.com/chr0nzz/omarchy-omafile/pull/53) — read file type from the name's trailing extension | Oct 26 | Oct 26 | ~14 h |
| chr0nzz/omarchy-omafile | [#54](https://github.com/chr0nzz/omarchy-omafile/pull/54) — folder merge and tab shortcuts | Oct 31 | Oct 31 | ~6 h |
| chr0nzz/omarchy-omafile | [#55](https://github.com/chr0nzz/omarchy-omafile/pull/55) — extra dialogs and symlink features | Nov 14 | Nov 15 | ~34 h |
| chr0nzz/omarchy-omafile | [#57](https://github.com/chr0nzz/omarchy-omafile/pull/57) — security tab, smart permissions | Nov 15 | Nov 15 | ~15 h |
| chr0nzz/omarchy-omafile | [#59](https://github.com/chr0nzz/omarchy-omafile/pull/59) — recent-history controls | Dec 3 | Dec 10 | 7 d |
| chr0nzz/omarchy-omafile | [#61](https://github.com/chr0nzz/omarchy-omafile/pull/61) — linkoder integration | Dec 3 | Dec 10 | 7 d |
| iamwavecut/ninfer-all | [#362](https://github.com/iamwavecut/ninfer-all/pull/362) — image boxes and media-safe decision continuations | Nov 16 | Nov 16 | **8 h** |
| iamwavecut/ninfer-all | [#372](https://github.com/iamwavecut/ninfer-all/pull/372) — Q8PLE n-gram preservation and FP16 KV | Nov 17 | Nov 19 | 30 h |
| iamwavecut/ninfer-all | [#652](https://github.com/iamwavecut/ninfer-all/pull/652) — accept compressed System One requests | Dec 6 | Dec 8 | 2 d |

Seven merges into [omafile](https://github.com/chr0nzz/omarchy-omafile), the Omarchy file manager I already maintained a fork of, and three into [ninfer-all](https://github.com/iamwavecut/ninfer-all), the engine whose decision path I had been building for a month. The file manager went first by about six weeks, and it went first because it was *small, obviously correct, and immediately usable by the maintainer*. #53 reads a file type from the extension instead of guessing. #54 adds a folder-merge prompt and tab shortcuts. Nobody has to be convinced of those.

#61 is my favourite of the set: it wires [linkoder](https://github.com/CommanderTurtle/linkoder) — the LnKr/MkIt API and CLI I only open-sourced in October — into the file manager's share path. Two of my repos, one PR, merged.

**There is an eighth closed pull request and it is not in that table.** [The upstream closed-PR list](https://github.com/chr0nzz/omarchy-omafile/pulls?q=is%3Apr+is%3Aclosed+author%3ACommanderTurtle) says eight, seven merged: [#60](https://github.com/chr0nzz/omarchy-omafile/pull/60), *add `7zip` as an optional package*, opened December 3 and **closed unmerged on December 10**, the same day its two siblings merged. I found that by reading the upstream list rather than my own fork, which matters more than it sounds: the fork's default branch had drifted by then, so the fork was no longer a truthful ledger of what I had contributed. When a fork's `main` diverges, the only honest record of the contribution is the pull-request list on the repository you do not control.

The reason eight PRs were cheap is mechanical and worth stealing. In the fork, **every add got its own branch** — `feat/nas-patch`, `feat/file-extension-sorting`, `feat/conflicts-and-tabs`, `feat/link-creation-`, `feat/security-tab-smart-perms`, `feat/recent-qol`, `feat/7zip`, `feat/linkoder` — one branch per question a maintainer can answer alone. That is also why the turnaround column looks like it does: a branch that is one concern can be reviewed in a train ride, and `~6 h` for #54 is what that buys.

The 7zip rejection is not a loss, it is a fork in the road. Two weeks before that PR, [mk.it](https://github.com/CommanderTurtle/mk.it) had taken *filter ffmpeg testing muxers and 7z executable formats* (Nov 15); two days after it, linkoder's Rust history opened with *Vendor 7-Zip 26.06 WASM; range the npm dependencies* (Dec 8). The file manager did not want another optional package, so the archive support went into the tooling I own instead — where nobody has to agree with me to ship it.

## The engine trail is slower, and it should be

[decisive-ninfer](https://github.com/CommanderTurtle/decisive-ninfer) was created **October 9** and I opened [Neroued/ninfer #387](https://github.com/Neroued/ninfer/pull/387) the same evening: *feat(jev): parallel-decision making through /v1/decision &amp; /v1/systemone.* It is **still open**. That is the original upstream, the research tree, and a PR that changes a serving surface is a hard thing to land there. That is the correct amount of caution about arithmetic in somebody else's engine.

[decisive-basalt](https://github.com/CommanderTurtle/decisive-basalt) followed on **November 1** with [jesdga95/basalt #206](https://github.com/jesdga95/basalt/pull/206), *Simulate Jev with local inference*. Eight commits, reviewed, **closed unmerged on November 8**. Fine. Basalt's own `CONTRIBUTING` says a change that does not win does not get merged, and a server-side decision surface on a Blackwell-only fast path is exactly the kind of thing that has to prove itself before it goes in. The work did not disappear — it lives in the branch trees (below) and it shipped three times over in ninfer-all instead.

Those ninfer-all merges are the ones I learned the most from, because I tried to make them easy to accept and said so in the PR body. For #372 I split the payload deliberately:

> I've kept the Basalt checkpoint/config conversion work in separate follow-up commits in case solely the n-gram stands on its own as a fairly small addition. The n-grams are particularly beneficial for the sake of perplexity in Flash-Next, but, the fp16 kv path is a documented gain for solely this architecture.

So #372 landed as three reviewable units: *preserve Q8PLE table rows* (keeping the original signed codes and FP16 scales, recording the stored table's SHA-256 in the artifact), *preserve Basalt packs and launch configs*, and *add native FP16 KV for Flash-Next* — that last one keeping K/V projections and key normalisation in FP32 until a single native half store, covering sparse attention, MTP and streamed caches, with independent numerical fixtures and **BF16 left as the default**. A reviewer who wants two of the three can take two of the three. That is how a 30-hour merge happens instead of a closed one.

## The playground came first, and it is the part with the games

Before any of that I shipped [jevinfer](https://github.com/CommanderTurtle/jevinfer) on **October 12**: a static Jev playground pointed at a configurable NInfer endpoint served with `--jev --cors`, on loopback, dark UI, no CDN, no account, no proxy, no telemetry. Ordinary HTML, CSS and ES modules, no build step.

It is not a toy client, it is a benchmark harness wearing a toy's clothes. **SystemOne** exposes the full probability distribution, **Decision** returns selected scores, and the app labels them accordingly rather than pretending they are the same thing — and it caches nothing, so every run is new inference. The experiment surfaces are where it gets strange: a Drive mode with neon Canvas 2D traffic, precision parking and a cone slalom whose questions adapt to your braking and lane choice, with state carrying a −100/0/+100 wall-position scale and closing time; *Green Light*, first-person rainy-backyard stealth where the CCTV sweep only observes what is actually in view; a Tornado view of streamed CSV/TSV/JSONL classification with an evidence matrix; [jev-paint](https://github.com/achimala/jev-paint)-derived colour tasks where probability distributions drive the pigment renderer; and [Jevman](https://github.com/opper-ai/jevman-benchmark), Pac-Man with ghost personalities, played by the model, the ghosts, or both. Batch CSV results are journaled in IndexedDB before completion is counted, so a browser tab dying mid-run does not quietly invent a denominator.

That last detail is the whole reason the games are legitimate: an eval you cannot audit is a story.

## Trees instead of branches

decisive-basalt is now four branch-trees on one remote — `feat/parallel-decision` for Blackwell, `sm_89-feat/parallel-decision` for Ada, `sm_86-feat/parallel-decision` for Ampere, and `basalt-ampere-sync` with its own remote for the sibling Basalt-Ampere line. Architecture selection happens at build time, in the tree you cloned, and none of the hot paths grow an `#if`. The price of that arrangement is cross-tree sync, which is what [dunkman/Basalt-Ampere #7](https://github.com/dunkman/Basalt-Ampere/pull/7) (*Sync Basalt-Ampere with Basalt-Ada v0.7.3*, opened December 13) is for.

## What the ledger taught me

Open the small obviously-useful PR in the repo you already maintain, first. It buys the maintainer's trust you will want when the big one arrives — and my big ones are still arriving: [omacom/omarchy #16329](https://github.com/omacom/omarchy/pull/16329) (AVIF/WebP and a resolution ladder for the transcoder, open since October 22), [hikarioyama's vLLM SM120 NVFP4 KV port #2](https://github.com/hikarioyama/vllm-nvfp4-kv-sm120/pull/2) (open since September 7), and eight Wingman PRs. Closed-unmerged ones count too: [imputnet/helium #3055](https://github.com/imputnet/helium/pull/3055) died in seven hours, which is at least an honest answer at the right speed.

Ten merges is ten more than last quarter, and one of them said *"network share support"*.

[github.com/CommanderTurtle/decisive-ninfer](https://github.com/CommanderTurtle/decisive-ninfer) · [github.com/CommanderTurtle/decisive-basalt](https://github.com/CommanderTurtle/decisive-basalt) · [github.com/CommanderTurtle/jevinfer](https://github.com/CommanderTurtle/jevinfer) · [github.com/CommanderTurtle/archive--omarchy-omafile](https://github.com/CommanderTurtle/archive--omarchy-omafile)

---

#### xkcd of the day, 12/14 - Helicopter Tree Trimming #3337

![xkcd of the day](https://imgs.xkcd.com/comics/helicopter_tree_trimming_2x.png)

[[the scientist blogger who shaped Azure and AWS]](https://lamport.org/)

"""

let render() = file
