# Spike kit — the material for the feasibility spikes (0D.1–0D.5)

> Prepared by the planner on 2026-12-22. Used by the implementer in the spikes; the hand-off is `plan/phase-0-define/handoff-0D.md`; the pass marks are in `plan/phase-0-define/README.md` §6.

## What it is and why it exists

A spike is a short, throw-away experiment that answers one question with numbers, such as *"does on-device speech recognition understand a spoken word within 1 second on the Pixel 10?"*. The numbers are only trustworthy if every spike is measured on **fixed, known material** with a known correct answer, and if every result is kept in the same format. This kit is that material: the words, sentences and changed sounds to record, the AI test requests, and the formats for recordings and results.

Because the material is fixed, the same test can be run again whenever a model changes (in phase 1 and later). The new result can then be compared fairly with the old one.

## How it fits together

```mermaid
flowchart LR
  K[Spike kit<br/>words · sentences · changed sounds · AI tests] --> R[Spike Recorder on the Pixel 10<br/>the author records once]
  R --> A[SpikeData/recordings/<br/>235 WAV files + manifest<br/>git-ignored]
  A --> S1[0D.1 recognition<br/>on-device and OpenAI]
  A --> S2[0D.2 pronunciation<br/>pitch · vowels · changed sounds]
  K --> S3[0D.3 AI gateway<br/>ai-tests.json · OpenAI]
  S1 & S2 & S3 --> RES[reports/0D.x/<br/>raw results CSV + summary]
  RES --> REP[Spike report<br/>reports/0D.x.md]
  REP --> ADR[ADR 0008–0011<br/>proposed decision]
```

## Files

| File | What it holds | Used by |
|---|---|---|
| `words.csv` | 50 household words (kitchen, food, living room, bathroom, bedroom), each with its category, first sound and **4 distractors**: words that sound alike (*kettle → kitten*) or belong together (*kettle → toaster*) | 0D.1 (AT-0-01), 0D.2 (AT-0-04), 0D.3 (AT-0-07) |
| `sentences.csv` | 20 short everyday sentences (at most 8 words) | 0D.1 (AT-0-02) |
| `sound-changes.csv` | 20 words, each with **one sound changed on purpose** (*kettle → "gettle"*: first sound k → g), 18 consonants and 2 vowels | 0D.2 (AT-0-06) |
| `ai-tests.json` | The language rule; 50 structured-output requests with their schema; 20 naming-cue cases with the prompt and reply schema; 4 tools, 10 ways to ask for bigger text and 5 other phrases | 0D.3 (AT-0-07 to AT-0-09) |
| `recording-script.md` | What the author records and why, in plain language (two sessions, about 27 minutes) | The author |

The distractors are deliberately hard. Some are not household objects (*kitten*, *widow*) because they test whether the recogniser confuses similar sounds. In the real activities, choices are always objects.

## Recordings: names and format

Recorded on the Pixel 10 with the *Spike Recorder* (built first in 0D.1), copied to `SpikeData/recordings/` at the project root. That folder is in `.gitignore` and is **never committed**.

| Set | File name | Count |
|---|---|---|
| A1–A3 words, three takes | `A1_w01.wav` … `A3_w50.wav` | 150 |
| A4 hesitant words | `A4_h01_w01.wav` … `A4_h10_w10.wav` | 10 |
| B1 sentences | `B1_s01.wav` … `B1_s20.wav` | 20 |
| B2 vowels | `B2_i_1.wav` … `B2_i_5.wav`, `B2_a_1.wav` …, `B2_u_1.wav` … | 15 |
| B3 changed sounds | `B3_c01_correct.wav`, `B3_c01_changed.wav` … | 40 |

- **Format:** WAV, mono, 16-bit PCM, **16 kHz** (what the recognisers expect). If the phone records at 48 kHz, resample when saving and note it in the report.
- **Manifest:** `SpikeData/recordings/manifest.csv` with the columns `file,set,item_id,expected_text,take,duration_s,recorded_at`. `expected_text` is what should be recognised (*kettle*, *the… the… kettle* counts as *kettle*, *gettle* for a changed take).
- Leave about 0.3 s of silence before and after the speech; do not trim inside the speech.

## Results: where and in what form

Raw results are small text files and **are committed**, next to the report, so the planner can recompute every number.

| Spike | Folder | Raw file columns (one row per recording or request) |
|---|---|---|
| 0D.1 | `reports/0D.1/` | `file,recogniser,mode,device,expected,recognised,correct,latency_ms` — latency is from the end of speech to the result |
| 0D.2 | `reports/0D.2/` | pitch: `file,frame_ms,f0_hz`; vowels: `file,vowel,f1_hz,f2_hz,in_region`; changed sounds: `file,word,is_changed,flagged,flagged_sound,method` |
| 0D.3 | `reports/0D.3/` | `case_id,test,model,request_ms,parsed,valid,fallback_used,reply` (+ the tool chosen for AT-0-09) |
| 0D.4 | `reports/0D.4/` | `t_s,fps,memory_mb,thermal_status,active_model` — one row per second |
| 0D.5 | `reports/0D.5/` | screenshots `<device>-<orientation>.png` and `rotation-check.md` |

Each folder also has `summary.json`: for every threshold, the measured value, the target and pass or fail.

## Rules

- **Never change the kit to make a result pass.** If an item seems unfair, say so in the report; the planner decides.
- **Exact versions:** record model names, file sizes, plugin versions and OpenAI model IDs in every report.
- **No secrets** in results or reports: the OpenAI key stays in the git-ignored files.
