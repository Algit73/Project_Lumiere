> **Legacy prototype documentation.** This describes the original prototype code (kept as reference, tag `prototype-final`). The new build is described in `ARCHITECTURE.md`; the order of work in `ROADMAP.md`.

# Lumiere Android — Project Documentation
> Branch: `xr-android` | Repo: `Algit73/Project_Lumiere`
> Last updated: October 2026

---

## 1. Project Overview

**Lumiere** is an AR language-learning app for Android built with Unity (URP + AR Foundation). The player sees the real world through the phone camera. NPC characters (humans, animals) are placed in the AR scene. The teacher/therapist presses the **Lumiere button** to open a task menu, selects an activity type, and the app guides a structured interaction.

---

## 2. Scene Architecture

**Terminology:** the **Main Scene** is `XR_Home` (live AR camera feed, placed content, Lumiere
button). A **Focus Scene** is whichever 3D scene a task/exercise actually runs in once selected
(`Farm`, `House`, etc. — note several similarly-named scenes exist in `Assets/Scenes/`; confirm
the exact one in use before wiring scene-specific references). `SceneTransitionManager.GoTo()`
moves Main → Focus; `ReturnHome()` moves Focus → Main. Use these two terms in conversation/docs
instead of "challenge scene"/"exercise scene"/"the other scene" so it's unambiguous which
direction a given bug or change applies to.

| Scene name | Purpose |
|---|---|
| `XR_Home` | **Main Scene.** Live camera feed, placed AR content, Lumiere button |
| `Farm` | A **Focus Scene** — pure-3D dialogue scene loaded for the Find Object task |
| `Main Menu` | App entry point (loads via `MainMenu.cs`) |

**Scene transition flow (Find Object task):**
```
XR_Home (Main)  →[SceneTransitionManager.GoTo("Farm")]→  Farm (Focus)  →[ReturnHome()]→  XR_Home (Main)
```
`SceneTransitionManager` is DontDestroyOnLoad and carries: pending task type + return-scene name + saved AR anchor pose.
Loads use the default `LoadSceneMode.Single`, so the entire outgoing scene (Main or Focus) is
unloaded/destroyed as part of the transition — nothing scene-local should need to be manually
torn down purely because a new scene is loading, though anything that must visibly disappear
*before* the load (e.g. a Screen Space Overlay bubble) should still be handled explicitly, since
a fade-less instant cut can otherwise overlap with the incoming scene's first frame.

---

## 3. Script Inventory — `Assets/Scripts/`

### 3.1 Core / Entry Points

| File | Role |
|---|---|
| `Lumier_MainController.cs` | Central controller. Holds refs to TaskMenu, FindObjectTask, HUD button, legacy scene controllers. Wires the Lumiere glow-button → opens TaskMenuController. |
| `UIManager.cs` | Simple helper with `BackToMenu()`. |
| `MainMenu.cs` | `LoadScene(string)` helper used by the main-menu scene. |
| `SceneTransitionManager.cs` | DontDestroyOnLoad singleton. Transfers task type + AR anchor pose across scenes. Saves `Camera.main` pose before GoTo() so it can be restored on return. |
| `ARSceneAnchorController.cs` | Placed on the AR content root in `XR_Home`. Saves/restores the placed-object world pose when returning from a task scene. Also restores `Camera.main` pose via `SceneTransitionManager.SavedCameraPose`. |
| `LumiereSceneDirector.cs` | Central scene director. Reads `SceneSetupConfigSO` and applies scene setup on `Start()`. Handles NPC icon visibility (chance-based for demo; API-driven in future). Place one instance in every scene. |

### 3.2 Task Menu — `Assets/Scripts/UI/`

| File | Role |
|---|---|
| `TaskMenuController.cs` | Controls the **LumiereMenuPanel**. 6 buttons: Find, Name, Story, Manipulate, Sort, Match. Scale-in/out animation. Fires `OnTaskSelected(TaskType)` event. |

**UI hierarchy (auto-created by `Tools > Build Lumiere Task Menu`):**
```
Canvas
 └── LumiereMenuOverlay        ← dim background; TaskMenuController lives here
       ├── LumiereMenuPanel    ← centered square card (scale-animated)
       │     ├── Title (TMP)
       │     ├── CloseButton
       │     └── ButtonGrid    ← GridLayoutGroup (2 cols)
       │           ├── Btn_Find
       │           ├── Btn_Name
       │           ├── Btn_Story
       │           ├── Btn_Manipulate
       │           ├── Btn_Sort
       │           └── Btn_Match
```

### 3.3 Find Object Task — `Assets/Scripts/Tasks/`

**Entry point:** `Lumier_MainController.HandleTaskSelected(TaskType.Find)`
→ saves AR anchor pose → calls `SceneTransitionManager.GoTo("Farm", TaskType.Find, …)`
→ Farm scene starts → `FindObjectTask.Start()` detects pending task → calls `Begin()`.

| File | Role |
|---|---|
| `FindObjectTask.cs` | Orchestrates the full Find-Object sequence (see §4): multi-line AI story → "Look Around" → guessing phase → correct/wrong/reveal handling → exit. Freezes/hides other NPCs while one is selected (including their floating icons) and moves the chosen one to an optional fixed `npcStagingPoint` for the session; restores both on exit. Hides the scene's "Lumiere_Button" (`lumiereButtonRef`, falls back to `GameObject.Find`) for the session's duration. Wires `SpeechBubbleUI.OnExitClicked`, `DialogueNavigationUI.OnLookAround`/`OnHint`. |
| `CharacterAgent.cs` | MonoBehaviour on every NPC. Exposes `characterID`, `eligibleTaskTypes`, `iconAnchor`, `CurrentTask`. Controls optional `NPCFloatingIcon` — `ShowIcon(TaskType)` / `HideIcon()` delegate to it; silently no-op when component absent. |
| `NPCFloatingIcon.cs` | Floating icon above NPC head. Supports a 3D model prefab (e.g. GLB) or a text-badge fallback. Starts hidden; `CharacterAgent` controls visibility. Billboard uses Y-axis-only rotation. Head position auto-detected via humanoid head bone → renderer bounds → collider fallback. |
| `CharacterProfileSO.cs` / `CharacterProfile` | Unified NPC registry ScriptableObject. Each entry: `characterID` (must match `CharacterAgent.characterID`), `displayName`, `ageRange`/`gender`/`creatureType`+`creatureDetail` (identity — fed into the AI prompt as a short descriptor via `KitchenFindGame.DescribeCharacterIdentity()`, and the basis for per-character TTS voice selection, planned), `bio` (personality/description fed to the AI prompt), `lastUpdate` (AI-written narrative continuity, refreshed after each session). Create via `Tools > Lumiere > Create Character Registry Asset` (see §8) — `creatureType` is auto-guessed from which Animator state-manager component (`CatStateManager`/`AnimalStateManager`) is present, everything else needs manual fill-in. |
| `FindObjectSessionPool.cs` | Static pool of 2 fully-prepared Find-Object sessions (item + character + AI story split into lines + a pre-synthesized TTS `AudioClip` per line), maintained in `XR_Home` (`Lumier_MainController.Start()`) so "Find Object" plays back instantly instead of waiting on OpenAI/TTS round-trips. Generates sessions in parallel and tops itself back up to 2 every time one is consumed. Persists completed sessions to `Application.persistentDataPath/FindObjectSessionPool/` (JSON + mp3 per line) and loads them back on the next run before falling back to fresh API calls — see §16. |
| `FillerLineBankSO.cs` / `FillerEntry` | ScriptableObject bank of hardcoded filler lines **with pre-recorded `AudioClip`s** (not live TTS) shown/played instantly on a wrong tap or hint request, to mask OpenAI latency. Create + populate via the `Tools > Lumiere > … Filler Line Bank …` menu items and `generate_filler_audio.py` (see §8). |
| `TaskRandomizer.cs` | Finds all `CharacterAgent`s in the scene, picks N random ones, assigns random `TaskInstance`s. |
| `TaskInstance.cs` | Runtime data for an assigned task (type, difficulty, status). |
| `TaskTemplateSO.cs` | ScriptableObject template for task configurations. |
| `TaskEnums.cs` | `TaskType` enum: Find, Name, Story, Manipulate, Sort, Match. |
| `FindObjectDialogueData.cs` | ScriptableObject / fallback for dialogue lines used in Find task. |
| `DialogueLine.cs` | Data struct: `speakerName` + `text`. |
| `NPCWander.cs` | NavMeshAgent-based wandering; movement is actually driven by a separate `Controller.CharacterMover` component (`ithappy/City_Characters`), not this script directly — pausing/resuming during dialogue must handle both (see §9). |
| `NPCRouteWander.cs` | Route-based wander. `Pause()` / `Resume()` called during dialogue. |
| `NPCPatrol.cs` | Waypoint patrol. `Pause()` / `Resume()` called during dialogue. |
| `SuccessCriteria.cs` | Evaluates whether a task condition has been met. |
| `FeedbackConfig.cs` | Config for feedback responses (correct/incorrect). |

### 3.4 UI Components — `Assets/Scripts/UI/`

| File | Role |
|---|---|
| `SpeechBubbleUI.cs` | Speech bubble, sized as **percentages of `Screen.width`/`Screen.height`** computed at `Awake()` (not `CanvasScaler` reference-resolution scaling — see §9's note on this below). Does **not** unconditionally own a `Canvas`: reuses an ancestor Canvas when parented inside one (see `FindObjectTask.EnsureDialogueStackParent()`), only creates its own Screen Space Overlay Canvas when spawned standalone. Auto-builds hierarchy at runtime — plain solid-color panels, no custom shader/`RoundedCorners` (removed; see §9 for what the glow artifact actually was). Contains: speaker label, dialogue text, replay button ("`>`"), speech-speed slider (0.5–2.0×), exit button ("`X`", top-right) — all plain ASCII glyphs, not emoji/symbol unicode, since TMP's default font asset doesn't guarantee those glyphs exist. Also builds a **secondary helper panel** directly below the main panel (`ShowHelper()`/`ShowHelperFiller()`/`HideHelper()`) for wrong-guess/hint text, a **keyword chip row** along the very bottom of the main panel (`ShowKeywords(List<string>)` — one rounded pill per keyword via `BuildKeywordChip()`, sized to its own text, backed by a procedurally-generated rounded-rect sprite (`GetOrCreateChipSprite()`, no custom shader); populated from the AI story's `keywords` JSON field, shown only once guessing starts via `FindObjectTask.EnterGuessingPhase()`, not any earlier), and hosts the **character face PiP** (`ShowFacePiP()`/`HideFacePiP()`, §17.2) positioned immediately left of the main panel. Fires `OnExitClicked`. (The hint/"reveal answer" button used to live here as a tiny corner badge — it's now on `DialogueNavigationUI`, see below.) |
| `DialogueNavigationUI.cs` | Screen-space ◀ ▶ nav arrows, swapped for a single "Look Around" button (`ShowLookAround()`/`OnLookAround`) on the last story line. Swapped back to ◀ ▶ once guessing starts (`Show()`) so the player can keep re-reading the story throughout guessing, not just before it. Also owns the hint/"reveal answer" button ("`!`", gold, `72×72`), centered between ◀ ▶, shown only via `ShowHintButton()`/hidden via `HideHintButton()` (not part of the normal arrow show/hide cycle) — fires `OnHint`. Auto-builds its own Canvas. Wired by FindObjectTask. |
| `ARDialogueMode.cs` | Handles AR↔3D transition: disables ARCameraBackground + TrackedPoseDriver, tweens camera to NPC framing pose, manages screen-fade overlay. Singleton. `FadeOutThen(callback)` fades to black, runs `callback`, then **always fades back in** — even though a real scene load triggered inside `callback` would destroy this object and make that moot — so the cover can never get stuck opaque when no scene load actually happens (e.g. `SceneTransitionManager.Instance` is `null` because the Focus Scene was opened directly rather than via the AR scene's hand-off). |
| `RoundedCorners.cs` | Component that feeds `cornerRadius` to the `Custom/RoundedUI` shader for panel aesthetics. |
| `DynamicSizeAdjuster.cs` | Adjusts UI element sizes at runtime (e.g. safe-area insets). |
| `TaskMenuBuilder.cs` (Editor) | `Tools > Build Lumiere Task Menu` — creates the full Canvas/LumiereMenuPanel hierarchy in the current scene. |

### 3.5 TTS / Speech

| File | Role |
|---|---|
| `TTSManager.cs` | Singleton (DontDestroyOnLoad). Routes `Speak(text)` and `SetSpeechSpeed(float)` calls to the active TTS provider. |
| `OpenAITTSManager.cs` | OpenAI TTS API integration. `SetSpeed(float)` applies playback-rate changes. |
| `tts_pc.cs` | PC/editor TTS fallback (Windows SAPI). |

### 3.6 Interaction System — `Assets/Scripts/Interaction/`

| File | Role |
|---|---|
| `Interactive.cs` | Base component for tappable/clickable objects. `OnClick()` is ubiquitous: fires `static event Action<Interactive> OnAnyInteractiveClicked` for every click on any Interactive, in every scene, regardless of active task — then runs the object's own `Action()`. Does **not** auto-add to any card/HUD by default (see `CommandsCenter.cs` below). |
| `InteractionData.cs` | Runtime interaction payload (label, description, etc.). |
| `InteractiveDataSO.cs` | ScriptableObject version of interaction data. |
| `CommandsCenter.cs` | Manages the 3-slot card/HUD system (`AddObjectToCard`, `put_single_object_in_card`). No longer invoked automatically on every click — callers (e.g. `FindObjectTask` during guessing) call `put_single_object_in_card(name, slotIndex)` explicitly. |
| `JustShowInCard.cs` | Shows a card UI for the tapped object. |
| `Prohibited_Objects.cs` | Marks objects that should not be interactable. |

### 3.7 Characters — `Assets/Scripts/Human and Animals/`

| File | Role |
|---|---|
| `HumanStateManager.cs` | Animator state machine wrapper for human NPCs. |
| `CatStateManager.cs` | Animator state machine for cat characters. |
| `CatController.cs` | Cat-specific movement/interaction logic. |
| `AnimalStateManager.cs` | Generic animal state machine. |
| `Points.cs` | Manages score/point tracking for characters. |

### 3.8 Visual Effects — `Assets/Scripts/Visual Effects/`

| File | Role |
|---|---|
| `SinusoidalGlowEffect.cs` | Sinusoidal pulse glow on the Lumiere main button. |
| `SinusoidalGlowEffect_Auto.cs` | Auto-starts the glow on Awake. |
| `ButtonGlowEffect.cs` | Glow effect specifically for UI buttons. |
| `GlowEffect.cs` | Pulsing emission glow on a 3D object's own material (`Activate()`/`Deactivate()`). Used by `FindObjectTask`'s reveal flow (§4), which `AddComponent`s this at runtime onto just the current session's target item rather than requiring it pre-authored on every find-able item. `EnsureMaterial()` resolves the renderer via `GetComponentInChildren` (most item prefabs have the mesh on a child, not the root), clamps `glowMaterialIndex` into whatever range the item's actual materials array has (most props only have one material, not the two the default index assumed), and explicitly enables the `_EMISSION` keyword — none of which happens automatically just from setting `_EmissionColor`. |
| `OutlineController.cs` | Manages outline shader parameters on selected objects. |

### 3.9 Other

| File | Role |
|---|---|
| `MobileCameraController.cs` | Touch/tilt camera control on mobile. |
| `ZoomCamera.cs` | Pinch-to-zoom for the AR camera. |
| `PlaneSelection.cs` | AR plane tap-to-place logic. |
| `DataHandler.cs` | Local persistence (PlayerPrefs / JSON). |
| `DelayUtility.cs` | Coroutine-free delay helper. |
| `SyncText.cs` | Syncs TMP text fields. |

---

## 4. Find Object Task — Detailed Flow

```
[User taps Lumiere Button]
        ↓
TaskMenuController.Open()  →  User selects "Find"
        ↓
Lumier_MainController.Start()
  • FindObjectSessionPool.Initialize(findGameRegistry) — tops the pool up to 2 fully-prepared
    sessions (item + character + AI story + pre-synthesized TTS audio per line); loads valid
    saved sessions from disk first (see §16)
        ↓ (user is still on the main screen)
[User taps Lumiere Button → selects "Find"]
        ↓
Lumier_MainController.HandleTaskSelected(TaskType.Find)
  • Saves AR anchor pose
  • SceneTransitionManager.GoTo(dialogueSceneName, TaskType.Find, "XR_Home", anchorPose)
        ↓
[Dialogue scene loads]
FindObjectTask.Start()  →  ConsumePendingTask → Begin()
        ↓
1. FindObjectSessionPool.TryConsume() — instant if a session is Ready (normal case)
2. FindNPCByCharacterID(session.Profile.characterID) — prefer the NPC matching the session's
   character, fall back to PickRandomNPC()
3. FreezeOtherNPCs() / PauseNPC()  — disables NPCWander/NPCRouteWander/NPCPatrol
4. ComputeCameraPose()             — frames NPC upper half at ~50% screen fill
5. ARDialogueMode.EnterDialogueMode(camPos, camRot, async callback)
   ├── Fades to black
   ├── Disables ARCameraBackground + TrackedPoseDriver
   ├── Tweens camera to framing pose
   └── Fades back in → awaits the (normally already-resolved) session → fires callback
        ↓ (in callback)
6. ApplyPreparedSession() → session.Lines become DialogueLines (each carrying its pre-synthesized
   AudioClip — SpeechBubbleUI plays it directly, no live TTS call)
7. SpawnBubble()                 — creates SpeechBubbleUI at a screen-space top-center anchor
8. DialogueNavigationUI.Show()   — shows ◀ ▶ arrows to page through the story lines
9. ShowLine(0)                   — displays first DialogueLine, plays its pre-baked audio
        ↓
[User taps ◀ / ▶ through the story]
  OnPrev / OnNext → ShowLine(index) → SpeechBubbleUI.Show(line) → plays clip or live TTS
        ↓
[User taps ▶ on the LAST story line]
DialogueNavigationUI.ShowLookAround() — ◀ ▶ replaced by a single "Look Around" button
(bubble keeps showing the last story line, which already ends with an inviting question)
        ↓
[User taps "Look Around"]
OnLookAroundClicked()
  • ARDialogueMode.ExitDialogueMode() → fade, restore pre-dialogue camera pose, re-enable AR,
    fade back in (bubble stays up throughout — it's Screen Space Overlay, camera-independent)
  • EnterGuessingPhase() → Interactive.OnAnyInteractiveClicked += OnItemTapped; resets the
    single HUD card slot (index 1 / "Object_2"); DialogueNavigationUI.Show() swaps the "Look
    Around" button back for ◀ ▶ (player can keep re-reading the story throughout guessing);
    SetupFacePiP() starts the live NPC face inset, shown beside the bubble (§17.2);
    SpeechBubbleUI.ShowKeywords() reveals the story's keywords in a thin strip at the bottom
    of the bubble — a quick reminder of what/why while searching, not shown any earlier
        ↓
[User taps any scene object — ubiquitous Interactive.OnAnyInteractiveClicked fires]
OnItemTapped(Interactive) [only acts while _guessingActive]
  • CommandsCenter.Manager.put_single_object_in_card(key, 1) — shows the tapped item in the
    middle HUD card slot (Object_2) regardless of correct/wrong
  • compares tapped.gameObject.name to TargetItemKey
        │
        ├── CORRECT → HandleCorrectTap()
        │     • StopGuessing() (unsubscribes from the click event), HideHintButton()
        │     • Clears Object_2 immediately (CardHandler.ForceHideImmediate) — doesn't wait for
        │       FinishSession(), which only runs once the success line below finishes playing
        │     • RunFollowupAsync(BuildSuccessMessage(...), useHelper: false)
        │       → celebration plays in the MAIN bubble → FinishSession()
        │
        └── WRONG → HandleWrongTap(wrongKey)
              • If _revealArmed (the post-glow "one more try" was also wrong) →
                RevealItemInHud() instead — see below. Otherwise:
              • wrongAttempts++; instantly shows a random FillerLineBankSO wrong-guess filler
                in the HELPER panel (pre-recorded audio, no API wait)
              • If wrongAttempts >= wrongAttemptsForHint (default 3) →
                DialogueNavigationUI.ShowHintButton() (gold "!" button, centered between ◀ ▶,
                glowing via SinusoidalGlowEffect)
              • RunFollowupAsync(BuildWrongGuessMessage(...), useHelper: true) — the AI's
                in-character spatial nudge plays in the HELPER panel, never overwriting the
                story still shown in the main bubble above
        ↓
[User taps the gold "!" hint button, any time after it appears]
OnHintRequested() — one-shot, not a repeatable escalating-hint button:
  • HideHintButton() (used up for this session)
  • Looks up the target Interactive (CommandsCenter.GetInteractive(TargetItemKey)), gets or
    runtime-AddComponents a GlowEffect on it, Activate()s it — the actual item glows in the 3D
    scene
  • _revealArmed = true — the player gets exactly one more tap
  • RunFollowupAsync(BuildGlowRevealMessage(...), useHelper: true) — "it's glowing now, look
    around and try again"
        ↓
[That one more tap is also wrong] → RevealItemInHud()
  • _revealArmed = false
  • Shows the target directly in the HUD slot (same ShowTappedItemThenReposition() path a real
    tap would use) — glow stays on, player just needs to tap it now
  • RunFollowupAsync(BuildFullRevealMessage(...), useHelper: false) — "here it is, go ahead and
    tap it", in the MAIN bubble since it's an important beat, not a nudge
        ↓
FinishSession()
  • Hides bubble + nav, stops sequential-lines coroutine, StopGuessing(), clears Object_2
    synchronously (ForceHideImmediate, not the delayed ResetImage coroutine — can get cut off by
    the scene transition that follows), hides HUD_Selected_Objects, restores the Lumiere button,
    deactivates (and destroys if runtime-added) the reveal glow, TeardownFacePiP()
  • Moves the chosen NPC back to its pre-session position/rotation if it was staged
    (`npcStagingPoint`), ResumeNPC() + RestoreOtherNPCs() (including their floating icons)
  • ARDialogueMode.ExitDialogueMode() only if still actually in dialogue mode (usually already
    exited via "Look Around" by this point), else FadeOutThen() — either way fades back in
    afterward so the screen can never get stuck opaque — then destroys the bubble, ReturnHome()

Note: HUD_Selected_Objects's visibility is tracked by a dedicated `_hudShouldBeVisible` flag (set
in EnterGuessingPhase(), cleared in FinishSession()) rather than `_guessingActive` directly — a
correct tap clears `_guessingActive` immediately via StopGuessing(), well before the bubble's
success line finishes and FinishSession() actually tears things down, so HUD and bubble now
disappear together instead of HUD vanishing first. A `LateUpdate()` self-heal force-closes HUD any
frame it's active while `_hudShouldBeVisible` is false, regardless of what activated it.
```

All OpenAI turns (story, wrong-guess, hint, success) share ONE running `List<Message> _conversation` —
appended to and re-sent via `OpenAIBasics.ContinueChatAsync()` — so the model always remembers the
original story, item, and character instead of treating each turn as a stateless new prompt.

The *initial* story turn is no longer made at `Begin()` time — it's consumed pre-made from
`FindObjectSessionPool` (see §16). Wrong-guess/hint/success follow-ups are still live API calls,
masked by instant pre-recorded filler audio from `FillerLineBankSO` while they're in flight.

---

## 5. SpeechBubbleUI — World-Space Canvas

**File:** `Assets/Scripts/UI/SpeechBubbleUI.cs`

The bubble is a **World Space Canvas** auto-built entirely in code (no prefab).

### Key Inspector fields
| Field | Default | Notes |
|---|---|---|
| `bubbleWidth` | `0.55f` | World units wide |
| `bubbleHeight` | `0.30f` | World units tall |
| `panelColor` | Dark blue-black | Background fill |
| `cornerRadius` | `18f` | Pixels, fed to RoundedUI shader |
| `verticalOffset` | `0.1f` | Extra upward nudge of the panel |

### Auto-built hierarchy
```
SpeechBubble_<id>  [Canvas — WorldSpace, scale 1/200]
 └── BubblePanel   [Image + RoundedCorners, 110×60 canvas px]
       ├── SpeakerLabel   [TMP, 14pt bold, light-blue]
       ├── BodyText       [TMP, 13pt white, word-wrap]
       └── ControlsRow    [HorizontalLayoutGroup]
             ├── ReplayButton   [Button "🔊", 34×34 px]
             └── SpeedSlider    [Slider 0.5–2.0, 140×20 px]
             └── SpeedLabel     ["Speed", 10pt grey]
```

### ⚠️ Scale rule (important!)
The bubble **must NOT be parented to an NPC transform**.  
Reason: Unity WorldSpace canvas uses `localScale` to map canvas-pixels → world-units. If the NPC has `lossyScale ≠ (1,1,1)` (common on imported humanoid models in cm), the canvas inherits that scale and appears enormous.  
`FindObjectTask.SpawnBubble()` creates the bubble at world root — no `SetParent()`.

---

## 6. ARDialogueMode — Camera Transition

**File:** `Assets/Scripts/UI/ARDialogueMode.cs`  
Singleton (`ARDialogueMode.Instance`).

```
EnterDialogueMode(targetPos, targetRot, onReady):
  fade black → disable ARCameraBackground + TrackedPoseDriver
            → tween Camera.main to (targetPos, targetRot) over moveDuration
            → fade back in → onReady()

ExitDialogueMode(onDone):
  fade black → snap Camera.main back to _savedPose
            → re-enable ARCameraBackground + TrackedPoseDriver
            → fade back in → onDone()
```

Inspector fields: `fadeDuration` (0.35s), `moveDuration` (0.8s), `fadeColor` (black), `disableARBackground` (false for AR scene, true for pure-3D scene).

---

## 7. TaskMenuController — Button Grid

**File:** `Assets/Scripts/UI/TaskMenuController.cs`

6 task buttons in a 2-column GridLayoutGroup. Buttons are assigned in Inspector order: Find, Name, Story, Manipulate, Sort, Match.

- `Open()` → scale-in animation + show overlay
- `Close()` → scale-out + hide overlay, fires `OnMenuClosed`
- Button press → fires `OnTaskSelected(TaskType)` + calls `Close()`

`Lumier_MainController` subscribes to `OnTaskSelected` and routes to the correct sub-system.

---

## 8. Editor Tools

| Menu item | Script | Purpose |
|---|---|---|
| `Tools > Build Lumiere Task Menu` | `TaskMenuBuilder.cs` | Creates the full Canvas/LumiereMenuPanel/ButtonGrid in the active scene. Assign the resulting `LumiereMenuOverlay` to `Lumier_MainController.taskMenu`. |
| `Tools > Create Sample Tasks` | `SampleTaskCreator.cs` | Creates sample `TaskTemplateSO` assets for testing. |
| `Tools > Fix Scene Materials (URP)` | `FixSceneMaterials.cs` | Upgrades legacy Standard materials to URP Lit. |
| `Tools > Material to URP Upgrader` | `MaterialToURPUpgrader.cs` | Batch-upgrades material assets. |
| `Tools > Android Debug Setup` | `AndroidDebugSetup.cs` | Configures Build Settings for Android ADB debugging. |
| `Tools > Lumiere > Create Character Registry Asset` | `CharacterRegistryTools.cs` | Creates `Assets/ScriptableObjects/CharacterRegistry.asset` (a `CharacterProfileSO`), auto-populated with one entry per `CharacterAgent.characterID` found in the open scene. Fill in `displayName`/`bio` per entry, then assign the asset to `Lumier_MainController.findGameRegistry` and `FindObjectTask.characterRegistry`. |
| `Tools > Lumiere > Refresh Character Registry From Scene` | `CharacterRegistryTools.cs` | Adds any newly-found `characterID`s to the existing registry without touching existing entries. |
| `Tools > Lumiere > Create Filler Line Bank Asset` | `FillerLineBankTools.cs` | **Legacy** — superseded by Filler Phrase Bank below. Creates `Assets/ScriptableObjects/FillerLineBank.asset` (a `FillerLineBankSO`) pre-populated with predefined wrong-guess/hint filler texts, one fixed voice. Assign the asset to `FindObjectTask.fillerBank` only as a fallback if `fillerPhraseBank` is unassigned. |
| `Tools > Lumiere > Export Filler Texts To JSON` | `FillerLineBankTools.cs` | **Legacy**, see above. Writes `Assets/Scripts/OpenAI/Tools/filler_lines.json` for `generate_filler_audio.py`. |
| `Tools > Lumiere > Auto-Assign Filler Audio Clips` | `FillerLineBankTools.cs` | **Legacy**, see above. |
| `Tools > Lumiere > Create Filler Phrase Bank Asset` | `FillerPhraseBankTools.cs` | Creates `Assets/ScriptableObjects/FillerPhraseBank.asset` (a `FillerPhraseBankSO`), pre-populated with the 4-part stitched phrase texts for wrong-guess and hint fillers (no audio yet). Assign the asset to `FindObjectTask.fillerPhraseBank`. |
| `Tools > Lumiere > Export Filler Phrases To JSON` | `FillerPhraseBankTools.cs` | Writes `Assets/Scripts/OpenAI/Tools/filler_phrases.json` (phrase texts + the voice id list) for `generate_filler_phrase_audio.py`. |
| `Tools > Lumiere > Auto-Assign Filler Phrase Clips` | `FillerPhraseBankTools.cs` | After running `generate_filler_phrase_audio.py`, parses each generated filename (`<context>_<part>_<index>_<voiceId>.mp3`) and assigns it onto the matching phrase's per-voice `VoiceClip` list. |

### Filler audio generation pipeline (offline, Python)

**Current (per-character-voice) pipeline** —
`Assets/Scripts/OpenAI/Tools/generate_filler_phrase_audio.py` synthesizes ONE clip per phrase PER
VOICE via the OpenAI TTS API (reuses the same `OPENAI_KEY.txt` as `OpenAIBasics.cs`). Not part of
the Unity runtime — run manually whenever phrase texts change:

```
1. Unity:   Tools > Lumiere > Create Filler Phrase Bank Asset   (first time only)
2. Unity:   Tools > Lumiere > Export Filler Phrases To JSON
3. Shell:   pip install requests
            python Assets/Scripts/OpenAI/Tools/generate_filler_phrase_audio.py
            → writes Assets/Audio/FillerPhrases/wrong_part1_00_alloy.mp3, ...
4. Unity:   Tools > Lumiere > Auto-Assign Filler Phrase Clips
```

**Legacy (single-voice) pipeline** — `generate_filler_audio.py`, same shape as above but one fixed
voice and full pre-written sentences instead of stitched phrases; kept only as a fallback path.

---

## 9. Known Issues & Decisions

| Issue | Fix / Decision |
|---|---|
| SpeechBubbleUI appeared bigger than the screen | **Root cause:** bubble was parented to NPC with non-unit world scale. **Fix (May 2026):** `FindObjectTask.SpawnBubble()` no longer calls `SetParent()` — bubble lives at world root. Defaults also reduced to `0.55 × 0.30` world units. |
| NPC facing: camera always looks at the character's face | Uses vector from NPC to current Camera.main position (not `NPC.transform.forward`) to stay on the user's side. |
| ARDialogueMode approach | "Pin" approach (disable AR background + TrackedPoseDriver) was chosen over a full AR↔3D scene switch to avoid losing the AR anchor. |
| NPCFloatingIcon at character feet | Root pivot of imported humanoid models is often at mid-torso or feet. Fixed by reading `Animator.GetBoneTransform(HumanBodyBones.Head)` as primary position source. |
| NPCFloatingIcon wrong size (GLB) | `localScale = Vector3.one` was stripping GLB import scale factor (e.g. 0.01). Fixed: `modelScale` on root parent is the only size multiplier; import scale is preserved by keeping child localScale = (1,1,1). |
| NPCFloatingIcon rotation (corner pointing up) | GLB export bakes a rotation on the prefab root. Fixed by preserving `modelPrefab.transform.localRotation` and only adding `modelRotationOffset` on top. Billboard changed to Y-axis-only yaw so X rotation is always 0. |
| `UIManager.RotateEnv()` rotates the room but `floorFull`/`wall (N)` (under `Env > Visuals`) visually stay put | **Root cause:** those objects are marked **Static** in the Inspector (unlike the furniture around them that rotates fine) — Unity's static batching bakes their render geometry into a combined mesh in world space at scene load, so their `Transform.rotation` keeps updating correctly but the renderer ignores it. Parenting/prefab overrides were ruled out first (all correctly parented under `Env`). **Not yet fixed** — any geometry that must visually rotate at runtime needs Static unchecked, trading away the batching performance win for that piece. |
| `OpenAITTSManager` random `NullReferenceException` + persistent native-memory console spam during heavy TTS use | The OpenAI Unity SDK's obsolete `AudioEndpoint.CreateSpeechAsync()` wrapper unconditionally invokes a null internal callback (`CreateSpeechStreamAsync(request, null, ...)` → `partialClipCallback.Invoke(...)`), throwing inside an unawaited continuation and apparently leaking the `SpeechClip`'s native buffers. Fixed by calling the non-obsolete `GetSpeechAsync(request)` directly (no streaming callback) and disposing the returned `SpeechClip` ourselves after extracting `.AudioClip`/`.CachePath`. See `FindObjectSessionPool` (§16) — this surfaced there because pooling multiplies TTS call volume. |
| Large white glow/halo appearing to surround `SpeechBubbleUI`'s bubble | **Root cause:** not `SpeechBubbleUI` at all — `HUD_Selected_Objects` (the card display, formerly a child of the legacy `Chat_Container`) has its own `Image` component using a sprite named "Glow", sized 1200×220, anchored near top-center — it simply overlapped the bubble since both sat in the same screen region. `SpeechBubbleUI`'s `Custom/RoundedUI` shader/`RoundedCorners` were removed as a precaution before this was isolated; that was a reasonable simplification (the shader's SDF math is scale-invariant on inspection) but not the actual fix. The real fix was architectural — see §18 (bubble now stacks dynamically below `HUD_Selected_Objects` instead of occupying independent, potentially-overlapping screen space). |
| `SpeechBubbleUI` sizing via `CanvasScaler` reference-resolution scaling swung between "way too big" and "way too small" | Reference-resolution `ScaleWithScreenSize` scaling is only predictable when the reference aspect ratio is close to the runtime aspect ratio. Testing alternated between a portrait phone target and a small landscape Editor Game view, and different match-axis choices landed the computed scale factor at roughly 1.0 (no-op) or very small, depending on which axis was matched. **Fixed by abandoning reference-resolution scaling entirely** — `SpeechBubbleUI` now sizes its panels as direct percentages of the actual current `Screen.width`/`Screen.height` (`panelWidthFrac` etc., computed in `Awake()`), and `UIScaling.ConfigureScaler()` just forces plain `ConstantPixelSize` (scaleFactor 1) so those computed pixel values land on screen unmodified. |
| HUD vanished the instant the correct item was tapped, before the bubble's success line finished | `LateUpdate()`'s HUD self-heal was keyed off `_guessingActive`, which `HandleCorrectTap()` clears immediately via `StopGuessing()` — well before the success message finishes and `FinishSession()` actually runs. **Fixed:** added a separate `_hudShouldBeVisible` flag, true from `EnterGuessingPhase()` and false only once `FinishSession()` tears both down — HUD and bubble now disappear together. |
| `ARDialogueFader` (the black screen-fade overlay) stayed stuck fully opaque after a Find Object session ended | `ARDialogueMode.FadeOutThen()` faded to black, ran its callback (which calls `SceneTransitionManager.Instance.ReturnHome()`), and deliberately never faded back in — on the assumption the triggered scene load destroys it and a fresh, hidden one renders in its place. That assumption breaks whenever `SceneTransitionManager.Instance` is `null` (e.g. opening the Focus Scene directly rather than via the AR scene's `GoTo()` hand-off) — `ReturnHome()` silently no-ops, no scene load happens, and the fader stays opaque with `blocksRaycasts = true`, swallowing all input. **Fixed:** `FadeOutThen()` now unconditionally fades back in after its callback runs — harmless if a real scene load does happen (the fade-back-in coroutine is just destroyed with the old scene), but reliably lifts the cover when it doesn't. |
| NPC landed at a seemingly random spot instead of the assigned `npcStagingPoint` | `PauseNPC()` disabled `NPCWander`, but actual movement is driven by a separate `Controller.CharacterMover` component with its own `Update()` that keeps applying whatever axis/target `NPCWander` last gave it via `SetInput()` — disabling `NPCWander` only stops it from calling `SetInput()` again, it doesn't zero that cached input, so the "paused" NPC kept walking on residual momentum right past the position `Begin()` had just set. **Fixed:** `PauseNPC()`/`ResumeNPC()` now also zero and disable/re-enable `CharacterMover`, so a staged NPC genuinely can't move. |
| `GlowEffect.Activate()` did nothing — no crash, no visible glow | Three separate bugs, all hit hard by runtime `AddComponent<GlowEffect>()` (the reveal flow's approach — see §4 and the `GlowEffect.cs` row in §3.8): (1) `Activate()` called before `Start()` had run (deferred until the component's next update) threw a `NullReferenceException` on `glowMaterial.renderQueue` — silently killed before the glow coroutine ever started; (2) `_EmissionColor` was being set without ever enabling the shader's `_EMISSION` keyword, which does nothing visually on a material that's never had that toggled in its Inspector; (3) the renderer lookup used `GetComponent<Renderer>()` on exactly the GameObject the script lives on, and defaulted `glowMaterialIndex` to `1` (assuming a dedicated second "glow" material slot) — most item prefabs have the mesh (and its `Renderer`) on a *child* transform with only one material, so both silently found nothing. **Fixed:** material resolution extracted into an idempotent `EnsureMaterial()` called from both `Start()` and the top of `Activate()`; it now also enables `_EMISSION`, uses `GetComponentInChildren<Renderer>()`, and clamps the material index into whatever range the renderer actually has instead of requiring a slot that doesn't exist. |
| Filler phrase audio generation 400'd on OpenAI's "ballad" voice | `CharacterVoiceMap`/`FillerPhraseBankTools.VoiceIds` included the newer OpenAI voices (ash/ballad/coral/sage/verse), which the `tts-1`/`tts-1-hd` models `OpenAITTSManager` actually uses don't support. **Fixed:** both restricted to the 6 "classic" voices (alloy/echo/fable/onyx/nova/shimmer); some age/gender combinations now share a voice as a result (e.g. all Seniors → Fable). |
| Glow effectively invisible on `Watermelon_Fridge` specifically (code "worked", nothing visible) | `GlowEffect` only ever glowed a single material slot (`glowMaterialIndex`). Most items have one material, so this went unnoticed — but many low-poly props (Kenney's food-kit models in particular) are built from several flat-colored materials, one per region: `Watermelon_Fridge` has 7 (rind/stripes/flesh/seeds/stem/etc, see `watermelon.dae`'s `library_materials`). Glowing only whichever one resolved to the configured index lit up a sliver of the mesh at best. **Fixed:** `GlowEffect` now glows every material on the renderer (`glowMaterials` list) instead of one indexed slot; `glowMaterialIndex` removed. |
| Glow still invisible on `Meat_Sandwich_Fridge` after the above fix | Different shape of the same underlying problem: the watermelon fix assumed ONE renderer with several material slots, but `Meat_Sandwich_Fridge` (`sub.dae`) is 7 SEPARATE `<node>`s (bread, lettuce, meat, tomatoes x3), each its own child GameObject with its own `Renderer` — `GetComponentInChildren<Renderer>()` (singular) only ever found the first one. **Fixed:** switched to `GetComponentsInChildren<Renderer>()` (plural), looping every renderer's every material — covers both a single multi-material mesh and several separate pieces the same way. |
| "Fast" follow-up model (`gpt-5-nano`) was actually slower than the main model (`gpt-5-mini`) | Benchmarked with `Assets/Scripts/OpenAI/Tools/test_model_speed.py` (3 trials/model, real API calls, not part of the runtime): `gpt-5-mini` avg ~4.2-5.5s/call, `gpt-5-nano` avg ~8.9-9.1s/call, `gpt-5.6-luna` (the low-cost/high-volume tier of the newer gpt-5.6 family) avg ~2.3s — faster than the rest of gpt-5, but `gpt-4o-mini`/`gpt-4.1-nano` both still beat it at ~0.6-0.7s. The whole `gpt-5` family appears to carry high latency overhead regardless of size/generation tier (likely internal reasoning steps even on the cheapest variants). **Fixed:** `OpenAIBasics.FAST_MODEL` set to `gpt-4o-mini`. Re-run that script to re-evaluate if a new model becomes available. |
| **Not yet fixed**: choosing a difficulty on the pre-game gate doesn't affect the session about to start, only the *next* one | `FindObjectSessionPool` keeps 2 sessions pre-generated in the background, each baking in `maxStoryLines`/`vocabularyGuidance` from whatever `FindObjectDifficultyManager.Current` was **at generation time** — which happens well before the player ever opens the difficulty picker. Picking a difficulty in `FindObjectDifficultyUI` only affects sessions generated *after* that point (i.e. the replacement slot(s) the pool tops up with), not the one about to be consumed, which was already baked with the old/default setting. Flagged by the user 2026-10-14, explicitly deferred ("address later") — needs a fix along the lines of: re-generating/discarding the about-to-be-consumed session's story if the difficulty changed since it was generated, or deferring story generation until difficulty is actually known. |
| **Not yet fixed**: prepared (buffered) content ignores a voice setting changed after it was made | Stories and lines are generated ahead of time with the voice **engine** and **speech speed** that were selected *then*, so changing either later does not change what is already buffered. Flagged by the user 2026-12-14, explicitly deferred ("address later"). Status per buffer: **`WordNamingSessionPool`** saves engine + speed with each round and skips rounds that no longer match (they are made again) — done. **`FindObjectSessionPool`** only checks the engine when loading from disk; a session already in memory is played as made, and its speed is not checked at all — needs the same engine + speed check in `TryConsume()` (discard and re-generate on a mismatch, as for the difficulty row above). **`FillerVoiceCache`** clips are made at speed 1 and ignore the slider. **`TTSManager` line cache** is keyed by engine, voice and speed, so it is already correct. Also: moving the speed slider does not re-prepare lines already queued, so the next few lines are generated live (slower) until the cache refills. Likely one shared fix: a single "voice settings signature" (engine + speed) stored with every buffered item and compared when it is used.

---

## 10. Adding a New Task Type

1. Add the new enum value to `TaskType` in `TaskEnums.cs`.
2. Add a button (`Btn_<Name>`) to the `LumiereMenuPanel > ButtonGrid` (or re-run `Build Lumiere Task Menu`).
3. Assign the button in `TaskMenuController`'s Inspector and wire it in `WireButton()`.
4. Add a `case TaskType.<New>:` in `Lumier_MainController.HandleTaskSelected()`.
5. Create a new task script (follow `FindObjectTask.cs` as the pattern).
6. Update `TaskRandomizer.cs` if the new task should participate in random assignment.

---

## 11. TTS Integration

`TTSManager` (singleton, DontDestroyOnLoad) is the single entry point for all speech. It routes each line to the selected **speech engine** (`ISpeechEngine`):
- `kitten` — on device (`KittenTtsProvider`, sherpa-onnx, Kitten mini 0.8). Default.
- `openai` — online (`OpenAiSpeechEngine`, wraps `OpenAITTSManager`). Used as the fallback when the selected engine cannot speak a line.

Another model is added by implementing `ISpeechEngine` (name, voices, speak, synthesize, play, stop) and calling `TTSManager.RegisterEngine(...)`. The Settings panel Voice button cycles through registered engines (`AccessibilitySettings.VoiceEngine`).

- `TTSManager.Manager.Speak(text, voice, pitch)` — speaks now (a line prepared earlier by `Prefetch`/`Preload` plays instantly)
- `PreSynthesizeAsync(text, voice, save)` — generates without playing (used by the pools)
- `SetSpeechSpeed(float)` — clamps [0.25, 4.0]; applies to lines generated afterwards. `IsPlaying` is true while any engine is generating or playing.

**Voices per character** come from `VoiceCast` (via `CharacterVoiceMap.GetVoice`): each engine lists its voices with a gender and a deep-to-bright order; every character gets one fixed, distinct voice from that list by gender and age (people before animals). Pitch for animals is applied at playback. **Tools > Lumiere > Voice Check** (Play mode) lists and plays every character's voice.

**Preparing ahead:** `FindObjectSessionPool` and `WordNamingSessionPool` prepare stories and speech in the background and save them to disk; `FillerVoiceCache` makes the filler phrases for each on-device voice (saved to disk). Buffered content depends on the engine and speed it was made with — see the Known Issues row and `BACKLOG.md` V1.

The speed slider in `SpeechBubbleUI` (range 0.5–2.0) calls `SetSpeechSpeed()` via `onValueChanged`.

Pinned versions for the on-device voice: sherpa-onnx native **1.13.8**, Kitten mini 0.8, plugin com.ponyudev.sherpa-onnx 0.2.0. The earlier nano and Pocket models were removed 2026-12-14.

---

## 12. Project Conventions

- All major UI panels are **code-built at runtime** (no prefab required). Each UI class has a `BuildHierarchy()` / `BuildCanvas()` private method that creates its children.
- **Inspector serialization** is used for all tunable parameters; defaults are chosen to be sensible but should be adjusted per scene scale.
- NPC movement components (`NPCWander`, `NPCRouteWander`, `NPCPatrol`) share a `Pause()` / `Resume()` API.
- AR-specific code is conditionally compiled with `#if UNITY_AR_FOUNDATION` / `#if UNITY_INPUT_SYSTEM`.
- Dialogue data is held in `FindObjectDialogueData` ScriptableObjects. If none is assigned, a built-in fallback list is used.

---

## 13. LumiereSceneDirector — Scene Setup

**Files:**
- `Assets/Scripts/LumiereSceneDirector.cs` — MonoBehaviour
- `Assets/Scripts/SceneSetupConfigSO.cs` — ScriptableObject data
- Asset instance: `Assets/ScriptableObjects/` (create via `Assets › Create › Lumiere › Scene Setup Config`)

### Purpose
`LumiereSceneDirector` is the single entry point for preparing any scene at runtime. It reads `SceneSetupConfigSO` and applies the configuration on `Start()`. The same director and the same SO asset are placed in every scene (XR_Home, Farm, etc.) for a consistent architecture.

### Current behaviour (demo)
On `Start()`, the director iterates every `CharacterAgent` in the scene and independently rolls `Random.value <= iconShowChance` for each. NPCs that pass the roll call `ShowIcon(TaskType.Find)`; others call `HideIcon()`.

### SceneSetupConfigSO fields
| Field | Type | Default | Notes |
|---|---|---|---|
| `iconShowChance` | float [0–1] | `0.5` | Probability per NPC of showing a floating icon |

### Re-rolling during demo
Right-click `LumiereSceneDirector` in the Inspector → **Refresh Icons** to re-roll all NPCs without restarting Play mode.

### Future (API integration)
When API integration is ready, replace `RollNPCIcons()` with a method that reads server data. The `SceneSetupConfigSO` will grow to include prop placements, forced icon NPCs, event tags, and task assignments. The director API (`SetupScene()`) stays the same — callers don't need to change.

---

## 14. NPCFloatingIcon — Floating Icon Component

**File:** `Assets/Scripts/Tasks/NPCFloatingIcon.cs`

### Purpose
Renders a floating icon above an NPC's head. Controlled entirely by `CharacterAgent` — starts hidden and never shows itself.

### Setup
1. Add `NPCFloatingIcon` to the NPC GameObject (alongside `CharacterAgent`).
2. Assign a GLB prefab to **Model Prefab** (optional — text badge used if empty).
3. `CharacterAgent.ShowIcon()` / `HideIcon()` control visibility.
4. `LumiereSceneDirector` calls those methods during scene setup.

### Key Inspector fields
| Field | Default | Notes |
|---|---|---|
| `modelPrefab` | none | 3D prefab (e.g. `yellow_question_box.glb`). Overrides text badge. |
| `modelScale` | `0.25` | World-space size in meters. Live — changes take effect immediately in Play mode. |
| `modelRotationOffset` | `(0,0,0)` | Euler offset added on top of the GLB's baked-in rotation. |
| `iconType` | Random | Text badge type when no model prefab. |
| `verticalOffset` | `0.4` | World-units above the detected head position. |
| `bobEnabled` | true | Gentle up/down sine animation. |
| `startVisible` | false | Set true only for isolated testing. |

### Head position detection (priority order)
1. `Animator.GetBoneTransform(HumanBodyBones.Head).position.y + 0.15 m` — most accurate, immune to collider fit
2. Union of all `Renderer.bounds.max.y` — works for non-humanoid meshes
3. `Collider.bounds.max.y` — fallback
4. `transform.position.y + 1.8 m` — last resort

### Billboard behaviour
Rotates around Y only (`toCamera.y = 0` before `LookRotation`) — X rotation is always 0.

### ⚠️ Lifecycle rule (important!)
All initialization (`BuildModel`/`BuildCanvas`, `_iconRoot` hide) runs in **`Awake()`**, not `Start()`. This guarantees `_iconRoot` is ready before `LumiereSceneDirector.Start()` calls `ShowIcon()`. Similarly, `CharacterAgent` caches `_floatingIcon` in `Awake()`. Do not move these back to `Start()` — the scene director will silently fail.

---

## 15. Find Object — Runtime Setup & Troubleshooting

### 15.1 Required scene setup

`FindObjectTask` is a MonoBehaviour, but the class file alone does **not** place it in the scene. Before the Find Object task can run, add a `FindObjectTask` component to an active GameObject in the **Farm** scene (e.g. an empty "TaskManager" object, or the same object that carries `LumiereSceneDirector`). Then assign these assets in the Inspector:

| Field | Asset to assign |
|---|---|
| `characterRegistry` | `Assets/ScriptableObjects/CharacterRegistry.asset` |
| `fillerBank` | `Assets/ScriptableObjects/FillerLineBank.asset` |
| `findGameRegistry` (on `Lumier_MainController` in XR_Home) | same `CharacterRegistry.asset` |
| `npcStagingPoint` *(optional)* | An empty `Transform` placed anywhere in the scene that won't block the player's view. The randomly-chosen NPC is moved there (position + rotation) for the duration of the session and moved back when it ends. Leave unassigned to keep the NPC wherever it already was. |
| `hudSelectedObjectsRef` *(optional but recommended)* | Drag the scene's `HUD_Selected_Objects` GameObject here directly — guarantees it starts hidden with zero visible flash (resolved before any `Awake()` runs). Falls back to `GameObject.Find()` if left empty, which can flash briefly. |
| `lumiereButtonRef` *(optional)* | Drag the scene's "Lumiere_Button" here. Hidden for the duration of a session, restored when it ends. Falls back to `GameObject.Find("Lumiere_Button")` if left empty. |

If these fields are not visible in the Inspector, the component is either:
- not present on a scene object, or
- present on a prefab asset rather than a scene instance (open the Farm scene and add it there).

### 15.2 Creating the required ScriptableObject assets

Use the editor tools under `Tools > Lumiere`:

1. `Create Character Registry Asset` — creates `Assets/ScriptableObjects/CharacterRegistry.asset`. Fill in `displayName` and `bio` for each entry; `lastUpdate` is written at runtime by the AI.
2. `Create Filler Line Bank Asset` — creates `Assets/ScriptableObjects/FillerLineBank.asset` with predefined texts.
3. `Export Filler Texts To JSON` → run `python Assets/Scripts/OpenAI/Tools/generate_filler_audio.py` → `Auto-Assign Filler Audio Clips`.

### 15.3 "No voice when I select Find Object" checklist

If the game runs but no audio plays after selecting Find Object, check in this order:

1. **Console logs** — look for `[FindObjectTask] Story received …` (or similar).  
   - If it is **absent**, the OpenAI call never returned or `Begin()` never ran. Check API key, internet, and that Farm scene loaded with a pending task.
2. **TTSManager presence** — ensure a GameObject in the Farm scene has the `TTSManager` singleton and it survived the scene load (`DontDestroyOnLoad`). Verify `TTSManager.Manager` is not null.
3. **SpeechBubbleUI reached `Show()`** — add a `Debug.Log` inside `SpeechBubbleUI.Show()` to confirm the bubble is trying to speak.
4. **Audio provider** — check which provider is active (`OpenAITTSManager` on device, `tts_pc` in editor). Make sure its volume/source is not muted and `SetSpeed()` did not push playback rate to an invalid value.
5. **Device volume** — on Android, media volume may be down; the app does not currently override it.

### 15.4 Planned "return to XR_Home with small bubble" UX

This is a **future iteration**, not yet implemented. §4 now implements a lighter-weight version of
step 1 — the "Look Around" button exits the NPC close-up camera framing back to a normal view of
the *current* scene before guessing starts — but staying in that scene, not returning to `XR_Home`.
The full intended flow is still:

1. After the AI story finishes, instead of just un-framing the camera in place, the app returns to `XR_Home` entirely.
2. A small, persistent speech bubble remains on screen (anchored to the chosen NPC or a fixed screen position) showing the current line and a tap-to-advance area.
3. The player taps objects in the AR scene; since tap detection is now the ubiquitous `Interactive.OnAnyInteractiveClicked` event (§3.6), no new ray-source plumbing is needed here — an AR/XR ray interactor just needs to be whatever raycasts and calls `Interactive.OnClick()` in that scene, the same contract `CursorHandler` already fulfills for mouse/touch.
4. Wrong/correct tap handling and hint button behave the same as the current flow, but the visual framing stays in AR.

---

## 16. FindObjectSessionPool — Background Session Prep

**File:** `Assets/Scripts/Tasks/FindObjectSessionPool.cs`

### Purpose
Removes the wait between tapping "Find Object" and hearing the story. Instead of picking an
item and calling OpenAI only after the user taps (as in earlier iterations), the pool keeps
**2 fully-prepared sessions** ready at all times — item, character, AI-generated story split
into lines, and a **pre-synthesized TTS `AudioClip` for every line**. `FindObjectTask.Begin()`
just consumes one and plays it back; no network/TTS wait on the golden path.

### Pipeline
```
Lumier_MainController.Start()
  → FindObjectSessionPool.Initialize(registry)
      1st call this run: scan Application.persistentDataPath/FindObjectSessionPool/ for
                          previously-saved sessions, load whatever's valid (near-instant,
                          no network) — then top up any shortfall.
      later calls:        just top up.

TopUp(): while pool size < 2, fire GenerateAsync() for each missing slot IN PARALLEL.

GenerateAsync(session):
  pick item + character → BuildInitialMessages() (no live scene description — not available
  yet, item location/neighbor data is enough) → SendAsync() → split into lines
  → synthesize + cache an AudioClip per line (TTSManager.PreSynthesizeAsync, no playback)
  → session.State = Ready → persist session to disk.
```

`FindObjectTask.Begin()` calls `FindObjectSessionPool.TryConsume()` first (instant if a session
is `Ready`). Consuming immediately triggers a `TopUp()`, so a replacement starts generating
right away — there are always up to 2 sessions in the pipe. If nothing is ready yet (only
realistically possible seconds after a cold app start, before disk-load/generation finishes),
`Begin()` awaits `ConsumeWhenReadyAsync()` (20 s timeout) concurrently with the camera tween —
same latency-hiding pattern used everywhere else in this flow — falling back to the built-in
placeholder lines only if that also times out.

### Disk persistence
Each completed session is written to
`Application.persistentDataPath/FindObjectSessionPool/<guid>/`:
- `session.json` — `schemaVersion`, item key, character id, the running `_conversation`
  (role+content pairs, so wrong-guess/hint follow-ups still have full context after a session is
  loaded from disk), and per-line text.
- `line_0.mp3`, `line_1.mp3`, … — the actual synthesized audio, copied from the OpenAI TTS
  response's cache file.

**`schemaVersion`** (`FindObjectSessionPool.CurrentSchemaVersion`): bump it whenever a change
affects what a saved session's audio/content should look like (e.g. the per-character voice
mapping, §17.2 item 2). A session loaded with a mismatched version is treated the same as a
corrupt one — discarded and regenerated — rather than silently replayed with stale content. Caught
one real case already: after adding voice selection, the two sessions already on disk kept getting
replayed with the old default voice for 2 full play-throughs before the mismatch would have
otherwise surfaced.

On load, `KitchenFindGame.GetItemByKey()` reconstructs the item from its key and
`CharacterProfileSO.GetProfile()` re-resolves the character from the *current* registry (so
bio edits take effect even for a saved session). A session is deleted from disk the moment it's
consumed; a corrupt/incomplete folder (missing files, stale item key) is deleted on load and
silently skipped.

**Why this matters day-to-day:** repeated Play-mode test runs (or app relaunches) usually start
with a full pool already on disk from the previous run — no OpenAI/TTS wait at all during
testing, only when the pool is actually empty (fresh clone, or both slots were just consumed
back-to-back).

### UI indicator
`FindObjectPoolIndicatorUI.cs` (`Assets/Scripts/UI/`) — small corner label subscribed to
`FindObjectSessionPool.OnPoolChanged`, showing "Preparing stories… X/2 ready" while the pool
is short; hides once both slots are `Ready`. Auto-added by `Lumier_MainController.Awake()`.

### Explicitly out of scope (for now)
- **Persistence across app closes on a server** — sessions are prepared locally on each run;
  no backend pre-generation yet.
- **Real-time AI-generated explanations** (a live "explain more" follow-up during guessing) —
  not implemented. Wrong-guess/hint/success follow-ups remain live API calls as before, masked
  by the existing pre-recorded `FillerLineBankSO` fillers while in flight.

---

## 17. Planned Future Work (Discussed, Not Yet Implemented)

Captured here so the design intent isn't lost between sessions.

### 17.1 Ad hoc per-item interactions (vibration, glow, etc.)
`Interactive.OnAnyInteractiveClicked` (§3.6) was specifically designed to make this cheap to add
later: it's a ubiquitous static event firing for every click on any `Interactive` object, in every
scene, regardless of whether any task is active. A future system can subscribe to it directly and
trigger per-object reactions (e.g. vibration on tap) without touching `Interactive.cs`,
`CursorHandler.cs`, or any task script again. Design specifics (which objects react, what the
reaction looks like) were deferred — "will talk about it later."

One specific case of this — **glow** — is now implemented, but only for the Find Object reveal
flow (§4): `FindObjectTask.OnHintRequested()` runtime-`AddComponent`s a `GlowEffect` onto whichever
item is the current session's target (not a click-driven reaction, and not generalized to other
items/tasks yet). See the `GlowEffect.cs` row in §3.8 and the Known Issues entry in §9 for the bugs
that had to be fixed before it actually worked.

### 17.2 Character identity → voice, prompt revision, difficulty, continuous play, demo/accessibility settings
Seven-item roadmap agreed 2026-10-07, built one at a time:

1. **✅ Character metadata (2026-10-07)** — `CharacterProfile` gained `ageRange`/`gender`/
   `creatureType`+`creatureDetail` (§3.3), fed into the AI prompt as a short identity descriptor
   (`KitchenFindGame.DescribeCharacterIdentity()`). `CharacterRegistryTools` auto-guesses
   `creatureType` from the Animator state-manager component present on each NPC.
2. **✅ Voice selection (2026-10-07)** — `CharacterVoiceMap.cs` (`Assets/Scripts/OpenAI/`) maps
   `ageRange`+`gender` → an OpenAI `Voice` (baked into the audio at synthesis time) and
   `creatureType` → a pitch multiplier (applied at playback via `AudioSource.pitch`, not baked in
   — Unity's simple AudioSource couples pitch with playback speed as a side effect, an accepted
   tradeoff rather than a real pitch-shift DSP effect). `OpenAITTSManager`/`TTSManager` gained
   optional `voiceOverride`/`pitch` parameters on `Speak()`/`SynthesizeAsync()`/`PlayClip()`
   (all backward compatible — existing single-argument call sites like `Finding_Items.cs` are
   unaffected). `FindObjectSessionPool.GenerateAsync()` passes the session's voice into
   `PreSynthesizeAsync()` so the pooled story audio already sounds like the character.
   `SpeechBubbleUI.SetVoice(voice, pitch)` — called once by `FindObjectTask` right after
   `SpawnBubble()`, from `CharacterVoiceMap` via `CurrentProfile` — carries both through every
   `Speak()`/`PlayClip()` call the bubble makes for the rest of the session (live follow-ups,
   fillers), not just the initial pooled story, so the voice stays consistent throughout.
3. **✅ Difficulty levels (2026-10-08)** — `FindObjectDifficultyManager.cs` (`Assets/Scripts/Tasks/`):
   a plain static singleton (not a ScriptableObject asset — the point is a presenter changing it
   live during a demo, not authoring it once at design time), holding `Current`
   (`FindObjectDifficulty`: Easy/Medium/Hard) + `OnDifficultyChanged` event, and a per-level
   `FindObjectDifficultySettings` table (`wrongAttemptsForHint`, `maxStoryLines`,
   `vocabularyGuidance`). Not persisted across app restarts — always starts at Medium.
   `FindObjectTask`'s old fixed `wrongAttemptsForHint` Inspector field is gone, replaced by
   `FindObjectDifficultyManager.CurrentSettings.wrongAttemptsForHint` read live at the point of
   use. `maxStoryLines`/`vocabularyGuidance` exist but aren't consumed yet — that's item 4.
4. **✅ Prompt revision (2026-10-14)** — `KitchenFindGame.BuildInitialMessages()` now explicitly
   requires FIRST PERSON narration ("I need...", never "{charName} needs..." or the character's own
   name) — applied to all five prompts (initial story, wrong-guess, hint/glow-reveal, full-reveal,
   success), since each is a separate turn the model could otherwise drift out of character on.
   Also now difficulty-aware: `maxStoryLines`/`vocabularyGuidance` (item 3) are read from
   `FindObjectDifficultyManager.CurrentSettings` and folded into the instructions, and the
   surrounding wording was tightened down generally (less verbose instruction-following overhead).
5. **✅ Continuous play (2026-10-29)** — after a correct guess and its success line,
   `DialogueNavigationUI.ShowPlayAgainChoice()` shows "Find another" / "I'm done" (events
   `OnPlayAgain` / `OnDone`). `FindObjectTask.FinishSession(bool playAgain = false)`: with `true`
   it runs the normal teardown but skips `ReturnHome()` and keeps the Lumiere button hidden, then
   `BeginNextRoundAfterFade()` calls `Begin()` after the fade-back-in, consuming the next pooled
   session. Difficulty carries over between rounds. Not yet device-tested.
6. **✅ Demo/config panel for Find Object (2026-10-08, re-gated 2026-10-08)** —
   `FindObjectDifficultyUI.cs` (`Assets/Scripts/UI/`): Easy/Medium/Hard picker plus a live readout
   of what that level actually changes (wrong-taps-before-hint, target story length, vocabulary
   guidance) — shown in plain sight, not buried in the Inspector, since the point is a presenter
   demonstrating it live. Writes to `FindObjectDifficultyManager` (item 3) via a
   `OnDifficultyChosen` event the caller decides what to do with.
   **Acts as a pre-game gate, not an in-session panel**: owned by `Lumier_MainController` (not
   `FindObjectTask`), opened in the Main Scene right after "Find" is picked from the task menu —
   `HandleTaskSelected(TaskType.Find)` no longer starts the game immediately; it opens the panel
   and defers the actual scene transition (`StartFindObjectGame()`, the logic that case used to
   run inline) to `OnDifficultyChosen`. Closing the panel without picking a level just cancels, like
   closing any other menu. (An earlier version of this wired the panel to the Lumiere button
   instead, opened mid-session — reverted; the Lumiere button is back to its original
   hide-during-a-session behavior, §9.)
7. **✅ General accessibility settings (2026-10-08)** — `AccessibilitySettings.cs`: static,
   PlayerPrefs-persisted (unlike item 3's difficulty, which deliberately resets every launch) font
   size / text color / panel background color, with an `OnChanged` event.
   `AccessibilitySettingsUI.cs`: swatch-based picker (not a full HSV picker — deliberately simple)
   + a font-size stepper, opened by rebinding the scene's existing gear-icon Settings button
   (previously wired to `UIManager.BackToMenu()`) — auto-added by `Lumier_MainController.Awake()`,
   which also exposes a `settingsButton` field so the button reference can be assigned normally in
   the Inspector despite the component itself only existing once auto-added at runtime (passed
   through via `SettingsButtonOverride`, consumed in `Start()` so it's available whichever order
   `Awake()`s run in). `SpeechBubbleUI.ApplyAccessibilitySettings()` applies all three to its body/
   helper text and both panel backgrounds at build time, and live via the `OnChanged` event while
   a bubble is on screen (subscribed in `OnEnable`/unsubscribed in `OnDisable`).

**New Inspector fields from this step** — `Lumier_MainController.settingsButton`: drag the existing
gear-icon Settings button here.

#### Follow-on: filler speech overhaul + fast-model follow-ups (2026-10-14)
Not part of the original 7 items, but fell directly out of testing them:
- **`FillerPhraseBankSO.cs`** (`Assets/Scripts/Tasks/`) supersedes `FillerLineBankSO` for Find
  Object's wrong-guess/hint fillers (that class/its field on `FindObjectTask` are left in place,
  now just a legacy fallback if `fillerPhraseBank` is unassigned). Instead of one flat bank of
  pre-written full sentences in one fixed voice, a `FillerPhraseSet` holds 4 short phrase pools
  (acknowledgment / reaction / status / transition — e.g. "Hmmmm" / "nice try" / "we're not far" /
  "let's try again") stitched together at playback into one longer line, with **one pre-recorded
  clip per phrase per character voice** (`VoiceClip`, keyed by `OpenAI.Voice.Id`) so every
  character's fillers actually sound like them, not one fixed narrator.
- **`SpeechBubbleUI.ShowHelperStitchedFiller(List<FillerPhrase>)`** plays the 4 clips back-to-back
  via a coroutine (`PlayStitchedFillerRoutine`), using whichever clip matches the bubble's own
  `_voice.Id` (falls back to any available clip for that phrase rather than silence). Once all 4
  finish, a "Thinking…" indicator (`ThinkingIndicatorRoutine`, a small animated label in the
  corner of the helper panel) takes over until the real API response arrives and calls
  `ShowHelper()`/`HideHelper()` (both now call `StopFillerAndThinking()` first) — directly fixes
  the old problem: a short single-sentence filler finishing well before the real response, leaving
  a silent, unindicated dead gap that looked broken.
- **Generation pipeline** mirrors the old one but fans out per voice:
  `Tools > Lumiere > Create Filler Phrase Bank Asset` → `Export Filler Phrases To JSON`
  (`filler_phrases.json`) → `generate_filler_phrase_audio.py` (loops every phrase × every voice in
  `FillerPhraseBankTools.VoiceIds`, matching `CharacterVoiceMap`'s voice set) → `Auto-Assign Filler
  Phrase Clips` (parses `<context>_<part>_<index>_<voiceId>.mp3` filenames back onto the bank).
- **Fast model for follow-ups**: `OpenAIBasics.FAST_MODEL` (`"gpt-4o-mini"`, see §9's benchmark
  entry for why not `gpt-5-nano`) is now used for every `RunFollowupAsync()` call (wrong-guess/
  hint/success/reveal — all low-stakes, latency-sensitive) via
  `KitchenFindGame.SendAsync(conversation, useFastModel: true)`; the main story turn (which
  sets up the whole session) still goes through the better/slower `GPT_5_MINI`. Both
  `ContinueChatAsync()`/`SendAsync()` gained an optional model parameter, defaulting to the
  original (unchanged) behavior for any other caller.

#### Follow-on: guessing-phase polish (2026-10-29)
- **Tap guard**: `FindObjectTask._processingTap` is set when a tap/hint click is accepted and
  cleared via `onComplete` on every `RunFollowupAsync()` call; `OnItemTapped()` ignores taps while
  it's set, so rapid re-tapping can't stack overlapping fillers/replies. Gating is central (the
  `Interactive.OnAnyInteractiveClicked` funnel), not by disabling colliders/raycasts. Reset in
  `Begin()`/`FinishSession()` too.
- **Helper panel hidden on a correct tap**: `HandleCorrectTap()` calls `_bubble.HideHelper()`.
- **No double filler**: the wrong-guess and glow-reveal prompts tell the model a spoken reaction
  already played, so replies skip their own opener.

### 17.3 Character face picture-in-picture during guessing — ✅ Implemented (2026-10-02, repositioned 2026-10-05)
`FindObjectTask.SetupFacePiP()`/`PositionFacePiPCamera()`/`TeardownFacePiP()` own a second `Camera`
("FacePiPCamera") that frames the NPC's head (`Animator.GetBoneTransform(HumanBodyBones.Head)`,
aimed slightly above it since the bone sits near the neck/jaw; falls back to NPC bounds center),
rendering continuously to a `RenderTexture`. **Display is hosted by `SpeechBubbleUI`**
(`ShowFacePiP(RenderTexture)`/`HideFacePiP()`), not a separate canvas — the PiP's `RawImage` is a
child positioned immediately left of `BubblePanel` via ordinary RectTransform anchoring, so it's
governed by the same coordinate space/scale factor as the bubble automatically rather than trying
to coordinate two independent Screen Space Overlay canvases. Active for the whole guessing phase
(`EnterGuessingPhase()` → `FinishSession()`). Renders the same live `CharacterAgent` GameObject the
bubble is speaking for, so `SetTalking()`'s existing "IsTalking" animator toggle (already active
throughout guessing, including during wrong-guess follow-ups) shows up here automatically — no
extra reaction-triggering plumbing was needed beyond the camera itself.

### 17.4 HUD card redesign — beyond 3 objects / carousel
Current `CardHandler` design: one dedicated `Camera` + one dedicated Unity `Layer` per slot
(`camTr1/2/3` → `"Card UI 1/2/3"`). This hard-caps at Unity's 32-layer budget (many already spoken
for) and wastes render cost on cameras for off-screen slots. Recommended redesign when more than
the current single slot (or the legacy 3) is needed:
- **One** shared preview `Camera` + **one** shared "Card Preview" `Layer`, regardless of object count.
- A small pool of per-slot `RenderTexture`s (allocated only for slots currently on/near screen,
  recycled as a carousel scrolls), each displayed via a `RawImage`.
- To fill a slot: position/instantiate the clone in front of the shared camera, call
  `Camera.Render()` once into that slot's `RenderTexture` — no continuous per-slot rendering needed
  unless that slot's content changes.
- The carousel itself should be a normal Unity UI `ScrollRect`/`HorizontalLayoutGroup` with a
  snap script (reusing the ◀ ▶ paging pattern already used in `DialogueNavigationUI`), not a
  hand-animated 3D world-space shelf — much easier to get smooth swipe/snap/fade behavior, and
  fully decoupled from how many objects exist.

---

## 18. DialogueStack — Shared HUD + Bubble Layout

**File:** `Assets/Scripts/Tasks/FindObjectTask.cs` — `EnsureDialogueStackParent()`

### Purpose
Makes the speech bubble and `HUD_Selected_Objects` (the card display) behave as one coordinated
unit — HUD on top, bubble stacked directly below it — instead of two independently-positioned UI
elements that had to be manually kept from overlapping. Built at runtime; not dependent on any
hand-authored scene container (the previous `Chat_Container` setup was legacy and has been removed
from the scene).

### How it works
On first use each scene load, `EnsureDialogueStackParent()`:
1. Finds `HUD_Selected_Objects` via `GameObject.Find` (same lookup `Lumier_MainController` already
   uses — unaffected by re-parenting, since it's a global name search, not path-based).
2. Creates a fresh `"DialogueStack"` GameObject as a child of whatever `Canvas` already hosts
   `HUD_Selected_Objects`, with a `VerticalLayoutGroup` (spacing 20, `Upper Center` alignment,
   `Control Child Size`/`Force Expand` both off — children keep their own authored sizes).
3. Re-parents `HUD_Selected_Objects` into it as the first child.
4. `FindObjectTask.SpawnBubble()` adds the speech bubble as the next sibling.

Because Unity's layout groups **skip inactive children** when computing stack position, and
`HUD_Selected_Objects`'s active state is already managed by existing Card code (shown once an item
is tapped, e.g. via `put_single_object_in_card`), the two now appear together dynamically with no
manual position coordination: bubble alone at the top while HUD is empty/inactive, HUD-then-bubble
once HUD is populated and shown.

### SpeechBubbleUI's role in this
`SpeechBubbleUI` no longer unconditionally owns a `Canvas` (`[RequireComponent(typeof(Canvas))]`
was removed). In `Awake()`, it checks `GetComponentInParent<Canvas>()`: if parented inside an
existing Canvas (i.e. under `DialogueStack`), it reuses that ancestor Canvas — a nested Canvas of
its own would ignore the parent's layout and just re-cover the full screen, breaking the stacking
above. Only when spawned standalone (no ancestor Canvas found — the fallback for scenes without
`HUD_Selected_Objects`) does it create its own Screen Space Overlay Canvas, exactly as before.
`SpawnBubble()` must `SetParent()` the bubble's GameObject **before** `AddComponent<SpeechBubbleUI>()`,
since `Awake()` fires synchronously on `AddComponent` and needs the parent already set to detect
the ancestor Canvas correctly.

### Fallback
If `HUD_Selected_Objects` isn't found in a given scene, `EnsureDialogueStackParent()` returns
`null` and `SpawnBubble()` falls back to the original standalone-Canvas bubble behavior — this
doesn't hard-break scenes without that hierarchy.
