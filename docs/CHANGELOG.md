# Changelog

All notable changes to this project should be documented in this file.

Format:
- New entries go at the top.
- Each release or working milestone should include `Added`, `Changed`, `Fixed`, and `Notes` when relevant.
- Dates use `YYYY-MM-DD`.

## [2026-12-22] Added — Spike Kit and Hand-off; Branch Ready

### Added
- `plan/phase-0-define/spike-kit/`: `words.csv` (50 household words, each with 4 distractors), `sentences.csv` (20), `sound-changes.csv` (20 words with one changed sound, with target and changed sound sequences), `ai-tests.json` (language rule, structured-output, naming-cue and tool-call sets), `recording-script.md` (for the author), and a README with the recording and result formats.
- `plan/phase-0-define/handoff-0D.md`: the order of the spike hand-offs, the rules for spike code, and each spike's build, measurements, pass marks and ADR.
- `plan/phase-0-define/reports/SPIKE-TEMPLATE.md`: the report for a spike (no test gate yet).
- `.gitignore`: recognition and VAD models, and `SpikeData/` (the author's recordings).

### Changed
- 0D.0: branch `lumiere-v1` created; tag `prototype-final` and both branches pushed.
- No tablet yet: phone first; tablet layouts checked in the Device Simulator until a tablet is available (`EXPERIENCE.md` §4, phase 0 §6, 0D.5, AT-0-11).
- 0D.1 starts with the Spike Recorder (0D.1a).

## [2026-12-22] Changed — Spike Device and Providers Decided; Prototype Tagged

### Changed
- Phase 0 §6 and the spikes: the spike phone is the Pixel 10; speech recognition is measured on-device (sherpa-onnx) and online (OpenAI); OpenAI is the only AI provider for now (the provider switch is proven with a fake); on-device models run on the CPU, the TPU is an optional later spike; a weaker reference phone is measured before sharing. Recordings of the author's voice are a fixed, git-ignored test set.
- `ARCHITECTURE.md` §6: speech input names OpenAI as the online option.

### Notes
- Prototype committed (`1c034eb5`) and tagged `prototype-final` (step 0D.0, part).

## [2026-12-22] Added — "Before You Start" in Every Action Plan

### Added
- Section 0 in every `ACTION-PLAN.md`, so the implementer understands the whole project before writing code:
  - 0.1 what Lumiere is and who does what; 0.2 the goals by group; 0.3 how it is built (layers, folders, the seven rules, technology); 0.4 the domain spine (how one moment of practice flows, with the kettle);
  - 0.5 **new build versus old prototype**: where each lives, the rules (never reference or copy, read only for the knowledge the audit names, documents win), and a glossary of old names that mean something else now (task, hint, difficulty, session pool, speech bubble, focus scene, ARDialogueMode, XR…);
  - 0.6 where the project stands (computed phase progress, what exists, what does not, recent decisions, what waits on the author); 0.7 this phase in context (builds on, leaves for later, modules, old scripts worth reading, watch-outs).
- `plan/tools/action-plans/`: the data and `generate.py` that write all nine action plans and check every step and test ID against the phase READMEs.
- Step **0D.0** "Prepare the reference and the branch" (phase 0): decide about the uncommitted prototype work, commit `docs/`, tag `prototype-final`, create `lumiere-v1`, move to the short path — before the spikes, which already run on `lumiere-v1`.

### Changed
- Step 1.1 is now only the project reset on `lumiere-v1` (tag, branch and short path moved to 0D.0); it also deletes the spikes folder.

## [2026-12-22] Added — Action Plan for Every Phase

### Added
- `plan/phase-*/ACTION-PLAN.md` for all nine phases. Each has: the phase in three lines (goal, before starting, when finished); how to use it; a **feature checklist** (feature, goals, steps, tests that prove it, status); and **every step** with why, what to do, an example, done when, tests and the documents it comes from.
- Progress per phase: phase 0 has 14 of 23 steps done; phases 1–8 are all to do.

### Changed
- Every phase README links its action plan. `plan/README.md` shows a checklist column, explains README versus ACTION-PLAN, and puts the action plan into the implementer's reading order. `plan/00-working-agreement.md`: the hand-off names the step's action-plan section. `docs/README.md` points to the action plans.

### Notes
- Step and test IDs in every action plan were checked against the phase READMEs automatically: every work-package step and every acceptance test appears.

## [2026-12-22] Changed — One Folder per Phase; Clearer Explanations

### Changed

- `plan/` now has one folder per phase (`plan/phase-0-define/` … `plan/phase-8-xr-headsets/`), each with its `README.md` (the phase plan), the documents the phase produced, and a `reports/` folder for the implementer's step reports.
- Phase 0 outputs moved into its folder: `skill-map.md`, `content-model/`, `legacy-audit.md`. Paths in entries below this one refer to the old locations.
- `plan/phase-0-define/content-model/README.md` rewritten: what a content model is, why Lumiere needs one, how it works (diagrams), the pieces, a worked example (the kettle), the rules and how they are checked.
- `plan/phase-0-define/README.md`: new section on how the four parts of phase 0 work together and feed phase 1 (diagram).
- `docs/README.md` and `plan/README.md` rewritten around the new layout; all links checked.

## [2026-12-17] Added — Phase 0 Technical Definition (0C)

### Added

- `content-model/`: JSON Schemas for content packs and evidence records, example packs for the Home kitchen and the bank counter (with the "take out cash" role-play), an evidence example, and `validate.py` (schema plus reference, cue, level and dialogue rules; it caught 7 of 7 deliberately broken copies).
- `adr/0001`–`0007` with an index.
- `legacy-audit.md`: all 134 prototype scripts with what each does, its verdict and where it goes.
- Test gate specification (`plan/01-testing-standard.md` §2): scripts, suites, commands, output file, exit codes, budget.

### Changed

- Persistence (ADR 0004): JSON Lines evidence files with an in-memory index instead of SQLite, behind `IEvidenceStore`.
- Phase 0: 0A, 0B, 0C done; only the 0D spikes remain.

## [2026-12-17] Added — Orb 3D Prototype; Design Decisions

### Added

- `Design/mocks-v2/orb3d.html`: the orb as a single WebGL shader (impostor sphere, drifting colour layers at two depths, soap-bubble iridescence, glass highlight, the L as a raised tube with a soft shadow); nine states with smooth blending; palettes set its colours; effects levels; written to port to Unity HLSL / Shader Graph.
- AT-1-54 (orb shader cost on a mid-range phone).

### Changed

- Decisions: phone-landscape dock option A; the orb's colours follow the chosen palette; design system v0 accepted in general (0B.5 done). Next step: 0C technical definition.

## [2026-12-17] Changed — Mocks v2 Revised: Controls, Tinted Glass, Lumiere Layer, Effects Levels, Section Names

### Added

- `Design/mocks-v2/lumiere-v2.html` is one page with controls: screen, device, palette (Lumiere, Warm home, Calm sky, Garden, Night, high contrast), effects level (full, light, solid), font, phone-landscape dock option (A, B, C), section names.
- Palette-tinted veil over the scene or camera image, and tinted glass panels; the **Lumiere layer** (full-page transparent layer with moving gradient colours) when Lumiere is tapped or held.
- Goals L12 (Lumiere layer), T7 (effects levels switchable on every platform); `EXPERIENCE.md` §9 section names and effects levels; architecture: effects level as a runtime setting in the platform profile; AT-1-51 to AT-1-53.

## [2026-12-17] Added — Mocks v2: Full-Screen Place, Acrylic Panels, the Logo as the Orb

### Added

- `Design/mocks-v2/`: naming round, Lumiere offering help, the Lumiere panel (tap) and Lumiere listening (hold) for phone portrait and landscape, tablet and PC; four palettes; `orb.html` (the logo as a living orb in nine states).
- Goals L10 (tap for options, hold to talk — optional shortcut), L11 (Lumiere never steals the focus); U6 extended (full-screen place, acrylic panels, focus frame, several palettes).
- `EXPERIENCE.md` §9: layout, palettes, the orb, focus rules (quiet dock, clear space, single microphone, panel from the orb), tap and hold; settings for palette, panel transparency and hold-to-talk.
- Acceptance tests AT-1-48 to AT-1-50.

## [2026-12-17] Changed — Documents in `docs/`, Status Page, Design Discussion Page

### Changed

- All documents moved into `docs/` (vision, goals, experience, architecture, roadmap, backlog, changelog, `plan/`, `Design/`); the old prototype's documents into `docs/legacy/`. Paths in older entries below are relative to the repository root as it was then.

### Added

- `docs/README.md` (index) and `docs/STATUS.md` (the current step, next steps, what waits on the author, log of finished steps).
- `docs/Design/design-options.html`: design directions to discuss (step 0B.5).

## [2026-12-17] Changed — 3D First, Then AR, Headsets Last; One Code Base

### Changed

- Order: **3D first** on PC, tablet and phone (phases 1–4); **AR on phone and tablet** in phase 5 (place the scene on a surface, investigate it, switch AR ↔ 3D, characters appearing in the room, twins, the map); **XR headsets last** in a new phase 8, included in the designs from the start. The phone-in-a-cardboard surface is removed.
- PC design: mouse and keyboard only. Hand tracking moves to headsets (phase 8); webcam hands on PC become an experiment (X1).
- First person in 3D on every device; on phone and tablet the camera follows the device's movement, with dragging as an alternative.
- The map: on the table only in AR and XR, explorable in 3D in immersive views, flat elsewhere.

### Added

- `ARCHITECTURE.md` §2c One code base for every platform (platform profiles, swappable rigs over one scene root, input sources, layouts per surface, same tests on every target); goal E8; ADR 0007 planned.
- `plan/phase-8-xr-headsets.md`; phase 5 rewritten; AT-1-46, AT-1-47.

### Fixed

- Earlier edits had placed some acceptance-test rows inside the step tables of phases 2, 3 and 5; tables rebuilt.

## [2026-12-17] Added — Immersive XR: Life-Size Places, Inspecting, Moving

### Added

- Goals W8 (immersive XR: explore and inspect everything; life-size scenes where they fit), W9 (walk, teleport or turn; physical movement can be switched off; first person on PC and tablet), W10 virtual pets (later), W11 physical activity as a goal (decide later).
- `EXPERIENCE.md` §8: views (tabletop, life-size virtual, life-size over the real room, real), what the user can do with objects, movement modes; AX-X1 and XR settings updated.
- Architecture: life-size views; grab, inspect and locomotion in Interaction; views diagram.
- Phase 3 step 3.14 inspect up close (AT-3-17); phase 5 steps 5.9 to 5.12 (AT-5-11 to AT-5-16).
- Five wireframes × 6 surfaces: find it life-size, inspect up close, the bank life-size, how would you like to move, a virtual pet.

## [2026-12-17] Changed — Lumiere's Core Abilities, Stepping In, Walkthrough; Sketches for Every Phase

### Added

- Goals L8 (Lumiere's core abilities always available, offline and without the AI) and L9 (walkthrough); L7 extended: Lumiere comes in by itself after 1 or 2 unsuccessful tries.
- `EXPERIENCE.md` §7: Lumiere's roles and the nine core abilities; Lumiere's panel (contextual help on top, core below); stepping in; the four-step walkthrough and first-time tips.
- Acceptance tests AT-1-44, AT-1-45 (core abilities on every screen, view and role, offline), AT-2-19 (stepping in), AT-2-20, AT-2-21 (walkthrough); phase 2 step 2.13.
- 20 more wireframe screens (198 images in all): Lumiere's panel, stepping in, walkthrough, the five games, level check, daily plan, reading shelf, hands, twins, 3D map, city, shops and services, transport, first run, consent. The headset view now shows each scene on the table. Journeys for the first day, reading and the bank use real frames.

## [2026-12-16] Changed — Phase 0 Started; Lumiere-Led Help, Tablet, Settings, Daily Practice

### Added

- Goals: L7 Lumiere offers help (no help button), A7 daily practice, A8 practice hub, U10 progress without competition or stress, U11 settings for personal needs, J5 therapist supervision (to discuss), SO1/SO2 friends and team activities (experimental, later). Priorities confirmed; first age group adults (18–64).
- `plan/skill-map.md`: skills S1–S9 with activities at levels 1–6, cue ladder, measures (confirmed).
- `EXPERIENCE.md`: tablet surface (PC-like landscape, portrait, XR option); phone landscape fallback rules; settings list (§6); Lumiere's help, nine orb states, Say it speed, summaries by Lumiere, tone of progress, daily practice and hub (§7).
- Wireframes: 13 screens for 6 surfaces (78 images) rendered with headless Chrome (`Design/wireframes/`), linked on the storyboard; experimental section on the board.
- Phase 1 steps 1.21 Settings v1 and 1.22 surfaces and landscape fallbacks; acceptance tests AT-1-40 to AT-1-43. Phase 2: help by Lumiere, Say it speed, summary by Lumiere, tone checks, today's practice (AT-2-15 to AT-2-18). Phase 3: practice hub (AT-3-16).

### Fixed

- Storyboard: pictures with an apostrophe in their title did not open.

## [2026-12-16] Added — Planning Separated From Implementation (`plan/`)

### Added

- `plan/README.md`: index connecting every document, the step loop (planner → author → implementer → verification) and phase status.
- `plan/00-working-agreement.md`: roles, hand-off, rules for the implementer, step report template, how the planner verifies.
- `plan/01-testing-standard.md`: test levels, the local test gate, rules for tests, acceptance tests, and how we make sure tests are right (red before green, break it on purpose, known answers, golden files, review checklist).
- `plan/02-traceability.md`: every goal mapped to phase steps and the tests that prove it.
- `plan/phase-0-define.md` to `plan/phase-7-ready-to-share.md`: per phase, goals served, entry criteria, required modules, steps, acceptance tests (Given / When / Then), phase-specific test checks, exit criteria.
- `plan/reports/` for the implementer's step reports.

### Changed

- `ROADMAP.md` is now a one-page overview pointing to `plan/`.

## [2026-12-15] Added — Product and Technical Strategy

### Added

- `GOALS.md`: all goals compiled with IDs (purpose, skills, Lumiere, world, practice, learning, fit, platform, engineering, project) and how they fit one domain model.
- `ARCHITECTURE.md`: the decision to build a new, modular code base in the same Unity project; principles; domain model; building blocks in five layers; module layout; technology choices; testing strategy; ADR practice.
- `ROADMAP.md`: eight phases (0 Define → 7 Ready to share), each removing one risk, with tracks for design, art, quality and content. Replaces `MVP_PLAN.md`.
- `Design/`: storyboard (`storyboard.html`, filter by phase and by surface) and folders for sketches, mocks and references.
- `EXPERIENCE.md`: age groups and engagement, accessibility requirements (AX-*), platforms and orientations, design-first rule and screen inventory.
- `ARCHITECTURE.md`: measured review of the prototype code (verdict: replace, keep as reference) and the high-level design as Mermaid diagrams.
- `ROADMAP.md`: every step of all eight phases with requirements, goals served and acceptance. Decisions: new branch, no CI service for now (local test gate), design before code.

### Changed

- `VISION.md` rewritten: Lumiere covers real-life scenarios broadly (home, city, school, farm, shops and services, transport and driving); Home is the starting scene.
- `LUMIERE_PROJECT_DOCS.md` marked as legacy prototype documentation.

## [2026-12-14] Added / Changed — On-Device Voice, Speech Engines, Prepared Word Naming Rounds, Plan Documents

### Added

- **On-device voice (Kitten mini 0.8 via sherpa-onnx)** behind `TTSManager`; default engine, with OpenAI as fallback. Lines are split into pieces and generated one while the previous plays; model loaded at startup with a silent warm-up.
- **`ISpeechEngine` and engine registry**: `KittenTtsProvider` and `OpenAiSpeechEngine` implement it; the Settings Voice button cycles through registered engines.
- **`VoiceCast`**: one fixed, distinct voice per character on each engine, chosen by gender and age from each engine's measured voice list. **Tools > Lumiere > Voice Check** lists and plays the cast.
- **`WordNamingSessionPool`**: rounds (word, choices, AI story, all speech) prepared in the background and saved to disk; the next round for the current character is prepared while one is played.
- **`FillerVoiceCache`**: filler phrases made once per on-device voice, saved to disk; the on-device voice never falls back to the recorded OpenAI fillers. Word Naming now plays a filler while waiting for a wrong-answer reply.
- `TTSManager.Prefetch` / `Preload`: lines prepared ahead of time play without a wait.
- `MVP_PLAN.md` (prioritized plan to a shareable prototype) and `BACKLOG.md` (deferred issues).

### Changed

- Removed the Kitten nano and Pocket TTS models and their profiles.
- Find Object / Word Naming pools save the voice engine, and Word Naming rounds also the speech speed, and skip content that no longer matches.
- Speed slider: prepared Word Naming rounds are only used while the speed matches.

### Notes

- Buffered content that ignores a changed engine or speed (Find Object sessions, fillers) is tracked as `BACKLOG.md` V1.
- Not all of this has been tested on a phone yet.

## [2026-11-10] Changed — Word Naming Follows the Find Object Flow, Adds Letter Tiles

### Changed

- **Step order reworked**: previously the HUD object and answer boxes appeared immediately. Now,
  like Find Object, the random character is framed in the Focus Scene close-up and tells a short
  story with clues (up to the difficulty's `maxStoryLines`, paged with ◀ ▶, object not shown). On
  the last line a "Show me" button (`DialogueNavigationUI.SetLookAroundLabel`) reveals the object
  in the HUD, shows the AI's keywords, and opens the answer step.
- `WordNamingGame.BuildInitialMessages` now writes the story (plus `keywords`) and takes a `Mode`.

### Added

- **Letter tiles version** (`WordChoiceUI.PresentLetters`): the word's letters are scattered as
  tiles; tapping places them in the next slot so the word builds up in order, tapping a filled
  slot takes the letter back, Submit checks it. Words of 3 to 9 letters only.
- Rounds rotate through: choice boxes audio-only, choice boxes audio + text, letter tiles.

### Notes

- Not yet tested in Unity.

## [2026-11-09] Added — Word Naming, Round One

### Added

- **`WordNamingTask`** (`Assets/Scripts/Tasks/`): the Name button now opens the Focus Scene and
  starts Word Naming (replaces the old `Word_Exercise`, which is left in the project but no longer
  wired). A character shows one scene object in the HUD and asks the player to name it, giving
  clues from the object's profile (category, color, description) without saying the name.
  Auto-created by `WordNamingBootstrap` when the pending task is `Name`, so no scene setup is needed.
- **`WordNamingGame`**: picks scene `Interactive` objects (preferring ones with a description),
  chooses 3 distractors (same category first) and builds the prompts. Uses the fast model.
- **`WordChoiceUI`** (`Assets/Scripts/UI/`): large rounded answer boxes in a bubble-style panel
  under the speech bubble. One tap selects a box and speaks its word; Submit confirms. Two
  versions that alternate by round (audio-only first, then audio + text).
- Wrong answer: the box greys out and the character gives a new clue. Correct answer: success
  line, then "Next word" / "I'm done".

### Changed

- `SceneTransitionManager.PeekPendingTask()` added; `FindObjectTask.Start()` now only consumes
  the pending task when it is `Find`, so it no longer swallows a `Name` task.
- `FindObjectTask` exposes a small shared surface (HUD, dialogue stack, framing, NPC hide/restore,
  `ExternalTaskOwnsHud`) and made `PauseNPC`/`ResumeNPC`/`SetTalking` `internal static`.
- `Lumier_MainController`: `StartFindObjectGame()` now delegates to `StartFocusSceneTask(TaskType)`.

### Notes

- Round order / question types (name, category, color, use, place, related items) are deferred;
  every round currently asks to name an object. Not yet tested in Unity.

## [2026-11-08] Docs — Feature Status Document, Project Docs Refresh

### Added

- **`FEATURES_STATUS.md`**: one table per area (Find Object, settings, planned Word Naming, other
  game ideas, cleanup) with a description and a status (implemented / in progress / not started)
  per feature.

### Changed

- `LUMIERE_PROJECT_DOCS.md` §17.2: continuous play marked implemented, and a follow-on note added
  for the tap guard, helper-panel hiding and double-filler fix.

### Notes

- Difficulty-for-current-session stays deferred. Word Naming is only planned so far.

## [2026-11-07] Added — Continuous Play ("Find another" / "I'm done")

### Added

- **Another round after a correct guess**: once the success line finishes, `DialogueNavigationUI`
  now shows two buttons (`ShowPlayAgainChoice()`, events `OnPlayAgain` / `OnDone`) instead of
  `FindObjectTask` ending the session automatically.
- **`FinishSession(bool playAgain = false)`**: with `playAgain: true` it runs the normal teardown
  (bubble, NPC restore, HUD, glow cleanup, state reset) but skips `ReturnHome()` and keeps the
  Lumiere button hidden; `BeginNextRoundAfterFade()` then calls `Begin()` once the fade-back-in
  has finished, which consumes the next pooled session (new item and character).

### Changed

- `DialogueNavigationUI`: the Look Around button builder was generalised into `BuildTextButton()`
  and shared by the two new buttons. `_bubble.OnExitClicked` is now a lambda because
  `FinishSession` gained an optional parameter.

### Notes

- Difficulty is not asked again between rounds; the chosen one carries over.
- Not yet tested on device.

## [2026-11-06] Fix — Helper Panel Lingering After Correct Tap, Double Filler Before Hints

### Fixed

- **Helper (filler/hint) panel stayed visible after the correct item was picked**:
  `HandleCorrectTap()` now calls `_bubble.HideHelper()` (also stops any filler audio/thinking
  indicator), so only the main-bubble success line remains.
- **Two fillers in a row before a wrong-guess/glow hint**: the recorded stitched filler played
  first, then the AI reply opened with its own reaction line ("Hmm, not quite…") adding nothing.
  `BuildWrongGuessMessage` and `BuildGlowRevealMessage` now tell the model a spoken reaction has
  already played and to skip any opener and go straight to the new information.

## [2026-11-05] Fix — Rapid-Tapping During the Guessing Phase Stacked Overlapping Dialogue

### Fixed

- **Repeated item taps during Find Object's guessing phase could each trigger a new
  filler + follow-up dialogue before the previous one finished**, stacking overlapping lines/TTS.
  `_guessingActive` alone didn't guard against this — it only flips `false` on a CORRECT tap, so
  wrong taps (and the hint button) were never blocked from re-firing mid-sequence. **Fixed:**
  added a `_processingTap` flag in `FindObjectTask`, set `true` the instant a tap or hint click is
  accepted and checked (alongside `_guessingActive`) in `OnItemTapped()`'s early-return guard, so
  no new tap is accepted until the current dialogue sequence (filler + real response, played
  sequentially) fully finishes. Reset via `onComplete` on every `RunFollowupAsync()` call site
  (`HandleCorrectTap`, `HandleWrongTap`, `OnHintRequested`, `RevealItemInHud`), plus defensively in
  `Begin()`/`FinishSession()` so a session never starts or ends with it stuck `true`.

## [2026-11-04] Fix — Glow Still Didn't Work for Multi-Piece Models (Meat_Sandwich_Fridge)

### Fixed

- **`GlowEffect` only glowed the FIRST renderer it found, not every renderer**: the previous
  multi-material fix (glow every material on *a* renderer) assumed one renderer with multiple
  material slots, which is how `Watermelon_Fridge` (a single mesh) is built — but models made of
  several separate pieces, each its own child GameObject with its own `Renderer`, are a different
  shape entirely. `Meat_Sandwich_Fridge` (`sub.dae`) is 7 separate `<node>`s — bread, lettuce,
  meat, tomatoes x3 — each a distinct Renderer. `GetComponentInChildren<Renderer>()` (singular)
  only ever grabbed the first one, so only one ingredient would glow while the rest of the mesh
  stayed dark — easily read as "doesn't work" if that one piece isn't prominent. **Fixed:**
  switched to `GetComponentsInChildren<Renderer>()` (plural) and loop every renderer's every
  material — covers both shapes (single multi-material mesh, or several separate pieces) the same
  way.

## [2026-11-03] Added — "Keywords" Label + Margin Above the Chip Row

### Added

- **"Keywords" label** (`_keywordsLabel`, bold, left-aligned, auto-sizing so it can't silently
  vanish the same way the old single-line text did) shown directly above the chip row, toggled on/
  off alongside the chips in `ShowKeywords()`.
- **`keywordsTopGapFrac`**: explicit gap between `ControlsRow` (speed slider) and the keywords
  block below it — previously an implicit, small fixed 10px gap baked into the position math with
  no dedicated control.

### Changed

- The keywords block is now gap + label + chip row (`keywordsBlockHeight` = all three combined),
  extending the panel's height the same way the chip row alone used to — `BodyText`/`ControlsRow`
  positioning already read this total via one field, so no other math needed touching.
- Chip row alignment changed from `MiddleCenter` to `MiddleLeft`, matching the label above it.

## [2026-11-03] Fix — Chip Sizing Measured Directly, Not Via ContentSizeFitter

The previous fix (forcing a layout rebuild) didn't actually resolve it — chips were still
collapsed with overlapping text. Root cause was one layer deeper than the layout pass itself.

### Fixed

- **`ContentSizeFitter` depends on `TMP_Text`'s own internal mesh/geometry for "preferred size",
  which has the identical "doesn't reliably recalculate synchronously for script-built content
  within one frame" problem as the layout rebuild pass — forcing the rebuild wasn't enough because
  the thing it was rebuilding *from* (TMP's preferred size) could itself still be stale/zero.**
  Replaced `ContentSizeFitter` with a direct measurement: `BuildKeywordChip()` now calls
  `TMP_Text.GetPreferredValues(text, 0, 0)` right after setting the text and applies the result to
  `sizeDelta` itself, immediately — no dependency on TMP's internal rebuild timing at all. The
  `LayoutRebuilder.ForceRebuildLayoutImmediate()` call (from the previous fix) stays, now only
  responsible for *positioning* the chips via the row's `HorizontalLayoutGroup`, using sizes that
  are already correct and final by the time it runs.

## [2026-11-03] Fix — Keyword Chips Rendered as Tiny Circles, Text Overlapping

### Fixed

- **Chips collapsed to their own corner radius instead of growing to fit their text, words
  overlapping on top of each other**: `ContentSizeFitter`/`HorizontalLayoutGroup` both resolve via
  Unity's layout rebuild pass, which doesn't run mid-frame on its own for UI built purely in
  script within a single frame — every chip stayed at its default near-zero `RectTransform` size,
  so the 9-sliced rounded sprite collapsed down to just its corner radius (reading as a small
  circle), while the unclipped `TextMeshProUGUI` child (no masking) rendered at its natural
  unconstrained size regardless, with every chip clustered at roughly the same position since none
  had been pushed apart by the (never-ran) layout pass. **Fixed:** `ShowKeywords()` now calls
  `LayoutRebuilder.ForceRebuildLayoutImmediate()` on the row after building all chips — this
  recursively rebuilds the whole subtree (each chip's `ContentSizeFitter`, then the row's
  `HorizontalLayoutGroup` repositioning them using their now-correct sizes), guaranteeing
  correctly-sized, correctly-spaced chips the same frame they're built.

## [2026-11-02] Changed — Keywords Shown as Individual Rounded Pills, Not One Text Line

Per feedback once keywords finally became visible: too small, italic, and wanted as individual
tag/chip boxes rather than one bullet-separated string.

### Changed

- **One chip per keyword** instead of a single `string.Join(" • ", keywords)` TMP text: each
  keyword now gets its own rounded-pill `GameObject` (`BuildKeywordChip()`) — a 9-sliced
  procedurally-generated rounded-rect sprite (`GetOrCreateChipSprite()`, cached/shared across
  chips and sessions) sized to the keyword's own text via `ContentSizeFitter`, laid out in a
  `HorizontalLayoutGroup` (`KeywordsRow`, now `_keywordsRowContainer` — a container, not a single
  `TextMeshProUGUI`). No custom shader involved (deliberately avoided, same reasoning as
  BubblePanel/HelperPanel) — just a small runtime-generated `Texture2D`/`Sprite`.
- **Normal style, full size**: chip text is `FontStyles.Normal` (was `Italic`) at
  `AccessibilitySettings.FontSize` directly (was auto-sized down to fit a thin single-line strip —
  no longer needed now that each chip grows to fit its own text instead of text shrinking to fit a
  fixed-height line). `keywordsRowHeightFrac` default raised (0.032 → 0.055) to comfortably fit
  normal-sized chips with padding instead of a thin caption strip.
- Chip background color is a fixed accent (not tied to `AccessibilitySettings`) so chips read as
  self-contained tags regardless of whatever panel/text colors the player has picked — same
  reasoning any badge/tag UI component uses a color independent of the surrounding theme.
- `ShowKeywords()` now clears and rebuilds all chips from scratch each call (`Destroy()` on
  existing `KeywordsRow` children first).

## [2026-11-02] Fix — Keywords Text Silently Dropped by TMP When It Didn't Fit Its Row

### Fixed

- **Keywords text still invisible after the color fix — text/color/position all verified correct
  via logging and manual Inspector check, yet nothing rendered**: the `KeywordsRow` container's
  height is a fixed screen fraction (`keywordsRowHeightFrac`, ~19.55px in the reported case), but
  `AccessibilitySettings.FontSize` is player-adjustable and had been raised enough that the text's
  actual line height (a 20pt line needs roughly ~24px) exceeded that fixed container height.
  Combined with `overflowMode = Ellipsis` (meant for horizontal single-line truncation), TMP can
  decide there isn't even room for the ellipsis itself and render nothing at all, rather than
  clip — reproducible exactly with the logged values (fontSize 20 in a 19.55px-tall box).
  **Fixed:** switched to `enableAutoSizing` (with `fontSizeMin = 8`, `fontSizeMax` driven from
  `AccessibilitySettings` instead of a fixed `fontSize`) so the text always shrinks to fit its row
  regardless of how large the player's font-size preference gets, with `overflowMode = Overflow`
  kept as a last-resort safety net on top so it can never silently vanish again even in some other
  edge case neither of us has hit yet.

## [2026-11-02] Fix — Keywords Text Invisible Against Custom Light Background

### Fixed

- **Keywords text was set correctly (confirmed via logging — right content, active, correctly
  sized/positioned) but never visible on screen**: `_keywordsText.color` was left as a fixed
  light-lavender color, the only bubble text element `ApplyAccessibilitySettings()` didn't tie to
  `AccessibilitySettings.TextColor`. Against a light/white custom background (e.g. the white
  swatch in `AccessibilitySettingsUI`), light text on a light background is effectively invisible.
  Diagnostic logging (fontSize logged as 20, not the built-in default of ~12) confirmed the
  player's accessibility settings were already customized. Now tracks `TextColor` like body/helper
  text, applied both at build time and live via the existing `OnChanged` subscription.

## [2026-11-01] Added — Story Keywords Strip at the Bottom of the Bubble

### Added

- **AI-generated keywords**: `KitchenFindGame.BuildInitialMessages()`'s JSON contract gained a
  `"keywords"` array alongside `"lines"`/`"character_last_update"` — 3-5 short keywords (never the
  item's name) capturing the character's reason, the item's traits, and the setting, generated in
  the SAME call as the story (no extra API round-trip). `ClueLinesResponse.Keywords` parses it.
- **Threaded through the pool**: `FindObjectPreparedSession.Keywords`, persisted to disk
  (`PersistedSession.keywords`, schema version bumped to 3 — an older cached session never asked
  for keywords and would otherwise silently load with none).
- **`SpeechBubbleUI.ShowKeywords(List<string>)`**: a new thin strip at the very bottom of the
  bubble panel (`KeywordsRow`), added on top of the panel's existing height (not carved out of
  it, so nothing else shifts). Empty until populated — no separate show/hide toggle needed.
  `FindObjectTask.EnterGuessingPhase()` calls it (confirmed timing: only once "Look Around" is
  tapped and guessing starts, not during the initial NPC-framed story) — the bubble stays on
  screen through the whole guessing phase, so the keywords act as a persistent quick reminder of
  what/why while the player searches, without needing to re-read the whole story.

## [2026-11-01] Fix — Glow Invisible on Multi-Material Items (e.g. Watermelon_Fridge)

### Fixed

- **`GlowEffect` glowed only ONE material slot** (`glowMaterialIndex`, previously clamped into
  range but still just a single index) — fine for single-material props, but many low-poly items
  (Kenney's food-kit models in particular) are built from several flat-colored materials, one per
  region. `Watermelon_Fridge` alone has 7 (rind, stripes, flesh, seeds, stem...); glowing only
  whichever one happened to be at the resolved index lit up a sliver of the mesh at best — easily
  invisible in practice, which is exactly what was reported. **Fixed:** `GlowEffect` now resolves
  and glows *every* material on the renderer (`glowMaterials` list, was a single `glowMaterial`)
  instead of one indexed slot. `glowMaterialIndex` is gone — nothing referenced it elsewhere.

## [2026-10-31] Added — `OpenAIBasics.FollowUpModelCandidates`: All Benchmarked Models, Named

### Added

- **`OpenAIBasics.FollowUpModelCandidates`**: every model actually benchmarked for the follow-up
  turns, named as constants with their avg latency in a trailing comment (`Gpt5Mini`, `Gpt5Nano`,
  `Gpt5_6Luna`, `Gpt4oMini`, `Gpt41Nano`, `Gpt35Turbo`). `FAST_MODEL` now reads
  `FollowUpModelCandidates.Gpt4oMini` instead of a bare string literal — switching to a different
  candidate later is a one-line change, no need to dig the model ids back out of the changelog or
  re-run `test_model_speed.py` just to remember what was tried.

## [2026-10-31] Notes — Verified gpt-5.6-luna, Still Slower Than gpt-4o-mini

Per correction: the right model id is `gpt-5.6-luna` (the low-cost/high-volume tier of the newer
GPT-5.6 family — Sol/Terra/Luna — released after this project's main story model, `gpt-5-mini`,
was originally chosen), not `sol-luna`. Benchmarked it with the same
`Assets/Scripts/OpenAI/Tools/test_model_speed.py`: avg ~2.3s/call — genuinely faster than the rest
of the `gpt-5` family (`gpt-5-mini` ~4.2-5.5s, `gpt-5-nano` ~8.9-9.1s), but still ~3.5x slower than
`gpt-4o-mini`/`gpt-4.1-nano` (~0.6-0.7s). `OpenAIBasics.FAST_MODEL` stays `gpt-4o-mini`.

## [2026-10-30] Fix — Fast Follow-Up Model Was Actually Slower; Thinking Indicator Build Path

### Fixed

- **`gpt-5-nano` (the previous `FAST_MODEL` choice) was slower than `gpt-5-mini`, not faster**:
  benchmarked with a new `Assets/Scripts/OpenAI/Tools/test_model_speed.py` (not part of the
  runtime) — `gpt-5-nano` averaged ~9s/call vs `gpt-5-mini`'s ~4s; the `gpt-5` family appears to
  carry high latency overhead across its whole size range, likely internal reasoning steps
  regardless of tier. `gpt-4o-mini` and `gpt-4.1-nano` both averaged ~0.7s in the same test — ~6x
  faster than `gpt-5-mini`, ~12x faster than `gpt-5-nano`. `OpenAIBasics.FAST_MODEL` switched to
  `gpt-4o-mini`. (`sol-luna`, also benchmarked per request, isn't a real/available model — 404s.)
- **Thinking indicator could silently never appear**: `BuildThinkingIndicator()` was only called
  from the code-built hierarchy path (`BuildHierarchy()`), which a prefab-based bubble (`Tools >
  Create Speech Bubble Prefab`) skips entirely — `ShowThinkingIndicator()` would then silently
  no-op forever (`_thinkingIndicatorGO` stays null). Now also built unconditionally right after
  the prefab-vs-code-built branch in `Awake()`, guarded so it only builds once either way.
- Added a `Debug.LogWarning` in `FindObjectTask.HandleWrongTap()` when neither `fillerPhraseBank`
  nor the legacy `fillerBank` is assigned, so a missing-assignment case (no filler, no indicator)
  is visible in the Console instead of just silently doing nothing.

## [2026-10-29] Fix — Unsupported TTS Voices, Thinking Indicator Redesign

### Fixed

- **Filler phrase audio generation 400'd on "ballad"**: `CharacterVoiceMap` (and the filler phrase
  voice list) included the newer OpenAI voices (ash/ballad/coral/sage/verse), but
  `OpenAITTSManager` uses the `tts-1`/`tts-1-hd` models, which only support the 6 "classic" voices
  (alloy/echo/fable/onyx/nova/shimmer) — the newer ones belong to a different model/endpoint this
  project doesn't use. This silently affected the MAIN story voice selection too (any character
  mapped to one of the unsupported voices would have failed the same way, not just fillers).
  `CharacterVoiceMap.GetVoice()` and `FillerPhraseBankTools.VoiceIds` both restricted to the 6
  supported voices — some age/gender combinations now share a voice (e.g. all Seniors → Fable)
  as an accepted tradeoff. Regenerated `filler_phrases.json` and re-ran
  `generate_filler_phrase_audio.py` with the corrected list.

### Changed

- **"Thinking…" indicator redesigned**: the plain animated-dots text label is replaced with a
  small glowing icon + "Thinking" label, reusing `SinusoidalGlowEffect` (the same glow already used
  on the Lumiere button/hint button) rather than inventing a new visual language. It's a
  self-contained element built by `SpeechBubbleUI` itself (not the real Lumiere button, which
  stays fully hidden for the whole session as before) — shown only between a stitched filler
  finishing and the real response arriving, exactly as before, just restyled.

## [2026-10-28] Added — First-Person Prompt, Stitched Per-Voice Fillers, Thinking Indicator, Fast-Model Follow-Ups

### Changed

- **AI prompts now require first-person narration**: `KitchenFindGame.BuildInitialMessages()` (and
  all four follow-up prompts — wrong-guess, glow-reveal hint, full-reveal, success) now explicitly
  instruct "speak in first person... never say '{charName}' or refer to yourself in third person" —
  fixes the model writing lines like "Victoria needs..." instead of "I was just thinking...".
- **`BuildInitialMessages()` is difficulty-aware**: now reads `maxStoryLines`/`vocabularyGuidance`
  from `FindObjectDifficultyManager.CurrentSettings` (added 2026-10-08 but never actually
  consumed until now) and folds them into the instructions; wording tightened generally.
- **Follow-up turns (wrong-guess/hint/success/reveal) now use a faster/cheaper model**:
  `OpenAIBasics.FAST_MODEL` ("gpt-5-nano") via `KitchenFindGame.SendAsync(..., useFastModel: true)`
  in `FindObjectTask.RunFollowupAsync()`. The main story turn (sets up the whole session) still
  uses the slower/better `GPT_5_MINI`. Both `ContinueChatAsync()`/`SendAsync()` gained an optional
  model parameter defaulting to the original behavior for any other caller.

### Added

- **`FillerPhraseBankSO.cs`**: replaces `FillerLineBankSO` for Find Object's wrong-guess/hint
  fillers (old class/field kept as a legacy fallback, not removed). A `FillerPhraseSet` holds 4
  short phrase pools (acknowledgment / reaction / status / transition) stitched together at
  playback into one longer line, each phrase carrying one pre-recorded clip PER CHARACTER VOICE
  (`VoiceClip`, keyed by `OpenAI.Voice.Id`) instead of one fixed narrator voice.
- **`SpeechBubbleUI.ShowHelperStitchedFiller()`**: plays the 4 picked phrases' voice-matched clips
  back-to-back via a new coroutine, showing the combined text immediately. Directly fixes the
  reported problem — a short single-sentence filler finishing well before the real API response,
  leaving a silent, unindicated dead gap that looked broken.
- **"Thinking…" indicator**: once the stitched filler finishes playing, a small animated label
  (`ThinkingIndicatorRoutine`) takes over in the corner of the helper panel and keeps cycling until
  the real response arrives — `ShowHelper()`/`HideHelper()` now both call `StopFillerAndThinking()`
  first, so it's always cleared the moment real content takes over.
- **`generate_filler_phrase_audio.py`** + **`FillerPhraseBankTools.cs`**: new generation pipeline
  (`Create Filler Phrase Bank Asset` → `Export Filler Phrases To JSON` → run the Python script →
  `Auto-Assign Filler Phrase Clips`) that fans out every phrase across every character voice
  (`FillerPhraseBankTools.VoiceIds`, matching `CharacterVoiceMap`'s voice set) instead of
  generating one fixed-voice clip per sentence.

### Notes

- The stitched phrase texts (`FillerPhraseBankTools.cs`) are the literal set requested: part1
  (Hmmmm/Oooh/Ahaaaa/Let's see/OK), part2 (I see/Nice try/Interesting/Nice shot), part3 (We're not
  far/It's still not there), part4 (Let's think again/Let's try again/Let me explain it again) for
  wrong guesses, with a parallel but distinct set for hints.
- Audio for the new phrase bank hasn't been generated yet — `generate_filler_phrase_audio.py`
  needs to actually be run (same as the original filler pipeline did) before
  `FindObjectTask.fillerPhraseBank` has real clips to play; until then it falls back to whatever
  text-only phrases exist (no audio, silent playback) unless `fillerBank` (legacy) is also assigned.

## [2026-10-27] Fix — Settings/Find Object Panels Stacked Canvases on One Shared GameObject

### Fixed

- **Neither the Settings button nor "Find" did anything**: `AccessibilitySettingsUI` and
  `FindObjectDifficultyUI` were both added directly onto `Lumier_MainController`'s own GameObject
  (`gameObject.AddComponent<...>()`), and each independently builds its own full
  `Canvas`/`CanvasScaler`/`GraphicRaycaster` in `Awake()` — meaning that one GameObject ended up
  carrying multiple stacked Canvases (on top of `FindObjectPoolIndicatorUI`'s own, already there).
  Multiple same-sort-order canvases sharing one GameObject have ambiguous raycast/render ordering.
  `Lumier_MainController.Awake()` now creates each on its own dedicated child GameObject instead —
  the same pattern `DialogueNavigationUI` already uses safely.

### Notes

- If the Settings button specifically still does nothing after this, double check
  `Lumier_MainController.settingsButton` is actually assigned in the Inspector — without it, the
  rebind falls back to `GameObject.Find("Settings Button")`/`"SettingsButton"`, which silently
  does nothing if the real GameObject is named differently (logs a warning in the Console).

## [2026-10-26] Changed — Difficulty Picker Re-Gated: Before the Game, Not Mid-Session

Corrects the previous entry's flow per feedback: difficulty should be chosen as a gate right after
picking "Find" in the task menu (Main Scene), with the scene transition only happening once a
level is chosen — not accessed mid-session via a repurposed Lumiere button.

### Changed

- **`FindObjectDifficultyUI`** is now owned by `Lumier_MainController`, not `FindObjectTask`.
  Gained an `OnDifficultyChosen` event, fired after a level button is tapped — the panel no longer
  closes or starts anything itself, the caller decides.
- **`Lumier_MainController.HandleTaskSelected(TaskType.Find)`** no longer starts the game inline —
  it opens `findObjectDifficultyUI` and sets `OnDifficultyChosen` to close the panel and call a new
  `StartFindObjectGame()` (the extracted GoTo()/Begin() logic that used to run directly in that
  switch case).
- **`FindObjectTask.Begin()`/`FinishSession()`**: reverted back to simply hiding/restoring the
  Lumiere button for the session (undoing the previous entry's rebind-to-open-settings change) —
  it has no settings-related role during a session anymore now that difficulty is chosen upfront.

## [2026-10-25] Added — Settings UI: Find Object Demo Panel + General Accessibility Panel (Items 6 & 7)

### Added

- **`FindObjectDifficultyUI.cs`**: Easy/Medium/Hard picker for Find Object, with a live readout of
  what the level changes (wrong-taps-before-hint, story length, vocabulary guidance) — shown in
  plain sight, not buried in the Inspector, since this is meant for a presenter to demonstrate
  live. Writes to `FindObjectDifficultyManager`.
- **`AccessibilitySettings.cs`**: static, PlayerPrefs-persisted font size / text color / panel
  background color, with an `OnChanged` event. Unlike `FindObjectDifficultyManager` (which resets
  every launch by design), this is meant to be a remembered player preference.
- **`AccessibilitySettingsUI.cs`**: swatch-based color pickers + a font-size stepper (deliberately
  not a full HSV picker — kept simple per request).

### Changed

- **Lumiere button repurposed during an active Find Object session, not hidden**: reverts the
  earlier "hide the Lumiere button for the session" behavior. `FindObjectTask.Begin()` now rebinds
  the button's `onClick` (`RemoveAllListeners()` first — defensively clears whichever listener
  `Lumier_MainController.Start()` already wired, regardless of which of the two `Start()`/`Begin()`
  calls happens to run first) to open `FindObjectDifficultyUI` instead of the main task menu, which
  has no use mid-task anyway.
- **The scene's existing gear-icon Settings button repurposed**: was wired to `UIManager.BackToMenu()`
  (load the Main Menu scene); `Lumier_MainController.Awake()` now auto-adds `AccessibilitySettingsUI`
  and rebinds that button to open it instead. New `Lumier_MainController.settingsButton` Inspector
  field — assign the existing gear button there.
- **`SpeechBubbleUI`** applies `AccessibilitySettings` (font size, text color, panel background) to
  its body/helper text and both panels at build time, and live (via `OnEnable`-subscribed
  `OnChanged`) while a bubble is on screen — a change made through the settings panel shows up
  immediately, not just on the next session.

### Notes

- `AccessibilitySettingsUI`'s gear-button rebind falls back to `GameObject.Find("Settings Button")`/
  `"SettingsButton"` if `settingsButton` is left unassigned — rename the fallback in code if the
  actual GameObject is named differently and assignment is skipped.

## [2026-10-24] Added — Difficulty Levels (Item 3 of the Roadmap)

### Added

- **`FindObjectDifficultyManager.cs`**: static singleton holding the current `FindObjectDifficulty`
  (Easy/Medium/Hard, starts at Medium, not persisted) and a per-level `FindObjectDifficultySettings`
  table (`wrongAttemptsForHint`, `maxStoryLines`, `vocabularyGuidance`). Deliberately not a
  ScriptableObject asset — the shared config needs to be changeable live by a presenter during a
  demo (roadmap item 6), not authored once at design time.

### Changed

- **`FindObjectTask`'s fixed `wrongAttemptsForHint` Inspector field removed** — the hint button's
  wrong-tap threshold now reads `FindObjectDifficultyManager.CurrentSettings.wrongAttemptsForHint`
  live, so changing difficulty actually changes behavior immediately, mid-session even.

### Notes

- `maxStoryLines`/`vocabularyGuidance` exist in the settings table but nothing reads them yet —
  that's roadmap item 4 (prompt revision), next.

## [2026-10-23] Fix — Pool Disk Cache Silently Reused Stale Pre-Voice-Mapping Audio

### Fixed

- **"No change in voices" after adding per-character voice selection**: `FindObjectSessionPool`
  loads up to `TargetPoolSize` (2) previously-saved sessions from disk before generating anything
  new, and only regenerates a slot once it's actually consumed — so the 2 sessions already
  persisted on disk from before the voice-mapping change kept getting replayed verbatim (old
  default voice baked into their audio) for exactly 2 play-throughs, long enough to look like the
  feature just wasn't working at all, before a 3rd attempt would have finally hit freshly
  generated (and correctly voiced) audio.
- Added `PersistedSession.schemaVersion` (`CurrentSchemaVersion = 2`, bumped for this change) —
  loading a session persisted under an older version now treats it the same as a corrupt/
  incomplete one: discarded and regenerated, rather than silently reused. This is a general
  safety net, not specific to voice — bump `CurrentSchemaVersion` for any future change that
  affects how a saved session's audio/content should come out.

## [2026-10-22] Added — Per-Character TTS Voice (Item 2 of the Roadmap)

### Added

- **`CharacterVoiceMap.cs`** (`Assets/Scripts/OpenAI/`): maps `CharacterProfile.ageRange`+`gender`
  to an OpenAI `Voice` and `creatureType` to a pitch multiplier. Single place to retune either
  table — OpenAI doesn't officially label its voices by age/gender, so these are best-effort,
  subjective pairings.
- **`OpenAITTSManager`/`TTSManager`**: `Speak()`, `SynthesizeAsync()`/`PreSynthesizeAsync()`, and
  `PlayClip()` all gained optional `voiceOverride`/`pitch` parameters (default `null`/`1f`,
  fully backward compatible with existing single-argument callers). Voice is baked into the
  synthesized audio at request time; pitch is applied at playback via `AudioSource.pitch` instead,
  since it has to apply the same way whether the clip came from a live call or a pre-synthesized
  one from the pool.
- **`FindObjectSessionPool.GenerateAsync()`** now resolves the session's voice via
  `CharacterVoiceMap.GetVoice()` once and passes it into every per-line `PreSynthesizeAsync()`
  call, so the pooled story audio already sounds like the character.
- **`SpeechBubbleUI.SetVoice(Voice, float)`**: called once by `FindObjectTask` right after
  `SpawnBubble()` (`CharacterVoiceMap.GetVoice/GetPitch(CurrentProfile)`), stored for the bubble's
  lifetime and threaded through every subsequent `Speak()`/`PlayClip()` call it makes — including
  wrong-guess/hint/success follow-ups and pre-recorded filler playback — so the character's voice
  stays consistent for the whole session, not just the initial pooled story.

## [2026-10-21] Added — Character Identity Metadata (Age/Gender/Creature Type)

First of a 7-item roadmap (see `LUMIERE_PROJECT_DOCS.md` §17.2): character identity → voice
selection, difficulty levels, prompt revision, continuous play, a demo config panel, and an
accessibility settings page. This entry covers item 1 only.

### Added

- **`CharacterProfile` gained identity fields**: `ageRange` (`CharacterAgeRange`: Child/Teen/
  Adult/Senior), `gender` (`CharacterGender`: Unspecified/Male/Female), `creatureType`
  (`CreatureType`: Human/Cat/Dog/OtherAnimal) + `creatureDetail` (free text, used only for
  OtherAnimal, e.g. "rabbit"). `CharacterProfile.CreatureLabel` returns `creatureDetail` when set
  and creatureType is OtherAnimal, else the enum name.
- **`KitchenFindGame.DescribeCharacterIdentity()`**: builds a short descriptor (e.g. "Senior Female
  Human", "Child Dog") now included in `BuildInitialMessages()`'s prompt as part of the character
  line, so the AI's writing already reflects who the character actually is — ahead of the full
  prompt revision (roadmap item 4).
- **`CharacterRegistryTools.GuessCreatureType()`**: `Create`/`Refresh Character Registry` now
  auto-guesses `creatureType` from whichever Animator state-manager component
  (`CatStateManager`/`AnimalStateManager`) is present on each NPC — a starting point, not a
  substitute for manually refining it (can't distinguish a dog from any other
  `AnimalStateManager`-driven creature on its own).

### Notes

- Voice selection driven by this metadata (roadmap item 2) is not implemented yet — these fields
  exist but nothing reads them for TTS purposes so far.

## [2026-10-20] Fix — Corrected Button Mixup: Hint Button (Not Replay) Moved to Nav Bar

### Changed

- **Reverted the previous turn's move of the Replay button** — that was the wrong button. The
  Replay button is restored to its original spot inside the speech bubble's `ControlsRow`
  (`SpeechBubbleUI.cs`), unchanged from before. What actually needed to move was the **hint**
  button: previously a tiny 36x36 gold corner badge on the bubble panel, easy to miss and hard to
  tap. It's now a full-size (`72x72`) button in `DialogueNavigationUI`'s bottom bar, centered
  between the ◀ ▶ story arrows — `SpeechBubbleUI.ShowHintButton()/HideHintButton()/OnHintClicked`
  and its `SinusoidalGlowEffect` wiring are gone from `SpeechBubbleUI` entirely and now live on
  `DialogueNavigationUI` instead (`ShowHintButton()/HideHintButton()`, new `OnHint` event).
  `FindObjectTask` wires `_navUI.OnHint` instead of `_bubble.OnHintClicked`, and its three
  `ShowHintButton()/HideHintButton()` call sites now go through `_navUI` instead of `_bubble`.
- Unlike the arrows, the hint button's visibility is NOT tied to `RefreshButtons()`/the normal
  show cycle — it only appears via explicit `ShowHintButton()` (after enough wrong guesses) and
  hides via `HideHintButton()`. Since `_navUI` persists across sessions (unlike `_bubble`, which
  is destroyed and recreated each time), `Begin()` now explicitly calls `_navUI.HideHintButton()`
  before showing nav for a new session — otherwise a hint shown but never used in a previous
  session would still be showing in the next one.

## [2026-10-20] Fix — Glow Still Not Visible, Replay Button Moved to Nav Bar

### Fixed

- **Glow still didn't show after the previous crash/keyword fix**: two more bugs in
  `GlowEffect.EnsureMaterial()`. (1) It called `GetComponent<Renderer>()` on exactly the GameObject
  the component lives on — but most item prefabs have the actual mesh (and its `Renderer`) on a
  *child* under an empty root transform, the same transform `Interactive`/`GlowEffect` are on, so
  it found nothing. Changed to `GetComponentInChildren<Renderer>()`. (2) `glowMaterialIndex`
  defaulted to `1`, assuming a dedicated second "glow" material slot — most props only have one
  material (index 0), so the bounds check failed and it silently gave up. Now clamps into whatever
  range the renderer's materials array actually has, so a single-material item glows on that one
  material instead of requiring a second slot it doesn't have. Also added a `Debug.Log` in
  `Activate()` reporting whether a material was actually resolved, to make this directly visible in
  the console next time instead of a silent no-op.

### Changed

- **Replay button moved out of the speech bubble into the bottom nav bar**: it used to be a 42x42
  button crammed next to the speed slider inside the bubble panel's `ControlsRow` — small and
  oddly placed. It's now a full-size (`72x72`) button in `DialogueNavigationUI`, centered between
  the ◀ ▶ story arrows, wired as a new `OnReplay` event (`FindObjectTask` forwards it to
  `SpeechBubbleUI.ReplayCurrentLine()`, a new public wrapper around the existing private
  `SpeakCurrentLine()`). Hidden together with the arrows whenever "Look Around" replaces them. The
  old in-bubble button is no longer built in the code-built hierarchy path; `SpeechBubbleUI`'s
  `_replayButton` field remains only for prefab-based wiring.

## [2026-10-19] Fix — GlowEffect Never Actually Glowed

### Fixed

- **`GlowEffect.Activate()` silently crashed when called the same frame the component was added**:
  `Start()` resolves `glowMaterial`, but Unity defers a runtime-`AddComponent()`ed script's own
  `Start()` until its next update — `FindObjectTask.OnHintRequested()` calls `Activate()`
  immediately after `AddComponent<GlowEffect>()`, so `glowMaterial` was still null, and
  `set_material_transparent(true)` threw a `NullReferenceException` on `glowMaterial.renderQueue`
  before the glow coroutine ever started. Extracted the material lookup into `EnsureMaterial()`,
  called from both `Start()` and the top of `Activate()` (idempotent), so activating immediately
  after adding the component now works.
- **Emission was never actually enabled on the material**: setting `_EmissionColor` via script does
  nothing visually unless the shader's emission feature is turned on for that material (normally
  done by checking "Emission" in its Inspector) — invisible on any material that's never had that
  touched, which every runtime-`AddComponent`ed case hits by definition. `EnsureMaterial()` now
  also calls `glowMaterial.EnableKeyword("_EMISSION")` and sets
  `globalIlluminationFlags = RealtimeEmissive`.

## [2026-10-19] Added — Lumiere Button Hidden During Find Object, Glow-Then-Reveal Hint Flow

### Added

- **`FindObjectTask.lumiereButtonRef`** (`[SerializeField] GameObject`): optional. Assign the
  scene's "Lumiere_Button" here — hidden for the duration of a Find Object session (`Begin()`)
  and restored when it ends (`FinishSession()`). Leave unassigned if this scene has no such button
  — falls back to `GameObject.Find("Lumiere_Button")`, cached the first time it's found (active)
  since `GameObject.Find()` can't find it again once hidden.
- **GlowEffect attached at runtime to only the current target item**, not pre-authored on every
  find-able item in the scene: `OnHintRequested()` checks `GetComponent<GlowEffect>()` on the
  resolved target and `AddComponent<GlowEffect>()`s one on the spot if it's missing. Cleaned up in
  `FinishSession()` — destroyed if it was added at runtime, left in place (just deactivated) if the
  item already had one authored.
- **Glow-then-reveal hint flow**, replacing the old open-ended "click for an increasingly specific
  text hint" loop: the hint button (still shown after `wrongAttemptsForHint` wrong taps, default 3)
  is now a one-shot "reveal" — clicking it:
  1. Makes the target item glow in the 3D scene via its own `GlowEffect` component
     (`OnHintRequested()` looks it up through the new `CommandsCenter.GetInteractive(name)`) and
     tells the player to look for the glow and try again (`KitchenFindGame.BuildGlowRevealMessage`).
  2. If that next tap is also wrong, `HandleWrongTap()` now checks a `_revealArmed` flag and routes
     to `RevealItemInHud()` instead of another spatial nudge — the item is shown directly in the
     HUD slot (reusing the same `ShowTappedItemThenReposition()` path a real tap would use) with a
     dedicated message (`KitchenFindGame.BuildFullRevealMessage`) inviting the player to tap it.
  The glow stays lit until the real correct tap; `FinishSession()` now explicitly deactivates it
  (nothing else in the teardown path touches a component living on the world item itself) and
  resets `_revealArmed`.
- **`CommandsCenter.GetInteractive(string name)`**: public lookup into the private
  `_interactivesDic`, needed so `FindObjectTask` can reach the target `Interactive`'s `GlowEffect`
  without the dictionary itself being exposed.

## [2026-10-18] Fix — NPC Drifted Off Staging Point, Object_2 Kept Showing Picked Item

### Fixed

- **NPC landed at a seemingly random spot instead of the assigned staging point**: `PauseNPC()`
  disabled `NPCWander`, but the actual movement is driven by a separate `CharacterMover` component
  with its own `Update()` that keeps applying whatever axis/target `NPCWander` last gave it via
  `SetInput()` — disabling `NPCWander` only stops it from calling `SetInput()` again, it doesn't
  zero that cached input. The "paused" NPC kept walking on that stale input every frame, so right
  after `Begin()` set its transform to `npcStagingPoint`, `CharacterMover.Update()` dragged it away
  again on the very next frame. `PauseNPC()` now zeroes `CharacterMover`'s input and disables the
  component outright (re-enabled in `ResumeNPC()`), so the NPC can't move at all while staged —
  every NPC now reliably lands on the exact same assigned point, not wherever its residual
  momentum happened to carry it.
- **Object_2 kept showing the tapped item after a correct guess**: the HUD slot was only cleared
  in `FinishSession()`, which doesn't run until the success line finishes playing in the bubble —
  so the picked item sat there for the whole congratulatory message. `HandleCorrectTap()` now
  clears it immediately via `CardHandler.ForceHideImmediate()` the instant the guess is confirmed
  correct; `FinishSession()`'s existing clear stays as a no-op safety net for the HUD-hide case.

## [2026-10-18] Fix — HUD Disappeared Before Bubble on Correct Guess

### Fixed

- **HUD vanished the instant the right item was tapped, well before the bubble's success line
  finished**: `LateUpdate()`'s HUD self-heal was keyed off `_guessingActive`, but
  `HandleCorrectTap()` calls `StopGuessing()` (clearing `_guessingActive`) immediately, while the
  success message still has to play in the bubble and `FinishSession()` doesn't run until that
  completes — so the self-heal force-closed the HUD a full response ahead of the bubble. Added a
  separate `_hudShouldBeVisible` flag (true from `EnterGuessingPhase()`, false only once
  `FinishSession()` tears both down) and keyed the self-heal off that instead — HUD and bubble now
  disappear together.

## [2026-10-18] Fix — ARDialogueFader Stuck Black After Find Object Ends

### Fixed

- **`ARDialogueFader` stayed visible (solid black) after a Find Object session ended**:
  `ARDialogueMode.FadeOutThen()` faded to black, ran its callback (which calls
  `SceneTransitionManager.Instance.ReturnHome()`), and deliberately never faded back in — on the
  assumption that the scene load it triggers destroys this fader and a fresh, hidden one renders
  in its place. That assumption breaks whenever `SceneTransitionManager.Instance` is `null` (e.g.
  testing a 3D scene like House directly, without having gone through the AR scene's `GoTo()`
  hand-off first) — `ReturnHome()` then silently no-ops, no scene load ever happens, and the fader
  is left permanently opaque with `blocksRaycasts = true`, swallowing all input.
  `FadeOutThen()` now unconditionally fades back in after its callback runs. If a real scene load
  does happen inside the callback, this fade-back-in coroutine is destroyed along with the old
  scene before it matters — harmless. If no scene load happens, the cover reliably lifts instead
  of staying stuck.

### Notes

- This only fixes the fader getting stuck; it doesn't address the underlying scene-topology
  question (Main Scene vs. Focus Scene) — right now there is no real AR scene wired into this
  test setup, so there's nothing yet to verify about the fader's cross-scene lifecycle beyond
  "it does not get stuck." Once an actual AR ↔ 3D scene hand-off exists, confirm the fader still
  behaves correctly across the real transition (a fresh `ARDialogueMode`/fader per scene, per
  `FindObjectTask.Awake()`'s auto-create-on-this-GameObject pattern, should already do the right
  thing — each scene's fader starts hidden via `BuildFaderCanvas()`).

## [2026-10-17] Fix — HUD Self-Healing Hide, Other NPCs' Floating Icons Hidden, NPC Staging Position

### Added

- **`FindObjectTask.npcStagingPoint`** (`[SerializeField] Transform`): optional. Place an empty
  Transform anywhere in the scene that won't block the player's view and assign it here — the
  chosen NPC is moved there (position + rotation) right before camera framing in `Begin()`, and
  moved back to its original spot during `FinishSession()`'s teardown. Not required; if left
  unassigned, behavior is unchanged (NPC stays wherever it already was).

### Fixed

- **HUD still briefly visible on first "Find Object" click**: rather than trust every possible
  activation path (reparenting into `DialogueStack`, a stray activation, a timing race before
  `Awake()`'s direct-reference hide takes effect) to never transiently show it, `LateUpdate()` now
  self-heals every frame — if `HUD_Selected_Objects` is active while `_guessingActive` is false, it
  gets force-closed immediately, regardless of what activated it or why.
- **Other (frozen/hidden) NPCs' floating "?" icons stayed visible**: `FreezeOtherNPCs()` disables
  renderers/`CharacterController` on each non-chosen NPC, but the floating icon lives outside that
  hierarchy (a separate object `CharacterAgent` controls, not a child of it) — disabling renderers
  never touched it. Now calls `agent.HideIcon()` for every frozen NPC, restored via
  `ShowIcon(TaskType.Find)` in `RestoreOtherNPCs()`.

### Notes

- Icon restoration (both the chosen agent's and other frozen NPCs') unconditionally calls
  `ShowIcon(TaskType.Find)` rather than restoring each NPC's actual prior visibility state —
  `NPCFloatingIcon` doesn't expose a way to query whether it was visible before, so this doesn't
  respect whatever random per-NPC roll `LumiereSceneDirector` originally made. Reasonable for now;
  revisit if that distinction matters later.

## [2026-10-16] Fix — HUD Reveal Timing Was Wrong, Not Missing: Should Show at "Look Around", Not First Tap

### Clarified requirement

`HUD_Selected_Objects` should become visible as soon as "Look Around" is tapped (empty, before any
guess), stay visible for the rest of guessing, and hide again only once the session concludes — not
gated behind the player's first actual tap, which is what was built. "Invisible after the bubble
appears" was accurately describing that gap: before any tap, the code correctly left HUD in its
default-hidden state, which just didn't match the actual intended timing.

### Changed

- **`EnterGuessingPhase()` now reveals `HUD_Selected_Objects` immediately** (right when "Look
  Around" is tapped), instead of `ShowTappedItemThenReposition()` doing it only after the first tap
  actually lands. `FinishSession()`'s hide-on-conclude was already correct and is unchanged.

## [2026-10-15] Fix — Bubble Position Was Event-Triggered, Not State-Driven (Found via User Diagnosis)

### Root cause (confirmed by directly toggling HUD_Selected_Objects active in the Inspector during Play)

`HUD_Selected_Objects`'s own position is fixed at the stack's top anchor (`Y=0`, always). The
*bubble* is the one that moves — to `Y=0` (HUD's spot) when HUD is inactive, or below HUD's actual
height when it's active — but `RepositionBubbleInStack()` was only called from specific trigger
points in `FindObjectTask` (spawn, `EnterGuessingPhase()`, after a tap). Any OTHER change to HUD's
active state — existing Card code this script doesn't control, or simply toggling the Inspector
checkbox by hand to test — left the bubble stuck at its last-computed position while HUD jumped to
its own fixed spot, landing both exactly on top of each other.

### Fixed

- **`RepositionBubbleInStack()` now runs every frame from `LateUpdate()`** (alongside the existing
  live face-PiP repositioning) instead of only at specific trigger points — state-driven, not
  event-triggered. The bubble now always reflects `HUD_Selected_Objects`'s actual current active
  state, regardless of what changed it or when.

## [2026-10-14] Fix — HUD Visible-Flash Root Cause: GameObject.Find() Is a Timing Race, Not Just an Active-Only Search

### Root cause

Every prior fix in this area (retry loop, caching after first find, etc.) patched a symptom of the
same underlying problem: `FindObjectTask` was locating `HUD_Selected_Objects` via
`GameObject.Find()` in `Start()`. That's inherently a **timing race** — nothing guarantees the
object is already instantiated/active at the exact moment `Find()` runs, and `Find()` only searches
active objects regardless. For however many frames that race takes to resolve, `HUD_Selected_Objects`
is genuinely visible in its original, un-hidden state — not a logic bug "putting it somewhere else",
just nothing hiding it yet.

### Added

- **`FindObjectTask.hudSelectedObjectsRef`**: a direct `[SerializeField] GameObject` Inspector
  reference — drag `HUD_Selected_Objects` into it directly in the Editor. A serialized reference is
  resolved during scene deserialization, before any script's `Awake()` runs, so hiding it via this
  reference in `Awake()` is guaranteed to happen before the first frame ever renders — zero race,
  zero visible flash, regardless of initialization order. **Requires one manual Editor step**: open
  the scene, select the `FindObjectTask` component, and assign this field. Falls back to the old
  `GameObject.Find()` + retry-loop behavior (timing-dependent, possible brief flash) if left empty.

## [2026-10-13] Fix — HUD Never Reappeared: GameObject.Find() Doesn't See Deactivated Objects

### Fixed

- **`HUD_Selected_Objects` never showed up again once hidden** — `GameObject.Find()` only searches *active* GameObjects in the scene. The moment `EnsureDialogueStackParent()` deactivates it, every subsequent `GameObject.Find("HUD_Selected_Objects")` call (in `ShowTappedItemThenReposition()`, `FinishSession()`, `RepositionBubbleInStack()`) silently returns `null`, so the re-show call had nothing to activate — the hide was permanent from that point on. Fixed by caching the reference once (`FindObjectTask._hudSelectedObjects`) the first time it's found, and using that cached reference everywhere instead of re-finding it by name; the only remaining `GameObject.Find(HudSelectedObjectsName)` call is the initial lookup inside `EnsureDialogueStackParent()`.

## [2026-10-12] Fix — HUD Hide-Race + PiP Now Locks Onto iconAnchor Instead of Bounds Heuristic

### Fixed

- **`HUD_Selected_Objects` briefly visible on Focus Scene start, then disappearing**: `EnsureDialogueStackParent()` (called once from `Start()`) could run before `HUD_Selected_Objects` actually existed yet, since Unity doesn't guarantee `Start()` execution order between different scripts — a failed `GameObject.Find` that early meant the hide never happened until `SpawnBubble()` tried again much later, during which the player saw it in its original visible state. Fixed by retrying across up to 60 frames (`FindObjectTask.EnsureDialogueStackParentRetrying()`, a coroutine) instead of attempting once.

### Changed

- **`PositionFacePiPCamera()` now locks its focus point onto `CharacterAgent.iconAnchor`** when assigned, instead of inferring "the head" from a fraction of the NPC's generic bounds height. `iconAnchor` is already the trusted, per-character-calibrated "above the head" reference point used elsewhere in this codebase (floating icon, speech bubble anchoring) — precisely because bounds/collider-based head inference is unreliable across different rigs (the bounds heuristic was very likely the cause of the reported "capsule/cube on their head" framing). Falls back to the humanoid head bone, then a bounds estimate, only for a character with no `iconAnchor` assigned. Camera distance still scales from the NPC's actual bounds height via the same FOV math as before, so framing remains size-appropriate regardless of the focus-point source.

## [2026-10-11] Fix — Face PiP Framing Now Bounds-Based (Scales to NPC Size), Not a Fixed Distance

### Fixed

- **`FindObjectTask.PositionFacePiPCamera()` rewritten to reuse `ComputeCameraPose()`'s bounds-based, FOV-driven distance approach** (used for the main dialogue camera) instead of a fixed world-unit `facePiPDistance` + `Animator` humanoid head-bone lookup. A fixed distance frames wildly differently depending on the NPC's actual size — reasonable for a human, but far too distant to fill the frame for a small character (e.g. an animal NPC), which is the likely reason the PiP "doesn't show the face" for some characters. It also silently fell back to the NPC's whole-body bounds center (not the face) for any non-humanoid `Animator`, since the head-bone lookup only works for `Animator.isHuman` rigs.
- New approach: frames the **top slice of the NPC's actual bounds** (`facePiPHeadHeightFraction`, default 0.2 = top 20% of total height) and computes camera distance from that slice's size via FOV math (`facePiPScreenFillFraction`, `facePiPMinDistance`/`facePiPMaxDistance` clamp) — scales correctly for any character size or rig type (humanoid or not), since it never depends on bone lookups. Replaces the removed `facePiPDistance` field; `facePiPVerticalOffset` now shifts the aim point from the head-slice's own center rather than from a bone position.
- Still live-tunable in Play mode via `LateUpdate()` (unchanged) — drag `facePiPHeadHeightFraction`/`facePiPScreenFillFraction`/`facePiPFieldOfView`/`facePiPVerticalOffset` on the `FindObjectTask` Inspector while testing to dial in framing per-character.

## [2026-10-10] Fix — Card-Preview Cameras Are Independent of the UI Stack; HUD Visibility Now Explicit

### Root cause found

`CardHandler.SetImage()` parents the cloned 3D object preview directly to `camTr1`/`camTr2`/`camTr3` —
**dedicated `Camera` GameObjects**, each rendering only its own object via a layer-restricted
culling mask, composited onto the screen through the **camera's own Viewport Rect** (normalized
screen coordinates). This is entirely independent of `HUD_Selected_Objects`'s `RectTransform`. All
the `DialogueStack` repositioning work only ever moved the "Glow" background decoration — the
actual rendered card content has been sitting in its own fixed, untouched screen position the
whole time. This also explains the black square: `CardHandler.ResetImage()` is a coroutine with a
**1-second delay** between destroying the cloned object and disabling its camera — a delay that can
get cut off by the scene transition immediately following `FinishSession()`, leaving the camera
active and rendering its own empty clear color (solid black) indefinitely at its fixed viewport rect.

### Added

- **`CardHandler.ForceHideImmediate(int)`**: synchronous equivalent of `ResetImage()` — destroys the
  cloned preview and disables its camera in the same call, no coroutine, no delay, cannot be cut off
  mid-way by a scene transition.

### Changed

- **`FindObjectTask`** now calls `ForceHideImmediate()` instead of the `ResetImage()` coroutine at
  both `EnterGuessingPhase()` and `FinishSession()`.
- **`HUD_Selected_Objects`'s visibility is now explicitly managed** rather than assumed to be
  handled by existing Card code (that assumption was wrong — it was visible even during the story
  phase, before any tap). `EnsureDialogueStackParent()` hides it immediately after building the
  stack; `ShowTappedItemThenReposition()` reveals it once a tapped item is actually in it;
  `FinishSession()` hides it again.
- **`EnsureDialogueStackParent()` now runs in `FindObjectTask.Start()`**, not lazily on first bubble
  spawn — previously `HUD_Selected_Objects` rendered at its original authored position for however
  long `Begin()`/`SpawnBubble()` took to run (camera tween + fades), then visibly jumped to the
  stack position once that finally happened. Running it at scene start means the player never sees
  the "before" position.

### Notes

- **Not yet fixed**: the card preview's camera viewport rect itself (wherever `camTr2` is configured
  to render on screen) is still independent of the bubble/HUD stack position — reasonable now that
  `HUD_Selected_Objects` starts hidden and only reveals once populated, but if the *camera's*
  rendered content needs to visually align with the (now correctly positioned) HUD background, that
  viewport rect would need to be read/repositioned too. Not attempted this pass — flagging it in
  case the rendered object still doesn't visually sit inside the HUD panel correctly.

## [2026-10-09] Face PiP — Full Teardown Instead of Disable, Live Framing Tuning in Play Mode

### Changed

- **`TeardownFacePiP()` now fully destroys the PiP camera and `RenderTexture`** (`Destroy()` + `RenderTexture.Release()`) instead of just disabling the camera — more defensive regardless of the exact mechanism behind a reported leftover black square after finishing a session; guarantees no stale camera/render-surface state can persist across a session boundary. `SetupFacePiP()` rebuilds both fresh next session. Also added to `OnDestroy()` as a safety net (RenderTexture is a plain object, not scene content — scene unload alone won't release it).
- **Face PiP framing is now live-tunable in Play mode**: added `FindObjectTask.LateUpdate()`, which re-reads `facePiPDistance`/`facePiPFieldOfView`/the new `facePiPVerticalOffset` every frame while guessing is active and re-applies them to the camera. These are ordinary `[SerializeField]` Inspector fields, so they can now be dragged during Play mode (select the `FindObjectTask` GameObject while testing) and see the framing update immediately — a practical way to dial in "doesn't show the face" without a code-change-and-retest round trip each time.

## [2026-10-08b] Revert — HUD_Selected_Objects Resize Was Wrong, Its 220px Height Is Load-Bearing

### Fixed

- **Reverted the `HUD_Selected_Objects` screen-percentage resize from the previous entry.** That resize (down to `Screen.height * 0.12` etc.) was based on an incorrect assumption that its fixed 1200×220px was an unadapted legacy size dominating small screens. It isn't — `CardHandler`'s card-preview rendering (the dedicated camera/layer compositing for `Object_1/2/3`) depends on that size to fit its content correctly, and shrinking it broke that rendering (content overflowing/misfit, rendering through the bubble) instead of fixing anything. `EnsureDialogueStackParent()` no longer touches `HUD_Selected_Objects`'s size at all — only its position (top of the shared stack). The now-unused `hudWidthFrac`/`hudHeightFrac` Inspector fields were removed.

## [2026-10-08] Fix — Dialogue Stack Rebuilt Without VerticalLayoutGroup (Explicit Positions)

### Fixed

- **Bubble rendered off-screen / at the bottom instead of below HUD**: `SpawnBubble()` created the bubble's root `GameObject` as a plain `new GameObject(...)` with no `RectTransform`. That used to get one implicitly, because `SpeechBubbleUI` unconditionally added a `Canvas` (which itself requires a `RectTransform`). Since `SpeechBubbleUI` now only conditionally owns a `Canvas` (reusing an ancestor one when hosted in the shared stack), the bubble's root carried a plain `Transform` into a UI/Canvas hierarchy when hosted — which does not anchor/position correctly. Fixed by explicitly giving it a `RectTransform` from creation (`new GameObject(name, typeof(RectTransform))`).
- **Removed `VerticalLayoutGroup` from `DialogueStack` entirely**, replacing it with directly-computed, explicit positions (`FindObjectTask.RepositionBubbleInStack()`): the bubble's `anchoredPosition.y` is set to `-(hudHeight + spacing)` when `HUD_Selected_Objects` is active, or `0` (right at the stack's anchor point) when it isn't — computed and set directly rather than left to a layout component whose behavior here proved unpredictable to reason about and debug without direct Editor access. Called at bubble spawn, after `EnterGuessingPhase()` resets the HUD card slot, and after a tap populates it (`ShowTappedItemThenReposition()`), since that's when `HUD_Selected_Objects`'s active state changes.
- **NPC's floating "?" task-eligibility icon hidden for the session**: it was rendering through/behind the bubble since both occupy the same screen region while the NPC stands under it (a separate, pre-existing `NPCFloatingIcon` overlap, unrelated to the HUD stacking work — conflated with it in testing since both showed up as "something behind the bubble"). `CharacterAgent.HideIcon()` at session start, `ShowIcon(TaskType.Find)` restored on `FinishSession()`.
- **Latent bug fixed in passing**: `FinishSession()`'s deferred `teardown` callback (invoked after an async fade) referenced `_chosenAgent` directly — but `_chosenAgent` is nulled synchronously right after `teardown` is *scheduled*, before the async fade actually completes and invokes it, so `SetTalking()`/`ResumeNPC()` were silently operating on `null` on the async paths. Fixed by capturing `_chosenAgent` into a local (`finishedAgent`) before the field is cleared, and using that inside the closure instead.

## [2026-10-07] Fix — HUD_Selected_Objects's Fixed 1200×220px Size Resized to Screen Percentage

### Fixed

- **`HUD_Selected_Objects` still visually dominated the screen after the `DialogueStack` stacking change** — that change only coordinates *position* (stacking the bubble below it); it never touched `HUD_Selected_Objects`'s own `RectTransform`, which was authored at a fixed **1200×220px**. On a small/differently-scaled test screen, that fixed size alone (same root cause as the bubble's original sizing bug, just on a different element) dominates the screen regardless of where the stack is anchored. Since the stack's `VerticalLayoutGroup` has `Control Child Size` off (children keep their own declared size), this fixed height also directly determined how much vertical space was reserved before the bubble — the actual "still like before" symptom for a *vertical* stack.
- Fixed in `FindObjectTask.EnsureDialogueStackParent()`: once `HUD_Selected_Objects` is re-parented into the new `DialogueStack`, its `RectTransform.sizeDelta` is now resized to `Screen.width * hudWidthFrac` / `Screen.height * hudHeightFrac` (new Inspector fields, defaults 0.55/0.12), the same screen-percentage pattern already used for the bubble.

### Notes

- Not yet verified: whether `Object_1`/`Object_2`/`Object_3` (children of `HUD_Selected_Objects`) have their own sizing/anchoring that assumes the old 1200×220 parent bounds — if so, shrinking the parent could make them overflow or misalign relative to it. Worth a specific look after this resize is confirmed to fix the dominant-size symptom.

## [2026-10-06] Find Object — Bubble Sized by Screen Percentage, Stacked Dynamically Below HUD

### Root cause update on the "glow" artifact

The large white glow/halo around the bubble (previously attributed to `SpeechBubbleUI`'s
`Custom/RoundedUI` shader and removed as a precaution) was actually **`HUD_Selected_Objects`'s own
`Image` component**, using a sprite literally named "Glow", sized 1200×220 and anchored near
top-center via the (now-removed) legacy `Chat_Container`. It simply overlapped the bubble because
both sat in the same screen region — nothing to do with `SpeechBubbleUI`'s rendering. Noting this
so the `RoundedCorners` removal isn't misread as "the" fix for that symptom; it was a reasonable
simplification on its own but not the actual cause.

### Changed

- **`SpeechBubbleUI` panel sizing switched from `CanvasScaler` reference-resolution scaling to plain
  screen-percentage sizing**, computed directly from `Screen.width`/`Screen.height` at `Awake()`
  (`panelWidthFrac`, `panelHeightFrac`, `topMarginFrac`, `helperPanelGapFrac`,
  `helperPanelHeightFrac`, `facePiPGapFrac`, `facePiPSizeFrac`). The reference-resolution approach
  (`UIScaling.ConfigureScaler`) was tried twice and reverted twice — it's only predictable when the
  reference aspect ratio is close to the runtime aspect ratio, and testing swung between a portrait
  phone target and a small landscape Editor Game view, landing on both "way too big" and "way too
  small" depending on which axis got matched. `UIScaling.ConfigureScaler()` now just forces plain
  `ConstantPixelSize` (scaleFactor 1) on every runtime-built canvas, so these percentage-computed
  pixel values are exactly what lands on screen.
- **`SpeechBubbleUI` no longer unconditionally owns a `Canvas`.** If parented inside an existing
  Canvas hierarchy, it reuses that ancestor Canvas instead of creating a redundant nested Overlay
  canvas (which would ignore parent layout and just re-cover the full screen). Only creates its own
  Canvas when spawned standalone — the fallback for scenes without the shared hierarchy below.
- **Bubble now stacks dynamically below `HUD_Selected_Objects`** instead of living in a fixed,
  independent screen position. `FindObjectTask.EnsureDialogueStackParent()` builds a fresh
  "DialogueStack" container at runtime (Canvas + `VerticalLayoutGroup`, spacing 20, top-center
  anchored) — replacing the legacy hand-authored `Chat_Container`, which has been removed from the
  scene — re-parents the existing `HUD_Selected_Objects` into it, and `SpawnBubble()` adds the
  bubble as the next sibling. Because Unity's layout groups skip inactive children, and
  `HUD_Selected_Objects`'s active state is already managed by existing Card code, the two now
  appear together dynamically: bubble alone at the top while HUD is empty/inactive, HUD-then-bubble
  once HUD is populated and shown — with zero manual position coordination between them.

### Notes

- If `HUD_Selected_Objects` isn't found in a given scene, `SpawnBubble()` falls back to the original
  standalone-Canvas bubble behavior, so this doesn't hard-break scenes without that hierarchy.
- Before deleting `Chat_Container` in the Editor: re-parent `HUD_Selected_Objects` out from under it
  first (e.g. to directly under `Canvas`) — deleting a parent deletes its children in Unity, and
  `Object_1/2/3` live under `HUD_Selected_Objects`.

## [2026-10-05] Find Object — Face PiP Hosted in Bubble, Bubble Glow Artifact Removed

### Changed

- **Face PiP moved into `SpeechBubbleUI`** (`ShowFacePiP(RenderTexture)`/`HideFacePiP()`), positioned immediately to the left of the main bubble panel via ordinary RectTransform anchoring, instead of living in its own separate Screen Space Overlay canvas. Answers a design question raised while testing: two independent canvases (even with identical `CanvasScaler` config) made "position the PiP relative to the bubble" awkward to reason about and keep correct — hosting the PiP's `RawImage` inside the bubble's own canvas means it's governed by the same coordinate space and scale factor as the bubble automatically. `FindObjectTask` still owns the `Camera`/`RenderTexture` (that's scene/NPC logic), it just hands the texture to the bubble to display.
- **Face PiP camera framing zoomed out and recentered**: `facePiPDistance` 0.6 → 1.1, `facePiPFieldOfView` 25° → 35°, and the aim point now sits slightly above the head bone (`+0.08` world units) instead of exactly on it — the head bone commonly sits at the neck/jaw, which was framing a close-up patch of skin instead of the face. Size increased from 140×140 to 160×160 (`SpeechBubbleUI.facePiPSize`).

### Fixed

- **`SpeechBubbleUI` panels no longer use the `Custom/RoundedUI` shader/`RoundedCorners`** for the main bubble or helper panel — they were producing a large white glow/halo extending well beyond the panel once the canvas started using a `CanvasScaler` (previously invisible under Constant Pixel Size). Root cause not fully isolated (the shader's SDF math itself is scale-invariant on inspection; no custom prefab is involved), so rather than keep guessing, removed the custom material/shader entirely — both panels now render as plain solid-color `Image`s with square corners, which is correct at any scale. Revisit rounded corners later if wanted, once Editor access allows live inspection of the actual glow.

## [2026-10-04] Fix — CanvasScaler Math Was a No-Op for the Tested Aspect Ratio + Emoji Tofu Boxes

### Fixed

- **`UIScaling.ConfigureScaler()` previous fix had no visible effect**: it used a fixed `matchWidthOrHeight = 0.5` against a portrait reference resolution (1080×1920). For a screen whose aspect is far from portrait (e.g. a landscape Editor Game view, or a landscape test device) — which the reported screenshot's wide/short framing strongly suggests — that computation lands the resulting scale factor close to **1.0, i.e. effectively no scaling at all**, indistinguishable from having no `CanvasScaler`. Fixed by computing `matchWidthOrHeight` dynamically from the actual runtime screen aspect vs. the reference aspect (match height when the screen is relatively wider than the reference, match width when relatively taller/narrower) — this always shrinks content to fit rather than risking a near-1.0 factor for a mismatched orientation.
- **Emoji/symbol button glyphs rendering as blank "tofu" boxes**: `✕` (exit), `💡` (hint), `🔊` (replay), and `◀`/`▶` (story nav) are not guaranteed to exist in TMP's default font asset — `💡`/`🔊` in particular are astral-plane emoji codepoints almost certainly absent from it, and would render as an empty box instead of the intended icon (very likely what the "□" squares in the reported screenshot actually are). Replaced all five with plain ASCII (`X`, `!`, `>`, `<`, `>`) which are guaranteed to render regardless of font glyph coverage.

## [2026-10-03] Fix — UI Scaling, Bubble/HUD Overlap on Scene Return, Face PiP Invisible

### Added

- **`UIScaling.cs`** (`Assets/Scripts/UI/`): shared `CanvasScaler` configuration (`ScaleWithScreenSize`, 1080×1920 reference, `matchWidthOrHeight = 0.5`) for the code-built runtime UI, so panels authored in fixed pixel dimensions stay proportionally consistent instead of literally that many pixels regardless of actual screen resolution.
- **`ARDialogueMode.FadeOutThen(Action)`**: a plain fade-to-black that doesn't fade back in (the incoming scene renders fresh) — independent of dialogue-mode state, safe to call whether or not `EnterDialogueMode` was ever used.

### Fixed

- **`SpeechBubbleUI` had no `CanvasScaler` at all** — every panel (700×220px main bubble, helper panel, etc.) rendered at literal fixed pixel size regardless of screen resolution, so on a low-resolution screen it dominated far more of the screen than intended. This was very likely the actual cause of "everything looks big." Now uses `UIScaling.ConfigureScaler()`, same as `DialogueNavigationUI`, `FindObjectPoolIndicatorUI`, and the new face PiP canvas (all now aligned to the same reference resolution for consistency).
- **Bubble/HUD overlap when returning from the Focus Scene to the Main Scene**: `FinishSession()`'s teardown (hiding/destroying the bubble, resuming the NPC, etc.) ran **synchronously with no fade at all** in the now-common case where "Look Around" already exited dialogue mode before guessing started — `ExitDialogueMode()` no-ops when not currently in dialogue mode, so that branch used to cut straight to teardown + scene load with zero masking, risking a one-frame overlap between the dying bubble and the incoming scene's HUD. Restructured so the whole teardown (bubble hide/destroy, nav hide, NPC resume, `ReturnHome()`) happens inside a callback — routed through `ExitDialogueMode()` when still actually in dialogue mode, or the new `FadeOutThen()` otherwise — so it's always masked by a fade instead of popping instantly.
- **Face PiP camera likely rendering nothing**: it copied `clearFlags`/`cullingMask` from `Camera.main`, which in an AR setup commonly uses `CameraClearFlags.Depth` (skips clearing color, relying on the AR background compositor to do it) — with no other camera ever writing into the PiP's private `RenderTexture`, that left its color buffer uncleared/undefined. Now always uses `CameraClearFlags.SolidColor` with an explicit background color and a full `~0` culling mask, independent of whatever state `Camera.main` happens to be in.

### Notes

- Adopted **"Main Scene"** (`XR_Home`) / **"Focus Scene"** (whichever 3D scene a task runs in, e.g. `Farm`) as the conversational/doc terminology for these two roles going forward — see `LUMIERE_PROJECT_DOCS.md` §2. Several similarly-named scenes exist in `Assets/Scenes/` (`Farm`, `Farm 1`, `House`, `House 2`); confirm the exact one in use before wiring scene-specific references.

## [2026-10-02] Fix — NPCWander Spams "can only be called on an active agent..." When Detached From NavMesh

### Fixed

- **`NPCWander.Update()`**: unrelated to the Find Object work — pre-existing issue in the general NPC wander system. The script manually syncs `_agent.nextPosition = transform.position` every frame (since `updatePosition = false`, the agent is used purely as a path planner, with `CharacterMover` driving the actual transform). If that synced position ever lands off the baked NavMesh (e.g. `CharacterMover` pushes the NPC slightly past its edge), the `NavMeshAgent` detaches (`isOnNavMesh == false`), and every property access after that — `remainingDistance` (line 120), `pathPending`, `steeringTarget` — throws `"... can only be called on an active agent that has been placed on a NavMesh"`, every single frame from then on with no recovery. Fixed by checking `_agent.isOnNavMesh` right after the sync and, if detached, re-warping onto the nearest valid NavMesh point via `NavMesh.SamplePosition` (falling back to idling that frame if none is found within 5m) instead of proceeding into the throwing code path.

## [2026-10-02] Find Object — Story Nav Stays Live During Guessing + Character Face PiP

### Added

- **Character face picture-in-picture** (`FindObjectTask.SetupFacePiP`/`TeardownFacePiP`/`PositionFacePiPCamera`): a small top-left inset (`FacePiPCamera` → `RenderTexture` → `RawImage` on a dedicated Screen Space Overlay canvas), live for the whole guessing phase. Frames tightly on the NPC's head (via `Animator.GetBoneTransform(HumanBodyBones.Head)`, falling back to NPC bounds center), positioned in front of the same direction the dialogue camera framed the NPC from. Renders the same live `CharacterAgent` GameObject the bubble is speaking for — not a clone — so animator-driven reactions (e.g. the existing `SetTalking()` toggle during wrong-guess follow-ups) show up here automatically in real time, no extra wiring needed. Implements the plan recorded in `LUMIERE_PROJECT_DOCS.md` §17.2.

### Changed

- **`FindObjectTask`/`DialogueNavigationUI`**: the ◀ ▶ story-paging arrows are no longer hidden once guessing starts — `EnterGuessingPhase()` now calls `_navUI.Show()` again (swapping the "Look Around" button back for the arrows) so the player can keep re-reading the original story at any point while searching for the item, not just before tapping "Look Around". `OnNext()` no-ops at the last line once `_guessingActive` is true (previously re-triggering the "show Look Around" prompt would have been wrong at that point, since it's already been consumed).

## [2026-10-01] Fix — Live TTS Follow-ups Skipped Their Own Wait (Instant Jump-Out, No Audio)

### Fixed

- **`OpenAITTSManager.IsPlaying`**: used to read only `audioSource.isPlaying`, which stays `false` for the entire network round-trip inside `SpeakAsync()` (often 1-3+ seconds) before `audioSource.Play()` is ever reached. `FindObjectTask.SequentialLinesRoutine()`'s `WaitUntil(() => ... || !IsPlaying)` — used to pace wrong-guess/hint/success follow-ups (none of which have pre-baked audio, unlike the pooled story lines) — read `IsPlaying` as already false on the very first check and fell through almost immediately, before speech had even started fetching. This is why a correct tap could "instantly jump out" to `FinishSession()` without the celebration line ever finishing (or even starting) its audio, and likely why wrong-guess text in the new helper panel looked like it wasn't updating — the routine was racing past its own wait on every follow-up.
  - Fixed by adding `OpenAITTSManager._isFetching`, set `true` synchronously before the network call and `false` in a `finally` once `Play()` has been reached (or on failure), and changing `IsPlaying` to `_isFetching || audioSource.isPlaying`. This closes the gap between "Speak() was called" and "audio is actually flowing" so `SequentialLinesRoutine` now genuinely waits through the fetch, not just the playback.

## [2026-10-01] Fix — Look Around Button Unreachable + UI Clicks Falling Through to World Objects

### Fixed

- **`DialogueNavigationUI.RefreshButtons()`**: the ▶ button was set `interactable = false` exactly when the player landed on the last story line — but reaching the last line and pressing ▶ once more is what was supposed to reveal the "Look Around" button (`OnNext()` checks that same boundary). A disabled `Button` never fires `onClick`, so that final press was dead on arrival and the Look Around button could never appear. ▶ now stays enabled on the last line (it always has an action — advance, or reveal Look Around); only ◀ still disables at line 0.
- **`CursorHandler`**: clicking any UI element (buttons, the bubble, nav arrows, etc.) also fired `CursorHandler`'s own `Physics.Raycast` against the 3D scene underneath it, activating whatever world object happened to be behind the UI on the same click. `CursorHandler` never checked whether the pointer was over UI before raycasting. Fixed by checking `EventSystem.current.IsPointerOverGameObject()` (with the touch-`fingerId` overload on touch devices) at the top of `Update()` and skipping both hover and click handling entirely when true.

## [2026-09-30] Find Object — Guessing Phase: Look Around Button, Ubiquitous Click Dispatch, Helper Panel

### Added

- **Ubiquitous click dispatch** (`Interactive.OnAnyInteractiveClicked`, `Assets/Scripts/Interaction/Interactive.cs`): static event firing for every click on any `Interactive` object, in every scene, regardless of whether any task is active. Replaces the old behavior where `Interactive.OnClick()` unconditionally routed every click into the legacy 3-slot card system. `Interactive.OnClick()` now just raises this event and runs the object's own `Action()` — any future per-item behavior (glow, vibration, ad hoc interactions — discussed, not yet designed) can subscribe here without touching this class again.
- **"Look Around" button** (`DialogueNavigationUI.ShowLookAround()` / `OnLookAround`): on the last story line, ▶ is replaced by this button instead of silently starting the guessing phase. Tapping it calls `ARDialogueMode.ExitDialogueMode()` to reverse the NPC close-up camera framing back to a normal room view (bubble stays up, NPC stays frozen, no scene change), then enters guessing. Distinct from the existing ✕ exit button, which still ends the whole session.
- **`SpeechBubbleUI` helper panel**: a second text panel anchored directly below the main bubble (`ShowHelper()`, `ShowHelperFiller()`, `HideHelper()`), auto-built the same way as the rest of the bubble. Wrong-guess/hint AI text now renders here instead of overwriting the main bubble, which keeps showing the story. Correct-guess celebration still plays in the main bubble ("go back to the character").
- **Single-slot HUD display for Find Object**: guessing-phase taps now call `CommandsCenter.Manager.put_single_object_in_card(key, 1)` directly, showing only the currently-tapped item in the middle card slot (Object_2) — reusing `CardHandler`'s existing dedicated-camera clone-render mechanism, not the old "fill next of 3 empty slots" auto-behavior.

### Changed

- **`FindObjectTask`**: guessing now triggers off `Interactive.OnAnyInteractiveClicked` (gated by `_guessingActive`, only set once "Look Around" is tapped) instead of a dedicated raycaster. `FinishSession()` only calls `ARDialogueMode.ExitDialogueMode()` when still actually in dialogue mode (it usually isn't anymore, since "Look Around" already exited it) — calling it again on an already-exited state used to silently no-op and skip the bubble-cleanup/`ReturnHome()` callback entirely, so that path is now handled directly.
- **`CursorHandler`**: removed its hardcoded dependency on the legacy `Lumiere_Find`/`Finding_Items` GameObject (`GameObject.Find("Lumiere_Find")` + `Finding_Items.OnObjectClick()`). This was also a latent crash: if that GameObject didn't exist in a scene, every click threw a `NullReferenceException` since `Update()` called into it unconditionally with no null check. `CursorHandler` now just raycasts and calls `IClickable.OnClick()`.

### Removed

- **`FindObjectTapDetector.cs`** — superseded by the ubiquitous `Interactive.OnAnyInteractiveClicked` event; no longer has any consumer.

### Notes

- **Legacy `Finding_Items`/`CommandsCenter.AddObjectToCard`/`CardHandler`'s 3-slot auto-fill** (`single_object_card_mode`, `is_allowed_to_card`, `CardHandler.CardIsOpen`) is no longer invoked automatically from `Interactive.OnClick()`. `CommandsCenter`/`CardHandler` themselves are untouched and still used directly (single-slot display above); `Finding_Items.cs` itself (the old 6-method Q&A find-game) is left in place but appears to have no remaining caller from the active task-menu flow — likely dead code, not removed this pass since that wasn't confirmed.
- **Planned, not implemented this pass** (per discussion, to revisit later):
  - **Ad hoc per-item interactions** (vibration, glow, etc.) triggered ubiquitously on any tap, even with no task active — the new `Interactive.OnAnyInteractiveClicked` event is specifically designed to support this without further plumbing changes.
  - **Character face picture-in-picture**: a small top-left inset showing the storyteller NPC's face live during guessing (ideally reacting to wrong guesses in real time), reusing/duplicating the dialogue-framing camera setup into a second camera rendering to a `RenderTexture` shown in a `RawImage`.
  - **HUD card redesign for >3 objects / carousel**: replace the current N-cameras/N-Unity-layers-per-slot design (hard-capped by Unity's 32-layer limit) with **one shared preview camera + one shared layer + a small pool of per-slot `RenderTexture`s**, displayed through a normal Unity UI `ScrollRect`/paged list for real swipe/snap carousel behavior — instead of hand-animating a 3D world-space shelf. Object count becomes decoupled from camera/layer count entirely.
- `CommandsCenter.put_single_object_in_card()` indexes `_interactivesDic` by the tapped GameObject's name; if a scene object isn't registered there (e.g. inactive at `Start()`, or a name mismatch), this throws `KeyNotFoundException` — pre-existing risk in that dictionary access pattern, not newly introduced, but worth knowing if a wrong-tap ever hard-crashes instead of producing a wrong-guess reaction.

## [2026-09-29] Fix — OpenAI SDK's Obsolete CreateSpeechAsync() Throws NullReferenceException

### Fixed

- **`OpenAITTSManager.SpeakAsync()` / `SynthesizeAsync()`**: both called the OpenAI Unity SDK's obsolete `AudioEndpoint.CreateSpeechAsync(request, token)`, which internally forwards to `CreateSpeechStreamAsync(request, null, token)` — an SDK bug where a null `partialClipCallback` gets unconditionally `.Invoke()`d, throwing an unhandled `NullReferenceException` deep in an unawaited continuation (visible in the Console as a raw stack trace bypassing our `try/catch`, tagged `UnitySynchronizationContext.WorkRequest.Invoke`). Under the new `FindObjectSessionPool`'s much higher call volume (every line of both parallel pooled sessions, vs. one-at-a-time live `Speak()` calls before), this fired constantly and appears to also leak the `SpeechClip`'s native buffers (disposal never runs on that failure path), which is the most likely source of the persistent "TLS Allocator ... unfreed allocations" Play-mode console spam reported alongside it.
- Fixed by calling the SDK's non-obsolete `AudioEndpoint.GetSpeechAsync(request)` directly instead (with no streaming callback, which skips the buggy branch entirely), wrapped in `using var speechClip = ...` so its native buffers are disposed correctly after extracting `.AudioClip`/`.CachePath` (disposal only frees the internal `NativeArray` backing data, not the returned `AudioClip` itself).
- Cleared the (potentially poisoned, since generated under the buggy code path) `FindObjectSessionPool` disk cache at `%userprofile%\AppData\LocalLow\DefaultCompany\Interaction\FindObjectSessionPool\` so the pool regenerates clean under the fix.

### Notes

- Separately investigated a **second, unrelated** "TLS Allocator ALLOC_TEMP_TLS... unfreed allocations" report that reproduced even with the scene never played — confirmed (by ruling out any of this project's scripts running outside Play mode) to be a known Unity 2022.3.x Editor engine bug (reported on Unity's own forums/issue tracker across many versions), triggered by things like selecting certain GameObjects in the Hierarchy/Inspector. Cosmetic Editor-only console noise, unrelated to project code — no action taken.

## [2026-09-29] Diagnosis — Env Rotation Skips Static-Batched Floor/Walls

### Notes

- **Room-rotation buttons ("Next/Previous Rotation Button" → `UIManager.RotateEnv()`) visually skip `floorFull` and the `wall (N)` pieces** under `Env > Visuals` while every other child rotates correctly. Root cause: those objects are marked **Static** in the Inspector (unlike the furniture/props around them), so Unity's static batching bakes their render geometry into a combined mesh in world space at scene load — the GameObjects' `Transform.rotation` still updates correctly when `Env` rotates, but the renderer keeps drawing the old baked-in orientation, since static-batched geometry doesn't follow runtime transform changes.
- Diagnosed via Inspector (Static checkbox differs between `floorFull`/`wall (N)` and working objects like `pizza`/`trophy`) after scene-file analysis ruled out parenting/prefab-override issues (confirmed `floorFull`/walls are correctly parented under `Env`, with identity/valid local transforms, in every scene checked).
- **Not yet fixed in code/scene** — likely fix is unchecking Static on any geometry meant to rotate at runtime (accepting the batching/performance cost for those pieces), or building a separate "rotatable static" batch group if the performance win still matters. Revisit when doing the actual fix.

## [2026-09-29] Fix — gpt-5-mini Rejects Non-Default Temperature

### Fixed

- **`OpenAIBasics.llm_do_task()` / `OpenAIBasics.ContinueChatAsync()`**: both built `ChatRequest`s with an explicit `temperature` (0.5 / 0.7) against `GPT_5_MINI`, which only supports the default value (1) — every call 400'd with `"Unsupported value: 'temperature' does not support 0.7 with this model."`. This blocked all Find-Object story/follow-up generation, including `FindObjectSessionPool`'s background prep. Removed the explicit `temperature` argument from both call sites so the request uses the model's default.

## [2026-09-28] Find Object — Background Session Pool (Instant Playback, No Wait)

### Added

- **`FindObjectSessionPool`** (`Assets/Scripts/Tasks/FindObjectSessionPool.cs`): replaces `FindObjectPrewarm` with a real background pipeline. Maintains a pool of **2** fully-prepared sessions at all times — item, character, AI story split into lines, and a **pre-synthesized TTS `AudioClip` per line**. `Initialize(registry)` (called from `Lumier_MainController.Start()`) tops the pool up to 2 via **parallel** `GenerateAsync()` calls; consuming a session immediately triggers a top-up so a replacement starts generating right away — there are always up to 2 sessions in the pipe.
  - `TryConsume()` — instant if a session is ready. `ConsumeWhenReadyAsync(timeoutSeconds)` — polls as a fallback for the rare case nothing is ready yet (e.g. seconds after a cold app start), used concurrently with the camera tween the same way the old story API call used to be.
  - **Disk persistence**: every completed session is written to `Application.persistentDataPath/FindObjectSessionPool/<guid>/` — `session.json` (item key, character id, full running conversation for later wrong-guess/hint follow-ups, per-line text) plus `line_N.mp3` per line (copied from the OpenAI TTS response). `Initialize()` loads valid saved sessions from disk first (near-instant, no network) before generating any shortfall. A session's folder is deleted the moment it's consumed; corrupt/incomplete folders are cleaned up on load.
  - **Why**: repeated Play-mode test runs / app relaunches now normally start with a full pool already on disk — no OpenAI/TTS wait during day-to-day testing, only when the pool is genuinely empty.
- **`KitchenFindGame.GetItemByKey(string)`**: reconstructs a `KitchenGameItem` from a persisted item key (used when loading a saved session back from disk).
- **`OpenAITTSManager.SynthesizeAsync(text)`** / **`PlayClip(clip)`**: synthesize speech audio without playing it (returns the clip + the SDK's on-disk cache path), and play a previously synthesized clip. `TTSManager.PreSynthesizeAsync` / `PlayClip` expose the same through the singleton.
- **`DialogueLine.clip`**: optional pre-generated `AudioClip`. `SpeechBubbleUI.SpeakCurrentLine()` plays it directly when present, skipping the live TTS call entirely.
- **`FindObjectPoolIndicatorUI`** (`Assets/Scripts/UI/`): small corner label, code-built, subscribed to `FindObjectSessionPool.OnPoolChanged` — shows "Preparing stories… X/2 ready" while the pool is short, hides once fully stocked. Auto-added by `Lumier_MainController.Awake()`.

### Changed

- **`FindObjectTask.Begin()`**: no longer picks an item/builds the story conversation itself on the golden path — consumes a ready `FindObjectSessionPool` session (item, character, conversation, and lines-with-audio) via the new `ApplyPreparedSession()` helper. NPC selection still happens synchronously (prefers the session's character, falls back to any eligible NPC) so it's never blocked on the pool.
- **`Lumier_MainController.Start()`**: calls `FindObjectSessionPool.Initialize(findGameRegistry)` instead of the old `FindObjectPrewarm.Execute(...)`.

### Removed

- **`FindObjectPrewarm.cs`** — superseded by `FindObjectSessionPool`, which pools 2 complete sessions (including the story + audio) instead of just pre-picking a single item/character pair.

### Notes

- The story prompt no longer waits on `Interactive.Meta["description"]` from the live Farm scene — sessions are generated entirely from `XR_Home` before Farm ever loads, using only the item's static location/neighbor data (the prompt already degraded gracefully without a scene description).
- Real-time AI-generated explanations during a session (an "explain more" style live follow-up) are still **not implemented** — wrong-guess/hint/success follow-ups remain live API calls exactly as before, masked by the existing pre-recorded `FillerLineBankSO` fillers. Explicitly out of scope for this pass, along with server-side pre-generation while the app is closed.
- Multiple parallel stories (pool size > 2) and per-line clip resynthesis on speed-slider change are not implemented — out of scope for this pass.

## [2026-09-23] Find Object — Documentation & Setup Clarifications

### Changed

- Updated `LUMIERE_PROJECT_DOCS.md` with:
  - New §15 "Find Object — Runtime Setup & Troubleshooting" covering required scene component setup, asset assignment checklist, and no-voice diagnosis steps.
  - Clarified that `FindObjectTask` must be a component on an active Farm scene GameObject for its Inspector fields (`characterRegistry`, `fillerBank`, `tapDetectorLayer`, etc.) to be assignable.
  - Added note about the planned "return to XR_Home with small persistent bubble" UX for a future iteration.

### Added

- Added no-voice troubleshooting checklist to project docs:
  1. Confirm `FindObjectTask` component exists on a Farm scene object.
  2. Confirm `CharacterRegistry.asset` and `FillerLineBank.asset` are created via `Tools > Lumiere`.
  3. Confirm those assets are assigned to `Lumier_MainController.findGameRegistry`, `FindObjectTask.characterRegistry`, and `FindObjectTask.fillerBank`.
  4. Check Console for `[FindObjectTask] Story received ...` — proves API response arrived.
  5. Check that a `TTSManager` singleton is present in the Farm scene and `TTSManager.Manager` is not null.
  6. Verify device volume and that `OpenAITTSManager`/`tts_pc` provider is active.

### Notes

- The return-to-XR_Home-with-small-bubble flow is **not yet implemented**; docs capture the intended design so it can be picked up next.

## [2026-08-04] Fix Build Errors + Filler Bank Content + Character Registry Asset Tooling

### Fixed

- **`FindObjectTask.cs` compile errors**: missing `using OpenAI;` meant `Role` (used in `new Message(Role.Assistant, json)`) could not be resolved. Added the import.
- **`SpeechBubbleUI.cs` missing members**: an earlier edit that added `ShowFiller()`, `ShowHintButton()`, `HideHintButton()`, and the TTS-skip flag on `Show()` silently failed to apply (a prior multi-replace reported success without actually writing the change). Re-applied correctly — `FindObjectTask` now compiles against real methods instead of ones that only existed in comments/changelog text.

### Added

- **`Assets/Scripts/Editor/CharacterRegistryTools.cs`**: `Tools > Lumiere > Create Character Registry Asset` creates `Assets/ScriptableObjects/CharacterRegistry.asset` (the actual `CharacterProfileSO` instance — previously only the C# class existed, no asset had been created). Auto-populates one entry per `CharacterAgent.characterID` found in the currently open scene (`displayName`/`bio`/`lastUpdate` left blank for you to fill in). `Tools > Lumiere > Refresh Character Registry From Scene` adds newly-found characterIDs without touching existing entries. ScriptableObject assets can't be safely hand-authored as raw `.asset` YAML (they need a Unity-assigned script GUID), so this is implemented as a proper editor tool rather than a generated file.
- **`Assets/Scripts/Editor/FillerLineBankTools.cs`**: `Tools > Lumiere > Create Filler Line Bank Asset` creates `Assets/ScriptableObjects/FillerLineBank.asset` pre-populated with 16 wrong-guess and 10 hint-request filler texts (written to be warm/patient and non-repetitive — no audio yet). `Tools > Lumiere > Export Filler Texts To JSON` writes `Assets/Scripts/OpenAI/Tools/filler_lines.json` so narration always matches the displayed text. `Tools > Lumiere > Auto-Assign Filler Audio Clips` matches generated `.mp3` files back onto the bank entries by filename order.
- **`Assets/Scripts/OpenAI/Tools/generate_filler_audio.py`**: offline (non-runtime) Python script that synthesizes the filler audio clips via the OpenAI TTS API (`tts-1` / voice `alloy`), reusing the existing `OPENAI_KEY.txt`. Reads `filler_lines.json`, writes `Assets/Audio/Fillers/Wrong/wrong_NN.mp3` and `Assets/Audio/Fillers/Hint/hint_NN.mp3`. Requires `pip install requests`.

### Notes

- Full filler-audio pipeline: (1) `Create Filler Line Bank Asset` → (2) `Export Filler Texts To JSON` → (3) run `generate_filler_audio.py` → (4) `Auto-Assign Filler Audio Clips`.
- After creating the registry and filler bank assets, assign them: `Lumier_MainController.findGameRegistry` + `FindObjectTask.characterRegistry` → `CharacterRegistry.asset`; `FindObjectTask.fillerBank` → `FillerLineBank.asset`.
- `LUMIERE_PROJECT_DOCS.md` updated: §3.3 file table now lists `CharacterProfileSO`, `FindObjectPrewarm`, `FindObjectTapDetector`, `FillerLineBankSO`; §4 flow diagram rewritten for the multi-line story → guessing phase → correct/wrong/hint conversation; §8 documents the new editor tools + Python audio pipeline.

## [2026-08-04] Find Object — Multi-Line Story, Tap Detection, Wrong-Guess/Hint Conversation

### Added

- **`FindObjectTapDetector`** (`Assets/Scripts/Tasks/FindObjectTapDetector.cs`): new lightweight component that raises `event Action<Interactive> OnItemSelected` when the player taps a scene object during the "guessing" phase. Deliberately separate from `CursorHandler` (which is wired to the card-game flow — wrong semantics here). Raycasts from `Camera.main` on the `"Clickable"` layer on mouse-down/touch-began. `Listening` can be toggled without destroying the component. Ray-source lookup (`TryGetPointerRay`) is isolated so a future XR build can swap in an XR ray interactor's ray or forward `XRBaseInteractable.selectEntered` through the same event contract.
- **`FillerLineBankSO` / `FillerEntry`** (`Assets/Scripts/Tasks/FillerLineBankSO.cs`): ScriptableObject holding hardcoded filler lines **with pre-recorded/baked `AudioClip`s** (not live TTS) — played instantly on a wrong tap or hint request to mask the OpenAI round-trip latency. Two lists: `wrongGuessFillers`, `hintRequestFillers`. Create via **Assets › Create › Lumiere › Filler Line Bank**.
- **`SpeechBubbleUI` hint button**: new glowing "💡" button (top-left corner, gold, uses `SinusoidalGlowEffect` for an eye-catching idle pulse) — hidden by default. `ShowHintButton()` / `HideHintButton()` control visibility; `OnHintClicked` event fires on tap.
- **`SpeechBubbleUI.ShowFiller(FillerEntry)`**: shows filler text instantly and plays its `AudioClip` via a dedicated `AudioSource` — bypasses the live TTS pipeline entirely (no latency).
- **`OpenAIBasics.ContinueChatAsync(List<Message>)`**: sends a full multi-turn conversation (system + prior assistant/user turns) and returns the assistant's reply — powers the new conversation-based Find-Object flow instead of stateless one-shot prompts.

### Changed

- **`KitchenFindGame`** (`Assets/Scripts/OpenAI/KitchenFindGame.cs`) — replaced the single-line `ClueResponse`/`BuildPrompt`/`RequestClue` API with a conversation-based contract:
  - `ClueLinesResponse { List<string> Lines, string CharacterLastUpdate }` — response JSON is now `{"lines":[...],"character_last_update":"..."}`. We never ask the model to echo `item_name`/`item_position`/`character_name` back — we already know them locally.
  - `GetItemDescriptionFromScene(key)` — new: looks up `Interactive.Meta["description"]` from the live scene GameObject matching a KitchenItems key. Only works once the Farm scene is loaded.
  - `BuildInitialMessages(item, character, itemDescription)` — seeds the conversation. **Only known facts are sent as input** (character bio, item location/neighbors, item's scene description) — the AI itself invents the character's reason for wanting the item as part of the story; no "reason" field is ever sent by us.
  - `BuildWrongGuessMessage(targetItem, wrongKey)` — appends a user turn describing the wrong tap (using the wrong item's own known location) so the model can craft an in-character, encouraging spatial nudge without a new stateless prompt.
  - `BuildHintMessage(targetItem, hintLevel)` — escalating hint request (level 1 = vaguer, 2 = mentions a neighbor, 3+ = very direct).
  - `BuildSuccessMessage(targetItem)` — follow-up turn for a correct tap; the model may now say the item's name.
  - `ParseLinesResponse(json)` / `SendAsync(conversation)` replace `ParseResponse`/`RequestClue`.
  - `DescribeLocation()` / `DescribeNeighbors()` — extracted as reusable static helpers.

- **`FindObjectTask`** (`Assets/Scripts/Tasks/FindObjectTask.cs`) — full flow rework:
  - Maintains one running `List<Message> _conversation` per session instead of stateless prompts.
  - `Begin()` now builds the initial story conversation (including the live item description from the Farm scene) and fires it concurrently with the camera tween, same latency-hiding pattern as before — just moved one scene later since the description requires the Farm scene's GameObjects.
  - The story response's `Lines` feed the existing multi-line paging (`◀ ▶` arrows) + auto-TTS-per-line system — no UI rework needed for the story itself.
  - On the last story line, `OnNext()` now calls `EnterGuessingPhase()` (hides nav arrows, enables `FindObjectTapDetector.Listening`) instead of ending the session.
  - `OnItemTapped(Interactive)` routes to `HandleCorrectTap()` or `HandleWrongTap(wrongKey)` by comparing `tapped.gameObject.name` to `TargetItemKey`.
  - **Wrong tap**: increments `_wrongAttempts`, instantly shows a random filler (`fillerBank.GetRandomWrongGuessFiller()`) via `SpeechBubbleUI.ShowFiller()`, then appends `BuildWrongGuessMessage()` to the conversation and plays the AI's real reaction once it arrives (`RunFollowupAsync` → `PlaySequentialLines`). Shows the glowing hint button after `wrongAttemptsForHint` (Inspector field, default 3) wrong taps.
  - **Hint request**: `OnHintRequested()` (wired to `SpeechBubbleUI.OnHintClicked`) increments `_hintLevel`, shows a hint filler instantly, then appends an escalating `BuildHintMessage()` turn.
  - **Correct tap**: stops listening for further taps, hides the hint button, appends `BuildSuccessMessage()`, plays the AI's celebration lines, then calls `FinishSession()`.
  - `PlaySequentialLines()` / `SequentialLinesRoutine()` — new coroutine that shows each follow-up line one at a time in the bubble, auto-advancing once `TTSManager.Manager.IsPlaying` goes false (no manual arrow presses needed for these short reactive bursts).
  - `EnsureTapDetector()` — lazily adds `FindObjectTapDetector` alongside `ARDialogueMode`/`DialogueNavigationUI`; starts with `Listening = false`.
  - New Inspector fields: `fillerBank` (`FillerLineBankSO`), `wrongAttemptsForHint` (int, default 3).
  - `FinishSession()` now also stops the sequential-lines coroutine, disables the tap detector, and clears `_conversation`/`_wrongAttempts`/`_hintLevel`.

### Notes

- `CharacterProfile.bio` (already existed) doubles as "the line of description for the NPC" requested — no new field was needed.
- Multi-item tasks (e.g. gathering several ingredients for a recipe) are intentionally out of scope for this iteration — planned as a **separate future task type** built on top of this one, since it requires scanning/tracking multiple scene items instead of a single random pick.
- `FillerLineBankSO` entries need real `AudioClip` assets assigned manually (recorded or otherwise) — the bank ships empty; `GetRandomWrongGuessFiller()`/`GetRandomHintFiller()` return `null` gracefully if empty, and `HandleWrongTap`/`OnHintRequested` simply skip the instant filler in that case.
- The wrong-tap/hint prompts intentionally instruct the model to stay warm and patient — never sound frustrated or judgmental — per aphasia-friendly design requirements.

## [2026-07-16] Find Object Pre-warm — Item + Clue Ready Before User Taps

### Added

- **`FindObjectPrewarm`** (`Assets/Scripts/Tasks/FindObjectPrewarm.cs`): static cache that pre-warms the Find-Object session at scene startup.
  - `Execute(CharacterProfileSO registry)` — picks a random `CharacterProfile` from the registry, picks a random `KitchenGameItem`, fires `KitchenFindGame.RequestClue()` in the background. Safe to call multiple times (each call replaces the previous cache).
  - `IsReady` — true when both an item and an in-flight API task are cached.
  - `Clear()` — consumed by `FindObjectTask.Begin()` after the data is taken.

### Changed

- **`Lumier_MainController`** (`Assets/Scripts/Lumier_MainController.cs`):
  - Added `[SerializeField] CharacterProfileSO findGameRegistry` Inspector field.
  - `Start()` now calls `FindObjectPrewarm.Execute(findGameRegistry)` immediately, so the API call is already in-flight while the user is on the main screen.

- **`FindObjectTask.Begin()`** (`Assets/Scripts/Tasks/FindObjectTask.cs`):
  - **Pre-warm path** (normal): when `FindObjectPrewarm.IsReady`, consumes the cache — uses the pre-picked item, profile, and already-running API task. Calls `FindNPCByCharacterID()` to prefer the NPC that matches the pre-warmed profile; falls back to any random eligible NPC.
  - **Cold path** (fallback): if pre-warm is not available, picks fresh (same behaviour as before).
  - Added `FindNPCByCharacterID(string id)` private helper — finds an active `CharacterAgent` in the scene by `characterID` (case-insensitive).

### Notes

- `findGameRegistry` in `Lumier_MainController` should be the same asset assigned to `FindObjectTask.characterRegistry`.
- When `SceneTransitionManager` reloads XR_Home on return from Farm, `Start()` fires again and a new pre-warm is triggered automatically.

## [2026-07-16] Character Registry + Expanded ClueResponse JSON

### Added

- **`CharacterProfileSO`** (`Assets/Scripts/Tasks/CharacterProfileSO.cs`): new ScriptableObject acting as the unified registry of all NPC characters.
  - Each `CharacterProfile` entry has: `characterID` (link key matching `CharacterAgent.characterID`), `displayName`, `bio` (brief personality context fed to the AI), and `lastUpdate` (AI-generated narrative state updated after each session).
  - `GetProfile(string characterID)` — looks up a profile by ID (case-insensitive).
  - `SetLastUpdate(string characterID, string value)` — writes the AI's narrative update back in-memory during Play.
  - Create via **Assets › Create › Lumiere › Character Registry**.

### Changed

- **`KitchenFindGame.ClueResponse`** (`Assets/Scripts/OpenAI/KitchenFindGame.cs`): expanded from 2 fields to 5 to match the new JSON contract:

  | JSON key | C# property | Source |
  |---|---|---|
  | `item_name` | `ItemName` | model echoes item |
  | `item_position` | `ItemPosition` | model echoes location |
  | `character_name` | `CharacterName` | model echoes character |
  | `character_intro` | `CharacterIntro` | model generates clue in character's voice |
  | `character_last_update` | `CharacterLastUpdate` | model generates narrative update |
  | *(local only)* | `ItemKey` | always set from our own pick |

- **`KitchenFindGame.BuildPrompt()`**: now accepts an optional `CharacterProfile` parameter. When provided, injects character name, bio, and last known situation into the prompt so the model can write the clue in the character's voice. Falls back to a generic "Lumiere" persona when `null`.
- **`KitchenFindGame.RequestClue()`** / **`ParseResponse()`**: both accept the optional `CharacterProfile` and propagate it to fallback values.
- **`FindObjectTask`** (`Assets/Scripts/Tasks/FindObjectTask.cs`):
  - Added `[SerializeField] CharacterProfileSO characterRegistry` Inspector field (assign the registry asset in the scene).
  - After picking the NPC, resolves `CharacterProfile` via `characterRegistry.GetProfile(_chosenAgent.characterID)` and stores it as `CurrentProfile`.
  - Passes `CurrentProfile` to `RequestClue()` and `ParseResponse()`.
  - After a successful API response, writes `CharacterLastUpdate` back to the registry via `SetLastUpdate()` so the next session sees the updated narrative state.
  - Speech bubble `speakerName` now comes from `clue.CharacterName` (falls back to profile display name, then "Lumiere").
  - `CurrentProfile` is exposed as a public read-only property and cleared in `FinishSession()`.

### Notes

- `characterRegistry` is optional — if left unassigned, all sessions fall back to the generic "Lumiere" persona with no narrative continuity.
- `CharacterProfile.lastUpdate` changes are in-memory only during Play; persist them (e.g. to JSON / PlayerPrefs) when that feature is needed.

## [2026-07-13] FindObjectTask — Kitchen Item Selection + OpenAI Clue Integration

### Changed

- **`FindObjectTask`** (`Assets/Scripts/Tasks/FindObjectTask.cs`): integrated `KitchenFindGame` into the existing Find Object flow.
  - `Begin()` now immediately calls `KitchenFindGame.PickRandomItem()` and fires `RequestClue()` concurrently with the AR camera tween, minimising perceived wait time.
  - The `EnterDialogueMode` callback is now `async` — it awaits the in-flight API task, parses the JSON response, and replaces the dialogue lines with the AI-generated clue before the bubble appears.
  - If the API call fails, the bubble falls back to a "Let me think…" placeholder line (no crash).
  - Exposes `CurrentGameItem` (`KitchenFindGame.KitchenGameItem`) and `TargetItemKey` (`string`) as public read-only properties for the tap-verification step (next phase).
  - `FinishSession()` now also clears `CurrentGameItem` and `TargetItemKey`.
  - Added `BuildLoadingLines()` fallback helper (single placeholder line).
  - Added `using System.Threading.Tasks` and `using Newtonsoft.Json`.

- **`KitchenFindGame`** (`Assets/Scripts/OpenAI/KitchenFindGame.cs`):
  - `BuildPrompt()` updated to explicitly instruct the model to return `{"description":"…","item":"…"}` JSON only — no extra commentary.
  - Added `ClueResponse` class (`Description`, `Item`, `ItemKey` properties) with `[JsonProperty]` annotations.
  - Added `static ParseResponse(string json, KitchenGameItem item)` — deserialises the JSON, strips markdown code-fences if present, falls back to raw text on parse error, and always stamps `ItemKey` from the authoritative local pick.

### Notes

- Tap/click verification (checking `TargetItemKey` against the tapped object) is not yet implemented — `CurrentGameItem` and `TargetItemKey` are exposed and ready for that next step.

## [2026-07-13] KitchenFindGame — Random Item Picker + OpenAI Clue Generator

### Added

- **`KitchenFindGame`** (`Assets/Scripts/OpenAI/KitchenFindGame.cs`): self-contained class that implements the core mechanism for a "Find the Object" kitchen mini-game.
  - `PickRandomItem()` — randomly selects an item from the full kitchen map and returns a `KitchenGameItem` with its display name and resolved `ItemLocation` (section, subsection, row, position, all row-neighbors).
  - `BuildPrompt(item)` — composes an OpenAI system prompt that describes the item's kitchen area and same-row neighbors **without revealing the item name**, instructing Lumiere to generate a 2–3 sentence clue suitable for aphasia therapy.
  - `RequestClue(item)` — calls `OpenAIBasics.llm_do_task()` with the built prompt and returns the API response string.
  - Static `_map` — encodes the full kitchen layout from `house_items.txt` (Fridge/Freezer, Level-1 through Level-3, Stove top, Kitchen bar, Kitchen table) as `Dictionary<string, ItemLocation>`; only mapped items can be selected, ensuring every picked item has valid neighbor context.

### Notes

- `KitchenFindGame` has no MonoBehaviour dependency; it can be instantiated from any script.
- The click/selection verification step (player taps the correct object) is not yet implemented — `RequestClue` only prepares the clue to display.
- Next step: wire `KitchenFindGame` into the existing `Finding_Items` / `FindObjectTask` flow and add the tap-verification handler.

## [2026-07-13] NPCFloatingIcon Glow Fix — Remove GlowEffect Dependency

### Fixed

- **Icon root GameObject visible at `(0,0,0)`**: `GlowEffect.Activate()` was called during `BuildModel()` (at `Awake()` time) and immediately accessed `glowMaterial.renderQueue` — but `glowMaterial` is only initialized in `GlowEffect.Start()`, which had not run yet. The resulting `NullReferenceException` aborted `BuildModel()` before `_iconRoot = root.transform`, so `_iconRoot` stayed `null`, the icon root was never hidden, and `LateUpdate()` returned immediately every frame due to the null check.

### Changed

- **`NPCFloatingIcon`** (`Assets/Scripts/Tasks/NPCFloatingIcon.cs`): removed dependency on `GlowEffect` component entirely. `GlowEffect` used `GetComponent<Renderer>()` on the GLB root, which is always `null` for a multi-child GLB hierarchy. Glow is now driven directly: `BuildModel()` collects all material instances from child renderers via `GetComponentsInChildren`, enables `_EMISSION` on each, and caches them in `_glowMaterials`. `LateUpdate()` calls `mat.SetColor("_EmissionColor", ...)` on those cached instances — identical to what `GlowEffect` did internally, but without any `Start()` timing dependency and correctly applied across all child renderers.
- Removed now-unused `glowMaterialIndex` field from `NPCFloatingIcon`.

### Notes

- The `GlowEffect` component is no longer added to or referenced by `NPCFloatingIcon`. Any scene objects that previously relied on `GlowEffect` for icon glow should be verified.

## [2026-06-07] Execution-Order Fix for NPCFloatingIcon + CharacterAgent

### Fixed

- **`NPCFloatingIcon` icons not showing via `LumiereSceneDirector`**: icon geometry was built in `Start()`, so `_iconRoot` was still `null` when `LumiereSceneDirector.Start()` called `ShowIcon()` — Unity does not guarantee `Start()` order across objects. Fixed by moving all initialization (`BuildModel` / `BuildCanvas`, `_iconRoot` hide) from `Start()` to `Awake()`. All `Awake()` calls complete before any `Start()`, so `_iconRoot` is always ready.
- **`CharacterAgent._floatingIcon` was null during `LumiereSceneDirector.Start()`**: same race — `_floatingIcon = GetComponent<NPCFloatingIcon>()` was in `Start()`. Moved to `Awake()` so the reference is cached before the director iterates agents.

### Notes

- The guaranteed Unity lifecycle order is now: `Awake()` on all objects → `Start()` on all objects. Both `NPCFloatingIcon` and `CharacterAgent` initialise in `Awake()`; `LumiereSceneDirector` calls `ShowIcon()` / `HideIcon()` in `Start()` — order is deterministic.



### Added

- **`LumiereSceneDirector`** (`Assets/Scripts/LumiereSceneDirector.cs`): central scene-setup controller. Reads `SceneSetupConfigSO` on `Start()` and rolls per-NPC icon visibility. Works identically in all scenes (XR_Home, Farm, …). Exposes `SetupScene()` and `RefreshIcons()` (also available via Inspector context-menu for demo re-rolls).
- **`SceneSetupConfigSO`** (`Assets/Scripts/SceneSetupConfigSO.cs`): ScriptableObject holding scene configuration. Current field: `iconShowChance [0–1]`. Stub comments mark where API-driven fields will be added. Create via `Assets › Create › Lumiere › Scene Setup Config`.
- **`NPCFloatingIcon`** (`Assets/Scripts/Tasks/NPCFloatingIcon.cs`): floating 3D model or text-badge icon above NPC heads. Features: GLB model prefab support, Y-axis-only billboard, bob animation, live `modelScale` adjustment, `modelRotationOffset` for per-model orientation correction, humanoid head-bone position detection.

### Changed

- **`CharacterAgent`**: now caches an optional `NPCFloatingIcon` reference (`GetComponent` in `Awake()`). `ShowIcon(TaskType)` routes through it when the component is present; silently no-ops otherwise. Legacy `iconPrefab` spawn path retained as fallback. `HideIcon()` also delegates to `NPCFloatingIcon.HideIcon()`.
- **`NPCFloatingIcon`**: starts hidden by default — `CharacterAgent` (or `LumiereSceneDirector`) controls visibility. `startVisible` Inspector toggle available for isolated testing only.

### Fixed

- **NPCFloatingIcon position at feet**: root pivot of imported humanoid models is often at mid-torso. Fixed by using `Animator.GetBoneTransform(HumanBodyBones.Head)` as the primary head-Y source, falling back to renderer bounds → collider → +1.8 m estimate.
- **NPCFloatingIcon invisible after scale fix**: preserving the GLB import scale (`localScale` left as-is) made cm-scale models ~1 cm tall (invisible). Fixed: `instance.localScale = Vector3.one` normalises import scale; `modelScale` on the root parent is the only world-size multiplier.
- **NPCFloatingIcon corner pointing up**: `instance.localRotation = Quaternion.identity` was overriding the GLB's baked-in orientation fix. Fixed by setting `localRotation = modelPrefab.localRotation * Quaternion.Euler(modelRotationOffset)`.
- **NPCFloatingIcon wrong facing direction**: `_iconRoot.forward = Camera.main.transform.forward` made the icon face away from the camera. Fixed with Y-axis-only billboard (`toCamera.y = 0` before `LookRotation`), enforcing X-rotation = 0 at all times.
- **`modelScale` not updating at runtime**: scale was set only in `Start()`. Fixed by applying `_iconRoot.localScale = Vector3.one * modelScale` every `LateUpdate()`.

### Notes

- `LumiereSceneDirector` is intentionally simple for the demo. When API integration is added, replace `RollNPCIcons()` with a handler that reads server data; the `SetupScene()` call-site does not need to change.



## [2026-05-27] Teen Character Setup, Animation Loop Fix, And Global Idle-Vibration Fix

### Added

- Added `Teen_Movement.controller` — a dual-state Animator Controller (Idle + Movement BlendTree) wired to four Teen animation clips: `Teen_IdleLookAround`, `Teen_Walk`, `Teen_WalkFast`, `Teen_Run`.
- Added Teen family recognition to `CharacterRootSetupTool`: detects "Teen" in child names, assigns `Teen_Movement.controller` and `Basic_Characters_Teen.fbx` avatar, and sets BodyAnimator control mode.
- Added Teen family recognition to `CharacterMover.ResolveAnimatorControlMode()` so Teen characters are always driven in BodyAnimator mode.
- Added `CharacterAnimationDiagnostic` editor tool under `Tools → Diagnose Character Animation` for reporting all Animators, SkinnedMeshRenderers, root bones, and recommended actions on a selected character root.

### Changed

- Updated `CharacterRootSetupTool` so Senior characters resolve to BodyAnimator mode instead of SyncedChildren, and `MultiAnimatorSync` is removed during setup if present.

### Fixed

- Fixed all four Teen animation clips (`Teen_IdleLookAround`, `Teen_Walk`, `Teen_WalkFast`, `Teen_Run`) — `m_LoopTime` and `m_LoopBlend` were `0`; set to `1` so clips loop correctly. Without this fix the walk animation played once and froze.
- Fixed a global idle-vibration bug in `CharacterMover.AnimationHandler.Animate()` affecting all character families (Teen, Pumped/Charles, Adult/Victoria). The original code used `(axis - m_FlowAxis).normalized` and `Mathf.Sign(state - m_FlowState)` which always stepped by a fixed distance regardless of how close `FlowAxis`/`FlowState` were to their targets. At rest, this caused permanent ±overshoot oscillation around zero. At lower frame rates (more NPCs in scene = higher CPU load = larger `deltaTime`), the oscillation amplitude grew large enough to cross the `0.05` Vert threshold every frame, triggering continuous state-machine transitions and visible vibration. Fixed by replacing both with `Vector2.MoveTowards` / `Mathf.MoveTowards`, which stop exactly at the target and never overshoot.

### Notes

- Character `228` / Sophie (Senior) remains unresolved and was not worked on in this session.
- The Adult/Victoria structural skeleton jitter noted in the previous entry may be partially improved by the `MoveTowards` oscillation fix, but the underlying modular rig duplication issue is still open future work.

## [2026-05-25] Senior Character Investigation And Structural Tooling Update

### Added

- Added a dedicated `Senior_Movement.controller` wired to Senior idle, walk, walk-fast, and run clips.
- Added Senior family recognition to the editor repair workflow so Senior characters are no longer treated as Pumped by default.

### Changed

- Updated `CharacterMover` so modular character animator ownership can distinguish between root-driven, body-driven, and synchronized-child modes.
- Updated `CharacterRootSetupTool` so Senior characters resolve to Senior controller and avatar assets instead of falling back to Pumped or Adult assumptions.
- Updated `BoneRetargeter` to recognize Senior characters and use Senior-specific controller and avatar paths.
- Updated `SkeletonFlattener` to recognize Senior characters and prefer the master renderer's actual avatar before falling back to the family shared avatar.

### Fixed

- Restored Charles / `280` after regressions introduced while trying to generalize the runtime animator-selection path for Adult and Senior characters.
- Fixed the structural tools so Senior family assets are no longer routed through Pumped-specific controller/avatar assumptions.

### Notes

- Senior character `228` / Sophie is still not resolved.
- The current visible failure remains: Sophie stays in T-pose and modular parts drift out of alignment in Play Mode.
- This means the latest Senior controller assignment and Senior-aware structural tooling were not sufficient by themselves.
- A previous attempt to revisit `MultiAnimatorSync` did not provide a stable fix and should not be treated as the primary path forward.
- The most likely remaining causes are now narrower and should be investigated in this order:
	1. Senior avatar binding mismatch on the actual body/master renderer versus the shared Senior avatar asset.
	2. Senior modular parts were never structurally retargeted/flattened on the specific Sophie prefab or scene instance.
	3. Scene-instance overrides on Sophie may still preserve an older invalid animator/bone setup even after prefab-side fixes.
	4. Senior clips or avatar import settings may differ from Pumped/Adult in a way that prevents valid humanoid binding at runtime.

## [2026-05-18] NPC Setup Tool And Adult Character Follow-Up

### Added

- Added a new editor utility under `Tools` to set up selected NPC character roots automatically.
- The setup tool adds or refreshes the standard root components used by the project:
	- `CharacterController`
	- `CharacterMover`
	- `NPCRouteWander`
	- `Animator`
- The setup tool also assigns the correct shared controller and avatar for Adult vs Pumped character families and disables child animators.

### Changed

- Expanded the modular character repair workflow to support Adult characters as well as Pumped characters.
- Updated editor repair tools so Adult modular characters can use the same root-level animator workflow used for NPC setup.
- Added Adult support to the skeleton flattening workflow for cases where a simple retarget is not enough.
- Improved waypoint NPC movement behavior with obstacle avoidance, side-stepping, turn-in-place handling, and stuck recovery.
- Tuned movement animation behavior so walking and running no longer use the same overly strong blend values.

### Fixed

- Fixed the original `280` / Charles modular animation failure and T-pose issue.
- Fixed runtime animator selection so the movement system no longer blindly uses an invalid animator candidate.
- Fixed multiple-child-animator conflicts in modular characters by normalizing the hierarchy at runtime.
- Fixed Adult retarget warnings caused by incomplete master-bone lookup during modular retargeting.
- Fixed a play mode issue where a manually added root animator on `284` could be disabled by the runtime selection logic.

### Notes

- Character `284` now moves and animates, but it still has visible vibration / jitter in the modular rig.
- This Adult vibration issue is not resolved yet and should be treated as future work.
- The most likely remaining cause is structural duplication or instability inside the imported Adult modular skeleton hierarchy rather than the basic movement scripts.
- If this issue needs to be revisited later, start from the Adult modular rig structure and skeleton flattening path rather than repeating the earlier controller-only fixes.

## [2026-05-18] Modular Character Animation Fix

### Issue

The NPC character `280` in the House scene was stuck in a T-pose even though movement scripts were present and the project had a valid animator controller and avatar.

The character is a modular humanoid:
- each body part exists as a separate child object
- multiple child objects carried their own `Animator` and `Skeleton_Pumped`
- the root object carried movement scripts such as `CharacterController`, `CharacterMover`, and `NPCRouteWander`

This created a mismatch between:
- the object responsible for movement
- the object actually owning the playable humanoid rig
- the animator Unity should use at runtime

### Root Cause

The runtime could select or preserve the wrong `Animator` inside the modular hierarchy.

That caused one or more of these failures:
- the root-level animator was preferred even when the real rig lived on the body child
- extra animators stayed enabled in the hierarchy and conflicted with the playable body animator
- the correct body animator was not guaranteed to be the only active animator driving the character

Result:
- `CharacterMover` was executing
- the correct movement parameters were being generated
- but the wrong animation target could remain active, leaving the model in T-pose

### Fixed

- Updated `CharacterMover` to resolve the best animator candidate from the full hierarchy instead of blindly preferring the root object.
- Prioritized the real body animator for modular characters such as `Pumped_Male_Body_02`.
- Added runtime hierarchy normalization so the selected animator becomes the active animator.
- Disabled all non-selected animators in the same character hierarchy at runtime.
- Preserved or copied a valid controller and avatar onto the selected animator when needed.
- Corrected the editor repair workflow so retargeting no longer pushes modular characters toward an invalid root-animator setup.

### Validation

Validated by runtime log output confirming:

`[CharacterMover] Animator found: 'Pumped_Male_Body_02'`

After the fix:
- the character animates correctly
- movement and animation are synchronized
- the House scene NPC setup for `280` works as expected

### Files Involved

- `Assets/ithappy/City_Characters/Scripts/Character_Controller/CharacterMover.cs`
- `Assets/Scripts/Editor/BoneRetargeter.cs`

### Notes For Future Character Work

- For modular humanoid characters, keep movement scripts on the root object.
- Ensure only the correct playable animator remains active at runtime.
- Be careful with imported characters that include repeated skeletons or repeated animator components across body parts.
- If a character enters T-pose while movement code is still running, first verify which animator is actually being selected and enabled at runtime.