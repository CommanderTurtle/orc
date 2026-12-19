module Bl0g.Posts.N20261201StaticWasmOcrSpeechMd

let file = """---
layout: post
title: "ppocr-wasm and speakingwasm: OCR and Speech With No Backend to Own"
author: "CommanderTurtle"
date: 2026-12-01 04:00:00 +0000
tags: [project, wasm, webgpu, ocr, tts, stt, static-sites]
---

There is a shape these projects all take: a capability everybody assumes needs a server, shipped as a directory of static files. [llm.shel.sh](https://llm.shel.sh/) is a chat harness for local models with **no database at all**; [a.shel.sh](https://a.shel.sh) is a link-compression document; [app.shel.sh/make](https://app.shel.sh/make) is conversion and OCR in one page. Two more joined the set in the last five weeks, and they are the heaviest ones yet: [ppocr-wasm](https://github.com/CommanderTurtle/ppocr-wasm) on October 27, and [speakingwasm](https://github.com/CommanderTurtle/speakingwasm) today.

| Shipped | Repo | What it does |
|---|---|---|
| Oct 27 | [ppocr-wasm](https://github.com/CommanderTurtle/ppocr-wasm) | PaddleOCR as a WASM/WebGPU runtime library; *"slightly heavier alternative to Tesseract"* |
| Oct 29 | [studio](https://github.com/CommanderTurtle/studio) | Live lyric editing on a static page, for syncing |
| Oct 30 | [muzstatic](https://github.com/CommanderTurtle/muzstatic) | Standalone MIDI sharing over link encoding |
| Nov 14 | ocr-pages · tts-pages · mllm-pages | The demo surfaces: [ocr.shel.sh](https://ocr.shel.sh), [tts.shel.sh](https://tts.shel.sh) |
| Nov 30 | screw-pages | Another Pages target, same static discipline |
| Dec 1 | [speakingwasm](https://github.com/CommanderTurtle/speakingwasm) | *"wasm up some speech with cactus and bark!"* — TTS and STT in a static page |
| Dec 8 | [linkoder](https://github.com/CommanderTurtle/linkoder) | The LnKr and MkIt API and CLI, standalone; vendors 7-Zip 26.06 WASM and ranges its npm dependencies |

## Why Paddle and not just more Tesseract

The [llm harness](/blog/2026-09-02-llm/) already shipped OCR, on tesseract WASM plus the anydoc readers. It works, and it reads like a 2010s OCR engine: confident on a scanned page, unhelpful on a screenshot with a table in it. ppocr-wasm exists because Paddle's detection-plus-recognition pipeline is a different instrument — it finds boxes first, then reads them, which is what you need for interface screenshots, dense PDFs and anything with layout you care about. The cost is stated in the repo's own description: heavier. WebGPU is the escape valve, because the CPU path is a demo and the GPU path is usable.

That is the whole architecture argument, and it is not subtle. The page is still one origin, no account, no proxy and no telemetry; the model just happens to want a `GPUCanvasContext` and will tell you when it cannot get one.

## Two speech models in one tab

speakingwasm is the same bet pointed at audio: a TTS and STT runtime library in a static page, Paradee for synthesis and Bark for recognition. Nobody looking at [tts.shel.sh](https://tts.shel.sh) sees an orchestration layer, because there isn't one — the page loads models and runs them, and the only server in the relationship is whatever CDN the files came from.

Worth saying out loud what that costs: a speech stack in a tab is *heavy*, first paint is not the interesting metric, model load is. And STT in particular is the part users judge by microphone quality they did not choose. The static constraint does not make those problems smaller. What it does is make the **trust** surface smaller: nothing to breach, nothing to bill, nothing that has an opinion about your audio.

## The boring reason this set keeps working

Every one of these is wrapped, versioned and hosted the same way — through [vitality](/blog/2026-10-30-vitality-vit-bank/), whose WASM-asset hashing fix exists precisely because a bundler will happily rename a `.wasm` file that the running code asks for by name. When the artifact *is* a model, "the build succeeded" means nothing; the page has to fetch the right bytes at the right path.

The dependency discipline is the other half. [linkoder](https://github.com/CommanderTurtle/linkoder) — the LnKr/MkIt API and CLI, which is to say a *terminal* tool with no page at all — still ended up vendoring 7-Zip as WASM and pinning its dependency ranges within days of its first commit. Even a standalone CLI learns the lesson the [browser fork](/blog/2026-11-29-camofox-browser/) learned all quarter: an unpinned tree is a scheduled outage.

## What it is for

These are not side projects pretending to be products. They are the readers and writers the agent stack calls: OCR for a screenshot someone pastes, speech for the [vox](/blog/2026-08-08-vox/) routing, link encoding for handing a document back to a human in a URL. Shipping them as pages means the capability is available from a browser on a machine I do not control, which turns out to be most machines.

No backend means no uptime to promise, no key to rotate, no queue to drain. Just a page that is heavier than it looks.

[github.com/CommanderTurtle/ppocr-wasm](https://github.com/CommanderTurtle/ppocr-wasm) · [github.com/CommanderTurtle/speakingwasm](https://github.com/CommanderTurtle/speakingwasm) · [ocr.shel.sh](https://ocr.shel.sh) · [tts.shel.sh](https://tts.shel.sh)

---

#### xkcd of the day, 12/1 - Home Advice #3331

![xkcd of the day](https://imgs.xkcd.com/comics/home_advice_2x.png)

[[can you really run an OCR model in one browser tab]](https://ocr.shel.sh)

"""

let render() = file
