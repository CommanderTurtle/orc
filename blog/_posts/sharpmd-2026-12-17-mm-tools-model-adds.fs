module Bl0g.Posts.N20261217MmToolsModelAddsMd

let file = """---
layout: post
title: "mm-tools: What a Model Add Day Actually Costs"
author: "CommanderTurtle"
date: 2026-12-17 04:00:00 +0000
tags: [project, multimodal, comfyui, vram, local-ai, mm-tools]
---

[When I wrote about mm-tools in August](/blog/2026-08-10-mm-tools/), the argument was about cutting out the cloud: local frontends for the multimedia models, one installer, no per-service account. Since then the tree has taken three dated expansion passes and one consolidation pass, and the thing I would tell anyone building the same shape of project is that **adding a model is about twenty percent weights and eighty percent lifecycle**. Weights are the part that feels like work.

The README is where I keep the receipts: each expansion is written into it under a dated heading — *Update 9-17, new, local creative studios*, *Update 11-12, more local creative studios*, *Update 11-24, lanes that run their committed source* — with the port, the VRAM figure and the exact local service each studio owns. That documentation is not marketing. It *is* the scheduler's config, because all of these things have to coexist on one GPU.

The headings and the commit graph agree on the dates, which is the useful property of keeping both:

| README heading | What it announces | Commits on the graph | Days |
|---|---|---|---|
| Update 9-17 | new, local creative studios | **≥97** tree, **66** mine | Sep 17 (≥35 tree), Sep 18 (≥35 tree), Sep 19 (27 tree / 22 mine); Sep 20, 21, 22, 24 (45 mine) |
| Update 11-12 | thirteen additional runtimes folded into the shared runtime | 15 | Nov 12, 07:14 → 14:45 |
| Update 11-24 | lanes that run their committed source | 14 | Nov 24, 04:24 → 22:28 |
| not written up yet | the consolidation pass | 69 | Dec 17, 04:17 → 20:01 |

Two units, and they are worth keeping apart because GitHub only lets me get one of them cleanly. The commit **page** caps at 35 commits, and September 17 and 18 each fill one, so the tree total for those two days is a floor — call it ≥97 for the first three days and stop there, because I cannot page past the boundary. The **author-filtered** payload has no such cap inside its window: filtering that tree by my own name returns **66 commits across September 19-22** (22, 22, 18, 4 per day) and one more on the 24th, exact to the commit. What it cannot do is look backwards far enough — that payload's own floor is September 19, which is precisely the day the README pin is dated for.

**The split that actually matters is imported trees against written code.** Counting commit *subjects* separates what I vendored from what I typed, and the two passes come out opposite. Across September 19-22, **1 of 66** authored commits is a *cloned from `<sha>` checkout* import — pass one is almost entirely hand-written plumbing. On November 12, **13 of 15** are exactly that one-line import. Pass two is a re-clone; pass one is a build.

## Pass one, September 17 to 22

Six days. September 17 is the wall of lanes: every studio starts with a *cloned from `<sha>` checkout* commit and the commit that builds and registers what it imported comes immediately after it — *nvidia-sim: build the local ARDY motion studio*, *integrate SOMA-X body models*, *V2V: build the local identity video studio*, *yue2: build the local music studio*, *models: add pinned runtime manifests*. September 18 onward is the plumbing those lanes demanded: the workflows downloader, the `PYTHONPATH` fix for the launchers, disk-backed weight staging, better Comfy failure messages.

| Add | What landed |
|---|---|
| nvidia-sim | Motion-driven body mode; the ARDY → SOMA motion solver |
| 4d-ify | Moving-camera recovery |
| models | Pinned runtime manifests; the stemkit roformer bundle |
| music | Self-contained player export |
| YuE2 | Krea planning lane, Crisper lyric refine, persisted performance sync with manual stamping |
| animate | NVFP4 weights switch, resolution-classed inference with 720p delivery, source-preserving replacement |
| workflows | The standalone model downloader (Sep 19, *workflows: add the standalone model downloader*) |
| runtime | Local service entries; studio launchers get the project root on `PYTHONPATH` |

Two of those lines are the whole lesson in miniature. **Pinned runtime manifests** exist because "the model loads" on my machine and "the model loads" on a machine with a different Torch build are different sentences, and the second one is the one that gets reported as a bug. **The standalone model downloader** exists because a front-end that silently downloads five gigabytes on first run is a front-end nobody runs twice. Both are boring. Both came out of a bad afternoon.

## Passes two and three are one commit per lane

The expansion commits have a signature: *cloned from `<sha>` checkout*. One commit, one lane, one upstream source imported at a pinned revision. The pairing starts on September 17 and never changes, so counting them is counting the expansion:

- **November 12** — **thirteen** `cloned from` commits between 08:24 and 14:41, 13 of that day's 15, bracketed by *Organize multimedia runtimes by category* at 07:14 and *Align studio index and downloader setup* at 14:45. The README says the pass folds in *thirteen additional runtimes*, and the graph agrees commit for commit: one import per runtime, and the only other two commits of the day are the ones that make the index and the downloader agree with each other. Legible as a workday: roughly one lane every thirty minutes, and the wiring reconciled at the end.
- **November 24** — nine `cloned from` commits between 04:24 and 05:33, ten minutes apart, then the day's real work: *Download the RMBG-3.0 pipeline directly from ModelScope*, *Reuse shared motion assets and expose FAB's native fit and hand modes*, *Overlay kinematic G1 tracks and export the individual motion layers*.

The import commit is a deliberate unit. It is where a lane's upstream provenance is recorded, so "which revision does this studio actually run" is a `git log` question instead of a memory question, and it is what lets a lane be re-cloned at a new revision without touching the eleven around it.

## The infrastructure week that made the last pass cheap

On **November 25**, between 14:57 and 15:06, four commits built the machinery I used on December 17:

```
14:57  Add store audit sweep and plaintext hash registry
14:59  Audit: whole-repo snapshots claim their entire destination
15:02  Audit: registry covers claimed files; cleanup always prompts
15:06  Audit: enumerate and hash compatibility links in models/
```

The store audit sweep walks what is actually on disk against what the manifest says should be there; the plaintext hash registry is how a download gets verified without trusting the filename; *whole-repo snapshots claim their entire destination* is the commit that stops an audit from calling a legitimate nested checkout a stray file. Then at 21:29 on the 24th, *Consolidate upstream notices into the models info file*, so a licence change or a renamed checkpoint is one documentation edit rather than a hunt through a dozen studio folders — and at 22:21 on the 25th, *models: tier every bundle and maintain the store after each pass*, which turns "clean up afterwards" into a step the pass performs on itself. The next morning, at 08:32, is a commit called *perform science on model downloader*.

Related chores in the same stretch: the Jev HTTP-only NInfer adapter landed **October 25** (so the local decision endpoint is one more service the launchers can start), Cereal joined img2svg on October 30, and a `rollcat` workbench went into the LongCat folder on November 6.

## December 17: sixty-nine commits, not one new model

The consolidation pass added **zero** `cloned from` commits. It is 69 commits of making what is already there hold, and it is the first pass that looked like maintenance rather than acquisition:

```
18:13  Hold single-owner SQLite queues through worker shutdown and supervise YuE2 Comfy
18:38  Check Sophon backend readiness, reject unsupported bridge early and stop launcher warmup safely
18:44  Share one Comfy runtime across video studios with editable workflows, guarded updates and exact frame wiring
19:05  Fetch the pinned Jeveration codebook and switch decoders under VRAM pressure
19:54  Write finite PLY records directly in both Idol SDKs and exercise the real CPU decoder
20:00  Require verified shared Comfy publication before launch and isolate legacy environments
20:01  Keep Splat-V3 views and camera priors paired and bound PLY export memory
```

Read the verbs: *hold*, *check*, *reject*, *require*, *bound*, *verify*, *exercise*. A single-owner queue that survives worker shutdown is the difference between a studio that restarts cleanly and one that leaves a zombie holding four gigabytes. *Require verified shared Comfy publication before launch* means a workflow tab cannot be launched from a graph that failed to save. *Bound PLY export memory* means a big reconstruction does not eat the card it is rendering on.

Three of those commits are the ones I would keep if I lost the day:

- **Check Sophon backend readiness, reject unsupported bridge early, stop launcher warmup safely** — ask the backend whether it can do this before loading a model, fail before the user has waited ninety seconds, and when it fails, put the GPU back. Sophon is the duplex speech studio (`sophon-agent`, port 8298, roughly 24 GB resident) and a duplex stack has more ways to be half-working than most: the model runs, the voice clone loads, and the audio bridge does not exist on this machine. If you find that out after warmup, the user sees a spinner and I see a bug report with no information in it. Its runtime bump to v2, with the Triton patches to Ming3 that came with it, is the first commit of the day, at 04:17.
- **Add opt-in FastFrames-L block offload with FastOps and CPU rollout parity checks** — offload is opt-in, and the CPU path is *parity-checked* against the GPU path instead of assumed equivalent.
- **Write finite PLY records directly in both Idol SDKs and exercise the real CPU decoder** — the CPU path is not a fallback you get to claim without running it.

## One card, many schedulers

None of this is theoretical capacity planning. The README's own numbers say `sophon-agent` wants ~24 GB and the lanes table now carries Splat-V3 at 8295, Bud3D at 8294, Sophon at 8298 and Jeveration at 8300 — four studios that each want most of a card. Elsewhere the tree plans vLLM memory against WeMM AWQ shards, stages Fire3D flows for 24 GB GPUs, and releases an idle Ideogram slot when a workflow changes. That is the constraint the whole repo is shaped around: **one Blackwell card, a dozen studios, and a user who wants the model they asked for rather than the one that happens to be warm.** The runtime-profile selector, the per-workflow preload flags and the readiness gates are all ways of turning "please close the other thing" into a decision the launcher makes.

And yes — the Comfy consolidation is still in progress, and it is not in this post, because it is not finished. What is finished is the third expansion pass and the pass that made it cheap, and the pass after that should be cheaper still. That is the only metric a tool like this has.

[github.com/CommanderTurtle/mm-tools](https://github.com/CommanderTurtle/mm-tools) · [the August post](/blog/2026-08-10-mm-tools/)

---

#### xkcd of the day, 12/17 - Internet Friends #3338

![xkcd of the day](https://imgs.xkcd.com/comics/internet_friends_2x.png)

[[qwen on life techniques in containerland]](https://forum.qubes-os.org/t/secure-ai-inference-with-qubes-os-a-gpu-passthrough-ollama-guide/40093)

"""

let render() = file
