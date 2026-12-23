# Phase 6 — More Scenarios — Action Plan

> **The working checklist for this phase.** It turns the phase plan ([README.md](README.md)) into steps that can be done one at a time and ticked off, and shows which features are really finished. Every step says why it matters, what to do, an example, when it is done, which tests prove it, and **where it comes from** in the main documents.
> Paths in the text are written from the `docs/` folder. Current step for the whole project: [`STATUS.md`](../../STATUS.md). This file is generated from `plan/tools/action-plans/` — the planner edits the data there, not this file.

**Progress:** 0 of 7 steps done.

**Contents:** 0. Before you start (the project in brief) · How to use this action plan · 1. Feature checklist · 2. Steps · 3. When the phase is done

| | |
|---|---|
| **Goal of this phase** | Grow Lumiere's world with new real-life places, added as content packs, not code. |
| **Before starting** | Phase 3 is complete (activity, reading and dialogue engines proven). |
| **When finished** | City, shops and services, school, farm and transport exist as content packs; missions cross places. |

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
| [Phase 1 — Foundation](../phase-1-foundation/ACTION-PLAN.md) | ⬜ Planned |  |
| [Phase 2 — A Day at Home](../phase-2-day-at-home/ACTION-PLAN.md) | ⬜ Planned |  |
| [Phase 3 — Practice Breadth](../phase-3-practice-breadth/ACTION-PLAN.md) | ⬜ Planned |  |
| [Phase 4 — Personal Learning and Lumiere as Assistant](../phase-4-personal-learning/ACTION-PLAN.md) | ⬜ Planned |  |
| [Phase 5 — AR on Phone and Tablet, and the Real World](../phase-5-real-world-xr/ACTION-PLAN.md) | ⬜ Planned |  |
| [Phase 6 — More Scenarios](../phase-6-more-scenarios/ACTION-PLAN.md) | ⬜ Planned | **← this action plan** |
| [Phase 7 — Ready to Share](../phase-7-ready-to-share/ACTION-PLAN.md) | ⬜ Planned |  |
| [Phase 8 — XR Headsets](../phase-8-xr-headsets/ACTION-PLAN.md) | ⬜ Planned |  |

- **What exists:** the documents (vision, goals, experience, architecture, roadmap, the phase plans and these action plans); designs for every screen and device in `Design/` (storyboard, wireframes, mocks v2, the 3D orb); the content model with two validated example packs; decision records `adr/0001`–`0007`; the legacy audit; the test gate specification.
- **What does not exist yet:** any new code. There is no `Assets/Lumiere/` and no test-gate scripts yet. The tag `prototype-final` and the branch `lumiere-v1` exist (2026-12-22); all new work happens on `lumiere-v1`.
- **Decided since the main documents were written:** progress is stored as JSON Lines files with an index, not SQLite (ADR 0004); UI Toolkit with a layout per device (ADR 0005); no CI service, a local test gate (ADR 0006); one code base with platform profiles, swappable rigs and effects levels (ADR 0007); the phone-landscape dock sits at the bottom centre of the 3D side; the orb's colours follow the chosen palette; the spike phone is the author's **Pixel 10**; every capability has an **on-device and an online** version and the spikes measure both; **OpenAI is the only AI provider for now**; on-device models run on the CPU (the phone's TPU is an optional later spike); **no tablet yet**: the phone is the first priority, tablet layouts are checked in Unity's Device Simulator until a tablet is available (it will be the device of choice later).
- **Next:** the author moves the project to a short path (end of 0D.0); the spikes are handed off in the order of `plan/phase-0-define/handoff-0D.md` — Spike Recorder first, the author records the spike kit, meanwhile 0D.3 and 0D.5, then 0D.1, 0D.2, 0D.4; then phase 1 starting with step 1.1.
- **Waiting on the author:** the short project path; USB debugging on the Pixel 10; recording the spike kit (about 27 minutes, once the recorder exists); open choices in `ROADMAP.md` and `BACKLOG.md` §7.

### 0.7 This phase in context

**Builds on** (already exists when this phase starts):

- Phase 3: activity, reading and dialogue engines proven; adding by content only proven (3.13).
- Phase 5 for the map links (if done).

**Leaves for later phases** (they rely on it, so keep it general):

- A world of places for sharing (phase 7) and headsets (phase 8).

**Modules this phase creates or extends:**

- Creates: one content pack per scenario under `Scenarios/<Name>`.
- Extends: `Lumiere.Content` (pipeline), `Lumiere.Assistant` and `Lumiere.Dialogue` (missions). **No engine or service changes expected.**

**Old scripts worth reading for this phase** — for knowledge only, never copied (rules in 0.5):

| Old script | What to learn from it | Used in step |
|---|---|---|
| `City/Car.cs`, `LumiereSceneDirector.cs`, `SceneSetupConfigSO.cs` | How the old City, Farm and Class scenes were set up (their art is reused) | 6.2–6.6 |
| `Human and Animals/AnimalStateManager.cs`, `CatController.cs` | Animal animation states for the farm | 6.5 |

**Watch out in this phase:**

- A scenario commit should contain only content and art files (AT-6-02). Any code change needs the planner's approval as a general feature.
- AI drafts are never used before the author approves them.

## How to use this action plan

1. **Features first.** Section 1 lists what this phase must deliver. A feature is finished only when all its steps are done **and** the tests in *Proven by* pass.
2. **Then the steps.** Section 2 has every step in working order. Read *Why* before *What to do*; use the *Example* to check you understood it the same way.
3. **Done means verified.** The implementer sends a step report (`reports/`); the planner checks it against *Done when* and the tests, then changes the status here and in `STATUS.md`. Nobody ticks their own step.
4. **When something is unclear**, the *From* line points to the document the step was taken from — that document wins. If it is still unclear, ask the planner before building.

**Status:** ⬜ To do · 🟡 In progress · ✅ Done (verified) · ⛔ Blocked  ·  **Size:** S = up to a day · M = a few days · L = about a week  ·  **Tests:** `AT-…` = acceptance tests in the phase README §6; `RC-…` = review checks for planning work (phase 0 README §6).

## 1. Feature checklist

| # | Feature | Goals | Steps | Proven by | Status |
|---|---|---|---|---|---|
| 1 | Content pipeline: AI drafts, author review, validation | E2 | 6.1 | AT-6-01 | ⬜ To do |
| 2 | City streets | W1, W2 | 6.2 | AT-6-02, AT-6-03 | ⬜ To do |
| 3 | Shops and services | W1, W2 | 6.3 | AT-6-02, AT-6-03 | ⬜ To do |
| 4 | School | W1, W2 | 6.4 | AT-6-02, AT-6-03 | ⬜ To do |
| 5 | Farm | W1, W2 | 6.5 | AT-6-02, AT-6-03 | ⬜ To do |
| 6 | Transport and driving | W1, W2 | 6.6 | AT-6-02, AT-6-03 | ⬜ To do |
| 7 | Missions across places | W4 | 6.7 | AT-6-04 | ⬜ To do |

*Goals* are IDs from [`GOALS.md`](../../GOALS.md); [`plan/02-traceability.md`](../02-traceability.md) shows every goal across all phases.

## 2. Steps

### Overview

| Step | Title | Owner | Size | Status |
|---|---|---|---|---|
| 6.1 | Content pipeline | Implementer | M | ⬜ To do |
| 6.2 | City streets | Implementer (author approves content) | L | ⬜ To do |
| 6.3 | Shops and services | Implementer (author approves content) | L | ⬜ To do |
| 6.4 | School | Implementer (author approves content) | L | ⬜ To do |
| 6.5 | Farm | Implementer (author approves content) | L | ⬜ To do |
| 6.6 | Transport and driving | Implementer (author approves content) | L | ⬜ To do |
| 6.7 | Missions | Implementer | M | ⬜ To do |

### Making content faster

#### 6.1 · Content pipeline

`M` · Implementer · ⬜ To do

- **Why:** Each scenario needs hundreds of objects, words, texts and lines. AI can draft them, but nothing reaches the user without the author's approval and the validator.
- **What to do:**
  - AI drafts entities, words, texts and scripts in the content-model forms.
  - Every draft is marked 'unreviewed' and cannot be used.
  - The author approves or rejects in a simple review list.
  - Approved items go through the validator; new content kinds get new validator rules, each tested with a broken example.
- **Example:** 20 AI-drafted shop items → all 'unreviewed'; the author approves 18 → those 18 validate and appear; 2 are discarded.
- **Done when:** Unreviewed drafts can never be used; approved ones validate.
- **Tests:** AT-6-01.
- **From:** `plan/phase-0-define/content-model/README.md` §2, §9 · `GOALS.md` E2

### New places (each one is a content pack)

#### 6.2 · City streets

`L` · Implementer (author approves content) · ⬜ To do

- **Why:** Reading signs, following directions and finding places are everyday needs outside the home.
- **What to do:**
  - Link places to the map from phase 5 where it exists.
  - Draft the scenario's entities, words, texts and role-plays through the content pipeline (6.1); the author approves them.
  - Build its places from the shared low-poly kit (reuse the service counter where it fits).
  - Give every place at least one activity, one text and one role-play, with age and level tags.
  - Change no engine or service code. If something is truly missing, stop and ask the planner: it becomes a general feature.
- **Example:** A street with a bakery, a bus stop and a crossing; activity 'Find the bus stop'; text: the sign 'Bus 12 — every 10 minutes'; role-play: asking the way.
- **Done when:** The pack validates, plays on every device, and the commit has only content and art files.
- **Tests:** AT-6-02, AT-6-03.
- **From:** `plan/phase-6-more-scenarios/README.md` §5–§6 · `GOALS.md` W1, W2 · `ARCHITECTURE.md` §10

#### 6.3 · Shops and services

`L` · Implementer (author approves content) · ⬜ To do

- **Why:** Shops, café, pharmacy, post office, bank and doctor's reception are where the user needs language most.
- **What to do:**
  - Draft the scenario's entities, words, texts and role-plays through the content pipeline (6.1); the author approves them.
  - Build its places from the shared low-poly kit (reuse the service counter where it fits).
  - Give every place at least one activity, one text and one role-play, with age and level tags.
  - Change no engine or service code. If something is truly missing, stop and ask the planner: it becomes a general feature.
- **Example:** Pharmacy: name items on the shelf; read a medicine label at level 3; role-play: ask for something for a headache.
- **Done when:** The pack validates, plays on every device, and the commit has only content and art files.
- **Tests:** AT-6-02, AT-6-03.
- **From:** `plan/phase-6-more-scenarios/README.md` §5–§6 · `GOALS.md` W1, W2 · `ARCHITECTURE.md` §10

#### 6.4 · School

`L` · Implementer (author approves content) · ⬜ To do

- **Why:** Classroom objects, instructions and reading — useful for children and for parents.
- **What to do:**
  - Draft the scenario's entities, words, texts and role-plays through the content pipeline (6.1); the author approves them.
  - Build its places from the shared low-poly kit (reuse the service counter where it fits).
  - Give every place at least one activity, one text and one role-play, with age and level tags.
  - Change no engine or service code. If something is truly missing, stop and ask the planner: it becomes a general feature.
- **Example:** 'Put the pencil in the box'; read a timetable; role-play: talk to the teacher.
- **Done when:** The pack validates, plays on every device, and the commit has only content and art files.
- **Tests:** AT-6-02, AT-6-03.
- **From:** `plan/phase-6-more-scenarios/README.md` §5–§6 · `GOALS.md` W1, W2 · `ARCHITECTURE.md` §10

#### 6.5 · Farm

`L` · Implementer (author approves content) · ⬜ To do

- **Why:** Animals, food and nature give rich, concrete vocabulary for every age.
- **What to do:**
  - Draft the scenario's entities, words, texts and role-plays through the content pipeline (6.1); the author approves them.
  - Build its places from the shared low-poly kit (reuse the service counter where it fits).
  - Give every place at least one activity, one text and one role-play, with age and level tags.
  - Change no engine or service code. If something is truly missing, stop and ask the planner: it becomes a general feature.
- **Example:** Sort animals and food; read 'Fresh eggs'; role-play: buy eggs at the farm shop.
- **Done when:** The pack validates, plays on every device, and the commit has only content and art files.
- **Tests:** AT-6-02, AT-6-03.
- **From:** `plan/phase-6-more-scenarios/README.md` §5–§6 · `GOALS.md` W1, W2 · `ARCHITECTURE.md` §10

#### 6.6 · Transport and driving

`L` · Implementer (author approves content) · ⬜ To do

- **Why:** Tickets, timetables, road signs and asking the way are needed for independence.
- **What to do:**
  - Draft the scenario's entities, words, texts and role-plays through the content pipeline (6.1); the author approves them.
  - Build its places from the shared low-poly kit (reuse the service counter where it fits).
  - Give every place at least one activity, one text and one role-play, with age and level tags.
  - Change no engine or service code. If something is truly missing, stop and ask the planner: it becomes a general feature.
- **Example:** Read a timetable; name road signs; role-play: buy a train ticket.
- **Done when:** The pack validates, plays on every device, and the commit has only content and art files.
- **Tests:** AT-6-02, AT-6-03.
- **From:** `plan/phase-6-more-scenarios/README.md` §5–§6 · `GOALS.md` W1, W2 · `ARCHITECTURE.md` §10

### Connecting places

#### 6.7 · Missions

`M` · Implementer · ⬜ To do

- **Why:** Real life crosses places: a problem at home is solved at the shop. Missions make practice a story.
- **What to do:**
  - A character's problem with steps in two places.
  - Lumiere guides between them; each step records evidence.
- **Example:** 'Help Sophie get what she needs for breakfast': check the kitchen (naming) → go to the shop (role-play: buy milk) → back home.
- **Done when:** The mission completes with evidence for each step.
- **Tests:** AT-6-04.
- **From:** `GOALS.md` W4 · `ARCHITECTURE.md` §4 (Assistant, Dialogue)

## 3. When the phase is done

The phase is done when every feature in section 1 is ✅, the exit criteria in [README.md](README.md) §8 are verified by the planner, and the author has tried the result. The planner then records it in `STATUS.md` and `CHANGELOG.md`, and updates section 0.6 in every action plan.
