# Phase 1 — Foundation

> Status: Planned · Index: `plan/README.md` · Architecture: `ARCHITECTURE.md` §4–§5
> **Action plan:** [ACTION-PLAN.md](ACTION-PLAN.md) — the feature checklist and every step explained with an example, its tests and its sources. Work from it; this README stays the full specification.

## 1. Purpose

Build the building blocks as a **walking skeleton**: every foundation module real but minimal, tested, and wired together end to end on PC, tablet and phone, **in 3D** (AR starts in phase 5, XR headsets in phase 8). Removes the risk that the foundation does not hold up.

## 2. Goals served

| Goal | Contribution |
|---|---|
| E1–E7 | Modules, content as data, tests, test gate, logs, no secrets, local data with export and delete |
| T1–T6 | Runs on all surfaces; offline core; phone budget; swappable providers; strings ready for other languages |
| A5, A6, U3 | Answer input (text, voice, tap, picture), cue ladder, gentle feedback policy |
| L2, L5 | Lumiere's orb and action registry |
| U7, U9 | Learner profile with age group; accessibility settings |

## 3. Entry criteria

Phase 0 complete: content model, ADRs 0001–0006, design system v0, wireframes, spike decisions (recognition model, pronunciation approach, AI gateway approach, UI approach).

## 4. Required modules

| Module (assembly) | Built in this phase |
|---|---|
| `Lumiere.Core` | Domain types (§3 of the architecture), IDs, clock, configuration, event bus, logging with session log, result and error types |
| `Lumiere.Persistence` | Learner, settings and evidence store; queries per skill, word, day; export and delete |
| `Lumiere.Content` | Schemas, content packs, loading, validator |
| `Lumiere.Speech.Output` | `ISpeechEngine`, Kitten and OpenAI engines, voice cast, preparation cache with settings signatures, fake |
| `Lumiere.Speech.Input` | `ISpeechInput`, microphone, voice activity, expected-word and dictation modes, fake |
| `Lumiere.Pronunciation` | `IPronunciationAnalyzer`, pitch track, word check, fake |
| `Lumiere.AI` | `IAiGateway`, templates, schemas, language and safety rules, caching, timeouts, offline fallback, fake |
| `Lumiere.Models` | Model install and checks, device tiers, heavy-model scheduler |
| `Lumiere.World` | Entities, places, affordances, spatial queries |
| `Lumiere.Interaction` | Pointer abstraction (mouse, touch, gaze), selection |
| `Lumiere.Answers` | Answer requests, providers (text, voice, tap, picture), tolerant matching |
| `Lumiere.Activities` | Activity engine v0: rounds, prompts, expected answers, cue ladder, feedback policy, evidence |
| `Lumiere.Learner` | Learner profile v0 (age group, hand, text size, level per skill) |
| `Lumiere.Assistant` | Orb state machine driven by events, action registry, panel actions |
| `Lumiere.Settings` | Preferences store and live application; settings as Lumiere actions |
| `Lumiere.Views` | 3D rig: view and first person (PC mouse and keys; phone and tablet device look, drag and tap-to-go); platform profiles; state kept across switches and rotation |
| `Lumiere.UI` | Design tokens, components, layouts per surface, accessibility settings |
| `Lumiere.App` | Boot, composition (dependency injection), settings screen |
| Test assemblies | One EditMode test assembly per module; `Lumiere.Tests.Flows` (PlayMode) |

## 5. Work packages

| # | Step | Size | Requirements | Acceptance tests | Done when |
|---|---|---|---|---|---|
| 1.1 | Project reset on the new branch | M | On `lumiere-v1` (tag, branch and short path made in 0D.0): `Assets/Lumiere/` with assemblies; legacy in `Assets/_Legacy/`; Input System only; URP Render Graph; analyzers | AT-1-01, AT-1-02 | App boots from new code on PC and Android, no warnings |
| 1.2 | Local test gate | S | Batch-mode script per `01-testing-standard.md` §2 | AT-1-03 | Gate prints a summary and writes a result file |
| 1.3 | Core | M | Types, clock, config, event bus, logging, session log | AT-1-04, AT-1-05 | Tests pass |
| 1.4 | Composition | S | Every service swappable for its fake by a setting | AT-1-06 | App runs fully on fakes |
| 1.5 | Persistence | M | Evidence store, export, delete | AT-1-07, AT-1-08 | Tests pass |
| 1.6 | Content and validator | M | Schemas from phase 0; packs; validator in editor and gate | AT-1-09, AT-1-10 | Broken asset fails the gate |
| 1.7 | Lexicon v0 | M | 200 Home words with pronunciation, category, level, age tags, definition, picture or model | AT-1-11 | All validate |
| 1.8 | Speech output | M | Engines, voice cast, cache with settings signature | AT-1-12, AT-1-13, AT-1-14 | Tests pass; voices audible on PC and phone |
| 1.9 | Speech input | L | Microphone, voice activity, modes, Android permission | AT-1-15, AT-1-16 | Tests pass; works on phone |
| 1.10 | Pronunciation v0 | M | Pitch track, word check | AT-1-17, AT-1-18 | Tests pass |
| 1.11 | AI gateway | M | Templates, schemas, rules, cache, timeouts, fallback | AT-1-19, AT-1-20, AT-1-21 | Tests pass |
| 1.12 | Models and scheduler | M | Install checks, tiers, one heavy model at a time | AT-1-22, AT-1-23 | Tests pass |
| 1.13 | World and interaction | M | Entities, affordances, spatial queries, pointers | AT-1-24, AT-1-25 | Tests pass |
| 1.14 | Answer input | M | Four providers, tolerant matching, modality | AT-1-26, AT-1-27, AT-1-28 | Tests pass |
| 1.15 | Activity engine v0 | M | Rounds, cue ladder, feedback, evidence | AT-1-29, AT-1-30, AT-1-31 | Tests pass |
| 1.16 | Views v0 | M | 3D view and first person on PC, tablet and phone; platform profile picks rig, inputs and layouts | AT-1-32, AT-1-46, AT-1-47 | Test and device check pass |
| 1.17 | UI system v0 (palettes, effects levels, named sections) | M | Tokens, components, layouts per surface, accessibility settings | AT-1-33, AT-1-34 | Screens match designs on all surfaces |
| 1.18 | Assistant v0 | M | The orb as a shader ported from `Design/mocks-v2/orb3d.html` (palette colours, nine states, effects levels); nine orb states; action registry; **core abilities always available** (offline, no AI); Lumiere's panel with contextual help on top and the core below; tapping the orb asks the current activity for help | AT-1-35, AT-1-36, AT-1-42, AT-1-44, AT-1-45, AT-1-48, AT-1-49, AT-1-50, AT-1-52, AT-1-54 | Tests pass; orb states visible |
| 1.19 | Learner profile v0 | S | Age group, hand, text size, levels | AT-1-37 | Tests pass |
| 1.20 | End-to-end skeleton | M | One flow across all modules | AT-1-38, AT-1-39 | Passes with fakes and for real |
| 1.21 | Settings v1 | M | All groups of `EXPERIENCE.md` §6 that phase 1 can apply (profile, look, text, voices, speed, help timing, hearing, moving, sessions, XR comfort, data); live preview; defaults; each also a Lumiere action | AT-1-40, AT-1-43 | Tests pass; every setting changes the app live |
| 1.22 | Surfaces and landscape fallbacks | M | Layouts for PC, tablet (landscape, portrait, XR option), phone portrait, phone landscape with the fallback rules (`EXPERIENCE.md` §4) | AT-1-33, AT-1-41 | Every case handled |

## 6. Acceptance tests

| ID | Given | When | Then |
|---|---|---|---|
| AT-1-01 | The new project | Any assembly under `Assets/Lumiere/` is compiled | It references no legacy script and no assembly above its layer |
| AT-1-02 | The project settings | Inspected | Active Input Handling is the Input System only; URP is not in Compatibility Mode |
| AT-1-03 | One deliberately failing test | The gate runs | It prints `GATE FAILED` naming that test and exits with a non-zero code; with the test fixed it prints `GATE PASSED` |
| AT-1-04 | Two subscribers to an event | The event is published | Both receive it once, in subscription order; an exception in one does not stop the other and is logged |
| AT-1-05 | A session | Events are logged | The session log file holds them with timestamps from the injected clock, and contains no string matching a key pattern (`sk-…`) |
| AT-1-06 | Setting "use fakes" on | The app boots | Every service resolves to its fake; a naming round can be played with no network and no microphone |
| AT-1-07 | 10 evidence records over 3 days for 2 skills | Queried per skill and per day | Counts and order are exactly right |
| AT-1-08 | A learner with data | Export, then delete | The export holds all records; after delete, no record remains in any store |
| AT-1-09 | A valid Home pack | Loaded | All entities, lexicon entries and activities resolve |
| AT-1-10 | An entity referencing a missing lexicon entry | The validator runs | It fails, naming the entity and the missing entry |
| AT-1-11 | The 200 lexicon entries | Validated | Each has spelling, phonemes, first sound, syllables, category, level, age tags, definition and a picture or model |
| AT-1-12 | 5 characters and an engine with 8 voices | Voices are resolved twice and after a restart | 5 distinct voices, identical each time |
| AT-1-13 | A line prepared at speed 1.0 | Speed is set to 1.5 and the line is requested | The prepared clip is not used; a new one is made at 1.5 |
| AT-1-14 | A line prepared with engine A | Engine B is selected | The clip is not used |
| AT-1-15 | Fake recognition returns "cup" with expected words cup, mug, glass, plate | An answer is requested by voice | The answer is "cup", modality voice |
| AT-1-16 | Fake recognition returns nothing within the timeout | An answer is requested by voice | "Didn't catch that" is offered with the other answer types; no error |
| AT-1-17 | Synthetic tones at 110, 220, 330 Hz | Pitch is tracked | Each is within ±2% |
| AT-1-18 | Recognized "cap" for target "cup" | Word check runs | Result is "close", not "correct" |
| AT-1-19 | A recorded reply that is valid JSON for the schema | Parsed | Fields are filled exactly |
| AT-1-20 | A recorded reply with a missing field | Parsed | It is rejected and the template's fallback is returned; the failure is logged |
| AT-1-21 | No network | A request is made | The offline fallback is returned within the timeout; no exception reaches the caller |
| AT-1-22 | On a phone tier, recognition is running | Speech generation is requested | Generation waits until recognition stops (fake clock) |
| AT-1-23 | A model file missing | The model is checked | It reports "missing" and the model is not loaded (no crash) |
| AT-1-24 | A place with a cup on a table and a plate 3 m away | "Near the table" is queried | Only the cup is returned |
| AT-1-25 | Each pointer (mouse, touch, gaze) aimed at the cup | Select | The cup is selected; event raised once |
| AT-1-26 | Expected answer "cup" | Typed "cupp" | Accepted; spelling slip recorded |
| AT-1-27 | Expected answer "cup" with "cap" among the choices | Typed "cap" | Not accepted as "cup" |
| AT-1-28 | One question | Answered by text, voice, tap and picture in turn | Four answers with the right modality each |
| AT-1-29 | A round with the cue ladder | Two wrong answers | Cue 1 (use), then cue 2 (category) are given, in order; cue level recorded as 2 when answered correctly |
| AT-1-30 | A wrong answer | Feedback is produced | It contains no "wrong" wording, offers a model to hear, and the session ends on a success |
| AT-1-31 | A completed round | Evidence is written | One record with learner, skill, word, correctness, cue level, time, modality |
| AT-1-32 | An activity mid-round in the 3D view | Switched to first person and back, and the device rotated | Same round, same prompt, nothing lost |
| AT-1-33 | Each surface (PC, tablet landscape, tablet portrait, phone portrait, phone landscape) | The test screen opens | Layout matches the design card (screenshot evidence) |
| AT-1-34 | Text size at maximum, high contrast on | The test screen opens | Nothing is cut off; contrast meets WCAG AA (measured) |
| AT-1-35 | Events: mic open, AI request started, speech playing, answer correct | Published | Orb goes listening → thinking → speaking → happy, then idle |
| AT-1-36 | An action registered by the settings module | Run from Lumiere's panel | The setting changes; the action is listed in the registry |
| AT-1-37 | Age group "adult" vs "young child" | Content is requested | Only content tagged for that age group is offered |
| AT-1-38 | All fakes | A naming round: prompt → voice answer → cue → feedback → evidence | The flow completes; one evidence record; orb states in order |
| AT-1-39 | Real services on the phone | The same flow | Completes; session log shows each stage with timings |
| AT-1-40 | Each setting in Settings v1 | Changed | The app changes live (text size, contrast, voice, speed, help timing…); "back to default" restores it; the value survives a restart |
| AT-1-41 | Phone landscape cases: short screen (640 × 320), keyboard open, tall content, split screen, rotation lock, rotation mid-round | Each case is run | Each follows its rule in `EXPERIENCE.md` §4; nothing is cut off; state kept (screenshots) |
| AT-1-42 | An activity waiting for an answer, help after 8 s (fake clock) | 8 s pass with no answer; then the orb is tapped | The orb enters "offering help" once, with no other effect; tapping gives cue step 1; with help timing "never", no offer appears but tapping still gives the cue |
| AT-1-43 | The user says "make the text bigger" (fake recognition) | Lumiere runs the settings action | Text size goes up one step, the same as using the settings screen |
| AT-1-44 | Each screen type (home, round, say it, reader, role-play, settings, chat) in each view, with the network off and the AI gateway faked as failing | The orb is tapped, and each core ability is requested by voice | The panel shows the nine core abilities in the same order on every screen; each works (help, say it again, what do I do, talk, break, home, quick settings, back, show me around) |
| AT-1-45 | Lumiere's role changes from host (round) to reader (Reading Room) | The orb is tapped in each | The top action changes with the role; the core list below is identical |
| AT-1-46 | The same build of the skeleton flow | Started on PC, tablet and phone | The platform profile picks the right rig, inputs and layouts; no feature code checks the device (code search in the gate) |
| AT-1-47 | First person on phone and tablet | The device is turned, then dragging is used | The camera follows the device; dragging gives the same result; tap-to-go reaches a spot |
| AT-1-48 | Lumiere in the dock during a round | Tapped; then held for 1 s; then held with hold-to-talk off | Tap opens the panel; hold starts listening; with the shortcut off, holding does nothing special and "Talk to me" in the panel still starts listening |
| AT-1-49 | Lumiere listening | The user also presses "Say it" | Only one microphone is active: "Say it" is disabled while Lumiere listens, and vice versa; the caption names who is listening |
| AT-1-50 | Every activity screen on every surface | Layout checked | No control lies within the dock's clear space; the orb is the only circular gradient control; the answer microphone carries a text label |
| AT-1-51 | Each platform (PC, tablet, phone) | The effects level is switched full → light → solid during a round | Each takes effect at once without a restart; the round continues; frame time drops measurably on the phone from full to solid (measurement file) |
| AT-1-52 | A round in progress | Lumiere is tapped, then Close; then held, then released | The Lumiere layer covers the whole page each time and the round pauses; Close or release returns to the round exactly as it was |
| AT-1-53 | Every palette | Applied | Veil, glass, buttons and text follow the palette; text and buttons meet the contrast targets on glass over the scene (measured on screenshots) |
| AT-1-54 | The orb shader on a mid-range phone, effects level full | 10 minutes with state changes every few seconds | GPU time for the orb ≤ 0.5 ms per frame; state and palette changes blend smoothly (no jumps); light and solid levels cost less (measurement file) |

## 7. How we make sure the tests are right (phase-specific)

- **Break it on purpose** for AT-1-13, AT-1-14 (remove the signature check), AT-1-27 (loosen matching), AT-1-29 (skip a cue), AT-1-22 (bypass the scheduler): each must fail.
- **Known answers:** pitch values (AT-1-17) are exact synthetic inputs; evidence counts (AT-1-07) are worked out in the test.
- **Fakes match reality:** each fake has a contract test that the real service also passes where possible (for example recognition returns a result object of the same shape).
- **Architecture tests** (AT-1-01) run in the gate, so layer rules cannot erode later.
- **Device evidence** for AT-1-33, AT-1-34, AT-1-39: screenshots per surface and the session log file, attached to the report.

## 8. Exit criteria and verification

| Exit criterion | Evidence |
|---|---|
| All AT-1-xx pass in the gate | Gate result file |
| Coverage ≥ 80% in Core and engine assemblies | Coverage report |
| Skeleton works on PC, tablet and phone (both orientations), in 3D and first person | Screenshots and session logs per surface |
| Phone run: 20 minutes of the skeleton flow | ≥ 30 fps median, no thermal warning (measurement file) |

**Achievement:** a walking skeleton on every surface; one complete practice flow, tested with fakes and working for real.

## 9. Risks

| Risk | Mitigation |
|---|---|
| Android build path length | Short project path in 1.1 |
| Render Graph port of the AR background pass | Do it in 1.1; fall back is a decision for the planner, not silent |
| Microphone permission flows on Android | Covered in 1.9 with a device check |
