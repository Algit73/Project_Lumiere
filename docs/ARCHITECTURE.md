# Lumiere — Architecture and Technical Approach

> Written 2026-12-15 as the technical strategy for the new build. Goals referenced by ID are in `GOALS.md`; users, ages, accessibility and platforms in `EXPERIENCE.md`; the order of work is in `ROADMAP.md`; the detailed plan per phase in `plan/`. Decisions marked **(spike)** are confirmed by a short test in Phase 0 before they are final; each final decision is recorded as an ADR (§9).

## 1. Starting point and the main decision

### What exists — review of the current code (measured 2026-12-15)

The current Unity project (Unity 6000.3, URP, AR Foundation 6, XR Interaction Toolkit 3) is a prototype that proved the core ideas: characters telling stories with AI, Find Object and Word Naming in a 3D home, on-device voice (Kitten via sherpa-onnx), a voice per character, background preparation of stories and speech.

| Measure | Value | What it means |
|---|---|---|
| Scripts / lines | 134 / about 20,800 | A real code base, not a sketch |
| Assemblies / namespaces | 1 / 1 | Everything can depend on everything; no module boundaries |
| Interfaces | 2 | Almost no seams to swap or fake services |
| Tests | 0 | No safety net for change |
| MonoBehaviours | 65 | Most logic lives in scene components, hard to test |
| Scene lookups (`FindObjectOfType`, `GameObject.Find`) | 41 | Hidden dependencies on what is in the scene |
| Static mutable fields | about 60 | Shared global state; order-dependent bugs |
| `async void` methods | 20 | Errors can vanish; no cancellation |
| Largest files | `FindObjectTask` 1,505 lines, `SpeechBubbleUI` 1,022 | Flow, UI, AI and camera mixed in one class |

**By area**

| Area | Today | Verdict |
|---|---|---|
| Game flows (`FindObjectTask`, `WordNamingTask`) | Large classes mixing flow, UI, AI, camera; second game copied from the first | **Replace** with the Activity Engine; keep the game designs |
| Speech bubble and UI (`SpeechBubbleUI`, `WordChoiceUI`, UI built in code) | Not themable, not responsive to orientation | **Replace** with the UI System |
| AI calls (`OpenAIBasics`, `KitchenFindGame`, prompts in code) | Prompts in code, parsing by hand, no schemas | **Replace** with the AI Gateway; keep the prompt texts as content |
| Speech (`TTSManager`, `ISpeechEngine`, Kitten provider, `VoiceCast`) | Newest and best part; interface-based, but singleton and scene-bound | **Port the design** into Speech Output |
| Preparation pools (Find Object, Word Naming) | Two static classes, duplicated | **Replace** with one generic preparation pool with settings signatures |
| Interaction (`Interactive`, `CursorHandler`, `CommandsCenter`) | Old input API, scene lookups | **Replace** with Interaction and Answer Input |
| XR and scene switching (`ARDialogueMode`, `SceneTransitionManager`, `XR_Home`) | Works, coupled to scenes | **Reference** for the Views module |
| Characters (`CharacterProfileSO`, `CharacterAgent`, NPC movement) | Useful data, movement scripts scene-bound | **Migrate the data** into Character profiles; replace behaviour |
| Editor tools | Material upgraders, builders | Keep the useful ones under `_Legacy/Editor` until replaced |

**Verdict: the current architecture is not a good base for the start.** It cannot meet the engineering goals (E1 modular, E2 content as data, E3 tested) without rewriting most of it anyway, and every feature added to it now would have to be moved later. It is a valuable **reference** for the game designs, the prompts, the voice work and the XR set-up.

### Decision: a new code base, same Unity project

| Option | For | Against |
|---|---|---|
| Keep improving the prototype | Fastest next week | Every feature carries the old structure; testing stays hard |
| **New code base inside the same Unity project** (chosen) | Clean architecture and tests from day one; keeps scenes, models, characters, import settings, XR and voice setup | Two code bases side by side for a while |
| New Unity project | Cleanest start | Re-importing and re-setting up all art, XR and native plugins; slower |

**How (decided 2026-12-15):**
1. Tag the prototype (`prototype-final`) and keep it runnable as the reference. The new build starts on **a new branch** (`lumiere-v1`) of the same repository and Unity project.
2. New code lives in `Assets/Lumiere/` with one assembly per module (§5). It **never** references the old scripts.
3. Old scripts move to `Assets/_Legacy/` and are deleted piece by piece as the new modules replace them.
4. Art (scenes, models, characters, animations) is reused as content and cleaned during the art track.
5. The project moves to a short path (Windows' 260-character limit broke Android builds).

### What we carry over (as knowledge or content, not code)

| Carried over | How |
|---|---|
| On-device voice | sherpa-onnx 1.13.8 + Kitten mini 0.8; lessons: pin native versions, check model files before loading, never dispose while generating, unpack models on Android first |
| Speech engine abstraction | The `ISpeechEngine` + `VoiceCast` idea (engine-agnostic voices, each character one distinct voice) becomes the Speech Output module |
| Preparation pools | Prepared rounds with a **settings signature** (engine, voice, speed, difficulty) so buffered content never goes stale |
| Prompts and fillers | Prompt texts, filler phrase lists and character bios become content assets |
| Scenes and art | Home, City, Farm, Class scenes and their models, characters, animations |

## 2. Principles

1. **Purpose first (P1).** Every module either helps practise language or helps measure it, or supports those that do.
2. **One domain model for everything** (§3). Games, reading, role-play and chat are all *activities* on the same model, so they share input, feedback, cues and progress.
3. **Scenario-agnostic foundation.** Nothing in the foundation knows about "kitchen" or "bank". A scenario is a content pack (E1).
4. **Content as data** (E2). Items, words, texts, scripts, activity definitions, prompts are assets with schemas, validated in the editor and in CI.
5. **Logic in plain C#, Unity at the edges.** Domain logic lives in assemblies without engine references, so it is fast to unit-test; MonoBehaviours only present and connect.
6. **Every external capability behind an interface** (T4): speech out, speech in, AI, vision, hands, maps. Each has an on-device and/or online implementation and a **fake** for tests.
7. **Offline-first core** (T2). Practice works without internet from prepared content; online AI enriches it.
8. **Budgets are part of the design** (T3): one heavy model at a time on the phone; frame, memory and heat budgets checked on the device.
9. **Accessible and safe by construction** (U1 to U4): language and safety rules are enforced centrally, not by each feature.
10. **Tested and observable** (E3 to E5): no feature is done without tests and logs.

## 2b. High-level design at a glance

The design is **modular and layered**: independent modules with one job each, grouped in five layers, talking downward through interfaces and sideways through events. On top of the modules sits **one domain model** that every feature shares. The diagrams are Mermaid; they render in VS Code (with a Mermaid extension) and on GitHub.

### Layers and modules

```mermaid
flowchart TB
  subgraph L5[Layer 5 · Features and content]
    ACTS[Activities<br/>Find · Name · Match · Sort · Tell · Manipulate · Navigate · Reading · Role-play]
    SCN[Scenario packs<br/>Home · City · Shops and services · School · Farm · Transport]
    APP[App<br/>boot · first run · settings · Lumiere panel]
  end
  subgraph L4[Layer 4 · Presentation]
    VIEWS[Views<br/>3D · XR tabletop · real]
    UI[UI system<br/>design system · accessibility · layout per surface]
    PRES[Presenters<br/>bubble · answers · reader · chat · orb · progress]
  end
  subgraph L3[Layer 3 · Engines]
    WORLD[World]
    INTER[Interaction]
    ANS[Answer input]
    ACTE[Activity engine]
    DLG[Dialogue engine]
    READ[Reading engine]
    LRN[Learner model]
    ASST[Assistant · Lumiere core]
  end
  subgraph L2[Layer 2 · Services · on-device, online and fake versions]
    SOUT[Speech output]
    SIN[Speech input]
    PRON[Pronunciation analysis]
    AI[AI gateway]
    VIS[Vision]
    HANDS[Hand tracking]
    MAPS[Maps]
    MODELS[Model runtime and scheduler]
  end
  subgraph L1[Layer 1 · Core]
    CORE[Core<br/>domain types · events · logging · config]
    PERS[Persistence]
    CONT[Content<br/>schemas · packs · validation]
  end
  L5 --> L4 --> L3 --> L2 --> L1
```

**How to read it:** a module may use modules in the layers below it, never above. Engines (layer 3) hold the rules of practice and know nothing about scenes or particular scenarios. Services (layer 2) wrap everything whose provider can change (speech, AI, vision, maps). Scenarios (layer 5) are content packs on top.

### The domain model

```mermaid
classDiagram
  direction LR
  Scenario "1" o-- "many" Place
  Place "1" o-- "many" Entity
  Entity <|-- Item
  Entity <|-- Character
  Entity <|-- Landmark
  Entity "many" --> "many" LexiconEntry : named by
  ActivityDefinition "many" --> "many" Skill : trains
  ActivitySession --> ActivityDefinition
  ActivitySession --> Place : happens in
  ActivitySession "1" *-- "many" Round
  Round --> Prompt
  Round --> Answer
  Round --> CueStep : uses
  Round --> Feedback
  Round ..> Evidence : produces
  Evidence --> Skill
  Evidence --> LexiconEntry
  Learner "1" o-- "many" Evidence
  Learner --> AgeGroup
  Learner --> LevelPerSkill
  Text "1" o-- "many" LexiconEntry
  DialogueScript --> Character : roles
```

**How to read it:** everything the user does is a **Round** of an **ActivitySession**. Rounds always produce **Evidence** in the same shape, which is why progress, the word schedule and reports work for games, reading, role-play and chat alike. Content is tagged by **age group** and **language level** separately (`EXPERIENCE.md` §1).

### One round, answered by voice

```mermaid
sequenceDiagram
  participant U as User
  participant P as Presenter
  participant AE as Activity engine
  participant AN as Answer input
  participant SI as Speech input
  participant PA as Pronunciation
  participant LM as Learner model
  participant L as Lumiere orb
  AE->>P: show prompt (object, text, spoken)
  P->>U: "What is this?"
  U->>AN: holds mic, says "cup"
  AN->>SI: recognise (expected: cup, mug, glass, plate)
  SI-->>AN: "cup", confidence
  AN->>PA: analyse attempt against the lexicon entry
  PA-->>AN: word ok, vowel close, pitch curve
  AN-->>AE: Answer(voice, "cup", scores)
  AE->>AE: correct? cue level? feedback policy
  AE->>P: gentle feedback + "say it again?"
  AE->>LM: Evidence(naming, cup, cue 0, voice)
  AE-->>L: event: answer correct
  L->>L: happy state
```

### Lumiere acting from chat

```mermaid
sequenceDiagram
  participant U as User
  participant A as Assistant
  participant G as AI gateway
  participant R as Action registry
  participant M as Any module
  U->>A: "Make the text bigger" (voice or text)
  A->>G: chat + tools from the registry + language and safety rules
  G-->>A: tool call set_text_size(+2), schema-checked
  A->>R: run set_text_size
  R->>M: Settings.SetTextSize
  M-->>A: done
  A->>U: "Done. Is this better?" (shown and spoken)
```

### A scenario pack

```mermaid
flowchart LR
  PACK[Scenario pack: Bank] --> SCENE[Scene or service-counter set]
  PACK --> ENT[Entity profiles<br/>counter, card, cash machine, employee]
  PACK --> LEX[Lexicon additions<br/>balance, withdraw, PIN]
  PACK --> ACT[Activity definitions<br/>reuse existing activity types]
  PACK --> DLG[Dialogue scripts<br/>take out cash · lost card · switch roles]
  PACK --> TXT[Texts<br/>bank letter, opening hours]
  PACK --> ART[Low-poly flat art]
  VALID{{Content validator}} -.checks.-> PACK
```

### Views

```mermaid
stateDiagram-v2
  [*] --> Screen3D
  Screen3D --> XRTabletop: place on a table
  XRTabletop --> Screen3D: leave XR
  XRTabletop --> LifeSize: step inside
  LifeSize --> XRTabletop: back to the table
  LifeSize --> Real: show my room
  XRTabletop --> Real: show my room
  Real --> XRTabletop: back to the table
  Real --> Screen3D: leave XR
  note right of XRTabletop: activity state is kept across every switch
```


## 2c. One code base for every platform

Goal E8: the same scenes, content and activities on PC, phone, tablet, AR and later XR headsets, with the least per-platform work.

```mermaid
flowchart TB
  subgraph SAME[Written once — identical on every platform]
    C[Content packs<br/>scenes, entities, words, texts, scripts]
    E[Engines and services<br/>activities, dialogue, reading, learner, Lumiere]
    P[Presenters<br/>bound to engines, not to devices]
  end
  subgraph PROFILE[Chosen per platform at build and start-up]
    PP[Platform profile asset<br/>views, input sources, layouts, quality tier, models]
  end
  subgraph RIGS[Swappable rigs over the same scene root]
    R1[3D rig<br/>PC: mouse and keys · phone/tablet: device look, tap to go]
    R2[AR rig<br/>surface detection, place the scene root, anchors]
    R3[Headset rig<br/>OpenXR, life-size, locomotion — last]
  end
  subgraph INPUT[Input sources behind one pointer and answer interface]
    I1[Mouse and keyboard]
    I2[Touch, gyroscope]
    I3[AR screen ray]
    I4[Controllers, hands — headset]
  end
  subgraph UIL[Layouts per surface from one component set]
    U1[PC and tablet landscape]
    U2[Phone and tablet portrait]
    U3[Phone landscape fallbacks]
    U4[World-space panels]
  end
  PP --> RIGS & INPUT & UIL
  SAME --> RIGS
```

**The mechanism**
1. **Nothing above the presentation layer knows the device.** Engines, services and content never ask "am I on a phone?"; they talk to the pointer, answer and view interfaces.
2. **A platform profile** (one asset per target, picked by the build profile and confirmed at start-up by capability checks) lists the views available, the input sources, the layout set, the quality tier, the **default effects level** and the on-device models. The effects level (full, light, solid) is a runtime setting read by the UI system and the orb shader, so it can change at any moment on any platform without a restart.
3. **Rigs, not scenes, change.** Every place has one scene root; the 3D rig, the AR rig and later the headset rig are swapped over it. Placing the scene in AR moves the root, not the content.
4. **Input sources plug into one interface** (pointer and answer input): mouse and keyboard, touch, device motion, AR screen ray, controllers, hands. A new device adds a source, not features.
5. **One component set, several layouts.** The UI system picks the layout for the surface (`EXPERIENCE.md` §4); components are shared.
6. **One build script per target** (PC, Android phone/tablet; later headsets) using Unity build profiles, run the same way locally.
7. **The same tests on every target.** Flow tests run against each rig with fakes; a feature that needs platform-specific code fails review unless it is added to the platform layer for every feature to use.

## 3. The domain model (the spine)

> An **activity** happens in a **place** of a **scenario**, uses **entities** and **lexicon entries**, presents **prompts**, collects **answers** (text, voice, tap, picture, hand), gives **feedback** through the **cue ladder**, and records **evidence** about **skills** for the **learner**. **Lumiere** chooses and guides activities; any activity can run in any **view**.

| Concept | What it is |
|---|---|
| **Scenario** | A content pack for a real-life setting (Home, City, Bank…): places, entities, characters, activities, texts, dialogues |
| **Place** | A space inside a scenario (kitchen, counter, street corner, map area) with an anchor and a scale |
| **Entity** | Anything in a place: **Item** (cup), **Character** (Charles), **Landmark** (bank on the map). Has a profile, affordances (what can be done with it) and a link to lexicon entries |
| **Lexicon entry** | A word or phrase: spelling, pronunciation (phonemes, syllables, stress, first sound), category, attributes, frequency/level, simple definitions per level, picture and 3D model, related words |
| **Skill** | One of S1 to S10 (`GOALS.md` §2) |
| **Activity definition** | Data describing an activity type and its settings: skills trained, rounds, prompt templates, expected-answer rules, modes (producing / understanding), levels |
| **Session / Round** | A running activity and one item of it |
| **Prompt** | What the user is asked: spoken, written, shown (object, picture, text) |
| **Answer** | What the user gave, with its modality (text, voice, tap, picture, hand), timing and raw data (recognized text, audio features) |
| **Cue** | A help step on the ladder: use → category → first sound → whole word |
| **Feedback** | What Lumiere or a character says and shows after an answer; always gentle (U3) |
| **Evidence** | A record: learner, skill, lexicon entry, correctness, cue level, time, modality, pronunciation scores |
| **Learner** | Profile (age group, hand, text size, preferences), personal words, memory, level and mastery per skill and word |
| **Content tags** | Every entity, text, dialogue and activity carries an **age suitability** and a **language level**, separately (`EXPERIENCE.md` §1) |
| **Text** | A reading text: level, sentences, words (each linked to the lexicon), timings for read-along, questions |
| **Dialogue script** | A role-play: roles, goal, slots (amount, item), steps, scaffold levels, success rules |
| **View** | 3D screen, XR tabletop, real |

## 4. The building blocks (foundation)

These are the fundamentals common to every scenario and every activity. Grouped in layers; a layer may use the layers below it only.

### Layer 1 — Core

| Module | Responsibility |
|---|---|
| **Core** | Domain types (§3), results, IDs, time, configuration, typed event bus, logging abstraction, errors and fallbacks |
| **Persistence** | Local storage for learner data and evidence (queryable per skill, word, day), settings, caches; export and delete (E7) |
| **Content** | Asset schemas and loading for scenarios, entities, lexicon, activities, texts, dialogues, prompts; validation rules; content packs per scenario |

### Layer 2 — Services (each behind an interface, with fakes)

| Module | Responsibility |
|---|---|
| **Speech Output** | Speech engines (on-device and online), voice cast per character, preparation cache keyed by a settings signature, playback with pitch and speed |
| **Speech Input** | Microphone, voice activity detection, recognition with an **expected-word mode** (small vocabulary, robust for unclear speech) and an open dictation mode |
| **Pronunciation Analysis** | Pitch track, vowel formants, phoneme alignment and scoring against the lexicon entry; returns gentle, structured results |
| **AI Gateway** | One door to language models: provider-agnostic, prompt templates as versioned assets, **structured outputs validated against schemas**, the shared language rule (U1) and safety rules (U4), tool calls for actions, caching, timeouts, offline fallbacks, cost and latency tracking, no keys in builds (E6) |
| **Vision** | Object detection in a scan mode; label → entity mapping (digital twins) |
| **Hand Tracking** | Native hand tracking on XR headsets (phase 8); webcam hands on PC as an experiment (`GOALS.md` X1) |
| **Maps** | Streaming real-world 3D map tiles, places, attribution |
| **Model Runtime** | On-device model files (install, unpack, version, check), device capability tiers, and the **scheduler** that keeps one heavy model busy at a time on phones |

### Layer 3 — Engines (game-agnostic logic)

| Module | Responsibility |
|---|---|
| **World** | Entities in places, affordances, spatial queries ("what is near the character", "what is the user pointing at"), entity knowledge handed to the AI |
| **Interaction** | One pointer abstraction (mouse, touch, gaze, hand, controller), selection, **grab, turn, open and put down**, gestures; **locomotion** (physical walking, teleport, snap turn, first-person keys and mouse, click to go) with a "no physical movement" switch and cleared-space checks |
| **Answer Input** | An activity asks for an answer; text, voice, tap, picture or hand provides it; tolerant matching (spelling, near-pronunciation); records modality |
| **Activity Engine** | Runs activity definitions: rounds, prompts, expected answers, cue ladder, feedback, evidence; producing and understanding modes; preparation pools |
| **Dialogue Engine** | Conversations with characters and role-plays: scripted and AI turns mixed, goals and slots, fading scaffolds, role switch |
| **Reading Engine** | Texts at levels, read-along timing, tap-a-word lookup, read-aloud checking, comprehension questions, retelling |
| **Learner Model** | Mastery per skill and word from evidence, spaced-repetition schedule, level check, adaptivity, frustration and fatigue signals, reports |
| **Assistant (Lumiere core)** | The **orb**: one circular UI element with a small shader (drifting colour fields, rim, highlight, the L on top; states set speed, brightness and rings; same shader on a sphere in XR); **tap** opens the panel, **hold** starts listening (optional shortcut); the **single-microphone rule** (Lumiere and answer input never listen at once); **Core abilities** registered once by the App and always available (help with this, say it again, what do I do, talk, break, home, quick settings, back, show me around — offline, no AI needed); **contextual help** provided by the running activity; Lumiere's current **role**; the walkthrough and first-time tips; presence states driven by events (including **offering help** on a pause and **stepping in** after unsuccessful tries), the entry point for cues, daily practice composition, summaries, chat, **action registry** (any module can expose actions Lumiere may run), memory, daily plan |
| **Settings** | The user's preferences (`EXPERIENCE.md` §6): stored, applied live to UI, speech and help, each exposed as a Lumiere action |

### Layer 4 — Presentation

| Module | Responsibility |
|---|---|
| **Views** | Rigs over one scene root: **3D** (view and first person — mouse and keys on PC, device look and tap-to-go on phone and tablet), **AR** on phone and tablet (surface detection, placement, anchors), real, and later **XR headsets** (tabletop, life-size); camera rigs, anchoring and scaling; switching while keeping state; surfaces (PC, tablet, phone portrait and landscape with fallbacks, headset) |
| **UI System** | Design system (tokens, components), screen and world-space UI, **a layout per surface and orientation** (`EXPERIENCE.md` §4), accessibility requirements AX-* (`EXPERIENCE.md` §3), age-group styles, localization-ready strings |
| **Presenters** | The visible parts of engines: bubbles, answer cards, keyboards, reader view, chat panel, orb, progress screen, pronunciation charts |

### Layer 5 — Features and content

| Module | What it is |
|---|---|
| **Activities** | Concrete activity definitions and any special presenters: Find, Name, Match, Sort, Tell, Manipulate, Navigate, Reading levels, Role-plays, Pronunciation drills |
| **Scenarios** | Content packs: Home first, then City, Shops and services, School, Farm, Transport and driving… |
| **App** | Boot, first run, settings, Lumiere's panel, scenario selection |

### Cross-cutting

| Concern | Approach |
|---|---|
| Observability | Structured session log on the device (answers, recognition results, timings, errors), a debug overlay, and later crash reporting |
| Security | No secrets in builds; development keys in a git-ignored file; before sharing, an online proxy for AI services |
| Privacy | Data on the device; consent before keeping recordings; export and delete |
| Licences | A register of every package, model and content source with its licence (espeak-ng GPL, model licences, map terms, text sources) |
| Localization | All user-visible strings in string tables from the start, even with only English |

## 5. Module layout and dependency rules

```
Assets/Lumiere/
  Core/            Lumiere.Core            (no UnityEngine where possible)
  Persistence/     Lumiere.Persistence
  Content/         Lumiere.Content
  Services/        Lumiere.Speech.Output, Lumiere.Speech.Input, Lumiere.Pronunciation,
                   Lumiere.AI, Lumiere.Vision, Lumiere.Hands, Lumiere.Maps, Lumiere.Models
  Engines/         Lumiere.World, Lumiere.Interaction, Lumiere.Answers, Lumiere.Activities,
                   Lumiere.Dialogue, Lumiere.Reading, Lumiere.Learner, Lumiere.Assistant, Lumiere.Settings
  Presentation/    Lumiere.Views, Lumiere.UI, Lumiere.Presenters
  Features/        Lumiere.Activities.<Name>, Lumiere.App
  Scenarios/       Home/, City/, …   (content packs, no code or very little)
  Tests/           one EditMode test assembly per module; PlayMode suites for flows
```

**Rules:** each folder is an assembly definition; dependencies point downward only (Features → Presentation → Engines → Services → Core); engines talk to services through interfaces; modules talk to each other through interfaces or the event bus, never through scene lookups; no static mutable state; every async call takes a cancellation token.

## 6. Technology choices

| Area | Choice | Why / alternatives |
|---|---|---|
| Engine | Unity 6 (pinned, currently 6000.3) | Already in use; XR and Android support |
| Rendering | URP with **Render Graph** (leave Compatibility Mode) | Required going forward; only one custom pass to port |
| XR | AR Foundation 6 + ARCore; XR Interaction Toolkit 3; XR Hands on headsets with hand tracking | Standard Unity XR stack |
| Input | Input System only | Old input blocks Android builds and hands |
| Composition | **VContainer** (dependency injection) | Clear wiring and easy fakes in tests; MIT |
| Async | **UniTask** with cancellation everywhere | Already in the project (sherpa plugin); allocation-light |
| Messaging | **MessagePipe** (typed events) or a small own event bus | Decouples Lumiere's presence and progress from features |
| Content | ScriptableObjects for authored content; JSON for generated content; JSON Schemas for AI outputs; **Addressables** for scenario packs | Editable without code, loaded per scenario |
| Persistence | **JSON Lines evidence files with an in-memory index**, JSON for learner and settings, behind `IEvidenceStore` (ADR 0004) | No native libraries on any platform; SQLite can replace it behind the same interface if volume grows |
| UI | UI Toolkit for screen UI; uGUI for world-space XR UI unless UI Toolkit world-space proves ready **(spike)** | Faster, themable screen UI; XR needs world space |
| Localization | Unity Localization | Strings ready for other languages (T5) |
| Speech out | sherpa-onnx Kitten (on device) + OpenAI (online) behind Speech Output | Proven in the prototype; licence of espeak-ng to settle before sharing |
| Speech in | sherpa-onnx recognition on device, with OpenAI online recognition as the other option **(spike 0D.1 measures both)** | Already in the plugin; expected-word mode for robustness |
| Pronunciation | Own pitch and formant analysis in plain C#; phoneme scoring by an on-device phoneme model or an online assessment service **(spike)** | Pitch and vowels are cheap and testable; phonemes need a model |
| AI | AI Gateway over OpenAI now, provider-swappable (for example Anthropic); structured outputs; on-device small model for offline later **(spike)** | No lock-in; testable prompts |
| Vision | Unity Inference Engine with a permissively licensed detector; online vision as an option **(spike)** | Some popular detectors carry copyleft licences |
| Hands on phones | Camera hand-landmark model (for example MediaPipe Hand Landmarker) **(spike)** | Phones in headsets have no native hand tracking |
| Maps | Cesium for Unity with Google photorealistic 3D tiles, or another provider **(spike)** | Real-world 3D on the table; check cost and terms |
| Tests | Unity Test Framework (NUnit), Code Coverage package, hand-written fakes | Standard; fast EditMode tests for plain C# |
| Test gate | **No CI service for now** (decided 2026-12-15). A local test gate: a script that runs all unit, integration and content tests in batch mode on the author's PC, required before any change is merged | One machine and one tester today; a CI service (for example GitHub Actions) is reconsidered when a second person contributes code or builds must come from a clean machine |
| Code quality | `.editorconfig`, Roslyn analyzers, nullable annotations in Core and engines | Fewer bugs early |

## 7. How key goals are achieved

| Goal | Approach |
|---|---|
| **Text and voice everywhere** (A5) | Only Answer Input collects answers; no feature reads the microphone or keyboard directly. Every presenter that asks a question gets the text field, mic button and choices for free |
| **Lumiere at the centre** (L1, L5) | Modules register actions with the Assistant's action registry; Lumiere's chat calls them through the AI Gateway's tool calls; every action is also a button (works without AI) |
| **Lumiere's six differences** (L4) | Chat speech goes through Speech Input and Pronunciation Analysis; objects come from World and Content; pointing uses Interaction and Views; progress from Learner Model; replies follow the language rule; practice words go to the scheduler |
| **Every object intelligent** (W3) | Entity profiles linked to the lexicon; affordances define actions; World hands entity knowledge to the AI Gateway so characters can talk about it |
| **New scenarios are cheap** (W1, E1) | A scenario pack = scene + entity profiles + lexicon additions + activity definitions + texts + dialogue scripts. A content validator lists what is missing. No engine code changes |
| **Progress that is real** (P1, R4) | Every activity writes evidence in the same shape; the Learner Model computes mastery, schedule and transfer; reports read only evidence |
| **Gentle and safe** (U1, U3, U4) | One feedback policy in the Activity Engine; language and safety rules applied in the AI Gateway to every request and checked on every response |
| **Phone budget** (T3) | Model Runtime scheduler; device tiers choose model sizes; automated performance runs on the device per milestone |
| **No stale prepared content** | Every prepared item stores a settings signature; a mismatch means re-prepare (the prototype's speed and engine bugs cannot recur) |

## 8. Quality and testing

### The test pyramid

| Level | What it covers | Where it runs |
|---|---|---|
| **Unit tests (EditMode)** | All plain-C# logic: answer matching (spelling, near words), cue ladder, feedback policy, activity round logic, scheduler intervals, mastery estimates, level check scoring, dialogue state machine and slot filling, reading segmentation and timing, voice cast assignment, settings signatures, content validators, prompt building, parsing and validating AI outputs, pitch and formant analysis on known signals | Every change, in seconds (test gate) |
| **Integration tests (PlayMode, with fakes)** | Whole flows with fake speech, AI and vision: a Word Naming session end to end, a role-play reaching its goal, read-along of a text, Lumiere running an action from chat, view switching keeping state, offline mode | Every change (test gate) |
| **Content tests** | Every asset validates: entity profiles complete, lexicon entries have pronunciation and level, texts within their level's limits, dialogue scripts reachable, activities reference existing content | Every change (test gate) |
| **AI evaluation suites** | A fixed set of prompts per template; replies checked for schema, sentence length and word level (U1), safety (U4), staying in character. Recorded replies for routine runs; live runs when prompts or models change | On prompt or model change |
| **Speech benchmarks** | Recorded sample sets (the author's voice first; others only with consent) measure recognition accuracy in expected-word and dictation modes, and pronunciation scoring agreement | On model change |
| **Device performance runs** | 30-minute XR session script on the phone: frame time, memory, temperature; results stored per build | Per milestone |
| **Exploratory test checklist** | Each milestone's flows by hand on PC and phone, all input types, both voice engines, all views | Per milestone |

### Rules

- **Definition of done** for any step: tests written and passing, content validated, design card updated (`Design/`), log events in place, docs and `CHANGELOG.md` updated.
- Every bug fixed gets a test that would have caught it.
- Fakes for every service interface live next to the interface and are used by default in tests.
- Coverage target on Core and engine assemblies: 80% of lines; presentation is covered by flow tests instead.
- The local test gate must pass before a change is merged; the implementer reports its result with each change.

## 9. Architecture decision records

Each significant decision gets a short record in `adr/NNNN-title.md` (index: `adr/README.md`): context, options, decision, consequences. The first ones: new code base on a new branch of the same project (§1), module layout (§5), VContainer and UniTask, persistence store, speech recognition model, pronunciation approach, AI gateway and provider, UI per surface and orientation, map provider, hands on phones, local test gate.

## 10. Adding a scenario (the test of the architecture)

A new scenario such as **Bank** should need:
1. A scene (or a set on the service counter) with anchors for its places.
2. Entity profiles for its objects and characters, linked to new lexicon entries.
3. Activity definitions that reuse existing activity types (name the objects, understand instructions).
4. Dialogue scripts for its role-plays (take out cash, report a lost card, switch roles).
5. Texts for the Reading Room (a bank letter, a form, opening hours).
6. Art in the low-poly flat style.

…and **no changes to engines or services**. If a scenario needs engine code, the engine gets a general feature that every scenario can use.
