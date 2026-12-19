module Bl0g.Posts.N20261030VitalityVitBankMd

let file = """---
layout: post
title: "vitality: I Thought a Stateful JS Converter Would Be Easy"
author: "CommanderTurtle"
date: 2026-10-30 04:00:00 +0000
tags: [project, javascript, typescript, vite, wasm, static-sites, vitality]
---

I wrote about [vitality in September](/blog/2026-09-01-vitality/) as a wrapper problem: take a Node project that refuses to ship source, gift it with a build you can actually host. Four weeks later I have stopped calling it a wrapper. It is a converter, the converter is stateful, and the statefulness is what ate October.

The claim I went in with was smug: converting a pile of JavaScript into a static, self-contained page is *solved*, there are bundlers. What I had not priced in is that a bundler is only correct for inputs it was designed around. The pages I care about — [llm.shel.sh](https://llm.shel.sh/), [ocr.shel.sh](https://ocr.shel.sh), the [mk.it](/blog/2026-09-02-mk-it/) and [ln.kr](/blog/2026-09-01-ln-kr/) harnesses — are exactly the ones it was not designed around: WASM assets loaded by URL at run time, workers, import maps, self-origin scripts, and a Vite config doing real work. Each of those survives bundling only if the converter remembers something about the project while it rewrites it. Remembering things is the hard part.

## A month of patches that are all the same argument with Vite

| Date | Commit |
|---|---|
| Sep 28 | Preserve Vite configuration and hash WASM assets |
| Oct 12 | Preserve dot literals when rewriting references |
| Oct 23 | Strip `sourceMappingURL` only when it owns the whole line |
| Oct 24 | Support self-origin scripts · embed secondary-page assets in no-public wrappers · restore compact no-public builds with isolated helper pages · preserve built-site runtime modules and helper routes |
| Oct 25 | Keep inline CSP hashes valid across HTML serialization · add toolchain doctor and fingerprint Vitality builds |
| Oct 30 | Align non-inline runtime asset names across worker builds · preserve public-mode runtime loading in inline wraps · trace file-URL recipes and preserve renamed module outputs · resolve Vite library output aliases from unbuilt sources · unify runtime resource layout and binary delivery · 0.5.0, then 0.6.0 |
| Oct 31 | Deduplicate no-public script identities and validate emitted assets |

Read that column as one bug list. The WASM hash is the same bug as the file-URL recipe and the worker asset name: **the emitted filename is not the name the running code asks for**, so the page loads until something reaches for a binary and then 404s in a browser console nobody is looking at. The CSP hash is the same bug as the duplicate script identity: rewriting HTML invalidates the hashes and de-duplicating the tags is what makes them valid again, so a converter that "improves" the document can silently break the policy that was protecting it. The `sourceMappingURL` line is the most honest commit message of the month: stripping a comment is only safe when it *owns the whole line*, and until you check, you have corrupted a source map for a file you did not touch.

October 30 is five fixes and two version bumps in one day, which is what it looks like when the runtime resource layout finally gets unified instead of negotiated per case. That day is also the difference between 0.5.0 and 0.6.0, i.e. two "majors of the mind" in a single afternoon.

## Why the converter has to know things

A pure function over source text is easy. This one is not a function, it is a session:

- it reads a `vite.config.*` and must decide whether to honour it (native plugins preserved) or repair it (`--fix` selects npm's current stable Vite, including a new major);
- it records identity in the generated wrapper's `package.json` — package version, a fingerprint of the *compiled code actually running*, and the installed Vite version, because a bare version number does not identify an older linked checkout;
- it refuses to retrofit: updating Vitality never rewrites an existing wrapper's copied runtime helpers, you generate a fresh wrapper instead, which is a design decision that only exists after you have been burned by the alternative;
- it keeps backups in `.vitality/doctor-*` and relinks nothing globally, so `doctor --fix` can be run against a live site without gambling the box.

That last set landed on October 25, the same day as the CSP hash fix, and it is the moment the tool stopped being a transpiler and started being an audit with an undo.

## vit-bank, or: version control was not enough

Here is the part that looks like a mess and is actually discipline. My working directory for this project is a bank of named snapshots, each pinned to a commit hash:

```text
vit-bank/
  vit-3-prenopublic-993385f/
  vit-3-wasm-49f8104/
  vit-4-CSPFix-dc8c8ba/
  vit-5-regressionfix-bc005af/
  vit-5-usuallyworks-bd48a52/
  vit-6-yy-issue-78a1c4c/
```

Git already stores all of these. The bank exists because the failure mode of a converter is not "the build is red" — it is "the shipped page is subtly wrong in a way only the browser shows", and when that happens you want a *known-good whole tree* you can point a browser at in one second, not a bisect you run while a live site is broken. Two `vit-5` snapshots on the same day, one named `regressionfix` and one named `usuallyworks`, says the honest version: on a good day I could not tell which build was better from the diff, so I kept both and let the page decide. Naming a snapshot after the symptom (`prenopublic`, `CSPFix`, `yy-issue`) makes the bank read like a changelog written in the present tense, which is what a changelog should be when the bug is still open.

## Still debugging it, thanks

The dedupe-and-validate pass on October 31 is the current frontier, and I am one refactor away from discovering the next category of "input the bundler was not designed around". What I would tell myself in September: the WASM hashing is not one fix, it is four; the CSP problem is not the browser's fault; and budget for a snapshot bank on day one, because you will want one by day ten.

What came out of it is still worth it. Every static harness in the orbit is a wrapped project that never agreed to be shipped, and they are all served without a backend to own. I just pay for that continuously, in patches, forever. And that is the deal.

[github.com/CommanderTurtle/vitality](https://github.com/CommanderTurtle/vitality) · [llm.shel.sh](https://llm.shel.sh/) · [ocr.shel.sh](https://ocr.shel.sh)

---

#### xkcd of the day, 10/30 - Earth Sized Planets #3318

![xkcd of the day](https://imgs.xkcd.com/comics/earth_sized_planets_2x.png)

[[the lead researcher for the manhattan project v2]](https://en.wikipedia.org/wiki/Jakub_Pachocki)

"""

let render() = file
