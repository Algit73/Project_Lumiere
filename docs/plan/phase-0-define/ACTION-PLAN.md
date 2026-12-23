# Phase 0 — Define — Action Plan

> **The working checklist for this phase.** It turns the phase plan ([README.md](README.md)) into steps that can be done one at a time and ticked off, and shows which features are really finished. Every step says why it matters, what to do, an example, when it is done, which tests prove it, and **where it comes from** in the main documents.
> Paths in the text are written from the `docs/` folder. Current step for the whole project: [`STATUS.md`](../../STATUS.md). This file is generated from `plan/tools/action-plans/` — the planner edits the data there, not this file.

**Progress:** 14 of 24 steps done.

**Contents:** 0. Before you start (the project in brief) · How to use this action plan · 1. Feature checklist · 2. Steps · 3. When the phase is done

| | |
|---|---|
| **Goal of this phase** | Decide what Lumiere must achieve, how it looks on every device, and how it will be built — before any new code is written. |
| **Before starting** | Nothing. This is the starting point. |
| **When finished** | Phase 1 can start: every building block has an agreed shape, every screen has a design, and the risky technologies have been measured. |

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
| [Phase 0 — Define](../phase-0-define/ACTION-PLAN.md) | 🟡 In progress — 14 of 24 steps done | **← this action plan** |
| [Phase 1 — Foundation](../phase-1-foundation/ACTION-PLAN.md) | ⬜ Planned |  |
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

- Nothing new. The old prototype exists and is the reference (section 0.5).

**Leaves for later phases** (they rely on it, so keep it general):

- The goals with priorities and the skill map → every later phase.
- Designs for every screen and device → built in phases 1–8.
- The content model and its validator → step 1.6 and every content pack.
- Decision records and the legacy audit → step 1.1 and the module layout.
- Spike measurements and ADRs 0008+ → speech, pronunciation, AI and budget steps 1.8–1.12.

**Modules this phase creates or extends:**

- **None.** No production code is written in phase 0. The spikes are throw-away code in `Spikes/` (outside `Assets/Lumiere/`) on branch `lumiere-v1`; only their numbers and decisions are kept. The folder is deleted in step 1.1.

**Old scripts worth reading for this phase** — for knowledge only, never copied (rules in 0.5):

| Old script | What to learn from it | Used in step |
|---|---|---|
| `Speech/KittenTtsProvider.cs`, `TTSManager.cs` | How sherpa-onnx and the Kitten model are loaded on PC and Android (unpack models first, check files, never dispose while generating) | 0D.1, 0D.4 |
| `OpenAI/OpenAIBasics.cs`, `OpenAI/Instructions.cs` | What requests and prompts looked like; why hand parsing failed | 0D.3 |
| `MobileCameraController.cs`, `UserMovement.cs` | Device-motion camera and first-person movement, for the budget scene | 0D.4 |

**Watch out in this phase:**

- Spike code is **throw-away**: it may be quick and untidy, but it lives only in `Spikes/` and nothing in it is moved into `Assets/Lumiere/` later.
- Measure with the protocol and keep the raw files; a number without its raw file does not count.
- Spikes may use the sherpa-onnx plugin already in the project; do not upgrade native plugins (pin versions).

## How to use this action plan

1. **Features first.** Section 1 lists what this phase must deliver. A feature is finished only when all its steps are done **and** the tests in *Proven by* pass.
2. **Then the steps.** Section 2 has every step in working order. Read *Why* before *What to do*; use the *Example* to check you understood it the same way.
3. **Done means verified.** The implementer sends a step report (`reports/`); the planner checks it against *Done when* and the tests, then changes the status here and in `STATUS.md`. Nobody ticks their own step.
4. **When something is unclear**, the *From* line points to the document the step was taken from — that document wins. If it is still unclear, ask the planner before building.

**Status:** ⬜ To do · 🟡 In progress · ✅ Done (verified) · ⛔ Blocked  ·  **Size:** S = up to a day · M = a few days · L = about a week  ·  **Tests:** `AT-…` = acceptance tests in the phase README §6; `RC-…` = review checks for planning work (phase 0 README §6).

## 1. Feature checklist

| # | Feature | Goals | Steps | Proven by | Status |
|---|---|---|---|---|---|
| 1 | Goals confirmed with priorities | P1, all | 0A.1 | RC-0-01 | ✅ Done |
| 2 | First age group and accessibility rules chosen | U7, U9 | 0A.2, 0A.3 | — | ✅ Done |
| 3 | Every activity linked to a language skill, with levels and measures | P1, S1–S10 | 0A.4 | RC-0-02 | ✅ Done |
| 4 | Storyboards and wireframes for every device | T6, U9 | 0B.2, 0B.3 | RC-0-03, RC-0-04 | 🟡 In progress |
| 5 | Design system and Lumiere's orb | U6, L2 | 0B.5, 0B.6 | — | ✅ Done |
| 6 | Accessibility check of every design | U9 | 0B.7 | RC-0-05 | ⬜ To do |
| 7 | Content model with validated examples | E2 | 0C.1 | RC-0-06 | ✅ Done |
| 8 | Architecture agreed and decision records written | E1, E3, E8 | 0C.2, 0C.3 | RC-0-07 | ✅ Done |
| 9 | Legacy audit of all old scripts | E1 | 0C.4 | RC-0-08 | ✅ Done |
| 10 | Test gate specified | E3, E4 | 0C.5 | — | ✅ Done |
| 11 | Prototype kept as a tagged reference; branch `lumiere-v1` ready | E1 | 0D.0 | — | 🟡 In progress |
| 12 | Risky technologies measured (speech recognition, pronunciation, AI, phone budget, UI) | A4, A5, L3, T2–T4, T6 | 0D.1–0D.5 | AT-0-01 to AT-0-11 | ⬜ To do |

*Goals* are IDs from [`GOALS.md`](../../GOALS.md); [`plan/02-traceability.md`](../02-traceability.md) shows every goal across all phases.

## 2. Steps

### Overview

| Step | Title | Owner | Size | Status |
|---|---|---|---|---|
| 0A.1 | Review and prioritise the goals | Author + planner | S | ✅ Done |
| 0A.2 | Choose the first age group | Author + planner | S | ✅ Done |
| 0A.3 | Confirm the accessibility requirements | Author + planner | S | ✅ Done |
| 0A.4 | Write the skill and activity map | Planner | M | ✅ Done |
| 0B.1 | Set up the design board | Planner | S | ✅ Done |
| 0B.2 | Draw the core journeys as storyboards | Planner | M | 🟡 In progress |
| 0B.3 | Draw wireframes for every screen and device | Planner | M | 🟡 In progress |
| 0B.4 | Confirm the orientation rules | Author + planner | S | ✅ Done |
| 0B.5 | Create the design system | Planner | M | ✅ Done |
| 0B.6 | Design Lumiere's orb | Planner | M | ✅ Done |
| 0B.7 | Check every design against the accessibility rules | Planner | S | ⬜ To do |
| 0B.8 | Higher-fidelity mocks for the phase 2 screens | Planner | M | 🟡 In progress |
| 0C.1 | Define the content model | Planner | M | ✅ Done |
| 0C.2 | Agree the architecture | Author + planner | S | ✅ Done |
| 0C.3 | Write the decision records | Planner | M | ✅ Done |
| 0C.4 | Audit the old code | Planner | S | ✅ Done |
| 0C.5 | Specify the test gate | Planner | S | ✅ Done |
| 0D.0 | Prepare the reference and the branch | Author + implementer | S | 🟡 In progress |
| 0D.1 | Spike: speech recognition (with the Spike Recorder, 0D.1a) | Implementer | M | ⬜ To do |
| 0D.2 | Spike: pronunciation analysis | Implementer | M | ⬜ To do |
| 0D.3 | Spike: AI gateway | Implementer | M | ⬜ To do |
| 0D.4 | Spike: phone budget | Implementer | M | ⬜ To do |
| 0D.5 | Spike: UI on every device | Implementer | S | ⬜ To do |
| 0D.6 | List the questions for later spikes | Planner | S | ✅ Done |

### 0A — Goals and users

#### 0A.1 · Review and prioritise the goals

`S` · Author + planner · ✅ Done

- **Why:** Everything later is measured against the goals. If a goal is missing or its priority is wrong, we build the wrong thing.
- **What to do:**
  - Go through every goal in `GOALS.md` together.
  - Mark each one Must, Should or Later.
  - Add or remove goals where needed.
- **Example:** L7 'Lumiere offers help' was marked Must; W5 '3D map on the table' was marked Later.
- **Done when:** Every goal has a priority and the author has confirmed the list (2026-12-16).
- **Tests:** RC-0-01 (every goal has an ID, a priority and a phase that serves it).
- **From:** `GOALS.md` §0–§6 · `plan/02-traceability.md`

#### 0A.2 · Choose the first age group

`S` · Author + planner · ✅ Done

- **Why:** Tone, themes, rewards and content all depend on age. Designing for everyone at once would design well for no one.
- **What to do:**
  - Confirm the five age groups and how engagement differs between them.
  - Pick the group to design for first.
- **Example:** Adults (18–64) with aphasia: adult themes and a respectful tone even at the lowest language level.
- **Done when:** Adults chosen; recorded in `EXPERIENCE.md` §2 (2026-12-16).
- **Tests:** —
- **From:** `EXPERIENCE.md` §1–§2 · `GOALS.md` U7, U8

#### 0A.3 · Confirm the accessibility requirements

`S` · Author + planner · ✅ Done

- **Why:** Many users had a stroke: one-handed use, vision changes, tiredness. Accessibility has to be built in from the first screen, not added later.
- **What to do:**
  - Read the AX list (language, vision, hearing, movement, speech, fatigue, XR).
  - Decide from which phase each one applies.
- **Example:** All from phase 1, except AX-M5 (hand gestures in XR), which waits for headsets.
- **Done when:** Recorded in `EXPERIENCE.md` §3 (2026-12-16).
- **Tests:** —
- **From:** `EXPERIENCE.md` §3 · `GOALS.md` U9

#### 0A.4 · Write the skill and activity map

`M` · Planner · ✅ Done

- **Why:** Lumiere exists to make people progress. Every activity must train a named language skill and measure it, otherwise progress cannot be shown.
- **What to do:**
  - For each skill S1–S9: list the activities that train it.
  - Describe levels 1 (basic) to 6 (complex).
  - Say how success is measured and how cues are used.
- **Example:** S1 Naming, level 2: 'Name an everyday object by voice or text; cues on request.' Measured by accuracy and the cue step needed.
- **Done when:** `plan/phase-0-define/skill-map.md` written and confirmed (2026-12-16).
- **Tests:** RC-0-02 (every skill has levels and a measure; every activity names a skill).
- **From:** `plan/phase-0-define/skill-map.md` · `GOALS.md` §2 (S1–S10), P1

### 0B — Experience design (before any code)

#### 0B.1 · Set up the design board

`S` · Planner · ✅ Done

- **Why:** Designs, plans and code must talk about the same screens. One board connects every picture to its plan step.
- **What to do:**
  - Create `Design/storyboard.html` with filters by phase and by device.
  - List the cards in `Design/board-data.js`.
- **Example:** Open `Design/storyboard.html?view=2` to see every phase 2 screen.
- **Done when:** Board works offline and filters by phase and device.
- **Tests:** —
- **From:** `Design/README.md`

#### 0B.2 · Draw the core journeys as storyboards

`M` · Planner · 🟡 In progress

- **Why:** A journey shows how screens follow each other from the user's point of view, so gaps and dead ends show up early.
- **What to do:**
  - Draw five journeys as frames: first day, a naming session, reading a text, a bank role-play, switching views.
  - One version per device where they differ.
- **Example:** 'A naming session': greeting → question → Lumiere helps → Say it → summary.
- **Done when:** Five journeys on the board (four done; 'switching views' still to draw).
- **Tests:** RC-0-03 (each journey goes from start to end with no missing frame).
- **From:** `Design/storyboard.html` (Journeys)

#### 0B.3 · Draw wireframes for every screen and device

`M` · Planner · 🟡 In progress

- **Why:** The implementer builds against a picture. A screen without a design for a device would be improvised on that device.
- **What to do:**
  - Draw every screen in the inventory (`EXPERIENCE.md` §5) for each device it appears on.
  - Render them with `Design/wireframes/render.sh`.
- **Example:** The naming round exists for PC, tablet (both orientations), phone portrait and landscape, and the headset.
- **Done when:** 41 screens drawn; still to draw: XR keyboard, view switch, the redone chat.
- **Tests:** RC-0-04 (every inventory screen exists for every device it appears on).
- **From:** `EXPERIENCE.md` §4–§5 · `Design/wireframes/`

#### 0B.4 · Confirm the orientation rules

`S` · Author + planner · ✅ Done

- **Why:** Phones are held in one hand in portrait; landscape fails on short screens or with the keyboard open. The rules decide layouts.
- **What to do:**
  - Agree which devices support which orientations.
  - List the cases where phone landscape is not reliable and what happens then.
- **Example:** Keyboard open in landscape → a full-width input bar; the 3D view is hidden while typing.
- **Done when:** Recorded in `EXPERIENCE.md` §4.
- **Tests:** —
- **From:** `EXPERIENCE.md` §4

#### 0B.5 · Create the design system

`M` · Planner · ✅ Done

- **Why:** One visual language makes every screen consistent and lets palettes, effects and accessibility settings change the look in one place.
- **What to do:**
  - Compare palettes, type and shapes on `Design/design-options.html`.
  - Draw mocks v2: full-screen scene, tinted glass, focus frame, Lumiere layer, six palettes, three effects levels, section names.
- **Example:** Palette 'Warm home' tints the veil, the glass panels and the orb.
- **Done when:** Mocks v2 accepted in general (2026-12-17); refined per section when each is built.
- **Tests:** —
- **From:** `EXPERIENCE.md` §9 · `Design/mocks-v2/lumiere-v2.html` · `GOALS.md` U6, T7

#### 0B.6 · Design Lumiere's orb

`M` · Planner · ✅ Done

- **Why:** Lumiere is the centre of the app; its orb must feel alive and show clearly when it listens, thinks, speaks or offers help.
- **What to do:**
  - Turn the logo into a living orb.
  - Show all nine states.
  - Make the palette set its colours.
- **Example:** Offering help: a soft glow and 'Need a hand?' next to the orb.
- **Done when:** 3D prototype `Design/mocks-v2/orb3d.html` (2026-12-17); can be refined later.
- **Tests:** AT-1-54 checks its cost on a phone in phase 1.
- **From:** `EXPERIENCE.md` §7, §9 · `GOALS.md` L2

#### 0B.7 · Check every design against the accessibility rules

`S` · Planner · ⬜ To do

- **Why:** It is cheaper to fix a picture than a built screen.
- **What to do:**
  - Go through every wireframe and mock with the AX checklist.
  - Note and fix failures (target sizes, captions, one-handed reach, colour-only meaning, text and voice input).
- **Example:** Fail found and fixed earlier: 'hold to speak' broke AX-M3 and became 'tap to speak, tap to stop'.
- **Done when:** Checklist complete for every screen; fixes made on the board.
- **Tests:** RC-0-05.
- **From:** `EXPERIENCE.md` §3

#### 0B.8 · Higher-fidelity mocks for the phase 2 screens

`M` · Planner · 🟡 In progress

- **Why:** Phase 2 is the first real test with you; its screens should be close to final.
- **What to do:**
  - Draw in the v2 style: home and today's practice, naming, Say it, summary, progress, walkthrough.
  - For PC, tablet and phone.
- **Example:** The naming round and Lumiere's layer are already drawn in v2.
- **Done when:** Every phase 2 screen has a v2 mock for each 3D device.
- **Tests:** Compared with the built screens in AT-2-12.
- **From:** `Design/mocks-v2/` · `plan/phase-2-day-at-home/README.md`

### 0C — Technical definition

#### 0C.1 · Define the content model

`M` · Planner · ✅ Done

- **Why:** Engines must find the same data in the same shape for every place, so new places need no code and mistakes are caught early.
- **What to do:**
  - Write the forms (JSON Schemas) for packs and for evidence records.
  - Fill in two examples (Home kitchen, bank counter).
  - Write a validator with the cross-reference rules and test it with broken copies.
- **Example:** The word 'kettle' carries its sounds, syllables, stress, first sound and a simple meaning per level.
- **Done when:** `plan/phase-0-define/content-model/` — examples pass; 7 of 7 broken copies caught.
- **Tests:** RC-0-06.
- **From:** `plan/phase-0-define/content-model/README.md` · `ARCHITECTURE.md` §3 · `GOALS.md` E2

#### 0C.2 · Agree the architecture

`S` · Author + planner · ✅ Done

- **Why:** The module layout decides what can be tested and changed independently.
- **What to do:**
  - Review `ARCHITECTURE.md` (layers, modules, diagrams, technology).
- **Example:** Engines never know about scenes or devices; services sit behind interfaces with fakes.
- **Done when:** Accepted with the plans (2026-12-16).
- **Tests:** —
- **From:** `ARCHITECTURE.md`

#### 0C.3 · Write the decision records

`M` · Planner · ✅ Done

- **Why:** A decision with its reasons is not re-argued later, and a new person understands why things are the way they are.
- **What to do:**
  - Write ADRs 0001–0007: new branch, modules, composition and async, storage, UI per device, local test gate, one code base.
- **Example:** ADR 0004: progress is stored as simple files with an index instead of SQLite, because SQLite needs native libraries on every platform.
- **Done when:** `adr/0001`–`0007` written.
- **Tests:** RC-0-07.
- **From:** `adr/README.md`

#### 0C.4 · Audit the old code

`S` · Planner · ✅ Done

- **Why:** Phase 1 moves the old scripts aside; we must know what each did and what knowledge it carries over.
- **What to do:**
  - List every script in `Assets/Scripts` with what it does, a verdict and where it goes.
- **Example:** `TTSManager.cs` → Port design → Speech Output (interfaces and voice lessons carry over; code is rewritten).
- **Done when:** `plan/phase-0-define/legacy-audit.md` lists all 134 scripts.
- **Tests:** RC-0-08.
- **From:** `plan/phase-0-define/legacy-audit.md` · `ARCHITECTURE.md` §1 · `adr/0001`

#### 0C.5 · Specify the test gate

`S` · Planner · ✅ Done

- **Why:** Every step must be proven the same way before it is merged; the gate is that proof.
- **What to do:**
  - Specify the scripts, the suites in order, the Unity commands, the result file, exit codes and the time budget.
- **Example:** `tools/test-gate.ps1` prints `GATE PASSED 550 tests in 6:52` and writes `test-results/gate-….json`.
- **Done when:** `plan/01-testing-standard.md` §2.
- **Tests:** —
- **From:** `plan/01-testing-standard.md` §2 · `adr/0006`

### 0D — Feasibility spikes (implementer; scheduled by the author)

#### 0D.0 · Prepare the reference and the branch

`S` · Author + implementer · 🟡 In progress

- **Why:** The prototype must be kept exactly as it is as a reference, and the new work needs its own branch. The Android spikes also need the short folder path, because Android builds broke on the long one.
- **What to do:**
  - The author decides what happens to the uncommitted prototype work on branch `tts-experiment` (the Kitten voice experiment, `Assets/Scripts/Speech/`, the Word Naming pool): commit it or discard it.
  - Commit the new documents in `docs/` (they are not committed yet).
  - Tag that state `prototype-final`.
  - Create the branch `lumiere-v1` from the tag.
  - Move the project to a short folder path and check that it still opens and builds for Android.
- **Example:** `git tag prototype-final` on the committed experiment; `git switch -c lumiere-v1 prototype-final`; project moved to `D:\Lumiere`; an Android build of the prototype succeeds there.
- **Done when:** The tag and the branch exist; the prototype opens and runs from the tag at the short path. (2026-12-22: committed, tagged, branch `lumiere-v1` created, all pushed; only the move to the short path is left, done by the author.)
- **Tests:** — (checked by the planner: `git tag`, `git branch`, one Android build).
- **From:** `adr/0001` · `ARCHITECTURE.md` §1 (How) · section 0.5 of this action plan

#### 0D.1 · Spike: speech recognition (with the Spike Recorder, 0D.1a)

`M` · Implementer · ⬜ To do

- **Why:** Every answer can be spoken. If recognition is too slow or wrong on the phone, the whole voice design changes.
- **What to do:**
  - First (0D.1a) build the Spike Recorder on the Pixel 10 so the author can record the spike kit (`spike-kit/recording-script.md`, 235 files).
  - Build a throw-away scene (in `Assets/Spikes/0D1/`, not in `Assets/Lumiere/`).
  - Run two recognisers behind one small interface: on-device (sherpa-onnx, on the CPU) and online (OpenAI).
  - Each in two modes: expected words (choose among a few) and free dictation.
  - Measure on PC and the Pixel 10 with the author's recorded word and sentence sets from the spike kit, following the protocol.
- **Example:** The recording of 'kettle' with choices kettle, toaster, pan, jug: on-device must answer within 1 second on the Pixel 10; the online result and its time are recorded next to it.
- **Done when:** Numbers for both recognisers recorded with the raw files; ADR 0008 proposes the default and the fallback.
- **Tests:** AT-0-01, AT-0-02, AT-0-03.
- **From:** `plan/phase-0-define/handoff-0D.md` §5 · `plan/phase-0-define/spike-kit/README.md` · `plan/phase-0-define/README.md` §6 · `GOALS.md` A5, T2 · `ARCHITECTURE.md` §4 (Speech Input)

#### 0D.2 · Spike: pronunciation analysis

`M` · Implementer · ⬜ To do

- **Why:** The pronunciation coach is one of Lumiere's main differences; we must know which parts work on the device.
- **What to do:**
  - Implement pitch tracking and vowel measurement in plain C#.
  - Compare two ways to flag a wrong sound: an on-device phoneme model and an online service.
  - Measure on recorded words.
- **Example:** Say 'kettle' with a different first sound — the changed sound should be flagged.
- **Done when:** Numbers recorded; ADR 0009 proposes the approach.
- **Tests:** AT-0-04, AT-0-05, AT-0-06.
- **From:** `GOALS.md` A4, L4 · `EXPERIENCE.md` §7 (Say it)

#### 0D.3 · Spike: AI gateway

`M` · Implementer · ⬜ To do

- **Why:** Lumiere's chat, stories and actions depend on AI replies that are short, safe and in a fixed format.
- **What to do:**
  - Send requests with a JSON schema; check every reply parses.
  - Measure sentence length and word level on 20 replies.
  - Test one action call ('make the text bigger').
  - Switch provider by configuration — OpenAI is the only real provider for now, so prove the switch with a fake second provider.
- **Example:** 'Make the text bigger' in ten different wordings should produce the right action at least nine times.
- **Done when:** Numbers recorded; ADR 0010 proposes the gateway design and provider.
- **Tests:** AT-0-07, AT-0-08, AT-0-09.
- **From:** `GOALS.md` L3, L5, U1, T4 · `ARCHITECTURE.md` §4 (AI Gateway)

#### 0D.4 · Spike: phone budget

`M` · Implementer · ⬜ To do

- **Why:** Voice and recognition together could overheat the phone or slow it down.
- **What to do:**
  - Run a 3D first-person scene on the Pixel 10 for 20 minutes with voice and recognition taking turns, models on the CPU.
  - Record frame rate, memory and temperature.
- **Example:** Target: at least 30 frames per second, no heat warning, memory under 1.8 GB.
- **Done when:** Numbers recorded; ADR 0011 sets the budget.
- **Tests:** AT-0-10.
- **From:** `GOALS.md` T3 · `ARCHITECTURE.md` §2 (phone rule)

#### 0D.5 · Spike: UI on every device

`S` · Implementer · ⬜ To do

- **Why:** ADR 0005 chose UI Toolkit; we must confirm it handles our layouts, rotation and palettes.
- **What to do:**
  - Build one test screen with UI Toolkit (the naming round of mocks v2) on PC and the Pixel 10 in portrait and landscape.
  - Rotate the phone during use; open the keyboard in landscape.
  - Check tablet sizes in Unity's Device Simulator (there is no tablet yet).
- **Example:** The Question card stays readable and the round keeps its state after rotating.
- **Done when:** Screenshots per device; ADR 0005 confirmed or changed.
- **Tests:** AT-0-11.
- **From:** `adr/0005` · `EXPERIENCE.md` §4

#### 0D.6 · List the questions for later spikes

`S` · Planner · ✅ Done

- **Why:** Hands, object detection and maps are needed later; their questions are written now so nothing is forgotten.
- **What to do:**
  - Write the questions into the phase 5 and phase 8 plans.
- **Example:** Map: frame rate, memory, cost per session, attribution terms.
- **Done when:** In `plan/phase-5-real-world-xr/README.md` and `plan/phase-8-xr-headsets/README.md`.
- **Tests:** —
- **From:** —

## 3. When the phase is done

The phase is done when every feature in section 1 is ✅, the exit criteria in [README.md](README.md) §8 are verified by the planner, and the author has tried the result. The planner then records it in `STATUS.md` and `CHANGELOG.md`, and updates section 0.6 in every action plan.
