module Bl0g.Posts.N20261031NineReposInTenDaysMd

let file = """---
layout: post
title: "Seventeen Repositories in Seventeen Days: What October Actually Shipped"
author: "CommanderTurtle"
date: 2026-10-31 04:00:00 +0000
tags: [local-web, github, omarchy, wasm, commit-log, retro]
---

I rebuilt this blog's launch calendar out of GitHub's own records and got a strange result. October has two posts on it. The commit pages have seventeen active days in the same month. So the month was not quiet - it was a month of small things that shipped fast, and fast small things leave nothing in a changelog.

These numbers come off the commit pages, not out of my head: **17 days with commits, 17 repositories touched, and three repositories created inside two days at the end of the month** (studio on the 29th, muzstatic and oh-my-openshell on the 30th). One caveat before the table. GitHub renders at most 35 commits per page, so a day where a tree fills a page is a floor, not a total. Where that happens I say so.

| Day | What moved |
|---|---|
| Oct 10-12 | jevinfer, 21 commits over three days — the standalone playground for a reachable `/v1/decision` |
| Oct 17-26 | omarsket, first commits on the same day [the Windows partition went cold](/events/left-windows-for-omarchy/), then 7 on Oct 18 and 7 more on Oct 26; on Oct 20 one Wayland-automation commit and my [PowerShell clipboard comment](https://github.com/PowerShell/PowerShell/issues/26832#issuecomment-6293390835) |
| Oct 22 | the Omarchy transcoder PR opens; gitdark records its first commit, two weeks before the repo is public |
| Oct 23 | the camofox browser tree takes **25 commits** — the biggest single-repo day of the month, and a day I had entirely forgotten; plus ln.kr 3, comfystatic 2, mm-tools 1, omarsket 1, vitality 1 |
| Oct 24 | vitality 4, comfystatic 3, camofox 1 |
| Oct 25 | six streams, 18 commits: camofox MCP adapter 5, muzstatic 5, omarsket 3, vitality 3, comfystatic 1, and the Jev HTTP-only adapter into mm-tools |
| Oct 27 | ppocr-wasm's first commit; the repo and the commit are the same day |
| Oct 29 | studio and llm |
| Oct 30 | **eleven repositories in one day**: the v1 Basalt tree (11+), vitality 7, muzstatic 3, mm-tools 2, camofox browser 2, omarsket, ppocr-wasm, a-pages, llm, oh-my-openshell, Wayland-automation |
| Oct 31 | the same v1 tree takes 24 of the 27 commits recorded that day |

## The static-webapp cluster

The cluster's premise is one sentence: **if it can run in a static page, it should not have a backend.** OCR runs against Paddle in WebGPU ([ppocr-wasm](https://github.com/CommanderTurtle/ppocr-wasm)); a MIDI sharing service encodes its whole state into the link ([muzstatic](https://github.com/CommanderTurtle/muzstatic)); a Comfy graph becomes a page ([comfystatic](https://github.com/CommanderTurtle/comfystatic)); a live lyric studio is a page that syncs words to a timeline ([studio](https://github.com/CommanderTurtle/studio)); a GUI for OpenShell instances is a page pointed at a socket ([oh-my-openshell](https://github.com/CommanderTurtle/oh-my-openshell)). The OCR and speech halves of it are their own repositories, built the same way. That is also the honest answer to why October has no write-up of its own: at the time, each of these looked like an afternoon, and afternoons don't get posts.

These are not one project and they share no code. They share a failure mode: a static page has no server to hold state, so whatever would have lived in a database gets encoded into the URL, the file, or the model you ship instead. That is why Oct 30 looks like it does - eleven repositories in a day is what happens when the hard part is already solved and only the domains are new.

## The one that is still waiting

[omacom/omarchy #16329](https://github.com/omacom/omarchy/pull/16329) opened **October 22** and is still open. It adds WebP and AVIF output to `bin/omarchy-transcode`, a long-edge resolution ladder instead of a fixed scale list, and WebM/AVIF paths for animated and transparent media in the video side. The commit is called *AVIF/WEBP/ResolutionLadder*; the second commit is *test: cover transparent WebM and AVIF gifs*, because transparent WebM is exactly the case that quietly produces garbage.

The shape of the change is the part worth copying. Omarchy's transcode binary exists at **two paths** — the one the desktop router execs and the one the package owns — so the PR carries a patch set (`gen-patch.sh`, `apply.sh`), patches both copies, and states the base: applied over `omarchy 4.5.0-3 / omarchy-settings 4.5.0-3`, patch built from `73a8e68cd`. A reviewer can reproduce the change in three commands without having my machine. Greptile has reviewed it 23 times, which is what a small diff looks like when the base underneath it keeps moving. JPEG has had friends for a long time. The codecs that cost less to store never made the menu, and that is not a technical reason.

## Two dates worth putting in writing

**gitdark's first commit is October 22 and its repo goes public on November 6.** The tool existed for two weeks before it existed on GitHub, which is why its commit graph and its launch date disagree. The write-up gets filed under the launch, and that is right, but if you ever reconstruct someone's month from repository creation dates alone you lose exactly this: the fortnight where a thing is built and tested against nobody but you.

**omarsket's first commits are October 17, the same day [the Windows partition went cold](/events/left-windows-for-omarchy/).** The scheduler is a Hyprland thing — it automates simulations inside a compositor that cannot exist on the other partition — so the ordering was not accidental. The machine changed shape on the 17th and the first commits are that afternoon, then seven more the next day while the new desk was still being found.

## The hinge

The engine shows up on **October 30**, not at the end of the month: the v1 Basalt tree takes 11+ commits that day (the page is capped, so call it a floor). On October 31 it holds the day - 24 of the 27 commits recorded anywhere. The sibling architecture trees, `sm_89`, `sm_86` and the AMPERE sync, are where that work goes next. That is the seam between two kinds of month, and it is the part I would have missed writing this from memory on October 15.

[github.com/CommanderTurtle](https://github.com/CommanderTurtle) · [omarsket, which started the same afternoon the Windows partition went cold](/blog/2026-10-26-omarsket/)

---

#### xkcd of the day, 10/31 - Earth Sized Planets #3318

![xkcd of the day](https://imgs.xkcd.com/comics/earth_sized_planets_2x.png)

[[cheap racks are less than rent]](https://www.datacentermap.com/usa/florida/tampa/bohler-places-llc-fort-meade/)

"""

let render() = file
