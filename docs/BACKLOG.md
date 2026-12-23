# Lumiere — Backlog

> Last updated: 2026-12-14. Things found or deferred along the way, to be done later.
> The order of work is in `ROADMAP.md`, goals in `GOALS.md`, the technical approach in `ARCHITECTURE.md`.
> **Note (2026-12-15):** Lumiere moves to a new code base (`ARCHITECTURE.md` §1). Items marked as prototype bugs (console noise, legacy scripts) only matter while the prototype is used; the rest carries over as requirements for the new build.
> Add new items at the bottom of their section. When an item is done, move it to `CHANGELOG.md` and delete it here.

**Priority:** **P0** blocks the next roadmap phase · **Share** needed only before sharing with others (the author is the only tester for now) · **P1** should be done for the prototype · **P2** nice to have · **P3** someday
**Size:** S under an hour · M a few hours · L a day or more

---

## 1. Voice and speech

| ID | P | Size | Item | Notes |
|---|---|---|---|---|
| V1 | P1 | M | **Buffered content ignores changed voice settings** | Stories and lines are made ahead of time with the engine and speed selected *then*. Word Naming rounds now check both (done). **Find Object sessions** check the engine only when loaded from disk and never check speed. Fillers are made at speed 1. Fix: one "voice settings signature" (engine + speed) saved with every buffered item and compared when it is used; discard and re-make on a mismatch. Also in `legacy/LUMIERE_PROJECT_DOCS.md` §9. |
| V2 | P1 | S | **Speed slider only affects lines made after the change** | After moving the slider, lines already queued are not re-made, so the next few lines are generated live (slower). Re-prepare the queued lines when the speed changes. |
| V3 | P1 | S | **Tune character voices by ear** | Kitten voices were assigned from measured pitch (even speakers male, odd female) but not yet listened to. Run **Tools > Lumiere > Voice Check** on Kitten and OpenAI; fix wrong ones in the engine's voice list (`KittenTtsProvider.Voices`, `OpenAiSpeechEngine.Voices`). |
| V4 | P2 | M | **Per-character voice override** | Let a character pick a specific voice in the Inspector (or a small asset) instead of the automatic choice in `VoiceCast`. |
| V5 | P1 | M | **Fillers: slow the first run, ignore speed** | Fillers for every voice take about 2 to 3 minutes the first time (saved to disk afterwards). Option: ship them pre-made with the build, or make only the voices of characters in the scene. They also ignore the speed slider. |
| V6 | Share | M | **espeak-ng licence (GPL-3.0-or-later)** | Built into sherpa-onnx 1.13.8, which Kitten needs here. Fine while only the author uses the app. Before sharing the prototype: decide between (a) keeping it and meeting the GPL terms, (b) a sherpa-onnx 2.x build without espeak plus a Kitten lexicon (OOV words such as "Lumiere" are skipped), (c) OpenAI voices only. Also check the Kitten model licence. |
| V7 | P2 | M | **Round 2 clean-up of TTS code** | Remove leftover benchmark pieces once the phone test is done: `TtsBenchmark` scene, `LocalTtsBenchmark.cs`, `TtsBenchmarkBuild.cs`, the Tools menu entries. (Nano and Pocket models were removed 2026-12-14.) |
| V8 | P1 | M | **Phone: long XR session test** | Heating, memory (about 1.3 GB with 1 engine copy in the earlier test), frame rate, with the pools and fillers running. Phone speed was better than PC. |
| V9 | P2 | S | **Document pinned versions** | sherpa-onnx native **1.13.8** (1.13.0/1.13.1 crash with Kitten 0.8), Kitten mini 0.8, plugin com.ponyudev.sherpa-onnx 0.2.0. Android library cache is reused regardless of version — clear it before reinstalling. Add to `legacy/LUMIERE_PROJECT_DOCS.md` §11. |
| V10 | P2 | S | **Offline stories/hints still need internet** | Only speech is on-device. Stories, hints and wrong-answer replies use OpenAI chat. Decide if the prototype needs a fully offline mode (would need an on-device language model). |

## 2. Security and distribution

| ID | P | Size | Item | Notes |
|---|---|---|---|---|
| S1 | Share | M | **OpenAI key ships inside builds** | `Assets/Resources/OpenAIConfiguration.asset` is packed into the app. Anyone who gets the APK/PC build can extract the key. Needed before sharing: a small key-exchange/proxy service, or testers use their own key, or builds carry no key (OpenAI voices and chat off). The user said they will create a key-exchange solution. |
| S2 | P0 | S | **Revoke the key that was printed** | A failed Gradle build printed environment variables, including the OpenAI key, to the Unity console and `Editor.log`. Revoke and replace it. |
| S3 | P1 | S | **Scan before each commit** | Check staged changes for `sk-` strings. `OPENAI_KEY.txt` and the config asset are git-ignored; keep it that way. |

## 3. Build and platform

| ID | P | Size | Item | Notes |
|---|---|---|---|---|
| B1 | P0 | M | **Real Android build with Optimized Frame Pacing on** | The test build disables it because of Windows' 260-character path limit (project root is 90 characters; a normal build would need about 73 or less). Fix: move the project to a short path (for example `D:\Lumiere`). Untested in Unity 6. |
| B2 | P0 | M | **Active Input Handling is "Both"** | Not supported on Android. Move the old `Input` calls (`UserMovement`, `CursorHandler`, `MobileCameraController`, `ZoomCamera`, `SceneReturnOnInput` and others) to the Input System, then set it to "Input System Package only". |
| B3 | P1 | L | **Render Graph migration** | Unity 6 runs URP in Compatibility Mode (`URP_COMPATIBILITY_MODE`). The only custom pass is `ARBackgroundRendererFeature`. |
| B4 | P2 | S | **Delete `Android_Export_old_unity2022/`** | The old Unity 2022 Gradle export, renamed 2026-12-14 (git-ignored). |
| B5 | P1 | S | **Unpushed branches** | `tts-experiment` and `unity6-migration` are not pushed, and the Kitten / pools / voice work is uncommitted. Split into 2 or 3 commits, then push. |
| B6 | P2 | S | **Phone runs 30 fps** | Check whether the target frame rate is set in `Application.targetFrameRate` / Player settings. |

## 4. Console noise and small bugs

| ID | P | Size | Item | Notes |
|---|---|---|---|---|
| N1 | P1 | S | **`CursorHandler` logs every child on hover** | `ProcessAllChildren` writes "Processing…" for every child each time the hovered object changes. Remove the logs. |
| N2 | P1 | S | **"There are 2 audio listeners in the scene"** every frame | Remove the extra `AudioListener`. |
| N3 | P1 | S | **`CharacterMover` animator warnings every frame** | Parameters `Hor`, `State`, `IsJump` do not exist on some characters' controllers. |
| N4 | P2 | S | **`NPCWander` NavMesh error** | |
| N5 | P2 | S | **Font lacks the 🔊 and ✕ glyphs** | |
| N6 | P2 | M | **Farm scene lighting** | House got generated environment lighting after the Unity 6 migration; Farm likely needs the same. |
| N7 | P2 | S | **`FindObjectTask._hintLevel` is unused** | Remove. |

## 5. Games

| ID | P | Size | Item | Notes |
|---|---|---|---|---|
| G1 | P1 | M | **Difficulty doesn't apply to the session about to start** | The pooled session was made before the difficulty was picked. Re-make or discard the about-to-start session when the difficulty changed. See `legacy/LUMIERE_PROJECT_DOCS.md` §9. Likely solved together with V1. |
| G2 | P1 | ? | **Word Naming corrections** | The user said "we have to correct it" without details. Ask what to change. |
| G3 | P2 | M | **Word Naming: round order and question types** | Name, category, colour, use, place, related items. |
| G4 | P2 | M | **Word Naming: difficulty** | Common vs rare words, number of choices, clue length. |
| G5 | P2 | L | **Word Naming: voice input** | Answering by speaking (the ASR module is disabled in the project settings). |
| G6 | P1 | S | **Word Naming pool needs objects in the scene** | In `XR_Home` there are no `Interactive` objects at startup, so nothing new is prepared there; only rounds saved from the House scene are used. |
| G7 | P2 | S | **Add a Word Naming section to `legacy/LUMIERE_PROJECT_DOCS.md`** | Pools, answer modes, voice cast, fillers. |
| G8 | P2 | S | **Update §11 of the project docs** | `TTSManager` now routes to engines (`ISpeechEngine`); the section still describes OpenAI only. |

## 6. Art

| ID | P | Size | Item | Notes |
|---|---|---|---|---|
| A1 | P1 | M | **Blender connection** | Install `uv`, a newer Blender (official server needs 5.1+; the community server works with 4.0), add the MCP server to Claude Code, enable the add-on. See `ROADMAP.md`, Art track. |
| A2 | P1 | S | **glTFast package** | Needed to import `.glb` models from asset packs. Use FBX for anything exported from Blender. |
| A3 | P2 | S | **Characters** | Review the five characters' models, animations and facial expression for the cast. |

## 7. To discuss

| ID | P | Item | Notes |
|---|---|---|---|
| D1 | Later | **Working under a therapist's supervision** (GOALS J5) | How a therapist follows and guides practice: what they see, what they can set (goals, words, levels), consent, how the user and therapist talk. To be discussed in detail before it is planned |
| D2 | Later | **Friends and team activities, experimental** (GOALS SO1, SO2) | Risks to check first: comparison and stress, privacy, safety for vulnerable users and children. Design shows "off by default, celebrations only, never rankings" |
| D3 | Later | **Webcam hand gestures on PC, experimental** (GOALS X1) | An extra input source behind the pointer interface; the PC design stays mouse and keyboard only |
| D4 | Later | **Pets and characters appearing in the room** (GOALS W10) | Which pets, how they behave, what they ask; the appearing mechanism is in phase 5 (step 5.4) |
