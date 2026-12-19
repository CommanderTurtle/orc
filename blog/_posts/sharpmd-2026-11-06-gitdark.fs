module Bl0g.Posts.N20261106GitdarkMd

let file = """---
layout: post
title: "gitdark: .gitinclude, Unironically"
author: "CommanderTurtle"
date: 2026-11-06 04:00:00 +0000
tags: [project, git, powershell, tooling, agents]
---

It started with the dumbest possible failure: I pushed a `.env` again. [denvit](https://github.com/CommanderTurtle/denvit) is the reply to that moment, and its tagline is the sound I made — *"gahd env it, my .env was uploaded again!"* First commit on September 17 as a "safe Git history scrubber", AGPL v3 eleven days later. PowerShell, small, does one job: keep the secret file out of what goes out.

A scrubber is a band-aid with good posture. The uncomfortable question it should have raised is: *why did the file matter enough to leak?* Because it was the only copy of something I wanted to keep.

## The two histories problem

Every repo I own has a second class of file that `git status` refuses to see: agent scratch, plan and TODO notes, generated manifests, weights sidecars, private snapshots of a working tree, a Windows binary that has no business in a Linux checkout but is exactly what I need tomorrow. `.gitignore` is doing its job — and by doing its job it throws away work every day.

The obvious answer has been ridiculed for a decade, so I built it anyway: [gitdark](https://github.com/CommanderTurtle/gitdark), *the dark side of git — add `.gitinclude` to a repo unironically.* The first real commit is dated **October 22**: *add independent private and archive Git histories.* The public commit is November 6, and the two dates are the difference between a tool that exists and a tool that is safe to tell anyone about.

The contract, since "another git wrapper" is not a specification:

- the primary repo's tracked bytes, index, branch SHAs and remotes are **untouched** — gitdark is a parallel history, not a rewrite;
- `.gitinclude` is an **editable JSON array of repository-relative paths, no globs** — the selection is a file you review before the first private commit, not a pattern you hope is right;
- the private metadata lives in `.gitdark/`, and all Git metadata plus `.gitinclude` itself are excluded from the alternate snapshots, which is the recursion guard that makes this survivable;
- a sibling command, `gitdarkive`, does the blunt version: a full working-tree snapshot into `.archive`, with `gitdarkive --no` for the tracked-plus-non-ignored set, i.e. an honest archive you can diff against normal Git;
- archives and scratch are versioned as a private history (or an upstream that only I fetch), so a public-facing repo can stay byte-clean while I keep the messy part;
- on Linux, the launchers get their exec bit repaired. Sounds trivial until a "works on my machine" afternoon turns out to be a mode bit.

## Why an agent changed my mind

Ten years ago `.gitinclude` was a joke because the files it would have tracked were disposable. Agents made them not disposable. A session that leaves behind a research note, a rejected plan, a diff transcript and a cache of scraped pages is producing *the exact artefacts I later want to grep*, and every one of them is ignored by design. Nothing about the repository model changed; the value of the untracked half did.

So the tool ships an agent-facing surface, not just a CLI: a `SKILL.md` you drop into the agent's skills directory, plus README instructions written for a model that has to decide, unprompted, whether a file belongs in the private history. That is a different documentation problem than writing for a human who already knows the answer, and it is why the November 6 public commit came with *Update README.md with Agent Information* rather than a feature.

One bookkeeping note, because the calendar and the commit graph disagree here: **the repository is public on November 6 and its first commit is dated October 22.** Two weeks of a tool existing with nobody to break it. If you are reconstructing anyone's month from repository creation dates alone, that fortnight is what you lose.

## What denvit is still for

The scrubber did not get deleted. If a secret is already in history you still want a surgical tool, and the private history makes that safer rather than harder: you can archive the pre-fix state before rewriting anything. denvit is the emergency lane; gitdark is the reason you take fewer trips down it.

Both are PowerShell, both are unglamorous, and neither has a star count worth mentioning. They are the two least interesting repos I shipped this quarter and the two I use most days, which is usually how it goes.

[github.com/CommanderTurtle/gitdark](https://github.com/CommanderTurtle/gitdark) · [github.com/CommanderTurtle/denvit](https://github.com/CommanderTurtle/denvit)

---

#### xkcd of the day, 11/6 - Simulation #3321

![xkcd of the day](https://imgs.xkcd.com/comics/simulation_2x.png)

[[the lucky owners of the .ai subdomain]](https://www.gov.ai/)

"""

let render() = file
