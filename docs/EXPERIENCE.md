# Lumiere — Experience: Users, Ages, Accessibility, Platforms

> Written 2026-12-15. Who uses Lumiere, how it adapts to their age, the accessibility it must meet, and how it looks on each platform and orientation. Goals: `GOALS.md` (U1 to U9). Design work: `Design/`. Order: `ROADMAP.md` Phase 0.

## 1. Two separate axes: age and language level

**Age** and **language level** are independent. An adult after a stroke may read at the level of single words but must never be given childish content; a 10-year-old may read well but need help with naming. So every piece of content carries **both**:

| Tag | Values | Decides |
|---|---|---|
| **Age suitability** | Young child · Child · Teen · Adult · Older adult (one or more) | Themes, characters, tone, look, rewards |
| **Language level** | 1 (sounds, single words) … 6 (news) per skill | Difficulty: word frequency, sentence length, number of choices, cues |

The learner profile holds the user's age group and their level per skill; activities pick content that matches both.

## 2. Age groups and engagement

**First age group to design for: adults (18–64)**, decided 2026-12-16. Designs, content and the first activities target adults with aphasia; the other groups follow on the same foundation.

| | **Young children (4–7)** | **Children (8–12)** | **Teens (13–17)** | **Adults (18–64)** | **Older adults (65+)** |
|---|---|---|---|---|---|
| Typical users | Developmental language disorder, speech sound difficulties | Language disorder, reading difficulty | Language disorder, acquired brain injury | Aphasia after stroke or brain injury | Aphasia after stroke; often hearing or vision changes |
| Session length | 5–10 min | 10–15 min | 15–20 min | 15–30 min, breaks | 10–20 min, breaks |
| Engagement style | **High play**: characters, animation, surprises, collecting | **Game**: challenges, levels, collections, badges | **Purposeful and social**: real situations, choice, no childish look | **Meaningful**: real-life tasks, goals, visible progress | **Calm and clear**: familiar situations, steady pace, encouragement |
| Rewards | Stickers, animations, character reactions after every success | Points, badges, unlocking places | Progress, unlocking scenarios, optional points | Progress per skill; points only if wanted | Progress and praise; no counters by default |
| Lumiere's tone | Playful friend | Friendly coach | Relaxed, respectful | Respectful assistant, adult to adult | Warm, patient, slower |
| Feedback | Big celebration, never a miss signal | Encouraging, "almost!" | Brief, specific | Specific, honest, kind | Gentle, reassuring |
| Text and reading | Audio first, pictures, very little text | Short texts, read-along | Normal texts at their level | Adult texts at their level (simplified, not childish) | Large text, high contrast, read-aloud always on |
| Themes | Toys, animals, home, food | School, hobbies, animals, games | School, friends, shops, transport, phones | Home, work, bank, doctor, shops, news | Home, family, health appointments, shops, memories |
| Daily use and streaks | Shown as a picture (a growing plant) | Shown as days in a row | Optional | Optional, off by default | Off by default |
| Who else is involved | Parent sets up, consents, may sit alongside | Parent consents; child plays alone | Teen controls; parent consents if under the local age of consent | The user; carer or therapist optional | The user; carer often helps set up |

**Rules**
1. **Never childish for adults.** The adult and older-adult experience uses adult themes, adult characters and adult language even at the lowest level.
2. **The style follows the age group by default and can be changed by the user** (for example an adult who wants points).
3. **Children's data and consent** follow the stricter rules (`ROADMAP.md` Phase 7); no open chat for young children without a parent setting it up.
4. **Engagement never costs practice time.** Rewards are short and come after the practice, not instead of it.

## 3. Accessibility requirements

**All requirements apply from phase 1**, except **AX-M5** (XR hand alternatives), which applies from phase 5 when hands arrive — decided 2026-12-16.

References: WCAG 2.2 level AA for all screen UI, the W3C *XR Accessibility User Requirements* for XR, the platforms' accessibility guidelines (for example minimum touch target sizes), and aphasia-friendly information guidelines (short sentences, key words in bold, one idea per line, supporting pictures). Each requirement has an ID so designs and tests can check it.

### Language and thinking (most important for aphasia)

| ID | Requirement |
|---|---|
| AX-L1 | Short sentences, common words, one idea per line; key words in bold; a picture or 3D object with important words |
| AX-L2 | One instruction at a time; the same layout and the same place for the same controls everywhere |
| AX-L3 | No time pressure by default; any timer can be turned off |
| AX-L4 | Every text can be read aloud; every spoken line is shown as text (captions) |
| AX-L5 | The user can always repeat, slow down, go back, skip or stop |
| AX-L6 | Answers by text, voice, tap or picture everywhere; no task requires speaking |

### Vision

| ID | Requirement |
|---|---|
| AX-V1 | Text size adjustable over a wide range without breaking layouts |
| AX-V2 | Contrast at least WCAG AA; a high-contrast theme |
| AX-V3 | Never colour alone to carry meaning (colour-blind safe) |
| AX-V4 | Visual field loss: important content near the centre; an option to shift the interface to the left or right side |
| AX-V5 | A reading-friendly font option, wider line and letter spacing |

### Hearing

| ID | Requirement |
|---|---|
| AX-H1 | Captions for all speech; visual signals for all sounds that matter |
| AX-H2 | Volume boost, mono audio, speech speed control |

### Movement

| ID | Requirement |
|---|---|
| AX-M1 | One-handed use on every screen; left- or right-hand layout |
| AX-M2 | Large targets (at least the platform minimum on phones; generous angular size in XR) with spacing |
| AX-M3 | No precise drag, double tap or long hold required; alternatives for each (holding Lumiere to talk is an optional shortcut with the same action in the panel) |
| AX-M4 | Tolerant of tremor (accidental touches ignored, hold-to-confirm option) |
| AX-M5 | In XR: everything reachable seated; gaze or tap alternative to hand gestures |

### Speech

| ID | Requirement |
|---|---|
| AX-S1 | Tolerant of unclear, slow or effortful speech; long pauses allowed before giving up |
| AX-S2 | Never punishes a failed recognition; always offers another way to answer |

### Attention, fatigue, emotion

| ID | Requirement |
|---|---|
| AX-F1 | Short sessions with break reminders; progress saved at any moment |
| AX-F2 | Calm screens, few distractions; reduce-motion setting |
| AX-F3 | Gentle feedback; no "fail" states; sessions end on a success |
| AX-F4 | The user stays in control: nothing starts by itself without a clear way to stop it |

### XR comfort and safety

| ID | Requirement |
|---|---|
| AX-X1 | The user chooses how to move (walk in the real room, walk in a cleared space, or seated) the first time; **physical movement can be switched off** at any time; no camera motion the user did not cause; easy recentre |
| AX-X2 | No flashing or fast strobing content |
| AX-X3 | Session time reminders; heat warning on the phone |
| AX-X4 | Content placed within comfortable viewing distance and angle |

## 4. Platforms and orientations

Designs are made **separately for each surface**; layouts are not just scaled. **3D comes first on every device; AR on phone and tablet follows once 3D is right; XR headsets are last** but are designed from the start.

**Devices for building and testing (decided 2026-12-22):** the **phone (the author's Pixel 10) is the first priority now**; the **tablet will be the device of choice** later, so its layouts stay fully designed. Until a tablet is available, tablet layouts are checked in Unity's Device Simulator and reports say so; real-tablet checks run as soon as one is available.

| Surface | Orientation | Input | Views |
|---|---|---|---|
| **PC** | Landscape; resizable, minimum 1280 × 720 | **Mouse and keyboard only** (the design never depends on anything else; webcam hands are a separate experiment, `GOALS.md` X1) | 3D view; first person (arrow keys or WASD with the mouse, or click a spot to go) |
| **Tablet** | Landscape (PC layout with touch-size targets) and portrait | Touch, keyboard, microphone | 3D view; first person (look by moving the tablet or dragging; tap a spot to go); **AR** |
| **Phone** | **Portrait first**; landscape supported with fallbacks (below) | Touch, on-screen keyboard, microphone | 3D view; first person (look by moving the phone or dragging; tap a spot to go); **AR** |
| **XR headset** (last) | — | Controllers, gaze, native hands, voice | Tabletop, life-size, real; world-space panels |

**3D and AR on phone and tablet.** The user can switch between them at any time (button or asking Lumiere), and the activity continues:
- **AR:** the scene is placed on a table or any surface; the user investigates it by walking around it with the device, moving closer, tapping objects. With "no physical movement" the scene turns and moves by touch instead.
- **3D first person:** the user is inside the scene as a character; the camera turns as the device moves (gyroscope), with dragging as an alternative for those who cannot move the device; moving by tapping a spot (and an optional on-screen stick).

**Characters in the user's surroundings.** For pets and similar cases nothing is placed by the user: Lumiere understands the room (floor, table, free spots) and the character appears at a natural spot. Details to define.

**The map** is on the table only in AR and XR, and explorable in 3D in immersive views; everywhere else it is shown as a normal flat map.

**Rules for orientation**
- An activity keeps its state when the device is rotated.
- The user can lock the orientation in Settings.
- Each design card says which surfaces it covers; a screen is not ready to build until it has a design for each surface it appears on.

### Phone landscape: when it is not reliable

Phones are designed **portrait first**; landscape is supported, but these cases need their own handling:

| Case | Rule |
|---|---|
| Very short screen (short side under about 360 px) | Use the portrait layout even when the phone is turned, or show a compact layout; never cut content |
| On-screen keyboard open | Typing opens a full-width input bar above the keyboard; the 3D view is hidden while typing |
| Screen with tall content (say it with pitch curve, reader) | Parts move over the 3D view or into a second step; nothing important is hidden |
| Split screen or a small window | Treated as the nearest size; minimum size shows a "make the window bigger" note |
| Rotation lock on, or one-handed use | Respect the phone's lock; never ask the user to turn the phone |
| Rotation during an activity | State kept; the round continues |

Each case has a design and a test (phase 1, `AT-1-41`).

## 5. Design first

No code is written for a screen before its sketch or mock is on the design board (`Design/storyboard.html`) for every surface it appears on, and checked against the accessibility IDs above.

**Screen inventory for Phase 0** (each for PC, phone portrait, phone landscape and XR headset where it applies):

| Area | Screens |
|---|---|
| Start | First run and profile (age group, hand, text size), consent (later), home screen with Lumiere and **today's practice** (daily achievements) |
| Lumiere | Orb states (including **offering help**), Lumiere's panel (actions and settings), chat |
| Activity frame | Prompt area, 3D view, answer area (choices, text field, microphone, keyboard), cue button, feedback |
| Pronunciation | Say it, word check, pitch curve, vowel chart, highlighted sound |
| After practice | Session summary **told by Lumiere**, progress analysis, **practice hub** |
| World | Item card and actions, inspect up close, talking to a character, view switch, XR placement on a table, life-size places, how to move |
| Reading | Shelf, reader with read-along, tap-a-word card, questions |
| Role-play | Goal card, conversation with phrase choices, summary and switch roles |
| System | Settings and accessibility, offline and error states, XR keyboard |

## 6. Settings

Everything a person with a language difficulty, a stroke or age-related changes may need. Every setting can also be changed by asking Lumiere, previews immediately, and has one-tap "back to default".

| Group | Settings |
|---|---|
| **Me** | Name, age group, which hand is easier, goals, interests, personal words |
| **Look** | **Palette** (Lumiere, Warm home, Calm sky, Garden, Night), high contrast, contrast of text and of graphics, **effects level** (full, light, solid), reduce motion, interface side (left or right, for visual field loss) |
| **Text** | Size, font (including a reading-friendly font), line and letter spacing, bold key words on or off |
| **Voices** | Lumiere's voice, voices on device or online, speech speed, slower model for "Say it" |
| **Help** | When Lumiere offers help (after how many seconds, or never), when it steps in (after 1 or 2 tries, or only when asked), how much help at once, show choices or not; **hold-to-talk** on Lumiere (hold time, or off) |
| **Hearing** | Captions always on, volume boost, mono audio |
| **Moving** | One-handed layout, larger targets, ignore accidental touches, tap instead of hold everywhere |
| **Sessions** | Session length, break reminders, rewards shown or hidden, daily practice size |
| **XR** | How to move (walk in my room / walk in a clear space / seated: point to jump and turn), **no physical movement**, comfort, recentre, distance of panels, session time reminder |
| **My data** | Recordings kept or not, export, delete everything, what is shared (friends, therapist — later) |

## 7. Lumiere at the centre: help, tone and summaries

**Lumiere's roles change; its core does not.** Lumiere is the guide on Home, the host of a game, the coach in Say it, the helper who whispers in a role-play, the reader in the Reading Room, and the chat partner. In every role the same **core abilities** stay available — one tap on the orb or one spoken request away, on every screen and in every view, **offline and without the AI**:

| Core ability | What it does |
|---|---|
| **Help with this** | The best help for this moment (in a round: the next cue; elsewhere: what to do here) |
| **Say it again** | Repeat the last thing said, slower on request |
| **What do I do?** | Explain the current screen in one or two short sentences |
| **Talk to me** | Open the chat, by text or voice |
| **Take a break** | Pause or stop; everything is saved |
| **Go home** | Back to today's practice |
| **Quick settings** | Text size, speech speed, volume and captions, contrast |
| **Go back** | Undo the last step |
| **Show me around** | Replay the walkthrough |

Tapping the orb opens **Lumiere's panel**: at the top the help that fits the moment, below it the core abilities, always in the same place and order. When Lumiere is offering help, tapping the orb gives the hint at once (the panel shows too).

**Lumiere offers help — and comes in after a try or two.** There is no "help" button.
- **After a pause** (default 8 seconds; adjustable; can be turned off) the orb gently glows and says "Need a hand?". The pause never acts as a timer: nothing else happens (AX-L3).
- **After one or two unsuccessful tries** (setting: 1, 2, or only when I ask; default 2) Lumiere comes in by itself with the next step of the cue ladder ("Let's do it together…"). Tried answers fade; the right one stays possible.
- **Any time**, tapping Lumiere gives the next cue.

**Walkthrough.** On first use Lumiere introduces the app in four short steps — who Lumiere is; how to answer (tap, type, talk), with one real try; how help works ("tap me any time"); where today's practice and settings are. Every step is spoken and shown, can be skipped, and the whole tour can be replayed from Lumiere's panel ("Show me around"). New screens later get a one-time short tip from Lumiere the first time they open.

**Orb states (nine)** — the orb's look follows the state, whatever Lumiere's role: idle · attention · listening · thinking · speaking · **offering help** · happy · encouraging · offline.

**Say it — speed.** The user can choose Slower, Normal or By sound. After two misses or two "listen again", the model slows down by itself and Lumiere says so. The chosen speed is remembered.

**Summaries are told by Lumiere.** At the end of a session Lumiere tells what went well (shown and spoken), shows a few stats, and the user can ask about it by voice or text and open their progress analysis.

**Tone of progress.** Never competitive or stressful:
- compare only with the user's own past, never with other people; no rankings;
- always positive wording; dips are described gently or not at all;
- real and great achievements are **shown in bold** and celebrated briefly;
- numbers are optional for adults and hidden for young children by default.

**Daily practice and the practice hub.** Each day Lumiere composes a short mix of activities ("today's practice"); finishing one is a daily achievement. The **practice hub** lets the user practise one thing on its own, grouped by what is practised (naming, understanding, saying words, reading, conversations, words and groups, stories, my words). The six games are only the start; the hub grows with new activities.

## 8. Being inside the place (first person, AR, XR)

Not a window: the user is **in** the place and explores it. On PC, phone and tablet this is **first person in 3D**; on phone and tablet also **AR**; on XR headsets (last) life-size.

**Ways to be there**

| View | When | Notes |
|---|---|---|
| Tabletop (AR on phone and tablet; XR) | Overview, investigating by walking around it | The place stands on a real table or surface |
| First person (3D, every device) | Going inside as a character | Device movement turns the camera on phone and tablet; mouse and keys on PC |
| Life-size, fully virtual | Doing things inside a place: the bank, a shop, a café | Walk in a cleared space, or seated |
| Life-size over the real room | Exploring and finding while seeing real furniture; pets in the user's room | Camera passthrough with the place laid over the room |
| Real | The user's own objects and their twins | Phase 5 |

**What the user can do with any object:** look at it, point at it, pick it up, turn it, open it or use it where it makes sense, put it down. Its **parts are named** (lid, handle, switch), so inspecting is also vocabulary practice. Find means *finding*: walking to it or pointing at it, not picking from a list.

**Moving**

| Mode | How | For whom |
|---|---|---|
| Walk in my room | Physical walking; the real room stays visible | Users who can walk safely |
| Walk in a clear space | Physical walking fully inside the place; Lumiere checks the space first and warns near its edges | Users with a cleared area |
| Seated | Point at the floor and tap to jump; turn in steps with a tap | Anyone; the default when walking is switched off |
| PC | First person: arrow keys or WASD with the mouse; or click a spot to go (one-handed) | Screen users |
| Phone and tablet, 3D | Look by moving the device (or drag); tap a spot to go; optional on-screen stick | Screen users |
| Phone and tablet, AR | Walk around the placed scene; or turn and move it by touch | AR users |

The first time a life-size place opens, Lumiere asks how the user wants to move; the answer is saved and can be changed in Settings or by asking Lumiere. **"No physical movement"** rules out walking everywhere.

**Physical activity** (walking, reaching) as a goal in itself is decided later (`GOALS.md` W11); the movement option exists from the start.

## 9. Look and Lumiere's place on the screen (mocks v2, 2026-12-17)

**Layout.** The 3D place fills the whole screen. A transparent **veil tinted with the palette** lies over the place (and over the camera image in AR), so panels and text stand out. Questions, answers and Lumiere's panel sit on **acrylic** (frosted glass) **tinted with the palette**. A **focus frame** marks what the activity is about (the kettle).

**Palettes.** Several palettes for personalisation: **Lumiere** (from the logo's green-to-blue), Warm home, Calm sky, Garden, **Night** (dark), plus high contrast. The user picks one in Settings › Look; each tints the veil and the glass **and sets the orb's gradient colours** (decided 2026-12-17). **The orb's colours follow the palette**; Lumiere stays recognisable by its glassy sphere and the white **L**, whatever the colours.

**The orb.** The logo as a glassy sphere: the gradient, soft lights drifting inside (snow globe or soap-bubble reflections), a highlight and a rim, and the white **L** hook in the middle (with a soft shadow so it stands out). States change motion, brightness and rings only. The **3D prototype** (`Design/mocks-v2/orb3d.html`) is a single shader — an impostor sphere with drifting colour layers at two depths, soap-bubble iridescence, a glass highlight and the L as a raised tube — written to port directly to Unity.

**Lumiere must not steal the focus.**

| Rule | Why |
|---|---|
| In an activity Lumiere waits in a **quiet dock** at the bottom centre: smaller, calm, slow drift | The question and answers are the focus |
| **Nothing else is placed in or next to the dock** (a clear space around it) | No accidental taps on Lumiere when aiming for an answer |
| **Lumiere is the only circle with the gradient**; the answer microphone is a labelled rectangle ("Say it") in the palette's colour | Two microphones must never look alike |
| **Only one microphone at a time**: while Lumiere listens, "Say it" is off and the question is dimmed, with the caption "Talking to Lumiere — not answering the question" | The user always knows who is listening |
| Lumiere becomes prominent only when it has something to offer (offering help, stepping in, speaking) | Calm by default |
| **Phone landscape:** the dock sits at the bottom centre of the 3D side, away from the Question card (option A, decided 2026-12-17) | Reachable, never in the way of answers |
| Tapping or holding Lumiere opens the **Lumiere layer**: it covers the whole page with a transparent layer in which the orb's gradient colours slowly move; the panel (or the listening caption) sits on it and the activity pauses underneath | Being "with Lumiere" is clearly a different mode from the activity |
| The panel rises **from the orb**; Close returns to the activity | Clear cause and effect |

**Tap and hold.** **Tap** Lumiere: the panel with help for this moment and the core abilities. **Hold** Lumiere for about a second: Lumiere listens (talk to it; release or tap to stop). Holding is an optional shortcut — the same is in the panel ("Talk to me") and by voice — and its time can be changed or the shortcut switched off (AX-M3).

### Section names

Every part of a screen has a name, so designs, plans and conversations can refer to it. The mocks show them with "Show section names".

| # | Name | What it is |
|---|---|---|
| 1 | **Scene** (+ **veil**) | The 3D place (or the camera image in AR) filling the screen, with the palette-tinted veil over it |
| 2 | **Status chip** | Activity name and progress dots, top left |
| 3 | **Focus frame** | The frame around what the activity is about |
| 4 | **Question card** | The glass card with the question, choices and answer bar |
| 5 | **Say it button** | The answer microphone: a labelled rectangle |
| 6 | **Lumiere layer** | The full-page layer with moving gradient colours, shown while the user is with Lumiere |
| 7 | **Lumiere panel** | Help for this moment and the core abilities |
| 8 | **Listening caption** | "Talking to Lumiere — not answering the question" |
| 9 | **Lumiere dock** | Lumiere's quiet place at the bottom centre, with its clear space |
| 10 | **Lumiere tip** | Lumiere's short line next to the orb ("Need a hand?") |

### Effects levels

Visual effects can be switched **at any time, on any platform**, to save battery and processing or for comfort:

| Level | Glass | Lumiere layer and orb | Use |
|---|---|---|---|
| **Full** | Frosted glass (blur), tinted | Moving colours | Default on PC and capable phones and tablets |
| **Light** | Tinted, no blur | Still gradient; slow orb | Default on mid-range phones; battery saver |
| **Solid** | Opaque, tinted | Plain gradient; no motion | Low-end devices; reduce motion; high contrast |

The platform profile picks the default level for the device; the user can change it in Settings › Look; the app can step down automatically when the device gets hot or slow (and says so).
