# Legacy Audit (step 0C.4)

> Generated 2026-12-17 from `Assets/Scripts` of the prototype (tag `prototype-final`). Every script appears once. Verdicts follow `ARCHITECTURE.md` §1: the new code never references these scripts; they move to `Assets/_Legacy/` and are deleted as the new modules replace them.

## Summary

| Verdict | Scripts | Meaning |
|---|---|---|
| Replace | 61 | Rewritten in the named module; the old script is reference only |
| Port design | 8 | The design carries over (interfaces, lessons); the code is rewritten |
| Migrate data | 5 | The data or texts move into content assets |
| Reference | 24 | Kept as a reference for behaviour or feel; rewritten later |
| Keep in _Legacy/Editor | 19 | Editor tools kept while the old art is used |
| Drop | 17 | Not needed in the new build |
| **Total** | **134** | 20,871 lines |

## Every script

| Script | Lines | What it does (from its comments) | Verdict | Goes to | Kept |
|---|---|---|---|---|---|
| `AR/ARSceneAnchorController.cs` | 78 | Placed on the AR content root GameObject in the XR_Home scene. On scene load: • If SceneTransitionManager has a saved anchor pose from this session, t… | Reference | Views (AR rig, phase 5) | Plane selection and placement experience |
| `Card/CardHandler.cs` | 332 | Immediately destroys a slot's cloned preview and disables its dedicated camera — synchronous, unlike ResetImage (a coroutine with a 1-second delay bef… | Replace | Presenters (object card) | HUD card idea |
| `Card/RotateToCamera.cs` | 41 | using UnityEngine.XR.ARFoundation; | Replace | Presenters (object card) | HUD card idea |
| `City/Car.cs` | 76 | class Car | Reference | Scenarios (Home, City) content | Scene behaviours as reference; art is reused |
| `Cursor/CursorHandler.cs` | 139 | True when the pointer (mouse or, on touch devices, the active finger) is over a uGUI element. | Replace | Interaction + Answer Input | Interactive object metadata (name, category, colour, description) → entity profiles |
| `Cursor/IClickable.cs` | 5 | this method will use to understand what should happen when we click on this object | Replace | Interaction + Answer Input | Interactive object metadata (name, category, colour, description) → entity profiles |
| `Data/DataHandler.cs` | 59 | this class written to handle transferring data through api and currently have no use | Migrate data | Content | Data values |
| `Debug/CatAnimTest.cs` | 82 | DROP THIS on the cat's root GameObject. It finds the Animator anywhere in the hierarchy, then cycles through the cat animation clips one by one so you… | Drop | — | — |
| `DelayUtility.cs` | 25 | Wait for the specified duration. | Drop | — | Small helpers |
| `DynamicBackgroundHeight.cs` | 46 | Check if the necessary components are assigned | Drop | — | Small helpers |
| `Editor/AdultAnimatorControllerBuilder.cs` | 111 | Creates an Animator Controller for Pumped-type characters (e.g. character 280 / Alex) wired to the Pumped animation clips and driven by CharacterMover… | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Editor/AndroidDebugSetup.cs` | 37 | Enable development build | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Editor/BoneRetargeter.cs` | 259 | Retargets all SkinnedMeshRenderers on a modular character so they share the skeleton of one "master" SkinnedMeshRenderer. Usage: 1. Select the ROOT Ga… | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Editor/CatAnimatorControllerBuilder.cs` | 110 | Creates a Cat_Movement Animator Controller wired to the Cat_01 animation clips. Run via: Tools > Create Cat Animator Controller | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Editor/CharacterAnimationDiagnostic.cs` | 175 | Diagnostic tool for investigating character animation setup. Select a character root in the Hierarchy, then run Tools → Diagnose Character Animation. … | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Editor/CharacterRegistryTools.cs` | 111 | Creates and maintains the unified CharacterProfileSO registry asset. Run via: Tools > Lumiere > Create Character Registry Asset The asset cannot be sa… | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Editor/CharacterRootSetupTool.cs` | 223 | Senior characters use BodyAnimator mode (same as Pumped) - NOT SyncedChildren. | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Editor/FillerLineBankTools.cs` | 169 | Creates and maintains the FillerLineBankSO asset used by FindObjectTask for instant wrong-tap/hint reactions. Workflow: 1. Tools > Lumiere > Create Fi… | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Editor/FillerPhraseBankTools.cs` | 188 | Creates and maintains the FillerPhraseBankSO asset — the stitched, per-character- voice filler system that superseded FillerLineBankSO. Workflow: 1. T… | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Editor/FixSceneMaterials.cs` | 458 | Tool to update materials on GameObjects in the scene that are using old/missing materials | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Editor/InteractiveDataMigrator.cs` | 170 | Reads the legacy serialized 'data' array on every Interactive in the scene, creates an InteractiveDataSO asset for each unique identity, and assigns i… | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Editor/MaterialToURPUpgrader.cs` | 509 | Editor utility to upgrade materials from Built-in Render Pipeline to URP | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Editor/SampleTaskCreator.cs` | 78 | Generates a ready-to-use placeholder TaskTemplateSO for testing. Tools > Create Sample Task Template | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Editor/SeniorAnimatorControllerBuilder.cs` | 108 | Creates an Animator Controller for Senior-type characters wired to the Senior clips and driven by CharacterMover's parameters: Hor (float) Vert (float… | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Editor/SkeletonFlattener.cs` | 315 | Moves the master skeleton (rootBone) from a modular character child directly under the character ROOT so that a single Animator on the ROOT with Basic… | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Editor/SpeechBubbleBuilder.cs` | 266 | Creates a fully wired SpeechBubble Screen-Space Overlay Canvas in the active scene. Run via: Tools > Create Speech Bubble Prefab Workflow: 1. Run the … | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Editor/TaskMenuBuilder.cs` | 313 | Generates the full Lumiere Task Menu UI hierarchy inside an existing Canvas. Run via: Tools > Build Lumiere Task Menu What it creates: Canvas (existin… | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Editor/TtsBenchmarkBuild.cs` | 61 | Experiment: builds a separate Android app that starts in the TTS benchmark scene and can switch to XR_Home. Uses its own package id, so it installs ne… | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Editor/VoiceCheck.cs` | 61 | Tools > Lumiere > Voice Check (in Play mode): lists which voice every character gets on every speech engine, then has each character say a sample line… | Keep in _Legacy/Editor | tools until replaced | Material upgraders and builders while old art is used |
| `Experiments/LocalTtsBenchmark.cs` | 336 | Experiment: times offline (sherpa-onnx) TTS models on typical game lines, in the editor or on a phone. Lists the profiles imported under Project Setti… | Drop | — | Benchmark results kept in docs (BACKLOG V8, ARCHITECTURE §1) |
| `Extensions/FloatExtensions.cs` | 12 | class FloatExtensions | Drop | — | Rewrite small helpers when needed |
| `Extensions/Vector3Extensions.cs` | 9 | class Vector3Extensions | Drop | — | Rewrite small helpers when needed |
| `House/Interactive_Anim.cs` | 47 | class Interactive_Anim | Reference | Scenarios (Home, City) content | Scene behaviours as reference; art is reused |
| `House/KitchenItems.cs` | 137 | Static dictionary to store kitchen items | Reference | Scenarios (Home, City) content | Scene behaviours as reference; art is reused |
| `House/PlayParticle.cs` | 23 | class PlayParticle | Reference | Scenarios (Home, City) content | Scene behaviours as reference; art is reused |
| `House/RotatePivot.cs` | 65 | class RotatePivot | Reference | Scenarios (Home, City) content | Scene behaviours as reference; art is reused |
| `House/Simple_Interaction.cs` | 80 | [SerializeField] private GameObject object1, object2; | Reference | Scenarios (Home, City) content | Scene behaviours as reference; art is reused |
| `House/Stove.cs` | 66 | class Stove | Reference | Scenarios (Home, City) content | Scene behaviours as reference; art is reused |
| `House/SwitchGameObject.cs` | 39 | class SwitchGameObject | Reference | Scenarios (Home, City) content | Scene behaviours as reference; art is reused |
| `Human and Animals/AnimalStateManager.cs` | 214 | class AnimalStateManager | Reference | World (character animation) | Animation set-up |
| `Human and Animals/CatCharacter.cs` | 48 | Initialize waypoints (you can set these in the Inspector) | Reference | World (character animation) | Animation set-up |
| `Human and Animals/CatController.cs` | 59 | Check if there are waypoints to follow | Reference | World (character animation) | Animation set-up |
| `Human and Animals/CatStateManager.cs` | 217 | animator.Play("walk", 0, 0.5f); | Reference | World (character animation) | Animation set-up |
| `Human and Animals/HumanStateManager.cs` | 214 | class HumanStateManager | Reference | World (character animation) | Animation set-up |
| `Human and Animals/Points.cs` | 46 | class Points | Reference | World (character animation) | Animation set-up |
| `Interaction/CommandsCenter.cs` | 213 | [SerializeField] private string[] test; | Replace | Interaction + Answer Input | Interactive object metadata (name, category, colour, description) → entity profiles |
| `Interaction/InteractionData.cs` | 8 | struct InteractionData | Replace | Interaction + Answer Input | Interactive object metadata (name, category, colour, description) → entity profiles |
| `Interaction/Interactive.cs` | 222 | Fires for every click on any Interactive object, in every scene, regardless of which task (if any) is active. Ubiquitous by design — this is the singl… | Replace | Interaction + Answer Input | Interactive object metadata (name, category, colour, description) → entity profiles |
| `Interaction/InteractiveDataSO.cs` | 20 | enum InteractableFlags | Replace | Interaction + Answer Input | Interactive object metadata (name, category, colour, description) → entity profiles |
| `Interaction/JustShowInCard.cs` | 4 | class JustShowInCard | Replace | Interaction + Answer Input | Interactive object metadata (name, category, colour, description) → entity profiles |
| `Interaction/Prohibited_Objects.cs` | 10 | class Prohibited_Objects | Replace | Interaction + Answer Input | Interactive object metadata (name, category, colour, description) → entity profiles |
| `Lumier_MainController.cs` | 251 | Actually starts the Find Object task — called once a difficulty has been chosen in findObjectDifficultyUI, not directly from task-menu selection anymo… | Replace | App + Assistant | Menu flow as reference |
| `LumiereSceneDirector.cs` | 78 | Central scene director for Lumiere. Reads SceneSetupConfigSO and applies scene setup on Start. Add one instance to every scene (XR_Home, Farm, …). All… | Reference | Content (scenario packs) + Views | Scene set-up ideas |
| `MainMenu.cs` | 8 | class MainMenu | Replace | App | Reference only |
| `MobileCameraController.cs` | 94 | Mobile-friendly camera controller for 3D scenes. On Android/iOS: - Uses the device gyroscope so tilting the phone rotates the view (phone acts as a wi… | Reference | Views (3D rig, first person) + Interaction (locomotion) | Camera and movement feel |
| `MultiAnimatorSync.cs` | 147 | Synchronizes all Animator parameters from a single "master" child Animator to every other child Animator on a modular character. Place this component … | Drop | — | Small helpers |
| `OpenAI/CharacterVoiceMap.cs` | 41 | Maps a character's identity (CharacterProfile — age range, gender, creature type) to an OpenAI TTS voice and a playback pitch multiplier, so a charact… | Port design | Speech Output | ISpeechEngine, VoiceCast, Kitten integration lessons, cache with settings signature |
| `OpenAI/Finding_Items.cs` | 466 | using UnityEngine.UIElements; | Replace | AI Gateway | Reference for requests and parsing |
| `OpenAI/Finding_Items_Obj.cs` | 79 | Class to hold each question-answer pair | Replace | AI Gateway | Reference for requests and parsing |
| `OpenAI/Instructions.cs` | 132 | write the get method for greating_message | Migrate data | Content (prompt templates) + AI Gateway | Prompt texts |
| `OpenAI/KitchenFindGame.cs` | 538 | Parsed result from any OpenAI turn in the Find-Object conversation. Maps to the JSON shape the model returns: { "lines": [...], "character_last_update… | Replace | Activities (Find) + AI Gateway | Prompt texts and the story/follow-up design |
| `OpenAI/Lumiere_Finding_Instructions.cs` | 250 | write the get method for greating_message | Migrate data | Content (prompt templates) + AI Gateway | Prompt texts |
| `OpenAI/OpenAIBasics.cs` | 252 | Every chat-completion model candidate actually benchmarked for Find Object's follow-up turns (wrong-guess nudge, hint, success line — see RunFollowupA… | Replace | AI Gateway | Reference for requests and parsing |
| `OpenAI/OpenAIClient_.cs` | 110 | using System; | Replace | AI Gateway | Reference for requests and parsing |
| `OpenAI/OpenAITTSManager.cs` | 183 | True from the moment Speak/SpeakAsync is called until playback actually finishes — covers the network round-trip BEFORE AudioSource.Play() is reached,… | Port design | Speech Output | ISpeechEngine, VoiceCast, Kitten integration lessons, cache with settings signature |
| `OpenAI/PlainOAI.cs` | 19 | Start is called before the first frame update | Replace | AI Gateway | Reference for requests and parsing |
| `OpenAI/Read_Environment_Variable.cs` | 20 | Replace "MY_VARIABLE_NAME" with the name of your environment variable | Replace | AI Gateway | Reference for requests and parsing |
| `OpenAI/Story_Telling.cs` | 267 | Start is called before the first frame update | Replace | AI Gateway | Reference for requests and parsing |
| `OpenAI/StoryObject.cs` | 19 | class StoryParagraph | Replace | AI Gateway | Reference for requests and parsing |
| `OpenAI/Word_Exercise.cs` | 256 | Start is called before the first frame update | Replace | AI Gateway | Reference for requests and parsing |
| `OpenAI/WordObject.cs` | 19 | class WordParagraph | Replace | AI Gateway | Reference for requests and parsing |
| `PlaneSelection.cs` | 118 | // This script allows us to create anchors with | Reference | Views (AR rig, phase 5) | Plane selection and placement experience |
| `SceneReturnOnInput.cs` | 95 | Temporary test helper. When added to a GameObject, shows a "Tap anywhere to return" overlay and calls SceneTransitionManager.ReturnHome() on any touch… | Reference | Views + App | Scene switching and anchor saving ideas |
| `SceneSetupConfigSO.cs` | 30 | ScriptableObject holding scene-setup configuration for Lumiere. For the demo this drives the chance-based NPC icon system. In production, fields will … | Reference | Content (scenario packs) + Views | Scene set-up ideas |
| `SceneTransitionManager.cs` | 151 | Persistent singleton that survives scene loads (DontDestroyOnLoad). Responsibilities: • Carries the pending task from the AR/Home scene to the 3D scen… | Reference | Views + App | Scene switching and anchor saving ideas |
| `Speech/FillerVoiceCache.cs` | 105 | On-device filler phrases ("Hmmmm", "nice try"...) for each on-device speaker. The recorded fillers in FillerPhraseBankSO exist only for the OpenAI voi… | Port design | Speech Output | ISpeechEngine, VoiceCast, Kitten integration lessons, cache with settings signature |
| `Speech/ISpeechEngine.cs` | 48 | One voice an engine can speak with, described well enough to give each character a fitting, distinct one. | Port design | Speech Output | ISpeechEngine, VoiceCast, Kitten integration lessons, cache with settings signature |
| `Speech/KittenTtsProvider.cs` | 300 | On-device speech with the Kitten model (sherpa-onnx), used through TTSManager. Uses the active profile under Project Settings > Sherpa-ONNX > TTS. A l… | Port design | Speech Output | ISpeechEngine, VoiceCast, Kitten integration lessons, cache with settings signature |
| `Speech/OpenAiSpeechEngine.cs` | 61 | OpenAI's online voices, through the scene's OpenAITTSManager. | Port design | Speech Output | ISpeechEngine, VoiceCast, Kitten integration lessons, cache with settings signature |
| `Speech/VoiceCast.cs` | 94 | Gives every character one fixed voice per speech engine, chosen from the engine's own voice list by the character's gender and age, and different from… | Port design | Speech Output | ISpeechEngine, VoiceCast, Kitten integration lessons, cache with settings signature |
| `SyncText.cs` | 16 | class SyncText | Drop | — | Small helpers |
| `Tasks/CharacterAgent.cs` | 110 | Marks a GameObject as a character eligible to receive tasks. Attach this alongside the character's animator / AI components. This is what differentiat… | Migrate data | Content (character profiles) + World | Character data: names, bios, age, gender, creature |
| `Tasks/CharacterProfileSO.cs` | 117 | Broad age bracket for a character — drives both AI prompt tone and voice selection. | Migrate data | Content (character profiles) + World | Character data: names, bios, age, gender, creature |
| `Tasks/DialogueLine.cs` | 33 | A single line of dialogue: the text to display and speak, plus the speaker's display name shown in the speech bubble header. Marked [Serializable] so … | Replace | Activity engine (domain model) | Task types and cue types as input to the domain model |
| `Tasks/FeedbackConfig.cs` | 20 | Audio and visual feedback played on task success or failure. | Replace | Activity engine (domain model) | Task types and cue types as input to the domain model |
| `Tasks/FillerLineBankSO.cs` | 50 | A single hardcoded filler line: display text plus its pre-recorded/baked AudioClip. Played instantly on a wrong tap or hint request to mask OpenAI API… | Replace | Content (filler phrases) + Speech Output | Filler phrase lists as content |
| `Tasks/FillerPhraseBankSO.cs` | 97 | One pre-recorded clip for a single OpenAI TTS voice (see CharacterVoiceMap / OpenAI.Voice). | Replace | Content (filler phrases) + Speech Output | Filler phrase lists as content |
| `Tasks/FindObjectDialogueData.cs` | 60 | ScriptableObject that holds all dialogue lines for a "Find Object" session. HOW TO CREATE: Right-click in the Project window → Create → Lumiere → Find… | Replace | Activity engine | Behaviour as reference |
| `Tasks/FindObjectDifficultyManager.cs` | 69 | Difficulty level for the Find Object task. | Replace | Learner model (adaptivity) | Difficulty settings (story length, vocabulary) |
| `Tasks/FindObjectSessionPool.cs` | 451 | State of a single pooled Find-Object session. | Replace | Activities (preparation pool) | Prepared rounds with a settings signature; disk persistence idea |
| `Tasks/FindObjectTask.cs` | 1505 | Orchestrates the full "Find Object" dialogue sequence: 1. Picks a random eligible NPC (has CharacterAgent component). 2. Computes an optimal camera po… | Replace | Activities (Find) | Game design: story with clues, guessing, hints, glow reveal |
| `Tasks/NPCFloatingIcon.cs` | 281 | Displays a floating icon above an NPC's head in world space. LIFECYCLE: Attach this component alongside CharacterAgent. The component builds its visua… | Replace | World (character behaviour) | Wander and patrol ideas only |
| `Tasks/NPCPatrol.cs` | 375 | Drives a CharacterMover along a list of waypoints automatically. Add this alongside CharacterMover (and CharacterAgent if the NPC receives tasks). The… | Replace | World (character behaviour) | Wander and patrol ideas only |
| `Tasks/NPCRouteWander.cs` | 475 | Moves an NPC along a circular waypoint loop using randomly selected subpaths. The waypoints form a single ordered loop: A → B → C → D → E → F → (back … | Replace | World (character behaviour) | Wander and patrol ideas only |
| `Tasks/NPCWander.cs` | 243 | Makes an NPC wander randomly within a radius using Unity's NavMesh for pathfinding and CharacterMover for actual movement/physics/animation. NavMeshAg… | Replace | World (character behaviour) | Wander and patrol ideas only |
| `Tasks/SuccessCriteria.cs` | 21 | Serializable rule that defines when a task is considered complete. The runtime task evaluator reads these fields to check player actions. | Replace | Activity engine (domain model) | Task types and cue types as input to the domain model |
| `Tasks/TaskEnums.cs` | 49 | Category of cognitive/language task. | Replace | Activity engine (domain model) | Task types and cue types as input to the domain model |
| `Tasks/TaskInstance.cs` | 201 | Runtime object created from a TaskTemplateSO and assigned to one character. Drives the full task lifecycle: Spawn → Trigger → Run → Evaluate → Feedbac… | Replace | Activity engine (domain model) | Task types and cue types as input to the domain model |
| `Tasks/TaskManager.cs` | 157 | Manages the full lifecycle of tasks in the scene. Attach to a persistent GameObject (e.g., GameManager). Lifecycle summary: Spawn → SpawnTask(template… | Replace | Activity engine (domain model) | Task types and cue types as input to the domain model |
| `Tasks/TaskRandomizer.cs` | 174 | On app start: 1. Finds all CharacterAgents in the scene. 2. Picks N (2-4) randomly. 3. For each: picks a weighted TaskTemplate, randomizes difficulty,… | Replace | Activity engine (domain model) | Task types and cue types as input to the domain model |
| `Tasks/TaskTemplateSO.cs` | 50 | Data template for a single task. Create instances via: Right-click in Project > Create > Tasks > Task Template | Replace | Activity engine (domain model) | Task types and cue types as input to the domain model |
| `Tasks/WordNamingGame.cs` | 198 | One scene object the Word Naming game can ask about. | Replace | Activities (Naming) | Game design: story clues, answer modes, letter tiles |
| `Tasks/WordNamingSessionPool.cs` | 383 | One Word Naming round prepared ahead of time: the word and its answer choices, the character's story (already written by the AI) and the speech for ev… | Replace | Activities (preparation pool) | Prepared rounds with a settings signature; disk persistence idea |
| `Tasks/WordNamingTask.cs` | 521 | Word Naming ("Name" task). Flows like Find Object: a random character is framed in the same Focus Scene close-up and starts talking (a short story wit… | Replace | Activities (Naming) | Game design: story clues, answer modes, letter tiles |
| `text_to_speech/tts_pc.cs` | 79 | class native_tts_manager | Drop | — | Superseded by Speech Output |
| `TTSManager.cs` | 237 | The one place speech is requested from. Routes lines to the selected ISpeechEngine (online or on-device), prepares lines ahead of time, and falls back… | Port design | Speech Output | ISpeechEngine, VoiceCast, Kitten integration lessons, cache with settings signature |
| `UI/AccessibilitySettings.cs` | 95 | General, player-facing display preferences — font size, dialogue text color, dialogue panel background color — shared across every game, not specific … | Replace | Settings | Settings list (now in EXPERIENCE.md §6) |
| `UI/AccessibilitySettingsUI.cs` | 341 | General display-settings panel: font size (-/+ stepper), dialogue text color and dialogue panel background color (preset swatches — deliberately not a… | Replace | Settings | Settings list (now in EXPERIENCE.md §6) |
| `UI/ARDialogueMode.cs` | 273 | Manages the transition between live AR mode and a "pinned 3D" dialogue mode used when the camera moves to face an NPC for a conversation. APPROACH — "… | Reference | Views (camera moves, fades) | Close-up framing and fade transitions |
| `UI/DialogueNavigationUI.cs` | 368 | Screen-space navigation HUD that shows ◀ / ▶ arrows for paging through dialogue lines during a character interaction. FEATURES: • Auto-builds its own … | Replace | Presenters | Layout lessons (bubble, choices, arrows) |
| `UI/DynamicSizeAdjuster.cs` | 30 | Get the screen height | Replace | UI System / Presenters | Reference only |
| `UI/FindObjectDifficultyUI.cs` | 230 | Find Object's difficulty picker: Easy/Medium/Hard, plus a readout of what that level actually changes (wrong-attempts-before-hint, target story length… | Replace | UI System / Presenters | Reference only |
| `UI/FindObjectPoolIndicatorUI.cs` | 83 | Small corner label that shows Find-Object background prep progress (FindObjectSessionPool): visible while fewer than FindObjectSessionPool.TargetPoolS… | Replace | UI System / Presenters | Reference only |
| `UI/RoundedCorners.cs` | 124 | Keeps the _RectSize and _CornerRadius material properties in sync with the RectTransform's actual pixel size, enabling the SDF rounded-corner logic in… | Replace | UI System / Presenters | Reference only |
| `UI/SpeechBubbleUI.cs` | 1022 | Screen-space speech bubble shown at the top of the screen during NPC dialogue. DESIGN DECISION — Screen Space Overlay (not World Space): World Space c… | Replace | Presenters | Layout lessons (bubble, choices, arrows) |
| `UI/TaskMenuController.cs` | 133 | Controls the Lumiere task-selection menu. Hierarchy expected (auto-created by Tools > Build Lumiere Task Menu): Canvas └── LumiereMenuOverlay ← this c… | Replace | App (practice hub) + Assistant | Activity list |
| `UI/UIScaling.cs` | 30 | Shared Canvas/CanvasScaler configuration for the code-built runtime UI (SpeechBubbleUI, DialogueNavigationUI, FindObjectPoolIndicatorUI, etc.). NOTE: … | Replace | UI System / Presenters | Reference only |
| `UI/WordChoiceUI.cs` | 437 | The answer panel for Word Naming: large rounded boxes (one per candidate word) plus a Submit button, hosted directly under the speech bubble. Tapping … | Replace | Presenters | Layout lessons (bubble, choices, arrows) |
| `UIManager.cs` | 46 | these two methods are assigned to buttons in UI | Replace | App | Reference only |
| `UserMovement.cs` | 51 | Mouse look (camera rotation) | Reference | Views (3D rig, first person) + Interaction (locomotion) | Camera and movement feel |
| `Vibration/FadingVibration.cs` | 45 | Store the original position and rotation of the object | Drop | — | Not in the plan; revisit if haptics are wanted |
| `Vibration/FadingVibrationCoroutine.cs` | 61 | Store the original position and rotation of the object | Drop | — | Not in the plan; revisit if haptics are wanted |
| `Vibration/MultiaxisVibration.cs` | 41 | Store the original position and rotation of the object | Drop | — | Not in the plan; revisit if haptics are wanted |
| `Vibration/RotationalVibration.cs` | 27 | Store the original rotation of the object | Drop | — | Not in the plan; revisit if haptics are wanted |
| `Vibration/Vibration.cs` | 26 | Calculate the new position based on sine wave | Drop | — | Not in the plan; revisit if haptics are wanted |
| `Vibration/XAxisVibration.cs` | 26 | Store the original position of the object | Drop | — | Not in the plan; revisit if haptics are wanted |
| `Vibration/XYVibration.cs` | 27 | Calculate the new position based on sine waves for x and y | Drop | — | Not in the plan; revisit if haptics are wanted |
| `Vibration/XZVibration.cs` | 26 | Calculate the new position based on a sine wave | Drop | — | Not in the plan; revisit if haptics are wanted |
| `Visual Effects/ButtonGlowEffect.cs` | 34 | class ButtonGlowEffect | Replace | Presenters (effects) | Glow effect lessons (all renderers and material slots) |
| `Visual Effects/GlowEffect.cs` | 162 | Resolves glowMaterials (every material on every renderer under this GameObject) and enables emission on each. Idempotent and safe to call from Activat… | Replace | Presenters (effects) | Glow effect lessons (all renderers and material slots) |
| `Visual Effects/OutlineController.cs` | 71 | Store original materials | Replace | Presenters (effects) | Glow effect lessons (all renderers and material slots) |
| `Visual Effects/SinusoidalGlowEffect.cs` | 64 | Use this method to initialize the button and outline component | Replace | Presenters (effects) | Glow effect lessons (all renderers and material slots) |
| `Visual Effects/SinusoidalGlowEffect_Auto.cs` | 76 | Use this method to initialize the button and outline component | Replace | Presenters (effects) | Glow effect lessons (all renderers and material slots) |
| `ZoomCamera.cs` | 25 | Start is called before the first frame update | Reference | Views (3D rig, first person) + Interaction (locomotion) | Camera and movement feel |
