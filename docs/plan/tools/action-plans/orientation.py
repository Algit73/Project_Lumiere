# Orientation ("section 0") for every ACTION-PLAN.md.
# COMMON_* blocks are identical in every phase; CONTEXT[folder] is phase-specific.
# Links are written relative to docs/plan/<phase>/ (the action plan's folder).

AS_OF = "2026-12-22"

COMMON_WHAT = """### 0.1 What Lumiere is, and who does what

**Lumiere helps people with aphasia and other language difficulties make measurable progress in language** — first adults after a stroke or brain injury (18–64), later children with language disorders and people who stutter. They practise the language of **real-life places**: home, city streets, shops and services (café, pharmacy, bank, doctor's reception), school, farm, transport and driving, and a real-world map. Home is only the first place.

Every object in a place knows what it is and every character can be talked to. **Lumiere** — a living orb at the bottom centre of the screen, made from the logo — is the user's daily assistant: it talks by voice or text, plans today's practice, offers help when the user pauses, notices how words are said, shows real 3D objects and follows progress. It never steals the focus from the task.

It runs on **PC (mouse and keyboard), tablet and phone in 3D first** (phases 1–4, including first person where moving the device turns the camera), then **AR on phone and tablet** (phase 5), and **XR headsets last** (phase 8) — one code base for all of them.

| Role | Who | Does | Does not |
|---|---|---|---|
| **Author** | The project owner, and for now the only tester | Decides goals and priorities, approves designs, tries every phase | Edit files (asks the planner) |
| **Planner** | A model: technical product manager and technology lead | Writes the documents, acceptance tests and designs; hands off steps; verifies reports | Write production code |
| **Implementer** | Another model — **probably you** | Builds one step at a time: tests first, then code, then the test gate, then a step report | Change goals, architecture or acceptance tests on its own |

Full rules: [`plan/00-working-agreement.md`](../00-working-agreement.md). Vision: [`VISION.md`](../../VISION.md).
"""

COMMON_GOALS = """### 0.2 What it must achieve — the goals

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
"""

COMMON_ARCH = """### 0.3 How it is built — the whole picture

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
"""

COMMON_SPINE = """### 0.4 How one moment of practice flows — the domain spine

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
"""

COMMON_OLD_NEW = """### 0.5 New build and old prototype — do not mix them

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

**The prototype as it is today ({as_of}):** all prototype work, including the newest Kitten voice experiment (`Assets/Scripts/Speech/`, `WordNamingSessionPool.cs`, a voice-check editor tool), is committed on branch `tts-experiment` and tagged **`prototype-final`**. All of that code is prototype, however new it looks.
"""

def status_block(phase_rows, current_folder):
    """phase_rows: list of (folder, title, status_text)"""
    L = [f"### 0.6 Where the project stands now\n",
         f"> As of **{AS_OF}**. Updated by the planner together with [`STATUS.md`](../../STATUS.md); if the two ever differ, `STATUS.md` wins.\n",
         "| Phase | Status | |", "|---|---|---|"]
    for folder, title, st in phase_rows:
        here = "**← this action plan**" if folder == current_folder else ""
        L.append(f"| [{title}](../{folder}/ACTION-PLAN.md) | {st} | {here} |")
    L.append("""
- **What exists:** the documents (vision, goals, experience, architecture, roadmap, the phase plans and these action plans); designs for every screen and device in `Design/` (storyboard, wireframes, mocks v2, the 3D orb); the content model with two validated example packs; decision records `adr/0001`–`0007`; the legacy audit; the test gate specification.
- **What does not exist yet:** any new code. There is no `Assets/Lumiere/` and no test-gate scripts yet. The tag `prototype-final` and the branch `lumiere-v1` exist (2026-12-22); all new work happens on `lumiere-v1`.
- **Decided since the main documents were written:** progress is stored as JSON Lines files with an index, not SQLite (ADR 0004); UI Toolkit with a layout per device (ADR 0005); no CI service, a local test gate (ADR 0006); one code base with platform profiles, swappable rigs and effects levels (ADR 0007); the phone-landscape dock sits at the bottom centre of the 3D side; the orb's colours follow the chosen palette; the spike phone is the author's **Pixel 10**; every capability has an **on-device and an online** version and the spikes measure both; **OpenAI is the only AI provider for now**; on-device models run on the CPU (the phone's TPU is an optional later spike); **no tablet yet**: the phone is the first priority, tablet layouts are checked in Unity's Device Simulator until a tablet is available (it will be the device of choice later).
- **Next:** the author moves the project to a short path (end of 0D.0); the spikes are handed off in the order of `plan/phase-0-define/handoff-0D.md` — Spike Recorder first, the author records the spike kit, meanwhile 0D.3 and 0D.5, then 0D.1, 0D.2, 0D.4; then phase 1 starting with step 1.1.
- **Waiting on the author:** the short project path; USB debugging on the Pixel 10; recording the spike kit (about 27 minutes, once the recorder exists); open choices in `ROADMAP.md` and `BACKLOG.md` §7.
""")
    return "\n".join(L)

def context_block(c):
    L = ["### 0.7 This phase in context\n"]
    L.append("**Builds on** (already exists when this phase starts):\n")
    L += [f"- {x}" for x in c["builds_on"]]
    L.append("\n**Leaves for later phases** (they rely on it, so keep it general):\n")
    L += [f"- {x}" for x in c["leaves"]]
    L.append("\n**Modules this phase creates or extends:**\n")
    L += [f"- {x}" for x in c["modules"]]
    L.append("\n**Old scripts worth reading for this phase** — for knowledge only, never copied (rules in 0.5):\n")
    L.append("| Old script | What to learn from it | Used in step |\n|---|---|---|")
    L += [f"| {a} | {b} | {s} |" for a, b, s in c["legacy"]]
    L.append("\n**Watch out in this phase:**\n")
    L += [f"- {x}" for x in c["watch"]]
    return "\n".join(L) + "\n"

CONTEXT = {
"phase-0-define": dict(
  builds_on=["Nothing new. The old prototype exists and is the reference (section 0.5)."],
  leaves=["The goals with priorities and the skill map → every later phase.", "Designs for every screen and device → built in phases 1–8.", "The content model and its validator → step 1.6 and every content pack.", "Decision records and the legacy audit → step 1.1 and the module layout.", "Spike measurements and ADRs 0008+ → speech, pronunciation, AI and budget steps 1.8–1.12."],
  modules=["**None.** No production code is written in phase 0. The spikes are throw-away code in `Spikes/` (outside `Assets/Lumiere/`) on branch `lumiere-v1`; only their numbers and decisions are kept. The folder is deleted in step 1.1."],
  legacy=[("`Speech/KittenTtsProvider.cs`, `TTSManager.cs`", "How sherpa-onnx and the Kitten model are loaded on PC and Android (unpack models first, check files, never dispose while generating)", "0D.1, 0D.4"),
          ("`OpenAI/OpenAIBasics.cs`, `OpenAI/Instructions.cs`", "What requests and prompts looked like; why hand parsing failed", "0D.3"),
          ("`MobileCameraController.cs`, `UserMovement.cs`", "Device-motion camera and first-person movement, for the budget scene", "0D.4")],
  watch=["Spike code is **throw-away**: it may be quick and untidy, but it lives only in `Spikes/` and nothing in it is moved into `Assets/Lumiere/` later.", "Measure with the protocol and keep the raw files; a number without its raw file does not count.", "Spikes may use the sherpa-onnx plugin already in the project; do not upgrade native plugins (pin versions)."]),
"phase-1-foundation": dict(
  builds_on=["Phase 0: goals, skill map, designs, content model with validator, ADRs 0001–0007 and 0008+ from the spikes, legacy audit, test gate specification.", "Branch `lumiere-v1`, tag `prototype-final` and the short project path (0D.0)."],
  leaves=["Every building block of layers 1–4, small but real and tested — phase 2 adds activities and content on top without changing them.", "The test gate, used by every step from now on.", "The platform profile and view rigs that AR (phase 5) and headsets (phase 8) extend.", "Lumiere's orb, layer, panel and core abilities."],
  modules=["Creates: `Lumiere.Core`, `Lumiere.Persistence`, `Lumiere.Content`, `Lumiere.Speech.Output`, `Lumiere.Speech.Input`, `Lumiere.Pronunciation`, `Lumiere.AI`, `Lumiere.Models`, `Lumiere.World`, `Lumiere.Interaction`, `Lumiere.Answers`, `Lumiere.Activities`, `Lumiere.Learner`, `Lumiere.Assistant`, `Lumiere.Settings`, `Lumiere.Views`, `Lumiere.UI`, `Lumiere.App` (see the phase README §4)."],
  legacy=[("`TTSManager.cs`, `Speech/ISpeechEngine.cs`, `Speech/VoiceCast.cs`, `Speech/KittenTtsProvider.cs`, `Speech/OpenAiSpeechEngine.cs`, `Speech/FillerVoiceCache.cs`, `OpenAI/CharacterVoiceMap.cs`", "Engine-agnostic voices, one distinct voice per character, Kitten loading lessons, cache keyed by settings", "1.8"),
          ("`Tasks/FindObjectSessionPool.cs`, `Tasks/WordNamingSessionPool.cs`", "Why prepared content needs a settings signature (stale audio after a speed change)", "1.8, 1.15"),
          ("`Tasks/TaskRandomizer.cs`", "The task and cue types that fed the domain model", "1.15"),
          ("`Cursor/CursorHandler.cs`, `Interaction/CommandsCenter.cs`", "Which object metadata (name, category, colour, description) became entity profiles", "1.13"),
          ("`MobileCameraController.cs`, `UserMovement.cs`, `ZoomCamera.cs`", "Device-motion look and movement feel", "1.16"),
          ("`Visual Effects/GlowEffect.cs`", "Glow over all renderers and material slots (for the focus frame)", "1.17"),
          ("`Tasks/CharacterProfileSO.cs`", "Character data to migrate (names, bios, age, gender, creature)", "1.6, 1.8")],
  watch=["The prototype's speech code is the newest and looks reusable — it is still **Port design**: rewrite it behind the new interfaces, without singletons or scene lookups.", "Do not build games yet. Phase 1 has **one** test activity to prove the engine; Naming and Show me come in phase 2.", "Every service needs a fake from day one (step 1.4); a service without a fake blocks offline tests.", "The old `AccessibilitySettings` list is not the specification — `EXPERIENCE.md` §6 is."]),
"phase-2-day-at-home": dict(
  builds_on=["Phase 1: every building block, the test gate, the walking skeleton on PC, tablet and phone.", "The phase 2 mocks (0B.8) and the 200-word Home lexicon (1.7)."],
  leaves=["The first real activities (Naming, Show me) as the pattern every later activity follows.", "Today's practice, the summary and the progress screen, extended in phase 4.", "The walkthrough, reused for onboarding in phase 7.", "The author's go or no-go, which decides phases 3–5."],
  modules=["Creates: `Lumiere.Activities.Naming`, `Lumiere.Activities.ShowMe`, `Scenarios/Home`.", "Extends: `Lumiere.Activities`, `Lumiere.Pronunciation`, `Lumiere.Assistant`, `Lumiere.AI`, `Lumiere.Learner`, `Lumiere.Presenters`."],
  legacy=[("`Tasks/WordNamingTask.cs`, `Tasks/WordNamingGame.cs`", "Game design: story clues, answer modes, letter tiles", "2.2"),
          ("`Tasks/FillerLineBankSO.cs`, `OpenAI/Lumiere_Finding_Instructions.cs`", "Filler phrases and prompt texts to move into content", "2.2, 2.5"),
          ("`UI/SpeechBubbleUI.cs`", "Layout lessons for text with choices (not the code)", "2.2"),
          ("`House/KitchenItems.cs`, `House/Simple_Interaction.cs`, `House/Stove.cs`", "How kitchen objects behaved in the old Home scene", "2.1, 2.6")],
  watch=["Naming is an **activity definition plus a presenter** on the phase 1 engine — not a new `WordNamingTask`. If you need to change the engine, ask the planner: it must become a general feature.", "There is **no help button**. Help comes from Lumiere after a pause or after one or two tries (setting), and from tapping the orb.", "Progress is only against the user's own past; never rankings, never 'wrong!'.", "Phases 1–4 are 3D only — no AR code here."]),
"phase-3-practice-breadth": dict(
  builds_on=["Phases 1–2: the engines, Naming and Show me, the Home pack, Lumiere v1, today's practice, the author's 'go'."],
  leaves=["The dialogue and reading engines, reused by every scenario in phase 6.", "Proof that new practice needs content only (3.13) — the basis of phase 6.", "The practice hub that lists every future activity."],
  modules=["Creates: `Lumiere.Activities.Find`, `.Match`, `.Sort`, `.Tell`, `.Manipulate`; `Lumiere.Dialogue`; `Lumiere.Reading`; `Scenarios/ServiceCounter`.", "Extends: `Lumiere.Activities`, `Lumiere.World`, `Lumiere.Pronunciation`, `Lumiere.Presenters`, `Scenarios/Home`."],
  legacy=[("`Tasks/FindObjectTask.cs`", "Find game design: story with clues, guessing, glow reveal (a 1,505-line class — read for the design only)", "3.1"),
          ("`Tasks/CharacterAgent.cs`, `Tasks/CharacterProfileSO.cs`", "Character bios and personalities to migrate into character entities", "3.7"),
          ("`House/Interactive_Anim.cs`, `House/RotatePivot.cs`, `House/SwitchGameObject.cs`", "How objects opened, turned and switched on", "3.6, 3.14"),
          ("`Human and Animals/HumanStateManager.cs`", "Character animation states", "3.7")],
  watch=["Every new game is a definition and a presenter on the **same** activity engine; separate game classes are the old mistake.", "'Dialogue' here means the **role-play engine**, not the old `ARDialogueMode`.", "Texts at level 4 or below: sentences of at most 12 words (validator rule 6)."]),
"phase-4-personal-learning": dict(
  builds_on=["Phase 2 (required) and phase 3 (recommended): evidence records from many activities, the learner model v0, reading and dialogue engines."],
  leaves=["Real measures and the report, used for clinical review in phase 7.", "Memory and the daily plan — Lumiere as the daily assistant.", "Age-group styles, needed before sharing with children (phase 7)."],
  modules=["Extends: `Lumiere.Learner`, `Lumiere.Assistant`, `Lumiere.Reading`, `Lumiere.Dialogue`, `Lumiere.UI`, `Lumiere.Presenters`."],
  legacy=[("`Tasks/FindObjectDifficultyManager.cs`", "The old difficulty settings — only as a contrast: levels are now per skill and come from evidence", "4.5")],
  watch=["The planner supplies the numbers (interval table, level-check scoring, expected measures); implement them exactly and never adjust a test to fit.", "Measures must include transfer and retention, not only accuracy.", "Memory stays on the device and a deleted item must never reach the AI again."]),
"phase-5-real-world-xr": dict(
  builds_on=["Phases 1–4 in 3D, accepted by the author on PC, tablet and phone.", "The platform profile and swappable view rigs from step 1.16 (ADR 0007)."],
  leaves=["The AR rig and environment understanding, reused for pets later and for headsets over the real room in phase 8.", "Vision and Maps modules, used by scenarios in phase 6."],
  modules=["Creates: `Lumiere.Vision`, `Lumiere.Maps`.", "Extends: `Lumiere.Views` (AR rig), `Lumiere.World` (environment understanding), `Lumiere.Interaction` (AR pointer), `Lumiere.Models` (scheduler)."],
  legacy=[("`AR/ARSceneAnchorController.cs`, `PlaneSelection.cs`", "Plane selection and placement experience", "5.1"),
          ("`SceneTransitionManager.cs`, `SceneReturnOnInput.cs`", "Saving the anchor when leaving and returning (now: switching rigs, not scenes)", "5.2"),
          ("`UI/ARDialogueMode.cs`", "Close-up framing and fade transitions", "5.3")],
  watch=["**No feature-specific AR code.** AR is a new view rig and pointer; if an activity needs an `if (AR)`, that is a finding to report.", "The old XR_Home scene shows how AR was set up in one scene; the new AR rig works over the same scene root as 3D.", "Detection and map providers need licences recorded (AT-5-07, AT-5-11)."]),
"phase-6-more-scenarios": dict(
  builds_on=["Phase 3: activity, reading and dialogue engines proven; adding by content only proven (3.13).", "Phase 5 for the map links (if done)."],
  leaves=["A world of places for sharing (phase 7) and headsets (phase 8)."],
  modules=["Creates: one content pack per scenario under `Scenarios/<Name>`.", "Extends: `Lumiere.Content` (pipeline), `Lumiere.Assistant` and `Lumiere.Dialogue` (missions). **No engine or service changes expected.**"],
  legacy=[("`City/Car.cs`, `LumiereSceneDirector.cs`, `SceneSetupConfigSO.cs`", "How the old City, Farm and Class scenes were set up (their art is reused)", "6.2–6.6"),
          ("`Human and Animals/AnimalStateManager.cs`, `CatController.cs`", "Animal animation states for the farm", "6.5")],
  watch=["A scenario commit should contain only content and art files (AT-6-02). Any code change needs the planner's approval as a general feature.", "AI drafts are never used before the author approves them."]),
"phase-7-ready-to-share": dict(
  builds_on=["Phase 4: real measures, memory, age-group styles, the report.", "Export and delete of data from phase 1."],
  leaves=["A build that can be given to other people safely."],
  modules=["Creates: an online proxy (outside Unity) for keyed services.", "Extends: `Lumiere.AI`, `Lumiere.Maps`, `Lumiere.App`, `Lumiere.Presenters`, `Lumiere.Persistence`."],
  legacy=[("`OpenAI/OpenAIBasics.cs` and the git-ignored key files of the prototype", "Only as a warning: keys were read on the device. In the new build no key may be in any build", "7.1")],
  watch=["Search the **built** files for secrets, not only the source.", "The licence register is checked against the build's real dependencies (espeak-ng GPL decision in 7.2).", "By now `Assets/_Legacy/` should be gone; if anything of it is left, it must not be in a release build."]),
"phase-8-xr-headsets": dict(
  builds_on=["Phases 1–5: 3D and AR proven with one code base; headset frames already in the designs.", "Phase 7 may be done before or alongside."],
  leaves=["Lumiere on every platform with one code base."],
  modules=["Creates: `Lumiere.Hands`.", "Extends: `Lumiere.Views` (headset rig), `Lumiere.Interaction` (controllers, hands, locomotion), `Lumiere.UI` (world-space panels)."],
  legacy=[("`MobileCameraController.cs`, `UserMovement.cs`", "Movement feel, as a contrast to comfortable headset locomotion", "8.4")],
  watch=["Same rule as AR: the phase 2–4 flow tests must pass on the headset rig with **no** feature-specific headset code (AT-8-02).", "Hands are optional for the user: controllers and gaze must always work too (tremor)."]),
}
