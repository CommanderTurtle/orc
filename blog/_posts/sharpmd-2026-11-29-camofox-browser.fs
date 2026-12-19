module Bl0g.Posts.N20261129CamofoxBrowserMd

let file = """---
layout: post
title: "archive--camofox-browser: The Browsing Stack You Can Actually Audit"
author: "CommanderTurtle"
date: 2026-11-29 04:00:00 +0000
tags: [project, fork, browser, npm, security, agents, mcp]
---

[Camofox Browser](https://github.com/jo-inc/camofox-browser) is an anti-detection browser server for AI agents, standing on [Camoufox](https://camoufox.com) — a Firefox fork that does fingerprint spoofing at the C++ level instead of in page script. It is MIT, it is on npm, and it is the piece of my stack that every agent calls and nobody thanks. I forked it on **September 12**, same day as the MCP adapter fork, and named both `archive--` because at the time that is what I thought they were: parked. The browser fork is now roughly two hundred commits deep and it is the browsing layer my harness actually uses, so the prefix is a fossil, not a status.

## The tech debt was the assignment

The honest origin story is a merge in both directions between two repos that had drifted apart. The browser server I forked from [jo-inc](https://github.com/jo-inc/camofox-browser) is the one `hermes-agent` depends on; the tool surface came from a **separate** MCP adapter, which I forked from [redf0x1's camofox-mcp](https://github.com/redf0x1/camofox-mcp) as [archive--camofox-mcp](https://github.com/CommanderTurtle/archive--camofox-mcp). Same browser, two tool surfaces, two sets of names, and a pile of small incompatibilities where they used to agree. Fixing that was not elegant work. It was a terrible series of maintenance commits, and the useful thing that came out of doing it is that I now have a browsing setup I can audit on purpose rather than by luck.

Upstream helps here in a way more projects should: the crash/hang telemetry endpoint is *in the repo*, and `GET /source` returns the deployed commit hash plus a sha256 so you can diff what is running against what is checked in. Private domains are HMAC-hashed rather than sent, paths stripped, tokens/IPs/emails redacted, and the whole thing is one environment variable off. That is the shape an audited dependency should have, and it is the shape I wanted the rest of the tree to keep.

## A maintenance rhythm, written down

The fork carries `./audit.sh`, described in its own README as *report upstream/fork, Bun, build, and no-idle state* — one command that answers "am I behind, and is the box in the state I think it is". Alongside it, a Bun owner maintenance workflow added on day one. What that produced over ten weeks:

| Date | What got cleared |
|---|---|
| Sep 12 | Refresh Camofox Browser dependencies; add the Bun owner maintenance workflow |
| Sep 30 | Three dependency commits: vulnerable transitive packages (twice) and `adm-zip` in the `npm_and_yarn` group across one directory |
| Oct 3 | Restore upstream `SESSION_TIMEOUT_MS` semantics — my patch had quietly changed the meaning |
| Oct 23 | Clear all Dependabot security alerts for 1.19 |
| Oct 23 · 24 · 30 | Bun auditing sweeps |
| Nov 4 | *Bun Forced Maintanance, Breaking Changes* — the toolchain itself moved |
| Nov 8 | Clear npm audit for 1.19 (bump `fast-uri`, `qs`; refresh lockfile) |
| Nov 9 | Clear all Dependabot alerts |
| Nov 28 | Merge `upstream/master` (v1.19.0) |
| Nov 29 | Clear the merged tree's audit **and lock drift** |
| Dec 2 | Bun auditing |

Six upstream merges between September 22 and November 28, including the v1.18.1 patch release and v1.19.0. That cadence is the point: an advisory lands, the tree goes back to zero alerts, and the merge that follows carries a lockfile that has been re-checked rather than one that has been *assumed*. In an npm world where a transitive package goes bad most weeks, "we ran audit in CI once" is not a control. A fork with a date on every clearance is.

## November 29: the two surfaces finally meet

Once the security floor was boring, the drift could be fixed, and it fit in one day:

| Commit | What it does |
|---|---|
| Port network capture, HAR export, console buffers, geo/proxy profiles | Brings the server capabilities the sibling line already had |
| Hover route, plus `server_status`, `get_stats`, `close_session` | Three tools an agent needs to stop guessing about its own browser |
| Eight composite tools that collapse multi-step flows into one call | Fewer round trips, fewer chances to desync |
| Element scrolling, blob inlining, asset-kind listing | The parts that make "read this page" one instruction |
| Drop the doubled `camofox_` tool-name prefix, match the sibling adapter's names | One tool vocabulary instead of two dialects |
| Prove network capture, HAR and console buffers against live Camofox | e2e, not unit, on the thing that matters |

The naming commit is the one that tells you what the quarter was actually about. A doubled prefix is what happens when two adapters grow from the same seed and nobody reconciles them; an agent that sees `camofox_camoufox_navigate` will use it less well than one that sees a clean name, and two harnesses calling two vocabularies is how a shared browser becomes two products. Matching the sibling adapter's names collapsed that. The composite tools are the second half of the same argument: multi-step flows belong behind one call, because every step is a place where a model can stall.

## What a fork like this buys

Nothing glamorous. A browser server that stays current with its upstream, ships a tool surface both harnesses agree on, and can be pointed at an audit log instead of a vibe. The fork is where the boring guarantees live, and boring guarantees are what make the rest of the stack — the [agents](/blog/2026-07-26-librarian/), the [search](/blog/2026-08-27-localflame/), the desktop automation — safe to run unattended.

It is still called `archive--`. I have stopped correcting myself on it.

[github.com/CommanderTurtle/archive--camofox-browser](https://github.com/CommanderTurtle/archive--camofox-browser) · [github.com/CommanderTurtle/archive--camofox-mcp](https://github.com/CommanderTurtle/archive--camofox-mcp) · [github.com/jo-inc/camofox-browser](https://github.com/jo-inc/camofox-browser)

---

#### xkcd of the day, 11/29 - Tiny Squirrels #3330

![xkcd of the day](https://imgs.xkcd.com/comics/tiny_squirrels_2x.png)

[[how often should you re-audit a dependency tree]](https://github.com/advisories)

"""

let render() = file
