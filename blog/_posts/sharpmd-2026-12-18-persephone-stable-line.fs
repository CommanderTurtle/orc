module Bl0g.Posts.N20261218PersephoneStableLineMd

let file = """---
layout: post
title: "persephone: A Stable Line Cut in Twenty-Seven Hours"
author: "CommanderTurtle"
date: 2026-12-18 04:00:00 +0000
tags: [omp, gateway, discord, messaging, agents, commit-log]
---

[persephone](https://github.com/CommanderTurtle/persephone) is the gateway layer that lets a running agent be driven from chat — the repo description calls it `OGGGG-GCL for Oh-My-Pi`, and the mm-tools README files it as "adds omp (pi agent) gateway layer". In practice: Discord and Slack on one side, a live OMP session on the other, and a *shelf* in between that holds what the conversation is allowed to remember.

It is a fork, and the fork has a release train running through it. The tree I track carries upstream's `v0.13.0` on November 25, `v0.14.0` and `v0.14.1` on December 6 and 8 — with the usual train cargo: *feat(omp): refresh the host baseline and embedded client to OMP 19.4.6*, *fix(qualification): pin FreeRDP 3.34.1 for the Windows lane*, *feat(notifications): alert only for input requests*, three dependency bumps before lunch.

Then, on December 15 at 17:40, my own line starts:

```
Dec 15 17:40  v.0.1.0 Initial Stable Commit
Dec 16 15:28  v.0.2.0 Revision Bump
Dec 16 21:19  v.0.3.0 Revision Bump
Dec 17 20:33  Bun Auditing
```

**0.1.0, under an upstream that is shipping 0.14.1.** That is the decision in one number: I am not versioning with the train, I am cutting my own stable line on top of it. Upstream's releases are *prepare / approve / record* commits — a process. Mine is one commit called *Initial Stable Commit*, because the work was the cut, not the ceremony.

## The ten commits between the bumps

Everything between `v.0.2.0` at 15:28 and `v.0.3.0` at 21:19 on December 16:

| Time | Commit | The problem it is actually about |
|---|---|---|
| 15:57 | resolve member mentions and scope shelf tools to the conversation | retention that leaks across conversations |
| 16:00 | render bounded SVG animations as looping AVIF attachments | a transport that cannot animate, but can carry AVIF |
| 16:04 | resume personal chats in OMP workspaces and flush RPC sessions | a session that is alive in two places at once |
| 16:12 | separate team permissions and Jev policy from conversation controls | three different "who may do this" questions wearing one flag |
| 16:17 | preserve thread, mention and reply semantics across personal transports | fidelity lost in translation between two chat systems |
| 16:22 | keep live shelf history current and page recall by retained day | a memory that is stale, or is one unbounded query |
| 16:29 | **steer running OMP turns and support side questions and background tasks** | an agent that cannot be interrupted mid-thought |

That last one is the reason the gateway exists. A chat transport for an agent has three failure modes, and only one of them is about chat. **Transport fidelity**: threads, mentions and replies are load-bearing in Discord and decorative in the thing you wired it to, so *preserve thread, mention and reply semantics across personal transports* is not polish, it is the feature. **Session liveness**: without *steer running turns*, every message that arrives while the agent is thinking either queues behind a five-minute answer or starts a second agent that disagrees with the first. A side question — "what model are you on?" — should not cost a turn, and a background task should not hold the conversation hostage. **Retention**: the shelf is where the conversation's memory lives, and both of its failure modes show up in that one commit: history that goes stale while you watch, and recall that has to page *by retained day* because the alternative is reading everything.

*Separate team permissions and Jev policy from conversation controls* is the boring one that keeps the interesting ones honest. Permission to talk, permission to spend inference, and permission to change a conversation are three questions; a single `can_post` flag will happily answer yes to one and mean yes to all three.

## Two codecs, one month

*Render bounded SVG animations as looping AVIF attachments* is a small adapter commit, and it is the same instinct as [the Omarchy transcoder pull request I opened on October 22](/blog/2026-10-31-nine-repos-in-ten-days/): the formats that cost less to store keep getting left out of the menus that decide what a picture may be. In October I asked a desktop binary for AVIF output; in December I used AVIF as a delivery container for something animated, because Discord will show an AVIF and will not run my SVG.

The next commit, at 20:33 on December 17, is *Bun Auditing* — the supply-chain pass on a gateway that now holds chat credentials. After you add transports you add dependencies, and after you add dependencies a gateway is a package.json with opinions.

[github.com/CommanderTurtle/persephone](https://github.com/CommanderTurtle/persephone) · [the October ledger](/blog/2026-10-31-nine-repos-in-ten-days/) · [the inference trees](/blog/2026-11-30-two-merges-in-four-days/)

---

#### xkcd of the day, 12/18 - Monthly #3339

![xkcd of the day](https://imgs.xkcd.com/comics/monthly_2x.png)

[[the competator of Link'R that needs a DB]](https://rentry.org/what#contacts)

"""

let render() = file
