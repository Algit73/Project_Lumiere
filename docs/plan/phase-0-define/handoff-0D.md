# Hand-off — 0D Feasibility spikes

> **For the implementer.** Written by the planner on 2026-12-22. The planner hands the spikes over **one at a time**, in the order below. This page is the reference for all of them.
> **Read first:** section 0 of [`ACTION-PLAN.md`](ACTION-PLAN.md) (the project in brief, and how the new build differs from the old prototype). **Then:** this page, [`spike-kit/README.md`](spike-kit/README.md), and the pass marks in [`README.md`](README.md) §6.

## 1. What the spikes are for

Phase 1 builds speech output, speech input, pronunciation analysis, the AI gateway and the UI for real. Before that, five questions must be answered **with numbers on the author's devices**, because the answers change the design:

| Spike | Question | Decision it feeds |
|---|---|---|
| 0D.1 | Does speech recognition understand a spoken answer well and fast enough — on the device, and through OpenAI? | ADR 0008: default recogniser and fallback (step 1.9) |
| 0D.2 | Can we measure pitch and vowels, and notice one changed sound in a word? | ADR 0009: how pronunciation is analysed (steps 1.10, 2.4, 3.12) |
| 0D.3 | Does OpenAI reliably return short, simple, well-formed replies and the right action? | ADR 0010: the AI gateway design (step 1.11) |
| 0D.4 | Can the Pixel 10 run a 3D scene with voice and recognition for 20 minutes without slowing down or overheating? | ADR 0011: the phone budget (steps 1.12, 2.10) |
| 0D.5 | Does UI Toolkit handle our layouts and rotation on PC and phone? | Confirms or changes ADR 0005 (step 1.17) |

Spike code is **throw-away**: it may be quick, but the measurements must be honest and repeatable. Only the reports, raw results and ADRs are kept.

## 2. Before the first spike

| Must be true | Who | State |
|---|---|---|
| Tag `prototype-final` and branch `lumiere-v1` exist; work happens on `lumiere-v1` | Planner | ✅ 2026-12-22 |
| The project is at a **short folder path** (Android builds broke on the long one) | Author | ⬜ |
| The OpenAI key is in the git-ignored file (`Assets/Scripts/OpenAI/OPENAI_KEY.txt`) | Author | ✅ (exists from the prototype) |
| The Pixel 10 has USB debugging on and is connected | Author | ⬜ |
| Unity 6000.3.29f1 opens the project with no errors | Implementer | ⬜ |

**Devices (decided 2026-12-22):** PC and the author's **Pixel 10**. There is **no tablet** yet: tablet layouts are checked in Unity's Device Simulator until one is available. The phone is the first priority now; the tablet will be the device of choice later.

## 3. Order of the hand-offs

```mermaid
flowchart LR
  R[0D.1a<br/>Spike Recorder] --> REC[Author records<br/>sessions A and B]
  REC --> S1[0D.1<br/>recognition]
  S1 --> S2[0D.2<br/>pronunciation]
  S1 --> S4[0D.4<br/>phone budget]
  R -. meanwhile .-> S3[0D.3<br/>AI gateway]
  R -. meanwhile .-> S5[0D.5<br/>UI]
```

1. **0D.1a: the Spike Recorder** (small), so the author can record while other spikes run.
2. **0D.3 and 0D.5** while the author records; they need no recordings.
3. **0D.1** recognition, then **0D.2** pronunciation (same recordings), then **0D.4** phone budget (uses the recogniser chosen in 0D.1).

## 4. Rules for every spike

1. **Where the code lives:** `Assets/Spikes/<ID>/` (for example `Assets/Spikes/0D1/`), each with its own assembly definition `Lumiere.Spikes.<ID>`. An assembly definition **cannot reference the prototype scripts** (they are in Assembly-CSharp), which keeps spikes independent of the old code. Read old code only as section 0.5 of the action plan allows.
2. **Nothing goes into `Assets/Lumiere/`.** That folder is created in step 1.1, when `Assets/Spikes/` is deleted.
3. **Android builds** of spikes use their own package id (`com.lumiere.spikes`) so they install next to the prototype. The prototype's `Assets/Scripts/Editor/TtsBenchmarkBuild.cs` shows how; write your own build script in the spike folder.
4. **Models** are imported through the sherpa-onnx plugin (Project Settings → Sherpa ONNX). Model files stay out of git (`.gitignore` already covers `asr-models/`, `vad-models/`, `tts-models/`). Record each model's name, URL, size and licence.
5. **Recordings** live in `SpikeData/recordings/` (git-ignored). Never commit audio.
6. **Results** go to `reports/<ID>/` in the formats of `spike-kit/README.md`, with `summary.json`. Any analysis script (Python is fine) is committed next to the results, so the planner can recompute every number.
7. **Report** with [`reports/SPIKE-TEMPLATE.md`](reports/SPIKE-TEMPLATE.md) as `reports/<ID>.md`, and the draft ADR with status *Proposed*.
8. **Commit** on `lumiere-v1`, one commit per spike: `0D.x: <summary>`. No keys in code, logs or results.
9. **Never change a pass mark or the kit to make a result pass.** A missed threshold is a valid result; the planner and author decide what follows.

> **Name trap:** in sherpa-onnx, an *"online"* recogniser means **streaming on the device** and *"offline"* means **whole-utterance on the device**. Neither uses the internet. In our documents, *online* means **through OpenAI over the internet**. In reports, write *on-device streaming*, *on-device whole-utterance* and *OpenAI*.

## 5. The spikes

### 0D.1a · Spike Recorder `S`

- **Build:** a screen on the Pixel 10 that walks through the items of `recording-script.md`, set by set: show the item (word, sentence, vowel, or the changed form, for example *"gettle"*); **Record / Stop / Play / Keep / Redo**; shuffle the order for A2 and A3; show progress (*"Session A: 37 of 160"*); allow stopping and continuing later.
- **Save:** names and format exactly as in `spike-kit/README.md` (WAV, mono, 16-bit, 16 kHz) plus `manifest.csv`, in the app's files folder; then copy them with `adb pull` to `SpikeData/recordings/`.
- **Done when:** the author has recorded both sessions and the manifest lists 235 files whose lengths look right (no empty or clipped files; check with a small script and list the result in the report).

### 0D.1 · Speech recognition `M`

- **Input:** recordings A1–A4 and B1; choices from `words.csv` (the word and its 4 distractors).
- **On-device (sherpa-onnx, CPU):** import 2–3 English candidates and quickly compare them on A1, then measure the best two fully. Start with **Moonshine** (tiny or base; whole-utterance), **Whisper** tiny.en or base.en (int8; whole-utterance) and one **streaming Zipformer** English model. Use **Silero VAD** to find the end of speech.
- **OpenAI:** the current OpenAI transcription model (record the exact ID). For expected-word mode, pass the five choices as the prompt.
- **Two modes for each recogniser:**
  - *Expected word:* recognise, then pick the closest of the 5 choices (by letters and by sounds); "nothing close enough" counts as wrong. Where a model supports biasing towards given words (hotwords), try that too.
  - *Dictation:* free text, compared with `sentences.csv` by word error rate.
- **Measure:** on PC and on the Pixel 10, feeding the recordings through the same code path; plus one short live check with the phone's microphone (10 words), to confirm that live use behaves like the files. Latency = from the end of speech (VAD) to the result. Memory and load time on the phone for AT-0-03. The hesitant set A4 is recorded with no pass mark.
- **Pass marks:** AT-0-01, AT-0-02, AT-0-03.
- **Example row:** `A2_w01.wav, moonshine-base, expected, pixel10, kettle, kettle, 1, 640`.
- **ADR 0008:** the default recogniser per mode, and the fallback (on-device versus OpenAI).

### 0D.2 · Pronunciation analysis `M`

- **Pitch (AT-0-04):** a pitch tracker (for example YIN) in plain C#. Generate pure tones at 100, 150, 200, 300 and 400 Hz in code (each must read within ±2%). Run it on A1_w01–A1_w10 and save each curve as a PNG for the author to review.
- **Vowels (AT-0-05):** first two formants (F1, F2) with LPC on B2. A sample is *in region* when F1 and F2 fall inside these adult ranges: /iː/ F1 200–450 Hz, F2 1900–3200 Hz · /ɑː/ F1 550–1000 Hz, F2 850–1500 Hz · /uː/ F1 200–500 Hz, F2 700–1800 Hz. If the author's vowels sit consistently outside, report the measured means; the planner may calibrate the regions to the speaker.
- **Changed sounds (AT-0-06):** for each pair in B3, decide whether the attempt differs from `target_sounds`, and which sound. Compare two methods:
  - *On-device:* a phoneme recogniser (for example a wav2vec2-style CTC phoneme model exported to ONNX). Find a candidate with a permissive licence and a size that fits the phone, and record both.
  - *OpenAI* (the only online provider for now): an audio-capable OpenAI model asked for the sounds that were actually said. Plain transcription is not enough: it tends to turn *"gettle"* back into *"kettle"*. Say so in the report if that is what happens.
- **Pass marks:** AT-0-04, AT-0-05, AT-0-06 (flagged in ≥ 70% of changed words, false alarms ≤ 20% of correct words).
- **ADR 0009:** how pitch, vowels and changed sounds are analysed, on-device and online.

### 0D.3 · AI gateway `M`

- **Input:** `spike-kit/ai-tests.json`.
- **Build:** a small gateway with one interface and two providers: **OpenAI** (real) and a **fake** that returns fixed replies. Switch between them by a setting only, with no code change; OpenAI is the only real provider for now. Send requests with the JSON schema as structured output, validate every reply again locally, and use the fallback when anything fails. Add timeouts and log timings, never the key.
- **Models:** run every test with the current small and the current large OpenAI chat model; record the exact IDs and the time per request.
- **Measure:** AT-0-07 (50 requests), AT-0-08 (20 naming cues: average sentence length and the share of common words using the `wordfreq` rule in the kit; the author reviews all 20), AT-0-09 (10 + 5 phrasings with the four tools).
- **ADR 0010:** the gateway design, the model for each kind of request, the timeouts and the fallback rules.

### 0D.4 · Phone budget `M`

- **Build:** a new scene with the Home art (models and prefabs only; **no prototype scripts**) and a first-person camera turned by the phone's motion. Every 30 seconds: Kitten speaks one line (CPU, as in the prototype settings), then the recogniser chosen in 0D.1 recognises one recording from `SpikeData` (fed as a file, with no microphone needed). The two must never run at the same time.
- **Measure:** 20 minutes on the Pixel 10. Each second log the frame rate, memory (the app's PSS), the Android thermal status and which model is active. Run twice: effects as in the mocks, and a lighter version.
- **Pass mark:** AT-0-10 (median ≥ 30 fps, no thermal warning, memory ≤ 1.8 GB).
- **ADR 0011:** the phone budget: frame, memory and heat limits, and the rule of one heavy model at a time.

### 0D.5 · UI on PC and phone `S`

- **Build:** one UI Toolkit screen copying the naming round from `Design/mocks-v2/lumiere-v2.html`: the Question card, four choices, the Say it button, the status chip and a placeholder for the Lumiere dock. Add switches for palette and effects level (full, light, solid).
- **Check:** PC window (landscape, resized); Pixel 10 portrait and landscape, rotating in the middle of a round (the round state must stay); landscape with the keyboard open; the tablet sizes in Unity's Device Simulator. Optionally, one world-space panel in the editor to see whether UI Toolkit's world space is usable for headsets later (screenshot only).
- **Pass mark:** AT-0-11 (screenshots per device and orientation, plus the rotation check).
- **Decision:** confirm ADR 0005, or propose a change.

## 6. When 0D is done

All six reports are verified by the planner, ADRs 0008–0011 are accepted by the author, and ADR 0005 is confirmed. Phase 0 then exits once the remaining planner work (0B.2, 0B.3, 0B.7, 0B.8) is also done, and phase 1 starts with step 1.1.
