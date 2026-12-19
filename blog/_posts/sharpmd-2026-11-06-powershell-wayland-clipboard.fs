module Bl0g.Posts.N20261106PowershellWaylandClipboardMd

let file = """---
layout: post
title: "Set-Clipboard Is a Dead, Non-Erroring Cmdlet on Wayland"
author: "CommanderTurtle"
date: 2026-11-06 08:00:00 +0000
categories: PowerShell Wayland Omarchy
---

**[The system clipboard silently fails to be read, via all Wayland compositors.](https://github.com/PowerShell/PowerShell/issues/26832)** That is the title of the report, opened February 15 and still open, still carrying `Issue-Enhancement` - *"the issue is more of a feature request than a bug"* - and `Needs-Triage`. Between those two labels and a working-group decision on November 4 there are nineteen comments, four of them mine, and the shape of a desktop bug that nobody can close.

## What the cmdlet is for, before what it does wrong

`Set-Clipboard` and `Get-Clipboard` exist so a pipe can cross into the graphical session. `Get-Process | Set-Clipboard` is how the output of a shell becomes something you paste into a window that has no idea a shell exists. On Windows that is plumbing. On Linux it is a subprocess call, and the failure lives entirely in that detail.

[mklement0 pinned the source](https://github.com/PowerShell/PowerShell/issues/26832#issuecomment-3905282130) on day one: `Clipboard.cs` uses **`xclip` on Linux** and `pbpaste` on macOS. `xclip` is an X11 client - it talks to the X selection owner over `$DISPLAY`. A Wayland compositor does not implement that protocol itself; the session's real clipboard is the compositor's, reached through the `wl-copy` / `wl-paste` helpers.

Then came the part that explains the silence, and it is not in the title:

> If `xclip` isn't available, PowerShell falls back to an internal, _PowerShell-only_ clipboard. That is, with `xclip` not found to be installed on a Linux distro, `Set-Clipboard foo && Get-Clipboard` works, but only because `Set-Clipboard` was the command to fill the PowerShell-only clipboard. Conversely, any clipboard provided by any other external utility will not be seen by `Get-Clipboard`.

So the cmdlet is never wrong from inside the shell. Read that again as a user on Hyprland: `Set-Clipboard` succeeds, `Get-Clipboard` returns what `Set-Clipboard` put there, your script is green, and the window you meant to paste into still holds what it held an hour ago. **A cmdlet that lies about having written is worse than one that refuses**, because an error reaches me at the pipe and a silent success reaches me in another application, later.

## What I brought

[My comment on October 20](https://github.com/PowerShell/PowerShell/issues/26832#issuecomment-6293390835) is blunt: **xclip is annoying - still unfixed, unclosed PR. `pwsh` as a linux shell hardcodes `xclip`. `wl-copy` is needed.** Then the practical options and one shim.

**The three answers I posted:**

1. **Native tools, called from the shell.** `Get-Content file | wl-copy` and `wl-paste`, instead of the cmdlets. Boring, works today.
2. **X11 or XWayland with `$DISPLAY` set:** `pacman -S xclip` and the cmdlets work, because now the binary they hardcode exists and has a server to talk to.
3. **The shim.** A script named `xclip` that speaks Wayland. My comment carries the installer: it resolves the invoking user's home, writes `$HOME/.local/bin/xclip`, and drops a line in `.bashrc`. The shim itself is `#!/bin/sh` - forward to `wl-clipboard` on Wayland, exec the real `xclip` otherwise - so `pwsh`'s hardcoded binary name resolves to something that works and stdin/stdout keep flowing. *"This fixes so stdin & out work under xclip without using anything but a fancy shim."*

The third one is the interesting shape. I cannot change what `pwsh` calls, so I change what the **name** resolves to: a `PATH` entry I own. Same costume as everything else I do [since the Windows partition went cold](/events/left-windows-for-omarchy/) - [Wayland-automation](https://github.com/CommanderTurtle/Wayland-automation) took eleven commits between August 18 and November 5, and they are all the same idea: the desktop exposes state and input through protocol objects a script cannot poke directly, so a small adapter holds the socket and exposes something ordinary instead.

## Getting argued with, and being wrong on my own machine

On November 4 the thread turned to *how* upstream should decide. [I argued](https://github.com/PowerShell/PowerShell/issues/26832#issuecomment-6645476955) that probing whether `xclip` responds is flimsy and that asking the package manager - `pacman -Q xclip` - is the more robust check, and I said the blast radius out loud: **Powershell effectively has no clipboard for all omarchy users - unless they run a shim workaround and stumbled on these very issue discussion threads.**

Then I tried my own suggestion. [November 5](https://github.com/PowerShell/PowerShell/issues/26832#issuecomment-6646043954):

> Turns out I was wrong. A package manager check isn't enough. Lol. Omarchy's hyprland shows xclip but only wl-clip is the proved working path. After shim, xclip still responds to package manager call.

Which is the actual lesson, and it is not about PowerShell. **Presence of a binary is a bad proxy for capability, and presence of a *package* is worse.** My desktop ships `xclip` because Hyprland expects XWayland apps to exist; the package database will happily confirm it; the thing that works is the one my `PATH` resolves first. Any fix that asks "is xclip installed?" will keep shipping a broken clipboard on exactly the systems where the clipboard is already broken.

The working group got there independently the same day. [SteveL-MSFT, November 4](https://github.com/PowerShell/PowerShell/issues/26832#issuecomment-6637306000):

> The @PowerShell/wg-powershell-cmdlets discussed this. We agree that for Linux, the clipboard cmdlets should use the Wayland tools if xclip is not available.

## Why the labels are the story

The issue is *labeled*, which is not the same as being *classified*. `Issue-Enhancement` says the reporter wants a feature; `Needs-Triage` says nobody has owned the category yet. From inside a shell, `Set-Clipboard` performing no operation and reporting success is a bug on every platform PowerShell supports - the contract is that it put something on the clipboard. From outside, Windows is the reference platform, Linux is supported-but-secondary, and "call a different helper depending on which display protocol is running" reads like polish.

That gap is how a nine-month difference between a shell and the desktop it runs on survives a release cycle: not malice, a category error, held in place by a label. The fix now has a name and a working group behind it. The labels are still the ones quoted at the top of this post.

## What I want, concretely

Not a Wayland port of the cmdlets. Three smaller things, in the order I would take them:

- **Resolve the helper at the session, not the package:** `WAYLAND_DISPLAY` set and `wl-copy` present → use it; else `xclip` and a live `$DISPLAY`; else say so.
- **Fail when neither answers,** non-zero and named. This is the whole complaint: today's behavior spends my afternoon in another window.
- **Say which helper carried the bytes,** so a script can log the provider instead of guessing from the distro.

Until then: `wl-copy`, `wl-paste`, and a shim named after a binary my desktop already ships and still cannot use.

---

#### xkcd of the day, 11/6 - Simulation #3321
![xkcd of the day](https://imgs.xkcd.com/comics/simulation_2x.png)
[[new is subjective]](https://www.youtube.com/watch?v=5Nv9E-rGKwY)
"""

let render() = file
