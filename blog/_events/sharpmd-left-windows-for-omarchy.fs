module Bl0g.EventsLeftWindowsForOmarchyMd

let file = """---
layout: post
title: "Left Windows for Omarchy: No Dual Boot, Just a Cold Partition"
author: "CommanderTurtle"
date: 2026-10-17 04:00:00 +0000
tags: [life, omarchy, hyprland, linux, powershell, wayland]
---

There was never a dual boot. For as long as the 5090 has been on this desk, Windows was the machine and WSL was the tax you paid for local models: the weights on one side of the boundary, the CUDA toolkit on the other, and a `/mnt/c` path that quietly made every file operation slower than the disk underneath it. It worked. It was also the reason a lot of my tooling was written twice, once in PowerShell and once in bash, and once in C++ for `sm_120` and once for whatever the Linux build happened to support that week.

In October the partition went cold and did not come back. Not with a ceremony &mdash; there is no "migration day" commit in any repo. The tell is that the work changed shape. In early September I built [omarchy-webapp-shell](https://github.com/CommanderTurtle/omarchy-webapp-shell) with the tagline *"usage of plugin store requires omarchy? Why not just webapp?"* &mdash; still a bridge, still arguing with the desktop. On **October 17** two things landed on the same day: the [Wayland-automation](https://github.com/CommanderTurtle/Wayland-automation) fork, and the first commit of [omarsket](https://github.com/CommanderTurtle/omarsket). One stops emulating an input layer, the other replaces it. That is the actual switch date.

## What "sovereign ecosystem" means in practice

Leaving `winget` for a distro that has opinions is not one decision, it is a pile of small ones that all point the same way:

- Packages come from `pacman` and the `oma` file manager's own updater, and a plugin is a repository you `omarchy plugin add` &mdash; source, not a signed blob you trust.
- The desktop is Hyprland, so the config is a text file I own. The window rules, the gaps, the keybinds and the bar are `git diff`-able, which is the property I actually wanted and never had on Windows.
- Nothing asks for elevation to write in my own home directory, and nothing runs a background updater that decides when I get rebooted.
- The automation stack could stop being a port. On Windows, [macrohard and macrohelp](/blog/2026-06-11-macrohard/) were an overlay driving a mouse on an OS that permits global input injection. On Wayland that permission barely exists, so the whole layer had to be re-thought &mdash; which is the [omarsket story](/blog/2026-10-26-omarsket/).

## The one thing I brought with me

PowerShell 7 stayed, because it is a genuinely handy shell to have around and I did not lose it just because the OS changed. It also walked straight into a hole: **`pwsh` on Linux hardcodes `xclip`.** There is no `xclip` on a Wayland compositor, and the clipboard needs `wl-copy`. So on October 20 I opened my mouth on [PowerShell #26832](https://github.com/PowerShell/PowerShell/issues/26832): *"xclip is annoying &mdash; still unfixed, unclosed PR. 'pwsh' as a linux shell hardcodes 'xclip'. wl-copy is needed"*, followed by a shim script that makes a `xclip`-shaped façade over `wl-copy` so the existing code path keeps working while the real fix is argued about. When a maintainer asked whether `xclip` would even function without an X compositor, the answer was: that is exactly the point, an abstraction above `xclip` is what is wanted, and a shim proves the request is not theoretical.

The thread also had GNOME 50 arriving with X11 axed and KDE's Plasma 6.8 saying the same farewell, which is a nice way to put it: the request stopped being niche sometime this year. My other contribution there was editorial &mdash; paste text as text, not as a screenshot, because OCR tools struggle and screen-reader users struggle more.

## What the move cost

Real things. Two of my engines had a Windows-only build path, one of my macros was a registry script, and about a month of evenings went into an input layer that had existed for free before. What it bought: the box now does the same thing every day, the audited browsing stack and the model stack share one scheduler, and every fix I make upstream lands on the platform people are actually moving to.

The Windows install is still on the disk. It is just not the machine.
"""

let render() = file
