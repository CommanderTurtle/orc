module Bl0g.Posts.N20261216MmToolsModelAddsMd

let file = """---
layout: post
title: "mm-tools: What a Model Add Day Actually Costs"
author: "CommanderTurtle"
date: 2026-12-16 04:00:00 +0000
tags: [project, multimodal, comfyui, vram, local-ai, mm-tools]
---

[When I wrote about mm-tools in August](/blog/2026-08-10-mm-tools/), the argument was about cutting out the cloud: local frontends for the multimedia models, one installer, no per-service account. Since then the repo has absorbed two full model-add passes and a store audit, and the thing I would tell anyone building the same shape of project is that **adding a model is about twenty percent weights and eighty percent lifecycle**. Weights are the part that feels like work.

The README keeps the receipts: the consolidated model-add days are written down there, with ports, VRAM and the exact local service each studio owns. That documentation is not marketing, it is the scheduler's config, because every one of these things has to coexist on one GPU.

## Pass one, September 17&ndash;21

Five days, one after another, each commit a small piece of plumbing:

| Add | What landed |
|---|---|
| nvidia-sim | Motion-driven body mode; the ARDY → SOMA motion solver |
| 4d-ify | Moving-camera recovery |
| models | Pinned runtime manifests; the stemkit roformer bundle |
| music | Self-contained player export |
| YuE2 | Krea planning lane, Crisper lyric refine, persisted performance sync with manual stamping |
| animate | NVFP4 weights switch, resolution-classed inference with 720p delivery, source-preserving replacement |
| workflows | The standalone model downloader |
| runtime | Local service entries; studio launchers get the project root on `PYTHONPATH` |

Two of those lines are the whole lesson in miniature. **Pinned runtime manifests** exist because "the model loads" on my machine and "the model loads" on a machine with a different Torch build are different sentences, and the second one is the one that gets reported as a bug. **The standalone model downloader** exists because a front-end that silently downloads five gigabytes on first run is a front-end nobody runs twice. Both are boring. Both came out of a bad afternoon.

## Pass two, December 16&ndash;17: Sophon

Sophon is the duplex speech studio: full-duplex voice calls with recorded-clip voices, `sophon-agent` on port 8298, roughly 24 GB resident. On a 32 GB card that number is not a spec, it is a negotiation with everything else on the desk.

The December pass was four commits, and only one of them is about Sophon:

- **Update Sophon Runtime to v2** — the actual upgrade, plus Triton patches to Ming3 that came along for the ride.
- **Check Sophon backend readiness, reject unsupported bridge early, stop launcher warmup safely.** Three behaviours, one commit: ask the backend whether it can do this before loading a model, fail before the user has waited ninety seconds, and when the thing fails, put the GPU back.
- **Add opt-in FastFrames-L block offload with FastOps and CPU rollout parity checks.** Offload is opt-in, and the CPU path is *parity-checked* against the GPU path rather than assumed equivalent.

"Reject the unsupported bridge early" is the one I would tattoo on the repo. A duplex speech stack has more ways to be half-working than most: the model runs, the voice clone loads, and the audio bridge does not exist on this machine. If you find that out after warmup, the user sees a spinner and I see a bug report with no information in it. Check the bridge, then load the weights.

## The audit that makes adds cheap

On **November 25** two commits did more for the next add day than any feature: *add store audit sweep and plaintext hash registry*, and *consolidate upstream notices into the models info file*.

The store audit sweep walks what is actually on disk against what the manifest says should be there; the plaintext hash registry is how a download can be verified without trusting the filename. Upstream notices gathered into one models-info file means a licence change or a renamed checkpoint is a documentation edit in one place instead of a hunt through ten studio folders. Those two commits are why the Sophon pass took four commits instead of fifteen: the procedure was already there, so the pass was procedural.

Related chores in the same stretch: the Jev HTTP-only NInfer adapter landed **October 25** (so the local decision endpoint is one more service the launchers can start), Cereal joined img2svg on October 30, and a `rollcat` workbench went into the LongCat folder on November 6.

## One card, many schedulers

None of this is theoretical capacity planning. The README's own numbers say `sophon-agent` wants ~24 GB, and elsewhere the tree plans vLLM memory against WeMM AWQ shards, stages Fire3D flows for 24 GB GPUs, and releases an idle Ideogram slot when a workflow changes. That is the constraint the whole repo is shaped around: **one Blackwell card, a dozen studios, and a user who wants the model they asked for rather than the one that happens to be warm.** The runtime-profile selector, the per-workflow preload flags and the readiness gates are all ways of turning "please close the other thing" into a decision the launcher makes.

And yes — there is a bug-test and consolidation effort in progress right now, and it is not in this post, because it is not finished. What is finished is the second add pass, and the pass after that should be cheaper, which is the only metric a tool like this has.

[github.com/CommanderTurtle/mm-tools](https://github.com/CommanderTurtle/mm-tools) · [the August post](/blog/2026-08-10-mm-tools/)

---

#### xkcd of the day, 12/16 - Internet Friends #3338

![xkcd of the day](https://imgs.xkcd.com/comics/internet_friends_2x.png)

[[how many models fit on one gpu before it becomes a scheduler]](https://github.com/CommanderTurtle/mm-tools)

"""

let render() = file
