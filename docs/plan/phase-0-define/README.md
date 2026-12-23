# Phase 0 — Define

> Status: **In progress** — 0A, 0B and 0C done; only the spikes (0D) left · Current step: `STATUS.md` · Owner: planner · Index: `plan/README.md`
> **Action plan:** [ACTION-PLAN.md](ACTION-PLAN.md) — the feature checklist and every step explained with an example, its tests and its sources. Work from it; this README stays the full specification.

## How the parts of phase 0 work together

Phase 0 has four parts. Each answers one question, and each feeds the next — and, at the end, phase 1.

| Part | Question it answers | What it produced (in this folder unless noted) |
|---|---|---|
| **0A Goals and users** | *What must Lumiere achieve, and for whom?* | Confirmed goals and priorities (`GOALS.md`); adults first (`EXPERIENCE.md`); accessibility rules; `skill-map.md` (which activity trains which language skill, levels 1–6, how success is measured) |
| **0B Experience design** | *What will the user see and do, on every device?* | Storyboards, wireframes and mocks (`Design/`); the design system; Lumiere's orb |
| **0C Technical definition** | *What shape does everything have, and how will we build and test it?* | `content-model/` (the forms for all content and for progress records); decision records (`adr/`); `legacy-audit.md` (what happens to each old script); the test gate specification (`plan/01-testing-standard.md` §2) |
| **0D Feasibility spikes** | *Do the risky technologies work on our devices?* | Measurements and new decision records (speech recognition, pronunciation, AI gateway, phone budget, UI per surface) |

```mermaid
flowchart TB
  subgraph A[0A · Goals and users]
    G[Goals and priorities]
    U[Adults first · accessibility rules]
    SK[Skill map<br/>skill → activities → levels → measures]
  end
  subgraph B[0B · Experience design]
    DS[Design system<br/>palettes, effects, section names]
    WF[Wireframes and mocks<br/>every device]
    ORB[Lumiere's orb]
  end
  subgraph C[0C · Technical definition]
    CM[Content model<br/>forms for all content + evidence]
    ADR[Decision records 0001–0007]
    LA[Legacy audit<br/>134 old scripts]
    TG[Test gate specification]
  end
  subgraph D[0D · Spikes — to do]
    SP[Speech recognition · pronunciation<br/>AI gateway · phone budget · UI]
  end
  subgraph P1[Phase 1 · Foundation]
    S11[1.1 branch and project reset]
    S12[1.2 test gate]
    S13[1.3–1.6 core, storage, content + validator]
    S18[1.8–1.12 speech, pronunciation,<br/>AI gateway, model scheduler]
    S17[1.16–1.18 views, UI system, Lumiere]
  end
  G --> SK --> CM
  U --> DS --> WF
  SK --> WF
  WF --> CM
  CM --> S13
  ADR --> S11 & S13 & S17
  LA --> S11
  TG --> S12
  SP --> ADR
  SP --> S18
  DS & WF & ORB --> S17
```

**Reading the diagram**
- The **skill map** decides which activities exist and what they measure; the **content model** gives those activities the data they need (a word's sounds for "Say it", an object's *use* for the first clue) and fixes the shape of the **evidence record** that measures progress.
- The **mocks** show what each screen needs to display; the content model makes sure that data exists (for example the parts of the kettle for "inspect up close").
- The **decision records** fix how the code is organised (0001 new branch, 0002 modules, 0003 composition, 0004 storage, 0005 UI, 0006 test gate, 0007 one code base) — phase 1 builds exactly that.
- The **legacy audit** tells step 1.1 which old scripts move to `_Legacy/` and what knowledge each carries over.
- The **test gate specification** is what step 1.2 builds first, so every later step is tested the same way.
- The **spikes** (0D) still have to confirm the risky parts; their results become decision records 0008 and onwards and shape steps 1.8–1.12.

## 1. Purpose

Agree what Lumiere must achieve, how it looks on every surface, and how it will be built — **before any new code**. Removes the risk of building the wrong thing, or the right thing the wrong way.

## 2. Goals served

| Goal | What this phase contributes |
|---|---|
| P1 | The skill and activity map ties every activity to a measurable skill |
| U1–U9 | Ages, engagement, accessibility requirements confirmed and applied to the designs |
| T6 | Designs for PC (mouse and keyboard), tablet, phone (3D and AR) and XR headsets (designed now, built last) |
| E1–E3 | Architecture, content model and test strategy agreed; ADRs written |
| A4, A5, L3, L5, T2–T4 | Spikes decide speech recognition, pronunciation, AI gateway and phone budget |
| J4 | The way of working is in place |

## 3. Entry criteria

None.

## 4. Required modules

No production modules are built. The spikes are throw-away code in a separate folder (`Spikes/`, outside `Assets/Lumiere/`) on the `lumiere-v1` branch; only their measurements and decisions are kept.

## 5. Work packages

Owner: **P** planner, **A** author, **I** implementer.

### 0A — Goals and users

| # | Step | Owner | Requirements | Done when |
|---|---|---|---|---|
| 0A.1 | Goals review | A, P | Go through `GOALS.md` together; mark each goal must / should / later | **Done 2026-12-16**: priorities confirmed |
| 0A.2 | Users and ages | A, P | Confirm the five age groups and engagement table (`EXPERIENCE.md` §2); choose the first age group | **Done 2026-12-16**: adults (18–64) first |
| 0A.3 | Accessibility requirements | A, P | Confirm the AX list; mark which apply from phase 1 | **Done 2026-12-16**: all from phase 1 except AX-M5 (phase 5) |
| 0A.4 | Skill and activity map | P, A | For each skill S1–S10: activity types, levels 1–6, measures, cue use; aligned with common speech-therapy practice | **Done 2026-12-16** (`plan/phase-0-define/skill-map.md`), confirmed as the starting assumption |

### 0B — Experience design (before code)

| # | Step | Owner | Requirements | Done when |
|---|---|---|---|---|
| 0B.1 | Design board | P | Board filters by phase and by surface (done 2026-12-15) | Board opens; filters work |
| 0B.2 | Journeys | P, A | Storyboards: first day with Lumiere; a naming session; a short text; a bank role-play; switching views — per surface where they differ | Five journeys on the board — **4 of 5 drawn** (naming session, first day, reading, bank; 2026-12-17); switching views still to draw |
| 0B.3 | Wireframes | P | Every screen in `EXPERIENCE.md` §5, for each surface it appears on | All inventory screens drawn — **41 low-fidelity screens drawn** (2026-12-17) for PC, tablet, phone, phone and tablet AR, and XR headset; still to draw: XR keyboard, view switch; the chat screen needs rework |
| 0B.4 | Orientation rules | P, A | Confirm `EXPERIENCE.md` §4 | Confirmed |
| 0B.5 | Design system v0 | P | Palette, type scale, spacing, components, age-group variants, high-contrast theme; directions compared on `Design/design-options.html` | **Done 2026-12-17**: mocks v2 accepted in general (full-screen scene, tinted glass, Lumiere layer, six palettes, effects levels, section names, dock A); refined per section when each is built |
| 0B.6 | Lumiere's orb | P | Nine states, including **offering help**, as frames (motion notes) | **3D prototype done 2026-12-17** (`Design/mocks-v2/orb3d.html`): nine states, palette colours, effects levels; to refine later (not blocking) |
| 0B.7 | Accessibility check | P | Each wireframe against the AX list | Checklist complete |
| 0B.8 | Phase 2 mocks | P | Higher-fidelity mocks of the phase 2 screens, per surface | Approved |

### 0C — Technical definition

| # | Step | Owner | Requirements | Done when |
|---|---|---|---|---|
| 0C.1 | Content model | P | Schemas for Scenario, Place, Entity, Lexicon entry, Activity definition, Text, Dialogue script, with age and level tags; examples from Home and a bank counter | **Done 2026-12-17**: `plan/phase-0-define/content-model/` (schemas, examples, validator); RC-0-06 passed |
| 0C.2 | Architecture review | A, P | `ARCHITECTURE.md` agreed | **Done**: accepted by the author with the plans (2026-12-16) |
| 0C.3 | ADRs | P | 0001 new branch in same project · 0002 module layout · 0003 composition and async · 0004 persistence · 0005 UI per surface · 0006 local test gate · 0007 one code base for every platform (`ARCHITECTURE.md` §2c) | **Done 2026-12-17**: `adr/0001`–`0007`; RC-0-07 passed |
| 0C.4 | Legacy audit | P | Each old script: purpose, what is kept as knowledge, target module, dropped | **Done 2026-12-17**: `plan/phase-0-define/legacy-audit.md`, 134 scripts; RC-0-08 passed |
| 0C.5 | Test gate specification | P | Inputs, suites, output format, result file, time target | **Done 2026-12-17**: `plan/01-testing-standard.md` §2 |

### 0D — Feasibility spikes

> Scheduling of 0D is left to the author (2026-12-16); 0B and 0C continue meanwhile.

| # | Step | Owner | Requirements | Done when |
|---|---|---|---|---|
| 0D.0 | Prepare the reference and the branch | A + I | The author decides what happens to the uncommitted prototype work on `tts-experiment` (commit it or discard it) and commits the new `docs/`; tag that state `prototype-final`; create the branch `lumiere-v1` from it; move the project to a short folder path (Android builds broke on the long one) | The tag and the branch exist; the prototype opens and runs from the tag at the short path |
| 0D.1 | Speech recognition | I | First a small *Spike Recorder* on the Pixel 10 so the author can record the spike kit (0D.1a); then on-device recognition (sherpa-onnx) **and** online recognition (OpenAI) in expected-word and dictation modes, PC and the Pixel 10 | Measurements meet or fail the thresholds below; ADR proposed |
| 0D.2 | Pronunciation analysis | I | Pitch (for example YIN) and vowel formants (LPC) in plain C#; compare phoneme scoring options (on-device model vs online service) | Measurements; ADR proposed |
| 0D.3 | AI gateway | I | Structured output with a JSON schema; language rule measured; one tool call; swap provider by configuration. **OpenAI is the only real provider for now**; the swap is proven with a fake second provider | Measurements; ADR proposed |
| 0D.4 | Phone budget | I | Voice + recognition on the Pixel 10 in a 3D scene for 20 minutes, models on the CPU (the default) | Measurements; ADR proposed |
| 0D.5 | UI per surface | I | UI Toolkit screen UI on PC and the Pixel 10 in both orientations; tablet sizes in Unity's Device Simulator (no tablet yet) | Screenshots per surface; ADR proposed |
| 0D.6 | Later spikes | P | Questions for hands, detection, maps written into phase 5 | Done |

## 6. Test plan

Phase 0 has no production code, so its "tests" are **review checks** for documents and designs and **measurement protocols** for spikes.

### Review checks (planner and author)

| ID | Check | Pass when |
|---|---|---|
| RC-0-01 | Goals | Every goal has an ID, a priority and at least one phase that serves it (`02-traceability.md`) |
| RC-0-02 | Skill map | Every skill has activities at levels 1 to 6 and a measure; every activity names at least one skill |
| RC-0-03 | Journeys | Each journey covers start to end with no missing frame; each frame names its step |
| RC-0-04 | Wireframes | Every inventory screen exists for every surface it appears on |
| RC-0-05 | Accessibility | Every wireframe passes the AX checklist (one-handed, target sizes, captions, no colour-only meaning, text and voice input) |
| RC-0-06 | Content model | The two examples validate against the schemas; every field has a type and a reason |
| RC-0-07 | ADRs | Each has context, options, decision, consequences |
| RC-0-08 | Legacy audit | Every script under `Assets/Scripts` appears once |

### Spike measurement protocols and thresholds

Thresholds are planner targets; if a spike misses one, the planner and author decide (change model, change design, or accept).

**Decided 2026-12-22 (author):** the spike phone is the author's **Pixel 10** (Tensor G5: one Cortex-X4 at 3.78 GHz, five Cortex-A725, two Cortex-A520; 12 GB RAM; TPU). Every capability is planned with an **on-device and an online** implementation and the spikes measure both where both exist. **OpenAI is the only AI provider for now.** On-device models run on the **CPU** (the prototype's Kitten voice already ran near real time on the CPU with 4 threads); using the TPU (LiteRT with Google's Tensor SDK, in gated beta) is an optional later spike, not a requirement. The Pixel 10 is faster than the mid-range phone of goal T3, so a weaker reference phone is measured before sharing (phase 7). **No tablet yet:** the phone is the first priority; tablet layouts are checked in Unity's Device Simulator until a tablet is available (it will be the device of choice later). **Material and instructions:** [`spike-kit/`](spike-kit/README.md) and [`handoff-0D.md`](handoff-0D.md). **Recordings:** the author records the word and sentence sets once (`spike-kit/recording-script.md`); they stay on the author's PC, git-ignored, and are reused as a fixed test set whenever a model changes.

| ID | Spike | Protocol | Pass threshold |
|---|---|---|---|
| AT-0-01 | Recognition, expected-word | 50 Home words, each said 3 times by the author, with 4 distractors each; on-device and online; PC and Pixel 10 | ≥ 90% correct for each; on-device ≤ 1.0 s from end of speech to result on the phone; online latency recorded |
| AT-0-02 | Recognition, dictation | 20 short sentences, author's voice; on-device and online | Word error rate ≤ 15% (each recorded; the better one becomes the default, the other the fallback) |
| AT-0-03 | Recognition, resources | Model loaded on the phone | ≤ 300 MB extra memory; loads in ≤ 5 s |
| AT-0-04 | Pitch | Synthetic tones 100–400 Hz, and 10 recorded words | Synthetic within ±2%; recorded curves plausible (reviewed) |
| AT-0-05 | Vowel formants | Recorded long vowels /i/, /a/, /u/ by the author, 5 each | F1/F2 land in the expected regions for each vowel in ≥ 80% of samples |
| AT-0-06 | Phoneme scoring | 20 words said correctly and with one deliberate sound change | The changed sound is flagged in ≥ 70% of changed words, false alarms ≤ 20% |
| AT-0-07 | AI structured output | 50 requests with a JSON schema | 100% parse and validate, or are caught and fall back |
| AT-0-08 | AI language rule | 20 replies to the Home naming prompt | Average sentence ≤ 12 words; ≥ 90% of words in a common-word list; reviewed by the author |
| AT-0-09 | AI tool call | 10 requests "make the text bigger" in varied words | ≥ 9 produce the right tool call |
| AT-0-10 | Phone budget | 20 minutes in a 3D first-person scene with voice and recognition alternating | ≥ 30 fps median; no thermal warning; memory ≤ 1.8 GB |
| AT-0-11 | UI per surface | One test screen on PC, phone portrait, phone landscape; tablet (both orientations) in the Device Simulator | Screenshots show correct layout; rotation keeps state |

## 7. How we make sure the checks are right

- Spike measurements are accepted only with their **raw results file** and the exact script followed (`01-testing-standard.md` §6).
- Thresholds are written **before** the spike runs (this table), so results cannot move the goalposts.
- For recognition and pronunciation, the author also listens to and checks a sample of 10 results by hand.
- Review checks are done by the planner and confirmed by the author; disagreements are written down.

## 8. Exit criteria and verification

| Exit criterion | Evidence |
|---|---|
| Goals, ages, accessibility confirmed | Marked `GOALS.md`, `EXPERIENCE.md` |
| Skill map written | `plan/phase-0-define/skill-map.md`, RC-0-02 passed |
| Journeys, wireframes, design system, orb, phase 2 mocks | Board cards with images, RC-0-03 to RC-0-05 passed |
| Content model, ADRs, legacy audit, test gate spec | `content-model/`, `legacy-audit.md` (this folder), `adr/`, `plan/01-testing-standard.md` §2; RC-0-06 to RC-0-08 passed |
| Spikes decided | Reports with raw files; AT-0-01 to AT-0-11 results; ADRs accepted |

**Achievement:** everything that shapes the foundation is decided and drawn.

## 9. Risks and open questions

| Item | Note |
|---|---|
| First age group | Decided: adults (18–64) |
| Recognition accuracy on unclear speech | Measured on clear speech now; real users later. Answer by text and tap always available |
| Phoneme scoring may need an online service | Allowed only with the key plan in phase 7; on-device first |
