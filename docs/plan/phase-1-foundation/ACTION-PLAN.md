# Phase 1 — Foundation — Action Plan

> **The working checklist for this phase.** It turns the phase plan ([README.md](README.md)) into steps that can be done one at a time and ticked off, and shows which features are really finished. Every step says why it matters, what to do, an example, when it is done, which tests prove it, and **where it comes from** in the main documents.
> Paths in the text are written from the `docs/` folder. Current step for the whole project: [`STATUS.md`](../../STATUS.md). This file is generated from `plan/tools/action-plans/` — the planner edits the data there, not this file.

**Progress:** 0 of 22 steps done.

**Contents:** 0. Before you start (the project in brief) · How to use this action plan · 1. Feature checklist · 2. Steps · 3. When the phase is done

| | |
|---|---|
| **Goal of this phase** | Build every building block for real but small, test it, and connect them into one working flow on PC, tablet and phone in 3D. |
| **Before starting** | Phase 0 is complete: content model, decision records, designs and spike results exist. |
| **When finished** | A 'walking skeleton': a naming question can be answered by voice, gets a cue and gentle feedback, and is recorded — on every 3D device, with the test gate green. |

## 0. Before you start — the project in brief

> **Read this once before the first step of the phase.** The project is being rebuilt from scratch next to an old prototype, so this section gives the whole picture: what Lumiere is, its goals, how it is built, how one moment of practice flows, how the new build differs from the old code, where the project stands, and how this phase fits in. Sections 0.1–0.5 are the same in every action plan; 0.6 and 0.7 are about this phase. If anything here disagrees with the main documents, the main documents win — tell the planner.

### 0.1 What Lumiere is, and who does what

**Lumiere helps people with aphasia and other language difficulties make measurable progress in language** — first adults after a stroke or brain injury (18–64), later children with language disorders and people who stutter. They practise the language of **real-life places**: home, city streets, shops and services (café, pharmacy, bank, doctor's reception), school, farm, transport and driving, and a real-world map. Home is only the first place.

Every object in a place knows what it is and every character can be talked to. **Lumiere** — a living orb at the bottom centre of the screen, made from the logo — is the user's daily assistant: it talks by voice or text, plans today's practice, offers help when the user pauses, notices how words are said, shows real 3D objects and follows progress. It never steals the focus from the task.

It runs on **PC (mouse and keyboard), tablet and phone in 3D first** (phases 1–4, including first person where moving the device turns the camera), then **AR on phone and tablet** (phase 5), and **XR headsets last** (phase 8) — one code base for all of them.

| Role | Who | Does | Does not |
|---|---|---|---|
| **Author** | The project owner, and for now the only tester | Decides goals and priorities, approves designs, tries every phase | Edit files (asks the planner) |
| **Planner** | A model: technical product manager and technology lead | Writes the documents, acceptance tests and designs; hands off steps; verifies reports | Write production code |
| **Implementer** | Another model — **probably you** | Builds one step at a time: tests first, then code, then the test gate, then a step report | Change goals, architecture or acceptance tests on its own |

Full rules: [`plan/00-working-agreement.md`](../00-working-agreement.md). Vision: [`VISION.md`](../../VISION.md).

### 0.2 What it must achieve — the goals

**One goal above all: P1 — users make measurable progress in language**, including on words and situations they did not practise directly, and keep it after a week without practice. Every other goal serves P1; a feature that neither practises nor measures language waits.

| IDs | Area | In one line |
|---|---|---|
| **S1–S10** | Language skills | Naming, understanding, reading, writing, pronunciation, repetition, describing and categories, sequencing, conversation (fluency later). Every activity names the skill it trains |
| **L1–L12** | Lumiere, the assistant | Plans the day, chats, notices pronunciation, offers help at the right moment, core abilities that always work offline |
| **W1–W11** | The world | Real-life places, objects that know what they are, characters to talk to, views (3D, first person, AR, headset), the map |
| **A1–A8** | Practice | Games with producing and understanding modes, Reading Room, role-play, Say it, every answer by tap, text, voice or picture, the cue ladder |
| **R1–R7** | Learning and progress | Level check, words that come back over days, personal words, honest measures, adaptivity, a report |
| **U1–U11** | Fit for the users | Aphasia-friendly language, gentle feedback, safety, age groups, accessibility, settings |
| **T1–T7** | Platforms | PC, tablet and phone (3D, then AR, headsets last), offline first, phone budget, swappable providers, English first, a design per device, effects levels |
| **E1–E8** | Engineering | Modules, content as data, tests, the test gate (E4 — local, no CI service, ADR 0006), logs, no secrets, privacy, one code base |
| **J1–J5** | Project | A personal prototype for the author first, sharing later, therapists, how planner, author and implementer work |

Every step below lists the goal IDs it serves. Full list with priorities: [`GOALS.md`](../../GOALS.md); which test proves which goal: [`plan/02-traceability.md`](../02-traceability.md).

### 0.3 How it is built — the whole picture

The new Lumiere is **modular and layered**: about 25 small modules, each with one job and its own assembly, in five layers. A module may only use the layers **below** it; modules talk to each other through **interfaces** and **events**, never by searching the scene.

```mermaid
flowchart TB
  L5["5 · Features and content<br/>activities (Naming, Find, Reading, Role-play…) · scenario packs (Home, City…) · App"]
  L4["4 · Presentation<br/>Views (3D, first person, AR, headset) · UI system · Presenters (question card, orb, reader…)"]
  L3["3 · Engines — the rules of practice, no scenes, no devices<br/>World · Interaction · Answers · Activities · Dialogue · Reading · Learner · Assistant · Settings"]
  L2["2 · Services — each behind an interface, with a fake for tests<br/>Speech output · Speech input · Pronunciation · AI gateway · Vision · Hands · Maps · Models"]
  L1["1 · Core<br/>domain types · events · logging · config · Persistence · Content"]
  L5 --> L4 --> L3 --> L2 --> L1
```

```
Assets/Lumiere/                 ← ALL new code, and only new code
  Core/ Persistence/ Content/   ← layer 1   (Lumiere.Core, Lumiere.Persistence, Lumiere.Content)
  Services/                     ← layer 2   (Lumiere.Speech.Output, Lumiere.AI, …)
  Engines/                      ← layer 3   (Lumiere.Activities, Lumiere.Learner, …)
  Presentation/                 ← layer 4   (Lumiere.Views, Lumiere.UI, Lumiere.Presenters)
  Features/                     ← layer 5   (Lumiere.Activities.<Name>, Lumiere.App)
  Scenarios/                    ← content packs: Home/, City/, … (no code, or very little)
  Tests/                        ← one EditMode test assembly per module; PlayMode suites for flows
```

**The rules that every step must respect** ([`ARCHITECTURE.md`](../../ARCHITECTURE.md) §2, §5):

1. **One assembly per module; dependencies point downward only.** An architecture test fails the gate otherwise.
2. **Logic in plain C#, Unity at the edges.** Engines have no `MonoBehaviour`s; MonoBehaviours only present and connect.
3. **Every outside capability behind an interface with a fake** (speech, AI, vision, maps). The whole app can run on fakes, offline.
4. **Content is data.** No object, word, prompt or line of dialogue in code — it lives in content packs, checked by the validator.
5. **Nothing knows about a particular place or device.** No "kitchen" in an engine; no `if (phone)` in a feature — a *platform profile* chooses rig, inputs and layouts.
6. **No scene lookups, no static mutable state, no `async void`; a cancellation token on every async call.**
7. **Tests first, then code, then the local test gate** ([`plan/01-testing-standard.md`](../01-testing-standard.md)).

**Technology:** Unity 6000.3 · URP (Render Graph) · Input System only · VContainer (wiring) · UniTask (async) · MessagePipe behind `IEventBus` (events) · ScriptableObjects + Addressables (content) · JSON Lines files behind `IEvidenceStore` (progress) · UI Toolkit (screens) · sherpa-onnx (on-device voice and recognition) · AR Foundation 6 (phase 5) · OpenXR (phase 8). Each lasting decision has a record in [`adr/`](../../adr/README.md).

### 0.4 How one moment of practice flows — the domain spine

Every game, text, role-play and chat runs on the **same chain**. If you understand this chain, you understand the project.

```mermaid
flowchart LR
  subgraph C[Content pack — data, checked by the validator]
    SC[Scenario<br/>Home] --> PL[Place<br/>Kitchen] --> EN[Entity<br/>the kettle] --> W["Word<br/>'kettle' — sounds, syllables, use, level"]
  end
  subgraph R[A round of an activity]
    PR["Prompt<br/>'What is this?'"] --> AN[Answer<br/>tap · text · voice · picture] --> CK{Correct?}
    CK -- no --> CU[Next cue<br/>use → category → first sound → first syllable → whole word] --> AN
    CK -- yes --> FB["Gentle feedback<br/>and Say it"]
  end
  W --> PR
  FB --> EV[Evidence record<br/>skill · word · cue step · answer type · time]
  EV --> LM[Learner model<br/>levels · word schedule · progress]
  LM -. "chooses the next practice" .-> PR
  LU((Lumiere)) -. "listens to events, offers help, speaks" .-> PR
```

Read it with the kettle: the Home pack says the **kitchen** has a **kettle**, named by the word **"kettle"** (sounds *k ɛ t əl*, first sound /k/, use *"You boil water in it."*). A **naming activity** shows it in the focus frame and asks *"What is this?"*. The user answers wrongly twice, so the **cue ladder** gives step 1, *"You boil water in it."*, and the user then says "kettle". Lumiere says *"Yes — kettle!"* and offers **Say it** to practise how it is said. One **evidence record** is written (skill S1 naming, word *kettle*, cue step 1, answered by voice, 6.2 s). The **learner model** uses all records for levels, for when *kettle* comes back, and for the progress screen.

The **same place** is shown through different **view rigs** — 3D overview and first person now, AR on a table in phase 5, life size in a headset in phase 8 — and the activity never knows which one is used. The forms for all this content are in [`plan/phase-0-define/content-model/`](../phase-0-define/content-model/README.md); the full domain model is in `ARCHITECTURE.md` §2b and §3.

### 0.5 New build and old prototype — do not mix them

There are **two code bases** in this Unity project. Everything in the documents is about the **new** one. The old one is a frozen reference.

| | **Old prototype** (reference only) | **New Lumiere** (what you build) |
|---|---|---|
| Where | `Assets/Scripts/` → moved to `Assets/_Legacy/` in step 1.1 → deleted piece by piece; always readable at the git tag `prototype-final` | `Assets/Lumiere/` only |
| Branch | `tts-experiment` / `main`, tagged `prototype-final` (step 0D.0) | `lumiere-v1` |
| Shape | 134 scripts, one assembly, 65 MonoBehaviours, 41 scene lookups, ~60 static fields, 20 `async void`, **no tests** | about 25 modules, one assembly each, plain C# engines, fakes, tests first |
| Source of truth | None — behaviour there is **not** a requirement | The documents in `docs/` |
| What happens to it | Each script has a verdict in [`legacy-audit.md`](../phase-0-define/legacy-audit.md): Replace, Port design, Migrate data, Reference, Keep (editor tools), Drop | — |

**Rules**

1. **New code never references, inherits from, or copies old scripts.** Test AT-1-01 fails the gate if a new assembly references legacy code. Copy-pasting a method and renaming it is still copying.
2. **Read old code only for the knowledge the audit names** in its *Kept* column (for example "Kitten integration lessons", "game design: story clues, answer modes"), then write it new to the new rules.
3. **When the old code and the documents disagree, the documents win.** If a document is silent and only the old code shows how something worked, ask the planner before you rely on it.
4. **Old content is reused as content, not through old scripts:** scenes, models, characters, animations, prompt texts, filler phrases and character bios move into content packs.
5. **Do not fix, extend or tidy the prototype.** It stays as it is at the tag.
6. **Old habits not to bring over:** singletons and static managers; `FindObjectOfType` / `GameObject.Find`; `async void`; prompts or UI built in code; the old Input Manager; one class that does flow, UI, AI and camera at once.

**Same word, different meaning.** These names appear in the old code. In the new Lumiere they mean something else, or have a new name:

| In the old code | What it was there | In the new Lumiere |
|---|---|---|
| *Task* (`FindObjectTask`, `WordNamingTask`), *game* | One whole game in one large class | An **activity** (a definition in content) run as an **activity session** made of **rounds**, on the activity engine |
| *Hint*, *glow reveal* | The game's own help | The **cue ladder** (five fixed steps) and the **focus frame** (screen section 3) |
| *Difficulty* (`FindObjectDifficultyManager`) | Story length and vocabulary settings | **Level 1–6 per skill** in the learner model; **age** is a separate tag on content |
| *Session pool* (`FindObjectSessionPool`, `WordNamingSessionPool`) | Two static caches of prepared rounds, one per game | **One generic preparation pool** with a **settings signature** (engine, voice, speed, level) |
| *Speech bubble* (`SpeechBubbleUI`) | The box with text and answer choices | **Question card** (section 4), **Lumiere panel** (section 7), **listening caption** (section 8) |
| *Focus scene* | The pure-3D Unity scene used for the tasks | **Does not exist.** One scene root per place, seen through a **view rig**. *Focus frame* is screen section 3 |
| *Scene switching* (`SceneTransitionManager`) | Loading another Unity scene to change mode | **Switching the view rig** over the same scene root, keeping the activity's state |
| `ARDialogueMode` | Camera close-ups and fades in the AR scene | Camera moves belong to **Views**. In the new code *Dialogue* means **role-play conversations** (the dialogue engine) |
| *XR*, `XR_Home` | The AR tabletop scene on the phone | **AR** = phone and tablet AR (phase 5). **XR headset** = phase 8. Phases 1–4 are **3D only** |
| `Lumier_MainController` | A singleton menu and flow controller | **App** (start-up and wiring with VContainer) and **Assistant** (Lumiere) |
| `CharacterProfileSO`, `CharacterAgent` | Character data and behaviour in one place | A **character entity** in a content pack; its voice in the **voice cast** of Speech Output |
| `TTSManager`, `ISpeechEngine`, `VoiceCast`, `KittenTtsProvider` | The newest prototype code (the Kitten voice experiment) | **Speech Output** module: the *design* carries over, the code is written anew |
| `AccessibilitySettings` | A few toggles | **Settings** module with all groups of `EXPERIENCE.md` §6 |
| `Interactive`, `CommandsCenter`, `CursorHandler` | Clicking objects with the old input | **Interaction** (pointers: mouse, touch, gaze, hands) and **Answer input** |

**The prototype as it is today (2026-12-22):** all prototype work, including the newest Kitten voice experiment (`Assets/Scripts/Speech/`, `WordNamingSessionPool.cs`, a voice-check editor tool), is committed on branch `tts-experiment` and tagged **`prototype-final`**. All of that code is prototype, however new it looks.

### 0.6 Where the project stands now

> As of **2026-12-22**. Updated by the planner together with [`STATUS.md`](../../STATUS.md); if the two ever differ, `STATUS.md` wins.

| Phase | Status | |
|---|---|---|
| [Phase 0 — Define](../phase-0-define/ACTION-PLAN.md) | 🟡 In progress — 14 of 24 steps done |  |
| [Phase 1 — Foundation](../phase-1-foundation/ACTION-PLAN.md) | ⬜ Planned | **← this action plan** |
| [Phase 2 — A Day at Home](../phase-2-day-at-home/ACTION-PLAN.md) | ⬜ Planned |  |
| [Phase 3 — Practice Breadth](../phase-3-practice-breadth/ACTION-PLAN.md) | ⬜ Planned |  |
| [Phase 4 — Personal Learning and Lumiere as Assistant](../phase-4-personal-learning/ACTION-PLAN.md) | ⬜ Planned |  |
| [Phase 5 — AR on Phone and Tablet, and the Real World](../phase-5-real-world-xr/ACTION-PLAN.md) | ⬜ Planned |  |
| [Phase 6 — More Scenarios](../phase-6-more-scenarios/ACTION-PLAN.md) | ⬜ Planned |  |
| [Phase 7 — Ready to Share](../phase-7-ready-to-share/ACTION-PLAN.md) | ⬜ Planned |  |
| [Phase 8 — XR Headsets](../phase-8-xr-headsets/ACTION-PLAN.md) | ⬜ Planned |  |

- **What exists:** the documents (vision, goals, experience, architecture, roadmap, the phase plans and these action plans); designs for every screen and device in `Design/` (storyboard, wireframes, mocks v2, the 3D orb); the content model with two validated example packs; decision records `adr/0001`–`0007`; the legacy audit; the test gate specification.
- **What does not exist yet:** any new code. There is no `Assets/Lumiere/` and no test-gate scripts yet. The tag `prototype-final` and the branch `lumiere-v1` exist (2026-12-22); all new work happens on `lumiere-v1`.
- **Decided since the main documents were written:** progress is stored as JSON Lines files with an index, not SQLite (ADR 0004); UI Toolkit with a layout per device (ADR 0005); no CI service, a local test gate (ADR 0006); one code base with platform profiles, swappable rigs and effects levels (ADR 0007); the phone-landscape dock sits at the bottom centre of the 3D side; the orb's colours follow the chosen palette; the spike phone is the author's **Pixel 10**; every capability has an **on-device and an online** version and the spikes measure both; **OpenAI is the only AI provider for now**; on-device models run on the CPU (the phone's TPU is an optional later spike); **no tablet yet**: the phone is the first priority, tablet layouts are checked in Unity's Device Simulator until a tablet is available (it will be the device of choice later).
- **Next:** the author moves the project to a short path (end of 0D.0); the spikes are handed off in the order of `plan/phase-0-define/handoff-0D.md` — Spike Recorder first, the author records the spike kit, meanwhile 0D.3 and 0D.5, then 0D.1, 0D.2, 0D.4; then phase 1 starting with step 1.1.
- **Waiting on the author:** the short project path; USB debugging on the Pixel 10; recording the spike kit (about 27 minutes, once the recorder exists); open choices in `ROADMAP.md` and `BACKLOG.md` §7.

### 0.7 This phase in context

**Builds on** (already exists when this phase starts):

- Phase 0: goals, skill map, designs, content model with validator, ADRs 0001–0007 and 0008+ from the spikes, legacy audit, test gate specification.
- Branch `lumiere-v1`, tag `prototype-final` and the short project path (0D.0).

**Leaves for later phases** (they rely on it, so keep it general):

- Every building block of layers 1–4, small but real and tested — phase 2 adds activities and content on top without changing them.
- The test gate, used by every step from now on.
- The platform profile and view rigs that AR (phase 5) and headsets (phase 8) extend.
- Lumiere's orb, layer, panel and core abilities.

**Modules this phase creates or extends:**

- Creates: `Lumiere.Core`, `Lumiere.Persistence`, `Lumiere.Content`, `Lumiere.Speech.Output`, `Lumiere.Speech.Input`, `Lumiere.Pronunciation`, `Lumiere.AI`, `Lumiere.Models`, `Lumiere.World`, `Lumiere.Interaction`, `Lumiere.Answers`, `Lumiere.Activities`, `Lumiere.Learner`, `Lumiere.Assistant`, `Lumiere.Settings`, `Lumiere.Views`, `Lumiere.UI`, `Lumiere.App` (see the phase README §4).

**Old scripts worth reading for this phase** — for knowledge only, never copied (rules in 0.5):

| Old script | What to learn from it | Used in step |
|---|---|---|
| `TTSManager.cs`, `Speech/ISpeechEngine.cs`, `Speech/VoiceCast.cs`, `Speech/KittenTtsProvider.cs`, `Speech/OpenAiSpeechEngine.cs`, `Speech/FillerVoiceCache.cs`, `OpenAI/CharacterVoiceMap.cs` | Engine-agnostic voices, one distinct voice per character, Kitten loading lessons, cache keyed by settings | 1.8 |
| `Tasks/FindObjectSessionPool.cs`, `Tasks/WordNamingSessionPool.cs` | Why prepared content needs a settings signature (stale audio after a speed change) | 1.8, 1.15 |
| `Tasks/TaskRandomizer.cs` | The task and cue types that fed the domain model | 1.15 |
| `Cursor/CursorHandler.cs`, `Interaction/CommandsCenter.cs` | Which object metadata (name, category, colour, description) became entity profiles | 1.13 |
| `MobileCameraController.cs`, `UserMovement.cs`, `ZoomCamera.cs` | Device-motion look and movement feel | 1.16 |
| `Visual Effects/GlowEffect.cs` | Glow over all renderers and material slots (for the focus frame) | 1.17 |
| `Tasks/CharacterProfileSO.cs` | Character data to migrate (names, bios, age, gender, creature) | 1.6, 1.8 |

**Watch out in this phase:**

- The prototype's speech code is the newest and looks reusable — it is still **Port design**: rewrite it behind the new interfaces, without singletons or scene lookups.
- Do not build games yet. Phase 1 has **one** test activity to prove the engine; Naming and Show me come in phase 2.
- Every service needs a fake from day one (step 1.4); a service without a fake blocks offline tests.
- The old `AccessibilitySettings` list is not the specification — `EXPERIENCE.md` §6 is.

## How to use this action plan

1. **Features first.** Section 1 lists what this phase must deliver. A feature is finished only when all its steps are done **and** the tests in *Proven by* pass.
2. **Then the steps.** Section 2 has every step in working order. Read *Why* before *What to do*; use the *Example* to check you understood it the same way.
3. **Done means verified.** The implementer sends a step report (`reports/`); the planner checks it against *Done when* and the tests, then changes the status here and in `STATUS.md`. Nobody ticks their own step.
4. **When something is unclear**, the *From* line points to the document the step was taken from — that document wins. If it is still unclear, ask the planner before building.

**Status:** ⬜ To do · 🟡 In progress · ✅ Done (verified) · ⛔ Blocked  ·  **Size:** S = up to a day · M = a few days · L = about a week  ·  **Tests:** `AT-…` = acceptance tests in the phase README §6; `RC-…` = review checks for planning work (phase 0 README §6).

## 1. Feature checklist

| # | Feature | Goals | Steps | Proven by | Status |
|---|---|---|---|---|---|
| 1 | New clean project structure with layers and modules | E1 | 1.1 | AT-1-01, AT-1-02 | ⬜ To do |
| 2 | Local test gate | E3, E4 | 1.2 | AT-1-03 | ⬜ To do |
| 3 | Core: types, events, session log | E5 | 1.3 | AT-1-04, AT-1-05 | ⬜ To do |
| 4 | Every service swappable for a fake (offline play) | T2, T4 | 1.4 | AT-1-06 | ⬜ To do |
| 5 | Progress storage with export and delete | E7, R4 | 1.5 | AT-1-07, AT-1-08 | ⬜ To do |
| 6 | Content packs and validator | E2 | 1.6, 1.7 | AT-1-09 to AT-1-11 | ⬜ To do |
| 7 | Speech output with one voice per character | T2, T4 | 1.8 | AT-1-12 to AT-1-14 | ⬜ To do |
| 8 | Speech input with expected words and dictation | A5 | 1.9 | AT-1-15, AT-1-16 | ⬜ To do |
| 9 | Pitch tracking and word check | A4 | 1.10 | AT-1-17, AT-1-18 | ⬜ To do |
| 10 | AI gateway with language and safety rules | U1, U4 | 1.11 | AT-1-19 to AT-1-21 | ⬜ To do |
| 11 | One heavy model at a time on the phone | T3 | 1.12 | AT-1-22, AT-1-23 | ⬜ To do |
| 12 | Objects in places, selectable by every pointer | W3 | 1.13 | AT-1-24, AT-1-25 | ⬜ To do |
| 13 | Answers by tap, picture, text and voice | A5 | 1.14 | AT-1-26 to AT-1-28 | ⬜ To do |
| 14 | Activity engine with cue ladder and gentle feedback | A6, U3 | 1.15 | AT-1-29 to AT-1-31 | ⬜ To do |
| 15 | 3D view and first person on every device | W6, E8 | 1.16 | AT-1-32, AT-1-46, AT-1-47 | ⬜ To do |
| 16 | UI system: palettes, effects levels, layouts per device, accessibility | T6, T7, U9 | 1.17, 1.22 | AT-1-33, AT-1-34, AT-1-41, AT-1-51, AT-1-53 | ⬜ To do |
| 17 | Lumiere: orb, layer, panel, core abilities, tap and hold | L2, L5, L8, L10–L12 | 1.18 | AT-1-35, AT-1-36, AT-1-42, AT-1-44, AT-1-45, AT-1-48 to AT-1-50, AT-1-52, AT-1-54 | ⬜ To do |
| 18 | Learner profile with age group | U7 | 1.19 | AT-1-37 | ⬜ To do |
| 19 | Settings for personal needs | U11 | 1.21 | AT-1-40, AT-1-43 | ⬜ To do |
| 20 | One full flow working end to end | — | 1.20 | AT-1-38, AT-1-39 | ⬜ To do |

*Goals* are IDs from [`GOALS.md`](../../GOALS.md); [`plan/02-traceability.md`](../02-traceability.md) shows every goal across all phases.

## 2. Steps

### Overview

| Step | Title | Owner | Size | Status |
|---|---|---|---|---|
| 1.1 | Reset the project on the new branch | Implementer | M | ⬜ To do |
| 1.2 | Build the local test gate | Implementer | S | ⬜ To do |
| 1.3 | Core: types, events, logging | Implementer | M | ⬜ To do |
| 1.4 | Composition: wire services, allow fakes | Implementer | S | ⬜ To do |
| 1.5 | Persistence: learner data and evidence | Implementer | M | ⬜ To do |
| 1.6 | Content: packs, loading and the validator | Implementer | M | ⬜ To do |
| 1.7 | Lexicon v0: 200 Home words | Implementer (planner reviews) | M | ⬜ To do |
| 1.8 | Speech output | Implementer | M | ⬜ To do |
| 1.9 | Speech input | Implementer | L | ⬜ To do |
| 1.10 | Pronunciation analysis v0 | Implementer | M | ⬜ To do |
| 1.11 | AI gateway | Implementer | M | ⬜ To do |
| 1.12 | Model runtime and scheduler | Implementer | M | ⬜ To do |
| 1.13 | World and interaction | Implementer | M | ⬜ To do |
| 1.14 | Answer input: tap, picture, text, voice | Implementer | M | ⬜ To do |
| 1.15 | Activity engine v0 | Implementer | M | ⬜ To do |
| 1.16 | Views v0: 3D and first person | Implementer | M | ⬜ To do |
| 1.17 | UI system v0 | Implementer | M | ⬜ To do |
| 1.18 | Lumiere v0: orb, layer, panel, core abilities | Implementer | M | ⬜ To do |
| 1.19 | Learner profile v0 | Implementer | S | ⬜ To do |
| 1.21 | Settings v1 | Implementer | M | ⬜ To do |
| 1.22 | Layouts per device and phone-landscape fallbacks | Implementer | M | ⬜ To do |
| 1.20 | One flow end to end | Implementer | M | ⬜ To do |

### Set-up

#### 1.1 · Reset the project on the new branch

`M` · Implementer · ⬜ To do

- **Why:** The new code must start clean and never depend on the old scripts (ADR 0001).
- **What to do:**
  - Work on branch `lumiere-v1` at the short path (both made in 0D.0); check that the tag `prototype-final` exists.
  - Delete the throw-away `Spikes/` folder of phase 0 (its results live in the reports and ADRs).
  - Create `Assets/Lumiere/` with one assembly definition per module (layout in `ARCHITECTURE.md` §5).
  - Move all old scripts to `Assets/_Legacy/` following `plan/phase-0-define/legacy-audit.md`.
  - Switch Active Input Handling to the Input System only; leave URP Compatibility Mode (Render Graph).
  - Add `.editorconfig` and code analyzers.
- **Example:** `Assets/Lumiere/Core/Lumiere.Core.asmdef` references nothing; `Lumiere.Activities` references Core, Content and the service interfaces only.
- **Done when:** An empty app starts from the new code on PC and Android, with no warnings.
- **Tests:** AT-1-01 (no legacy or upward references), AT-1-02 (input and render settings).
- **From:** `adr/0001`, `adr/0002` · `ARCHITECTURE.md` §1, §5 · `plan/phase-0-define/legacy-audit.md`

#### 1.2 · Build the local test gate

`S` · Implementer · ⬜ To do

- **Why:** From now on every step is proven by the gate before it is merged.
- **What to do:**
  - Write `tools/test-gate.ps1` (and `.sh`) exactly as specified.
  - Make it run EditMode and PlayMode suites, the coverage check and the secrets scan.
  - Print one summary line and write the result file.
- **Example:** With one deliberately failing test the gate prints `GATE FAILED 1 failing` and names it.
- **Done when:** The gate runs in under 10 minutes and reports pass or fail correctly.
- **Tests:** AT-1-03.
- **From:** `plan/01-testing-standard.md` §2 · `adr/0006`

### Core layer

#### 1.3 · Core: types, events, logging

`M` · Implementer · ⬜ To do

- **Why:** Every module uses the same basic types, talks through events, and logs what happens so sessions can be reviewed.
- **What to do:**
  - Create the domain types from `ARCHITECTURE.md` §3 (round, answer, cue step, evidence…).
  - Add an injectable clock, configuration, and a typed event bus behind `IEventBus` (MessagePipe).
  - Add logging with a per-session log file; never log secrets.
- **Example:** When an answer is checked, an `AnswerEvaluated` event is published; Lumiere's orb and the session log both receive it.
- **Done when:** Unit tests pass; a session log can be read after a run.
- **Tests:** AT-1-04, AT-1-05.
- **From:** `ARCHITECTURE.md` §3, §4 (Core) · `adr/0003` · `GOALS.md` E5

#### 1.4 · Composition: wire services, allow fakes

`S` · Implementer · ⬜ To do

- **Why:** Tests and offline play need every service (speech, AI, storage…) replaceable by a fake with one setting.
- **What to do:**
  - Set up VContainer with one app scope and child scopes for activities.
  - Register real and fake implementations for each service; choose by a setting.
- **Example:** 'Use fakes' on: a naming round plays with no network and no microphone (the fake recognizer returns 'kettle').
- **Done when:** The whole app runs on fakes.
- **Tests:** AT-1-06.
- **From:** `adr/0003` · `ARCHITECTURE.md` §2 principle 6

#### 1.5 · Persistence: learner data and evidence

`M` · Implementer · ⬜ To do

- **Why:** Progress must survive restarts and be exportable and deletable by the user.
- **What to do:**
  - Implement `IEvidenceStore` as monthly JSON Lines files with an in-memory index (ADR 0004).
  - Implement queries per skill, word and day.
  - Implement export (copy the files) and delete (remove them).
- **Example:** Ten records over three days for two skills: 'naming, last 7 days' returns exactly the six naming records, newest first.
- **Done when:** Queries, export and delete tested; start-up indexing time measured on the phone (target ≤ 200 ms).
- **Tests:** AT-1-07, AT-1-08.
- **From:** `adr/0004` · `plan/phase-0-define/content-model/evidence.schema.json` · `GOALS.md` E7, R4

#### 1.6 · Content: packs, loading and the validator

`M` · Implementer · ⬜ To do

- **Why:** All content comes from packs; a broken pack must never reach the user.
- **What to do:**
  - Create ScriptableObject types matching the content model.
  - Load a scenario pack (Addressables).
  - Port the rules of `validate.py` into an editor validator and a gate test.
- **Example:** An object pointing to a missing word makes the validator fail with 'entity home.kitchen.kettle: word.missing is not a lexicon'.
- **Done when:** The Home example pack loads; the seven broken cases from phase 0 are caught in Unity too.
- **Tests:** AT-1-09, AT-1-10.
- **From:** `plan/phase-0-define/content-model/README.md` · `GOALS.md` E2

#### 1.7 · Lexicon v0: 200 Home words

`M` · Implementer (planner reviews) · ⬜ To do

- **Why:** Phase 2's activities need real words with sounds, levels and meanings.
- **What to do:**
  - Create 200 word entries for the Home objects, with sounds, syllables, stress, first sound, category, level, age tags, a meaning and a picture or model.
  - Let the AI draft; the planner reviews a sample of 20.
- **Example:** 'kettle': sounds k ɛ t əl, 'ket·tle', stress 0, first sound /k/, level 2, 'You boil water in it.'
- **Done when:** All 200 pass the validator.
- **Tests:** AT-1-11.
- **From:** `plan/phase-0-define/content-model/README.md` §4 · `plan/phase-0-define/skill-map.md`

### Services layer

#### 1.8 · Speech output

`M` · Implementer · ⬜ To do

- **Why:** Lumiere and the characters speak every line; each character must always have the same voice, and prepared audio must never be stale.
- **What to do:**
  - Port the speech engine design (`ISpeechEngine`, Kitten on device, OpenAI online) from the prototype as knowledge, not code.
  - Give each character one fixed, distinct voice per engine (voice cast).
  - Cache prepared audio with a settings signature (engine, voice, speed).
- **Example:** Speed changed from 1.0 to 1.5: a line prepared at 1.0 is not reused; it is generated again at 1.5.
- **Done when:** Tests pass; voices audible on PC and phone.
- **Tests:** AT-1-12, AT-1-13, AT-1-14.
- **From:** `ARCHITECTURE.md` §1 (what we carry over), §4 (Speech Output) · `plan/phase-0-define/legacy-audit.md` (Speech rows)

#### 1.9 · Speech input

`L` · Implementer · ⬜ To do

- **Why:** Every answer can be spoken; unclear speech must still work, and failure must never block the user.
- **What to do:**
  - Microphone and voice activity detection.
  - Expected-word mode (choose among the round's words) and dictation mode, with the model chosen in spike 0D.1.
  - Android microphone permission flow.
  - A 'didn't catch that' path that offers the other answer types.
- **Example:** Nothing recognised within the timeout → 'I didn't catch that' and the choices, text field and Say it stay available.
- **Done when:** Saying one of five words selects it on PC and phone.
- **Tests:** AT-1-15, AT-1-16.
- **From:** `GOALS.md` A5 · `EXPERIENCE.md` §3 AX-S1, AX-S2 · ADR from 0D.1

#### 1.10 · Pronunciation analysis v0

`M` · Implementer · ⬜ To do

- **Why:** 'Say it' in phase 2 needs a word check and a pitch curve.
- **What to do:**
  - Pitch tracking and word check as chosen in spike 0D.2, in plain C#.
- **Example:** Recognised 'cap' for target 'cup' → result 'close', not 'correct'.
- **Done when:** Tested on known signals and recorded words.
- **Tests:** AT-1-17, AT-1-18.
- **From:** `GOALS.md` A4 · ADR from 0D.2

#### 1.11 · AI gateway

`M` · Implementer · ⬜ To do

- **Why:** All AI requests go through one door that enforces short, simple, safe language and a fixed reply format.
- **What to do:**
  - Prompt templates as assets; replies checked against JSON schemas.
  - Add the language rule (short sentences, common words) and safety rules to every request.
  - Caching, timeouts, offline fallback lines.
- **Example:** Reply with a missing field → rejected, the fixed fallback line is used, and the failure is logged.
- **Done when:** Golden tests pass; with no network the fallback arrives within the timeout.
- **Tests:** AT-1-19, AT-1-20, AT-1-21.
- **From:** `GOALS.md` U1, U4, T2 · `EXPERIENCE.md` §7 · ADR from 0D.3

#### 1.12 · Model runtime and scheduler

`M` · Implementer · ⬜ To do

- **Why:** On phones only one heavy model may work at a time, or the phone heats up and slows down.
- **What to do:**
  - Check model files before loading (a missing file must not crash the app).
  - Device tiers.
  - A scheduler that queues heavy work.
- **Example:** While recognition runs, speech generation waits until it stops.
- **Done when:** Recognition and speech never run their heavy parts together on the phone.
- **Tests:** AT-1-22, AT-1-23.
- **From:** `ARCHITECTURE.md` §2 (phone rule) · `GOALS.md` T3

### Engines layer

#### 1.13 · World and interaction

`M` · Implementer · ⬜ To do

- **Why:** Every object in a place must be selectable by any pointer, and the engines must be able to ask what is near what.
- **What to do:**
  - Entities in places with their affordances.
  - Spatial queries ('what is near the table').
  - One pointer interface with mouse, touch and gaze sources.
- **Example:** A cup on the table and a plate 3 m away: 'near the table' returns only the cup.
- **Done when:** Any entity in a test place can be selected by each pointer.
- **Tests:** AT-1-24, AT-1-25.
- **From:** `ARCHITECTURE.md` §4 (World, Interaction) · `GOALS.md` W3

#### 1.14 · Answer input: tap, picture, text, voice

`M` · Implementer · ⬜ To do

- **Why:** Rule 1: text and voice everywhere. Activities ask for an answer; they never read the microphone or keyboard themselves.
- **What to do:**
  - An answer request with expected answers.
  - Four providers: tap, picture, typed text (tolerant to spelling), voice.
  - Record which type was used.
- **Example:** Typed 'cupp' for 'cup' → accepted, one spelling slip recorded; typed 'cap' when 'cap' is also a choice → not accepted.
- **Done when:** One question can be answered all four ways.
- **Tests:** AT-1-26, AT-1-27, AT-1-28.
- **From:** `GOALS.md` A5 · `EXPERIENCE.md` §3 AX-L6 · Design card 'Answer input'

#### 1.15 · Activity engine v0

`M` · Implementer · ⬜ To do

- **Why:** Every game, reading and role-play runs on this engine, so cues, feedback and evidence work the same everywhere.
- **What to do:**
  - Rounds with prompts and expected answers.
  - The cue ladder in fixed order (use → category and place → first sound → first syllable → whole word).
  - The gentle feedback policy.
  - One evidence record per round.
- **Example:** Two wrong answers → cue 1 'You boil water in it', then cue 2 'It's a kitchen appliance'; when answered, cue step 2 is recorded.
- **Done when:** A test activity runs end to end with fakes.
- **Tests:** AT-1-29, AT-1-30, AT-1-31.
- **From:** `GOALS.md` A6, U3 · `plan/phase-0-define/skill-map.md` §1 (cue ladder) · `EXPERIENCE.md` §7

### Presentation and Lumiere

#### 1.16 · Views v0: 3D and first person

`M` · Implementer · ⬜ To do

- **Why:** 3D comes first on every device (AR waits for phase 5). The same place must work in the view and in first person.
- **What to do:**
  - A 3D rig over one scene root: overview view and first person.
  - PC: arrow keys or WASD with the mouse, or click a spot to go.
  - Phone and tablet: the camera turns as the device moves, with dragging as the alternative; tap a spot to go.
  - A platform profile per target picks rig, inputs and layouts.
- **Example:** Mid-round, switch to first person and rotate the phone: same question, nothing lost.
- **Done when:** Works on PC, tablet and phone; no feature code checks the device.
- **Tests:** AT-1-32, AT-1-46, AT-1-47.
- **From:** `adr/0007` · `ARCHITECTURE.md` §2c · `EXPERIENCE.md` §4, §8

#### 1.17 · UI system v0

`M` · Implementer · ⬜ To do

- **Why:** One set of components with palettes, effects levels, layouts per device and accessibility settings applied live.
- **What to do:**
  - Design tokens for the six palettes and three effects levels.
  - Components: Question card, choices, answer bar, Say it button, Lumiere panel, tiles, chip.
  - Element names = section names (`EXPERIENCE.md` §9).
  - Accessibility settings: text size, contrast, read-aloud, reduce motion, hand side.
- **Example:** Effects switched from full to solid mid-round on the phone: the glass becomes opaque at once, the round continues.
- **Done when:** Screens match the mocks on every device; contrast measured per palette.
- **Tests:** AT-1-33, AT-1-34, AT-1-51, AT-1-53.
- **From:** `adr/0005` · `EXPERIENCE.md` §3, §9 · `Design/mocks-v2/lumiere-v2.html`

#### 1.18 · Lumiere v0: orb, layer, panel, core abilities

`M` · Implementer · ⬜ To do

- **Why:** Lumiere is at the centre: always reachable, never stealing the focus, the same core abilities everywhere.
- **What to do:**
  - Port the orb shader from `Design/mocks-v2/orb3d.html` (nine states, palette colours, effects levels).
  - Tap → Lumiere layer and panel; hold about 1 s → listening (optional shortcut).
  - The nine core abilities, working offline and without the AI.
  - Offer help after a pause; one microphone at a time; the quiet dock with its clear space.
- **Example:** With the network off, 'Say it again' and 'Take a break' still work from the panel on every screen.
- **Done when:** All orb states visible; panel and core abilities work on every screen type.
- **Tests:** AT-1-35, AT-1-36, AT-1-42, AT-1-44, AT-1-45, AT-1-48, AT-1-49, AT-1-50, AT-1-52, AT-1-54.
- **From:** `GOALS.md` L2, L5, L7, L8, L10–L12 · `EXPERIENCE.md` §7, §9 · `Design/mocks-v2/orb3d.html`

#### 1.19 · Learner profile v0

`S` · Implementer · ⬜ To do

- **Why:** Content and style depend on the user's age group, easier hand and levels.
- **What to do:**
  - Profile with age group, hand, text size and level per skill (set by hand for now).
- **Example:** Age group 'adult' → only adult-tagged content is offered.
- **Done when:** Profile changes content and style.
- **Tests:** AT-1-37.
- **From:** `EXPERIENCE.md` §1, §2 · `GOALS.md` U7

#### 1.21 · Settings v1

`M` · Implementer · ⬜ To do

- **Why:** People with a language difficulty or after a stroke need to adapt the app to themselves.
- **What to do:**
  - Every setting group of `EXPERIENCE.md` §6 that phase 1 can apply: me, look, text, voices, help, hearing, moving, sessions, XR comfort, my data.
  - Live preview; one tap back to default; each setting also a Lumiere action.
- **Example:** 'Make the text bigger' said to Lumiere changes the text size exactly like the settings screen.
- **Done when:** Every setting changes the app live and survives a restart.
- **Tests:** AT-1-40, AT-1-43.
- **From:** `EXPERIENCE.md` §6 · `GOALS.md` U11 · Design card 'Settings'

#### 1.22 · Layouts per device and phone-landscape fallbacks

`M` · Implementer · ⬜ To do

- **Why:** Phones are portrait first; landscape fails in some cases and must be handled, not improvised.
- **What to do:**
  - Layouts for PC, tablet (both orientations), phone portrait and landscape.
  - The fallback rules: short screens, keyboard open, tall content, split screen, rotation lock.
- **Example:** Keyboard open in landscape → a full-width input bar above the keyboard.
- **Done when:** Every case follows its rule; nothing is cut off.
- **Tests:** AT-1-33, AT-1-41.
- **From:** `EXPERIENCE.md` §4

### Putting it together

#### 1.20 · One flow end to end

`M` · Implementer · ⬜ To do

- **Why:** Proves that the blocks really work together, not only alone.
- **What to do:**
  - A naming question: prompt → answer by voice → cue → gentle feedback → evidence record → orb states.
  - Run it with fakes and then with the real services on the phone.
- **Example:** The session log shows each stage with timings: prompt shown 0 ms, voice result 820 ms, feedback 900 ms, evidence written 905 ms.
- **Done when:** Passes with fakes and works for real on PC, tablet and phone.
- **Tests:** AT-1-38, AT-1-39.
- **From:** `plan/phase-1-foundation/README.md` §8

## 3. When the phase is done

The phase is done when every feature in section 1 is ✅, the exit criteria in [README.md](README.md) §8 are verified by the planner, and the author has tried the result. The planner then records it in `STATUS.md` and `CHANGELOG.md`, and updates section 0.6 in every action plan.
