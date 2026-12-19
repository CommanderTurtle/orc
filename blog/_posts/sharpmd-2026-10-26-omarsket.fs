module Bl0g.Posts.N20261026OmarsketMd

let file = """---
layout: post
title: "omarsket: Rebuilding the Macro Engine for a Desktop That Refuses to Be Poked"
author: "CommanderTurtle"
date: 2026-10-26 04:00:00 +0000
tags: [project, omarchy, hyprland, wayland, rust, qml, automation, macrohelp]
---

On Windows, driving the desktop from a script is a given. `SendInput` exists, every application can be poked from outside, and [macrohard / macrohelp](/blog/2026-06-11-macrohard/) could treat the whole screen as a scratchpad. Wayland takes the given away: there is no global input injection, no global key grab, and no way to ask the compositor "what is under this coordinate". Which is the entire reason [omarsket](https://github.com/CommanderTurtle/omarsket) exists, and the reason it landed on the same day as a fork whose only job is to fix input.

The repo says what it is in one line: *macro schedules for Omarchy Quattro / Hyprland — a Rust task engine with a private [Wayland-automation](https://github.com/CommanderTurtle/Wayland-automation) backend, no network listener, no telemetry, no separately installed service.* It is my port of a Windows program, [Tasket++](https://github.com/AmirHammouteneEI/ScheduledPasteAndKeys) by Amir Hammoutene, to a compositor that has to be asked politely. 37 commits, `src/`, `backend/`, `qml/`, `tests/`, `scripts/`, a `manifest.json` and a `quick-start.md`. The QML front end is the part you see; the Rust engine is the part that had to be written twice because the first assumption (paste-and-keys, like the original) does not survive contact with Wayland.

## The input layer, four commits deep

The fork and omarsket share a creation date, **October 17**, and the fork's history is the honest list of what was broken about poking Hyprland from userspace:

| Date | Fix |
|---|---|
| Oct 17 | Input lifecycle, plus timed keyboard sequences (the thing a macro scheduler actually needs) |
| Oct 17 | `wtype` modifier aliases and zero-delay typing |
| Oct 20 | Wayland object ID gap causing `EPIPE` on the virtual-pointer bind |
| Oct 25 | Preserve physical key identity in virtual keyboard input |

That last one is the interesting one. A virtual keyboard can report *keysyms* or *keycodes*, and they are not the same thing: a keysym is what a key means, a keycode is where the key is. Anything that holds a modifier, autotypes a chord, or replays a timed sequence needs the physical identity, or it drifts the moment the layout is not the one you assumed. Fixing it upstream-side means omarsket gets a backend that does not lie about which key it just pressed.

## One control socket, two ways to be driven

Nothing about the engine listens on a port. The surface is a control socket, and the thing that makes it worth running under an agent stack is [macrohelp](https://github.com/CommanderTurtle/macrohelp) on the other end of it — keyboard-first for me, `macrohelp-httpd` on `127.0.0.1:7777` for the model. That HTTP daemon is not a web service; it is one hop on loopback, and it terminates into the same Registry Hub workflow the keybinds use.

The desktop-computer surface [persephone](https://github.com/CommanderTurtle/persephone) exposes on top of that is deliberately one flat function — no nested menu, no route table, no secrets in the arguments:

| action | arguments |
|---|---|
| `screenshot` | none |
| `move`, `click`, `double_click`, `right_click` | `x`, `y` |
| `drag` | `x`, `y`, `to_x`, `to_y` |
| `scroll` | direction, optional amount, optional pair `x`, `y` |
| `type` | literal text |

A model that can call that function can operate the desktop, and a model that cannot still gets a deterministic reply. The guest bridge speaks JSON lines on stdin and stdout; the guest does not need to know what a Wayland protocol is.

## Two ways to put it somewhere disposable

`apps/persephone/DESKTOP.md` documents both, and both are honest about the trust boundary.

**Option A — a Docker image with a fake screen.** Build with `--build-context macrohelp=... --build-context omarsket=...`, pin the reference sources (Macrohelp `3e301bc`, Omarsket `ea5e782`), and the image brings Chrome from Google's signed amd64 APT repository. The desktop runs unprivileged under **Xvfb and Openbox with an Omarsket X11 worker** instead of demanding Wayland on the host, the profile sets `"network": "none"`, and the container gets one guest process. That is the whole containment story: no network, one function, source hashes you can rebuild.

**Option B — a disposable Omarchy VM.** KVM/QEMU with a virtio disk and a single virtio serial port at 1280×800, a non-root account that starts Hyprland, and Macrohelp plus Omarsket installed normally. The only channel in and out is one JSON line per action: **no SSH, no clipboard integration, no host display, no shared directory and no TCP listener.** This is the option that gets *native* Omarsket input, which matters because Option A is testing an X11 shim of the thing you shipped.

The two options disagree on purpose. One is cheap and auditable, the other is faithful. I run both and trust the VM more, which is annoying and correct.

## The static editor, because the overlay is not a form

[macrohard-webui](https://github.com/CommanderTurtle/macrohard-webui) is the last piece and the smallest: a static visual editor for the Registry Hub that uses the existing Tasket/Omarsket daemons. The README is emphatic about what it is *not*: the site contains no automation engine, no telemetry, no proxy. It is a form that talks to a daemon on your own machine, built with Bun and shipped as `dist/` with relative assets so it works at a domain root or a nested route. Editing a schedule in a browser and having it fire on a compositor three processes away is the trick; the site itself does nothing clever.

## Listing it, and the label I earned

On November 2 I submitted both halves to the official [Omarchy plugin marketplace](https://github.com/omacom/omarchy-plugin-marketplace/issues/13674): [omarsket as #13674](https://github.com/omacom/omarchy-plugin-marketplace/issues/13674) and [macrohelp as #13675](https://github.com/omacom/omarchy-plugin-marketplace/issues/13675), both under Developer Tools. Both came back `validated`, `approved-and-verified` and `listed` — and `manual-setup`, with the description that says it plainly: *standard install cannot produce a functioning plugin.* That is not a rejection, it is the marketplace telling the truth about a Rust program: you `omarchy plugin add` the repo and then build once (`bash scripts/install/build-plugin.sh`, needing cargo, a C compiler and `uv`; the prerequisites are a `pacman -S --needed rust gcc uv zenity` away), and macrohelp does the same through `bash runtime/source/wld/build.sh` with `--locked`, shipping the client into `$XDG_DATA_HOME/macrohelp`. The plugin store will not hide a compiler from you, and on this desktop that is a feature rather than a papercut.

Both issues also carried `security-review-required`. A macro scheduler that can type into any window is, in the most literal sense, a privilege — and the review label is the price of admission for shipping one into a plugin store instead of keeping it in `~/.config`.

## What it is still bad at

Physical key identity is fixed; *layout* fidelity is not — a schedule that types a literal string is still at the mercy of whatever keyboard map is active at fire time. Two daemons where the Windows original was one process is a tax I pay forever. And the plugin's manual build means an upgrade is a rebuild, which is fine for me and probably not for someone who wants it to just work.

None of that is a reason to go back. The box types on itself now, an agent can drive it through one flat function, and the whole path from a schedule to a keystroke fits in one repo I maintain. That was not possible on Wayland in September.

[github.com/CommanderTurtle/omarsket](https://github.com/CommanderTurtle/omarsket) · [github.com/CommanderTurtle/Wayland-automation](https://github.com/CommanderTurtle/Wayland-automation) · [github.com/CommanderTurtle/macrohard-webui](https://github.com/CommanderTurtle/macrohard-webui) · [github.com/CommanderTurtle/persephone](https://github.com/CommanderTurtle/persephone)

---

#### xkcd of the day, 10/26 - Siege Engine #3316

![xkcd of the day](https://imgs.xkcd.com/comics/siege_engine_2x.png)

[[why does wayland make global key injection so hard]](https://wayland.app/protocols/virtual-keyboard-unstable-v1)

"""

let render() = file
