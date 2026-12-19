module Bl0g.Posts.N20261219BasaltOrNinferMd

let file = """---
layout: post
title: "Basalt or ninfer: A Weekend Checking Whether The Other Engine Finally Won"
author: "CommanderTurtle"
date: 2026-12-19 04:00:00 +0000
tags: [research, inference, basalt, ninfer, blackwell, benchmark, quantization]
---

I have never left Basalt, and I am not a neutral party in this comparison. Back when I was running the 27B I contributed decision inference to it — the routes jev still carries, which ninfer-all later
shipped as `/v1/systemone` and `/v1/decisions`. I also contributed the Q8 PLE expert tier and the `.basalt` pack converter *to* ninfer-all. So when ninfer-all's docs started describing
something uncomfortably close to the engine I already run — same quant families, the same model list, the same drafter, a converter that reads my pack format — part of that convergence was my doing.

Upstream Basalt shipped 0.9.0 on Dec 18, and the question follows anyway: **has ninfer-all become the better engine, or would consolidating onto it be churn?**

The short answer, before the evidence:

- **The model side is nearly identical, and both repos say so out loud.** No quantization, drafter or packing advantage is on the table — and I'd know, my fingerprints are on both sides of that artifact boundary.
- **Three things still differ**, and only one touches how I use the box: architecture range, how a
  kernel gets chosen, and whether the engine promises *replayable* tokens or *measured* ones.
- **Nobody beat me into the ground on my own config.** At 2@parallel/252k the two are at parity, and my ">200 t/s" turned out to be an aggregate over both slots, i.e. weaker than it sounded. Placement behaviour, an sm\_120-only build and replayable tokens decided it — and Basalt brought all three from my *legacy v1 tree*, which has never executed continuous batching or DFlash 2.
- **Verdict: stay on Basalt.** ninfer-all keeps one lever I genuinely want and can't cheaply grow. The upgrade cost this research predicted — a rebase, cherry-picks, a tax every release — is already paid: `decisive-basalt` splits the work across four trees, so upgrading is cloning one.

## First, what's actually in the box

Half of this decision is vocabulary, and two of the words mean different things in the two trees, so
let me pin them down before I reason about them. See my classic comparison on the switch from 27B to FN, after <a href="https://a.shel.sh/#ss:.Za~k(!($;RVPsbGrr2RPW5h_On8Inn4_yeX23wIy'fZS!" target="_blank">the invention of strata</a> - and - <a href="https://a.shel.sh/#ss:Sx5_3jh:UZeX];89?MylxV6.b9kR1?(rAlvZDf__&cN.1,3+OD#" target="_blank">a dirty overview of dflash2.</a>

### The two engines

**Basalt** — the engine I run. A fork of Strata, MIT licensed, and deliberately narrow: Blackwell
consumer only. Its `CONTRIBUTING` says pull requests adding another backend or architecture will be closed. "Upstream" below means `upstream/main` of that repo.

**ninfer-all** — the other candidate, and the second tree I have commits in. Not a cousin of Basalt:
its lineage is Neroued/ninfer → `Don-Chad/ninfer-3090` → `ashalliants` → merged PRs, Apache-2.0. It also has a fork-of-a-fork ancestry I need to be careful about when reading other people's charts, because plain Neroued/ninfer is a different program than ninfer-all at the same date.

### The artifacts, and my trees

**The pack.** My `.basalt` file is Shockem's `IQ3_S-Q8PLE` build of Qwen3.8-Flash-Next — 105 GB in two independent budgets: **46.84 GiB** of routed experts at IQ3_S (a llama.cpp k-quant), and a
**54,400,261,120 B (50.7 GiB) table at Q8_0** with digest `e02bf3d7…`.

**The PLE table.** The second budget, and the thing I under-weighted going in. It isn't weights —
it's the n-gram lookup table that ships beside them, quantized and stored like a weight, and read at
run time instead of resident. Both trees have it and both name it inconsistently: Basalt's flag is
`--ple-io`, ninfer's flags are `--ngram-*`, and the artifact appears as "Q8PLE" in one catalog and
"IQ4_NL" in another. Treat them as one artifact and the comparisons get honest fast.

**MTP / DFlash 2 / DSpark.** Drafters — the small heads that propose tokens the big model verifies.
MTP is multi-token prediction; DFlash 2 arrives in both engines via z-lab's drafter; DSpark and
UBTree-style trees are the tree-structured variants of the same trick.

**jev / `live`.** jev is my fork of Basalt: twelve commits, all server routes plus one engine setting.
The routes are the decision-inference surface I wrote while I was on the 27B. The `live` status line it prints reports a `total` rate, and the meaning of that word matters more than I want to admit.

**My trees.** Two things I under-described the first time, and both matter below. `v1` is the artifact
generation my 105 GB checkpoint is still packed in, and the tree generation I still run: v1 was stable then, "don't fix what isn't broke" has held so far, and jev patches still land there. Every Basalt
number in this post comes out of that legacy tree. `decisive-basalt` is where the upgrade lives — on GitHub that feature branch is split across four trees: my v1 tree, upstream's native tree,
`basalt-ada`, and `basalt-ampere`.

My serving shape, throughout: **`--parallel 2` at 252k context, elastic KV, Q8 PLE, FP16 KV cache, experts in host RAM, on one RTX 5090 and 64 GB of system memory.** Every "would that help me" below is judged against that, not against a single-stream 512-token bench.

## The first surprise: the model side is the same side

You'd expect a switch to mean trading quant coverage or drafter support. Both repos say otherwise, in writing, in both directions.

**Basalt → ninfer-all.** ninfer-all has a Basalt-pack converter (`python -m tools.convert.basalt`),
which I contributed to that tree, and it keeps Q8PLE codes/scales plus the digest, routed-expert blocks, `hc8` int8 codes with FP16 scales, MTP, Vision, and the tokenizer
([basalt-conversion.html](https://iamwavecut.github.io/ninfer-all/docs/basalt-conversion.html)). It also ships a recipe, `qwen3_8_flash_next_gguf_preserve`, documented as keeping "the specified Basalt operand conventions" — HC8 nearest-even rounding against the stored scale, PLE's explicit FP16 load-time rounding, and a `--compat-bf16` flag whose whole job is reproducing Basalt's BF16 casts for HC, router, indexer, GDN and PLE
([flash-next-native-dflash2.html](https://iamwavecut.github.io/ninfer-all/docs/flash-next-native-dflash2.html)). A flag that exists to imitate my engine's rounding is not an engine I need to move to for fidelity.

**ninfer → Basalt.** Basalt's own README credits "[NInfer] (Neroued and contributors, Apache-2.0),
whose FP8, int8 and expert kernels are adapted", and `docs/model-file/qwen38-27b.md:59` adopts "NInfer's and Infernix's `block_scale_k16_m128x4`" NVFP4 layout.

And the feature lists have collapsed onto each other. Both now ship MTP **and** DFlash 2, DSpark /
UBTree-style trees, n-gram and PLE tables (including IQ4_NL conversion), adaptive expert tiers,
EXL3, and effectively the same model list: Qwen4-35B-A3B, Qwen3.8-Flash-Next, Qwen3.8-27B,
Qwen3.6-35B-A3B, DeepSeek-V4.1-Flash, Hy4, Inkling 2 Mini, Gemma 4, ERNIE-5.5, GLM-5.3, Mistral 5 Nano (Basalt 0.9.0, Dec 18), versus ninfer-all's overlapping set plus Bonsai / Flint / Edge0 / looped variants.

## I thought they were cousins. They aren't.

My prior was that a shared vocabulary meant shared code, and that a switch would be a lateral move between siblings. Reading for lineage killed that.

I found **no Strata lineage in ninfer-all at all** — no Strata credit anywhere I read. ninfer-all's
tree runs Neroued/ninfer → NInfer-3090 → forks (Apache-2.0); Basalt is a Strata fork (MIT). ninfer-all's [CONTRIBUTORS.md](https://raw.githubusercontent.com/iamwavecut/ninfer-all/master/CONTRIBUTORS.md) credits **no** Basalt and **no** Strata code. That isn't a contradiction of the commits I have in that tree: the `.basalt` converter and the Q8 PLE expert tier are ninfer-side code that *reads* Basalt artifacts, and neither one is Strata lineage.

So the shared words — PLE tables, hyper-connections (the extra residual-mixing streams around the blocks, stored as `hc8` int8 codes with FP16 scales), tail-skip, route bias, expert residency tiers — are **convergent design, not shared code**. The tell is in the flags. Basalt's `--route-tail-skip` carries the comment "idea from Strata's route tail skip"; ninfer's twin is `--expert-tail-skip`, with the same lossy, off-by-default contract. Two people read the same idea and built the same dial; that dial isn't mine. The convergence does have a hand in it that is, though — decision inference went into Basalt first and ninfer-all picked it up, while the Q8 PLE expert tier and the `.basalt` converter went the other way, into ninfer-all. None of those contributions changes the other engine's arithmetic, which is why the weekend still had to be spent.

That reframes the whole decision. What flows between the trees is **code one way and a numerics contract the other**:

| direction | what actually moves | source |
| --- | --- | --- |
| ninfer → Basalt (code) | "NInfer … whose FP8, int8 and expert kernels are adapted"; `docs/model-file/qwen38-27b.md:59` adopts "NInfer's and Infernix's `block_scale_k16_m128x4`" NVFP4 layout | `upstream/main:README.md:161` |
| Basalt → ninfer-all (fidelity contract) | `.basalt` pack converter (mine), Q8PLE payload + the SHA-256 it must match, HC8/PLE operand rounding, `--compat-bf16` casts; the Q8 PLE expert tier is also mine | `docs/basalt-conversion.html`, `docs/flash-next-native-dflash2.html` |

No shared codebase, no shared fork parent — two independent lineages that converged on the same model, the same quant payloads, and an explicit cross-engine contract at the *artifact* boundary.

That is exactly why the model side looks identical while answers won't be byte-identical: they agree on **what the weights mean**, not on **the arithmetic order that consumes them**.

## What still differs is three things

|  | Basalt (upstream @ `2b210fe8`) | ninfer-all |
| --- | --- | --- |
| Arch | sm\_120 only (+ sm\_121 on GB10/N1X). `CONTRIBUTING`: "Pull requests adding another backend or architecture will be closed"; Ada only as a *peer* card | sm\_70/75/80/86/89/120a in one build; 8 pipeline stages, `--tensor-parallel` (GDN key heads, KV heads, experts) |
| Kernel choice | "One fast path. No per-user tuning flags or alternative kernels selected at run time… a change that doesn't win isn't merged." Fused persistent kernels specialized to real geometry (`mid_chain` = qkv+z+recurrence+out in one launch; lazy L2 read-ahead during tier waits; device-planned MoE tail; two-stage Q6\_K verify head) | **Device route profiles**: per-device, per-width calibration; a candidate replaces the compiled route only if ≥3% faster, survives an interleaved re-measure, and matches output to within 5%. Buys speed on boxes the maintainer doesn't own |
| Bits | Batch/window-width **invariance is a test requirement**; 275/275 greedy prompts identical `--spec 0` vs `--spec 7`, full-vocab logit rows bit-identical; draft length "never a function of timing"; `--reproducible` pins adaptive placement to fixed costs | Output *may* move: verification width (K+1 columns) and batch composition change reduction order; `--adaptive-mtp` picks 15/7 drafts per round from **measured** survival; `--expert-dma-share auto` uses timings from earlier calls; a device profile made 4 simultaneous copies match its lone answer 1 time in 4 (fixed with `--device-profile off`) |

Reading those three rows as things rather than as spec bullets:

**1. Architecture range is a philosophy, not a gap.** sm\_120 is consumer Blackwell — my card.
ninfer-all compiles sm\_70 through sm\_120a into one binary, which is what a project serving other
people's GPUs has to do. Basalt refuses the same breadth on purpose, and that refusal is what makes its Blackwell path what it is. Since I own a 5090 and no one else's, this axis is a *downside* for me if I switch; it only becomes an upside on trees that don't run my card, which is precisely why
`basalt-ada` and `basalt-ampere` are trees rather than a build flag. Noted, not decisive.

**2. One fast path versus a measured route.** Basalt's fused persistent kernels are hand-specialized to the geometry they actually see — `mid_chain` folds qkv, z, the recurrence and the output into a single launch, so there is nothing left for a runtime chooser to improve. ninfer-all ships a chooser: it calibrates per device and per width, and swaps a compiled route only when a candidate is ≥3% faster, survives an interleaved re-measure, and matches output within 5%. That is a real mechanism, aimed at a real problem — the maintainer doesn't own my motherboard. It also means ninfer's speed on *my* box is a measurement of my box, which is the only honest way to get it, and the reason the numbers in the next section aren't comparable.

**3. Invariance versus measurement is the actual split.** Basalt treats "the same prompt yields the
same tokens regardless of batch or verify-window width" as a *test requirement*: 275/275 greedy
prompts identical between `--spec 0` and `--spec 7`, full-vocab logit rows bit-identical, draft length "never a function of timing", `--reproducible` pinning adaptive placement to fixed costs. ninfer-all tells you its output *may* move, because verification width and batch composition change the order floating-point reductions happen in, `--adaptive-mtp` chooses 15 or 7 drafts per round from *measured* survival, and `--expert-dma-share auto` uses timings from earlier calls. Its own docs say a request's numbers "depend slightly on what shares its steps".

Basalt optimizes for **replayable tokens**; ninfer-all optimizes for **measured tokens on your
machine**. For jev, replayability isn't a nicety — I A/B prompt and route changes on that fork, and a
result I can't reproduce run to run is a result I can't use. So the row that looks most academic is
the row that decides the argument. One correction to how I phrased this the first time: don't say
"one engine is bit-stable and the other isn't". Say **the reproducibility policy differs** — and
see the determinism note below for why I had to walk my own wording back.

## Then I went looking for the benchmark that would settle it

Both repos publish single-5090 numbers for my exact model. Here they are, and the useful part is how little they decide.

Single RTX 5090, Flash-Next GSQ-RCO IQ3\_S, experts in host RAM:

| run                                                                                                                             | decode tok/s            | prefill tok/s             |
| ------------------------------------------------------------------------------------------------------------------------------- | ----------------------- | ------------------------- |
| Basalt `--community` (int8 KV, drafting default spec 8, cold engine per fixture, 400 W house standard) — 92 GiB RAM, 2026-12-09 | **387.5**               | 7,063 (16K) / 9,963 (64K) |
| same preset, 62 GiB RAM, 2026-10-24 (@500 W / @575 W)                                                                           | 374.8 / 376.1           | 8,858 / 9,500             |
| ninfer-all `gpu-comparison` (INT8 KV, 450 W) no drafts                                                                          | 118.4 @512 / 101.4 @32K | —                         |
| ninfer-all, MTP 3                                                                                                               | 233.4 @512 / 200.4 @32K | —                         |
| ninfer-all, DFlash2 7 (median / peak)                                                                                           | **265.5 / 341.4** @512  | —                         |
| ninfer-all `flash-performance` (575 W, PLE table on disk) no drafts                                                             | 82.5 / 70.7             | 2,451                     |

Same card, ninfer's *headline* model Qwen4-35B-A3B, one 5090:

| run                                                               | decode                              | prefill                    |
| ----------------------------------------------------------------- | ----------------------------------- | -------------------------- |
| Basalt community rows (NVFP4 pack)                                | 770.6 / 891.5 / 1025.6 / **1118.7** | 20,689–31,170              |
| ninfer-all (IQ2\_S + BF16 table, all experts resident, DFlash2 6) | 873.6 median / 921.6 peak           | 9,624 (512) → 18,827 (32K) |

These aren't an A/B and neither repo would claim one. Basalt's measurement rule is "A/B comparisons alternate the two builds in the same session"; ninfer's is "small differences between runs do not establish a speedup". Different fixtures (conv/struct/prose token-weighted vs Guide/C++/Python medians), different context depths, different power labels (400 vs 450/500/575/600 W), and — look at the Flash-Next table — ninfer's no-draft rows and its DFlash2 rows differ by 3×, so "ninfer's speed" isn't one number. My own notes carry the same disease: that 62 GiB row is really two runs at different wattages, so I pinned each decode to the power label the community-runs table gives it instead of leaving them as a comma pair. Its prefill pair I'm leaving bare — the notes don't say at what depth either figure was measured, and there is no way to split it per run. If the 92 GiB row above is any guide they're 16K and 64K, but that's my inference, not a label in the source. That's the actual precision these tables carry.

And if you land here from the seven-engine chart on basaltllm.com, ignore it for this question: its
"ninfer" row is **Neroued/ninfer** @`64d10fbf` with an NF4-requantized PLE table, October 2026. That's not ninfer-all.

### My own number was the tiebreaker, and it said less than I wanted

My honest tiebreaker is the machine in front of me: **>200 t/s in both engines** at 2@parallel, 252k
elastic, q8 PLE, FP16 KV. Both published bests above assume single-stream, short context. Two slots of 252k FP16 KV spend the expert cache in either design, so on the config I actually run I am already at parity — Basalt's published edge lives in a regime I left.

Except my first pass asserted that parity too loosely, and the `total` in my `live` line is the
**sum of the slots'** rates. Normalized:

| reading of "200+"                | arithmetic     | what it means against those tables                                                                                                                                                                                                                                                |
| -------------------------------- | -------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| aggregate across both slots      | ≈100/stream    | *below* both engines' single-stream figures. ninfer's published ladder on a 5090 (IQ1\_M + IQ4\_NL, host experts, INT8 KV, no drafts) is 144.7 / 198.8 / 272.7 / 358.2 tok/s at 1 / 2 / 4 / 8 requests — so ~200 aggregate at two lanes is roughly ninfer's **lone-request** rate |
| per stream, at 252k with FP16 KV | ≈400 aggregate | beats every ninfer-all row published at that artifact weight                                                                                                                                                                                                                      |

Same number, opposite conclusions. Before quoting my box at anyone I have to name which one it is, and
my weekend's parity claim only survives the first row.

## My pack, byte for byte, in each engine

The other thing I assumed was that ninfer packs better, since its catalog lists my model at 54.24 GiB against my 105 GB file. The ledger doesn't support that, because the two numbers count different budgets:

|                                     | routed experts                                         | PLE table                                                                                                                     |
| ----------------------------------- | ------------------------------------------------------ | ----------------------------------------------------------------------------------------------------------------------------- |
| my `.basalt` (Shockem IQ3\_S-Q8PLE) | 46.84 GiB IQ3\_S                                       | 54,400,261,120 B (50.7 GiB) Q8\_0, digest `e02bf3d7…`                                                                         |
| ninfer-all IQ3\_S artifact          | same GGUF blocks, byte for byte (row permutation only) | **separate** artifact: IQ4\_NL ≈26.8 GiB, or the same 50.7 GiB Q8PLE — ninfer records the table digest and refuses a mismatch |

ninfer's "GSQ-RCO IQ3\_S · 54.24 GiB" row is *model only*, table external. At Q8_0 table precision the two engines hold the identical 50.7 GiB. The smaller number is the IQ4\_NL tier — which the GSQ-RCO authors themselves advise against. So don't read it as better packing; it's a different artifact on a shelf outside the file.

One thing in ninfer's favour that is genuinely relevant to 64 GB: as of its 2026-12-19 entry, host
experts the pinned block can't hold now *stay* in host memory, locked (`--expert-locked-mib`), instead of falling back to file reads.

## 64 GB turns out to be the floor class

I also wanted to know whether my RAM is the bottleneck, i.e. whether I'm "leaving machine on the
table". Basalt publishes runs by machine class — `upstream/main:docs/community/runs/qwen3.8-flash-next/`

(preset `community-1`, drafting on, int8 KV, token-weighted):

| date       | card / RAM                  | decode | note                                                                              |
| ---------- | --------------------------- | ------ | --------------------------------------------------------------------------------- |
| 2026-10-24 | 5090 @575 W, **62 GiB**     | 376.1  | "weights 28.1 GiB in VRAM and 22.8 GiB in RAM, 0 SSD spill"                       |
| 2026-10-24 | 5090 @500 W, **62 GiB**     | 374.8  | "46.8 GiB of experts, 0 SSD spill"                                                |
| 2026-12-09 | 5090, 92 GiB DDR4           | 387.5  | self-converted SC117 abliterated IQ3\_S + official MTP drafter — my pack's recipe |
| 2026-11-20 | 5090, 93 GiB                | 511.0  | —                                                                                 |
| 2026-11-06 | 5090 @ stock 575 W, 125 GiB | 486.7  | 431.1 at 489 W, same build                                                        |

My class is the bottom of that table, and the row that produced 376 t/s on 62 GiB did it with 28.1 GiB of experts in VRAM plus 22.8 GiB pinned in RAM — the full 46.84 GiB served with zero SSD reads. So 64 GB isn't what's holding me back; RAM tier buys ~30 t/s between 62 GiB and 93 GiB, not a multiple.

What *is* on the SSD in both engines is the 50.7 GiB Q8PLE table (`--ple-io direct` default; ninfer `--ngram-residency disk` default). Before comparing anything cross-engine, the useful move is `--gpu-plan` (0.8.0+), which prints what lands per card and what stays in RAM, per KV format, without loading. That answers "am I leaving machine on the table" better than any cross-repo ratio.

## Would it produce the same tokens?

Two different questions, and the answer splits on them.

**Distribution: yes, near enough.** ninfer reports WikiText agreement with llama.cpp of IQ3_S 2.1317 vs 2.1278 (and +0.0004 nats across 65,536-token windows). Basalt reports IQ3_S KLD 0.15264 against llama.cpp's own 0.1526, and now scores KLD 0.0200 vs llama.cpp's 0.0325 against the **BF16** reference on identical Q8_0 weights. So ±~0.001–0.02 nats of NLL between engines is a fair expectation: whatever I'd gain in quality by switching, it's inside the noise floor of the quant itself.

**Tokens: no** — and ninfer says it about itself:

> ".ninfer and .basalt have different containers, layouts, optional drafters and execution arithmetic;
> neither whole-file byte identity nor identical generated answers follows from matching weight
> payloads"

— even with a converter that preserves every payload. Placement differs (ninfer's planner; its MTP
uses the full draft head, not Basalt's vocab-subset; scaled experts take the GGUF vector/matrix route, not the fused one), and both engines flip near-tie argmaxes. Basalt's own single-chunking-change experiment measured a top-1 disagreement with a mean KLD of **0.0008** over 65,535 tokens and **0.0005** over 122,879, with 64/64 top-1 matches
(`upstream/main:docs/precision/qwen38-flash-next.md:71`) — my first pass quoted `KLD mean 0.0032, max 0.038, one word different in 64 greedy tokens at 65K`,
which is the **0.2.x** measurement of that same experiment and five times too pessimistic.
Use the current numbers. Cross-engine drift will still be larger than a chunking nudge, and it compounds in free-running text.

So: same checkpoint, same flags, greedy → the same answer most of the time, diverging at near ties; seeded sampling → same distribution, different draw sequence after the first divergence.
**Interchangeable, not identical.** Which was the point of the whole exercise: nothing I'd lose by
switching is a distribution shift, and nothing I'd gain is byte stability.

### On determinism, which I also overstated

Width-invariance is a *requirement* (`CONTRIBUTING.md`), not a property upstream got for free — they had to enforce it twice: 0.2.1, where "greedy text depended on the verify window width, and `--spec` 7 and 8 differed from 1 to 6", and 0.7.1, where wide-window int8 rounding differed when batched. Residual divergence is pack/build-dependent draft width plus adaptive tier placement — hence `--reproducible` and `--adapt-swaps 0`, which have no equivalent in what I pulled from ninfer. ninfer's divergence sources are different *in kind*: route-profile calibration, batch composition,
`--adaptive-mtp`. That's why the honest sentence is "the reproducibility policy differs", and why I
don't get to write "Basalt is bit-stable".

## The decision API is mine; upstream never took it

My actual reason for caring about this decision is jev's decision surface — and I wrote it. Those
routes went into Basalt back when I was running the 27B, and ninfer-all picked the idea up afterwards.

So the grep isn't asking *who has it*. It's asking whether upstream ever did, which decides whether I
can ever stop carrying it.

`git grep` across the whole `upstream/main` tree: no `systemone`, no `system_one`, no
`/v1/decisions`. The route surface is OpenAI/Anthropic plus llama.cpp/Kobold-style —
`/v1/chat/completions`, `/v1/messages`, `/v1/responses`, `/tokenize`, `/slots`, `/load`, `/sleep`, `/trace`, `/openapi.json`. Upstream never took it, so it stays a leaf in my fork: the engine underneath can churn through twenty releases and my routes survive. That turns out to be the same load-bearing argument the next section needs.

ninfer-all does have it, and has it *as a product* — `/v1/systemone`, `/v1/decisions`, box questions, and, nice, decision reads ordered PrefillOnly-style in the scheduler. Same shapes, because the shapes came from me, plus scheduler work I never wrote. It is a real implementation of my idea; it is not a reason to move, because moving somewhere else to get my own feature back is a round trip.

What ninfer-all has that I genuinely don't is PLE **partial** residency (`--ngram-residency ram-hot`,
`--ngram-ram-mib`, `--ngram-io-depth`, `--ngram-lock`). The Q8 PLE expert tier underneath it is mine, so this reads as the next increment on something I put there — and on 64 GB with 46.84 GiB of experts plus a 54.4 GB Q8PLE table, it's the one lever that could put part of the table into RAM. Basalt offers only `--ple-io direct|ram` plus a 1M-row cache. Add device-profile calibration, `--expert-direct`/`--expert-mirror` NVMe→VRAM reads, and non-Blackwell cards, and ninfer-all earns its place as the fallback — none of which is "faster at my serving shape".

## `basalt-all` was a speculation, and four trees already answered it

By Sunday the interesting question wasn't *switch engines*; it was *`basalt-all`* — one multi-arch
Basalt fork I kept half-drawing. Making that change wouldn't dilute Basalt (upstream never learns I
exist), but it would change my fork's **cost model**, and I had it filed as a worry rather than a plan:
if one branch has to serve Ada and Ampere as well as my card, then re-carrying twelve jev commits across upstream's ~20 releases a quarter becomes the recurring tax, and every architecture difference wants an `#if` somewhere near the hot path.

Then I looked at my own branch layout, which the analysis above had not: `decisive-basalt` already splits the feature branch across four trees — v1, upstream's native tree, `basalt-ada`,
`basalt-ampere`. The multi-arch future isn't a branch to maintain, it's trees to clone, and cloning one is a `git clone`. That deletes most of the predicted tax before it's ever paid. What's left of the
analysis stops being a risk list and becomes the reason the split exists.

**What stays free:** sm\_120 codegen and the fast path. If arch variants are separate CMake targets — the way ninfer-all ships `70;75;80;86;89;120a` builds, and the way Basalt already keeps `PEER_ADA` sm\_89 code on the MMQ sources — my 5090 runs byte-identical kernels at the same speed. Breadth costs *tuning surface*, not Blackwell throughput: ninfer-all's own `120a` rows are proof that coverage doesn't buy speed on my card.

**Why `basalt-ada` and `basalt-ampere` are separate trees rather than one build:**

- Basalt's Blackwell-only primitives have no lower-tier equivalent in-tree: thread-block clusters for
  the `hc` pair (ninfer's own device-profile table says "only sm_90 and newer cards have the pair" — Ada runs "the three launches older cards run"), TMA, the `mma kind::mxf4nvf4` W4A4 prefill, `mid_chain`'s one-CTA-per-SM ≤170 grid. Ada and Ampere need the *split* path back — precisely the "alternative kernels selected at run time" that `CONTRIBUTING` forbids.
- Every inherited default is a Blackwell measurement ("Defaults are measured"): 16,384 vs 65,536 chunk caps, `--prefill-cpu-share 0.6`, elastic-KV floors, mid-chain width caps. On 30–90 SM cards without TMA those are simply wrong, and nobody upstream will measure them for me.
- The quality gate (parity + microbench + PPL/KLD per kernel change) then has to run per arch, or my non-120 builds ship unmeasured numerics. Separate trees mean each arch's gate runs on the hardware it actually ships, which is the only version of that gate worth running.

**The rule that survives either layout:** keep `jev` a leaf — server routes plus one engine setting,
the same shapes ninfer-all later shipped as `/v1/systemone` and `/v1/decisions` — keep architecture selection at build time, which four trees enforce structurally instead of by my discipline, and never write `if (arch < 120)` inside `mid_chain`, `hc_fused`, or `dense_tc`. Cloning a tree is cheap. A hot path with arch conditionals in it is not, and `CONTRIBUTING` says upstream closes it anyway.

## Where I landed

Basalt is still the better engine for the 2@parallel/252k shape I serve. It wins the placement games
that config lives in — elastic KV that takes expert slots and hands them back, `--kv-pool`, prompt
reads yielding to short requests — it's built exactly for sm\_120, and its width-invariance is what
makes my jev A/Bs replay. ninfer-all keeps one thing I want and can't cheaply grow: PLE partial
residency, built on the Q8 PLE expert tier I contributed there myself. Everything else on its side of
the ledger is either my own work shipped by someone else, a mechanism I could grow in my own tree — device profiles, direct expert reads — or a card I don't own.

The honest sting is *how* the verdict came out. Basalt took the decision from an old tree — equal on
raw throughput at my shape, better on everything that shape actually depends on. I'm still running the v1 artifact because my 105 GB checkpoint is packed in v1 format, because v1 was stable, and because "don't fix what isn't broke" has held up so far — jev patches still land on that legacy tree. So every Basalt figure in this post is a floor, not a ceiling: upstream has since added continuous batching, DFlash 2, 64 slots, elastic-KV and split fixes and the Qwen4 packs, none of which my tree has ever executed. The engine that won the weekend is the version of it I let sit at `0.2.0` (2026-11-01).

Which is why I'm upgrading the tree anyway — and it isn't the rebase chore the research assumed.
`decisive-basalt` already carries a clone of upstream's native tree alongside the v1, Ada and Ampere ones, so moving forward is cloning a tree and re-applying jev's twelve commits to it, not cherry-picking across twenty releases. One thing to watch when I do: 0.8.x introduced the 45%-of-RAM pinned-expert roof, with — per the notes — a Windows-only restriction, and my legacy tree predates it entirely. I checked; the only `0.45` in it is `peer_hot_share_order`. The recorded cost of that roof was 24K-prompt prefill 10,505 → 5,334 tok/s on a 5090 on native Linux, so it's the first thing to re-measure after a clone, not a reason to stay on the old one.

[github.com/CommanderTurtle/decisive-basalt](https://github.com/CommanderTurtle/decisive-basalt) · [github.com/CommanderTurtle/decisive-ninfer](https://github.com/CommanderTurtle/decisive-ninfer) · [the merge trail](/blog/2026-12-14-merge-trail/)

---

#### xkcd of the day, 12/19 - Monthly #3339

![xkcd of the day](https://imgs.xkcd.com/comics/monthly_2x.png)

[[stencil joins fal, private equity: the good ending]](https://stencil.so/blog/joining-fal)

"""

let render() = file
