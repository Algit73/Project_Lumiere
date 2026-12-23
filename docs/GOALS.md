# Lumiere — Goals

> Compiled 2026-12-15 from everything discussed so far. Each goal has an ID so the roadmap, the architecture and the tests can refer to it. Vision: `VISION.md`. Users, ages, accessibility, platforms: `EXPERIENCE.md`. How the goals are built: `ARCHITECTURE.md`. When: `ROADMAP.md` and `plan/`.

## 0. Priorities (step 0A.1)

Proposed by the planner and **confirmed by the author on 2026-12-16**. **Must** = needed for the personal prototype (phases 1–4); **Should** = planned in phases 2–4 but can slip; **Later** = phase 5 or after.

## 1. The purpose goal

| ID | Goal | How we know | Priority |
|---|---|---|---|
| **P1** | Users with aphasia and other language difficulties **make measurable progress** in language | Per-skill measures improve over weeks, including on words and situations not practised directly, and are kept after a week without practice | Must |

Every other goal exists to serve P1. A feature that neither practises nor measures language waits.

## 2. Language skills Lumiere trains

Every activity names the skills it trains; progress is measured per skill.

| ID | Skill | Examples | Priority |
|---|---|---|---|
| S1 | Naming and word finding | Name the object, the place, the animal | Must |
| S2 | Understanding spoken language | "Show me the cup", yes/no questions, following instructions | Must |
| S3 | Reading | From letters and single words to stories, magazines and news | Must |
| S4 | Writing and spelling | Typing answers, letter tiles | Should |
| S5 | Pronunciation | Vowels, single sounds, word stress and pitch | Must |
| S6 | Repetition | Saying back a word or phrase | Should |
| S7 | Describing and categories | Colour, use, category, how things differ | Should |
| S8 | Sequencing and narrative | Putting a story in order, telling it back | Should |
| S9 | Conversation | Asking, answering, explaining, in role-play and chat | Must |
| S10 | Fluency (later) | Stuttering support | Later |

## 3. User-facing goals

### Lumiere, the assistant

| ID | Goal | Priority |
|---|---|---|
| L1 | Lumiere is at the centre: a daily assistant that greets, plans the day's practice, explains and starts activities, gives advice and follows progress | Must |
| L2 | Lumiere lives in an always-alive **orb made from the Lumiere logo** (a glassy sphere with the white **L** hook; soft lights drift inside it like a snow globe or a soap bubble; **its colours follow the chosen palette**), at the bottom centre; it shows when it listens, thinks, speaks and reacts | Must |
| L3 | The user can chat with Lumiere by voice or text | Must |
| L4 | Unlike other chatbots, Lumiere notices how words are pronounced, shows and explains real 3D objects, knows and points into the XR space, knows the user's progress, speaks in an aphasia-friendly way, and turns conversation into practice | Should |
| L5 | Lumiere can act: start activities, change settings, switch views, show progress | Must |
| L6 | Lumiere remembers the user (profile, interests, goals, what was hard), visibly and deletably | Should |
| L7 | **Lumiere offers help**: when the user pauses, the orb gently offers help; **after one or two unsuccessful tries Lumiere comes in by itself** with the next cue (user setting: 1, 2, or only when asked). No separate help button, so Lumiere stays at the centre | Must |
| L8 | **Lumiere's core abilities are always available**: whatever Lumiere is doing (guide, coach, host of a game, a character's helper in a role-play, reader), the same core can be reached in one tap or by voice on every screen, in every view, offline and without the AI (`EXPERIENCE.md` §7) | Must |
| L9 | **Walkthrough**: Lumiere introduces the app on first use, step by step, by voice and text; skippable; can be replayed any time | Must |
| L10 | **Tap Lumiere for options; hold Lumiere (about 1 s) to talk to it.** Holding is a shortcut, never the only way ("Talk to me" in the panel and voice work too); the hold time can be changed or the shortcut turned off | Must |
| L11 | **Lumiere never steals the focus**: in an activity it waits in a quiet dock with space around it; it looks and sits unlike any other control; only one microphone is ever active | Must |
| L12 | **The Lumiere layer**: tapping or holding Lumiere covers the page with a transparent layer of moving gradient colours, so being with Lumiere is clearly a separate mode | Must |

### The world

| ID | Goal | Priority |
|---|---|---|
| W1 | Real-life scenarios: home, city, school, farm, shops and services (bank, pharmacy, café, post office, doctor), transport and driving, more later | Should |
| W2 | Home is the first scenario; every new scenario reuses the same foundation | Must |
| W3 | Every object is interactive and intelligent: it knows its name, category, use, place, sound, and can be described, named, said and used | Must |
| W4 | Characters have personalities, can be talked to, have problems to solve and missions | Should |
| W5 | A real-world 3D map: **on the table in AR and XR**, explorable in 3D in immersive views; **a flat map elsewhere**; later places, routes, stories and characters on it | Later |
| W6 | Views: **3D** on every device (a view of the place, and **first person** inside it — on phone and tablet the camera turns as the device moves), **AR on phone and tablet** (the scene on a table or any surface, investigated by walking around it), real (own room with digital twins), **XR headsets last**; switchable at any time | Must (3D) · Should (AR) · Later (headsets) |
| W7 | Object recognition: real objects are recognized and their digital twins placed and used | Later |
| W8 | **Immersive XR**: inside a place the user explores and inspects everything — points at, picks up, turns and opens objects, whose parts are named. Tabletop stays for overview; **life-size scenes** where they fit (for example doing things at the bank, a shop, a café) | Should |
| W9 | **Moving through places**: walk physically (over the real room, or fully inside the place in a cleared space), jump to a spot (teleport), or turn while seated; **physical movement can be switched off on request**. PC and tablet: first person with mouse and keyboard, or click a spot to go | Should |
| W10 | **Virtual pets that talk**: not placed by the user — Lumiere understands the surroundings and the pet appears at a natural spot (details to define) | Later |
| W11 | **Physical activity** as a goal (walking, reaching) — to be decided later; for now only the movement option exists | Later |

### Practice

| ID | Goal | Priority |
|---|---|---|
| A1 | Games built on the world: find, name, match, sort, tell, manipulate, navigate; each with a producing and an understanding mode | Must |
| A2 | Reading Room: safe reading from sounds to stories, magazines and news, with read-along, word meaning, read aloud, questions and retelling | Should |
| A3 | Role-play of everyday services, from short exchanges to problems, with help that fades and switched roles (be the employee) | Should |
| A4 | Pronunciation coach: word check, pitch, vowels, one highlighted sound, always a model to listen to; **speed can be changed**, and the model **slows down by itself** when the user has trouble | Must |
| A5 | Text **and** voice everywhere, plus tap and picture choices; hands and gestures in XR | Must (text, voice, tap) · Later (hands) |
| A6 | A cue ladder in every activity: use → category → first sound → whole word | Must |
| A7 | **Daily practice**: each day Lumiere composes a short mix of activities; each finished one is a daily achievement. Games are part of daily life, not a separate menu | Must |
| A8 | **Practice hub**: practise one skill or activity on its own; the six games are only the beginning and the hub grows | Should |

### Learning and progress

| ID | Goal | Priority |
|---|---|---|
| R1 | Starting level check, repeated over time | Should |
| R2 | Words come back over days (spaced repetition) | Must |
| R3 | Personal words (family, own objects, favourite things) | Should |
| R4 | Honest measures per skill: accuracy, cue level needed, time, transfer to new words, retention | Must |
| R5 | Adapts difficulty; notices frustration and tiredness; ends on a success | Should |
| R6 | Points and daily use as light motivation, not the centre | Should |
| R7 | A progress report that can be shared with a carer or therapist; a carer/therapist view later | Later |

### Fit for the users

| ID | Goal | Priority |
|---|---|---|
| U1 | Aphasia-friendly language from Lumiere, characters and texts | Must |
| U2 | Accessible: large targets, one-handed use, read-aloud of any text, reduce motion, break reminders | Must |
| U3 | Gentle feedback: never red or "wrong", always a model, end on a success | Must |
| U4 | Safe: child-safe, no medical advice, no distressing content by default, kind response to distress | Must |
| U5 | Comfortable XR: seated, no forced camera motion, session limits | Must |
| U6 | Low-poly, flat, calm look; smooth motion; **the 3D place fills the screen** under a palette-tinted veil, with **tinted acrylic panels** and a **frame around what the activity is about**; **several palettes** (personalisation); **named screen sections** | Should |
| U7 | **Age-appropriate** for five age groups (young children, children, teens, adults, older adults); never childish for adults; age and language level are separate (`EXPERIENCE.md` §1, §2) | Must |
| U8 | **Engagement fitted to each age group**: session length, rewards, tone, themes; changeable by the user (`EXPERIENCE.md` §2) | Should |
| U9 | Meets the accessibility requirements AX-L, AX-V, AX-H, AX-M, AX-S, AX-F, AX-X (`EXPERIENCE.md` §3), with WCAG 2.2 AA for screen UI and the W3C XR accessibility requirements for XR | Must |
| U10 | **Progress never causes stress or competition**: always positive, against the user's own past only, never ranked; real and great achievements shown in bold | Must |
| U11 | **Settings for personal needs**: profile, themes, colours, fonts, text size and spacing, voices (including Lumiere's), speed, contrast of text and graphics, when Lumiere offers help, hearing, movement, sessions, XR comfort, data (`EXPERIENCE.md` §6) | Must |

## 4. Platform goals

| ID | Goal | Priority |
|---|---|---|
| T1 | Runs on PC (mouse and keyboard), tablets and phones (3D, then AR); **XR headsets as the last step**, included in the designs from the start | Must |
| T2 | Core practice works offline; speech out on device; speech in on device where possible | Should |
| T3 | A 30-minute XR session on a mid-range phone without crash, heavy slowdown or overheating | Must |
| T4 | Voice, speech recognition, AI and vision providers are swappable (online or on-device) | Should |
| T5 | English first; other languages possible later without redesign | Later |
| T6 | Designed separately for each surface: PC (landscape; mouse and keyboard only), tablet (landscape like PC, portrait; 3D and AR), phone (portrait first, landscape with fallbacks; 3D and AR), XR headset (world-space; last) (`EXPERIENCE.md` §4) | Must |
| T7 | **Effects levels** (full, light, solid) switchable at any time on every platform; the default comes from the device; steps down automatically when the device is hot or slow | Must |

## 5. Engineering goals

| ID | Goal | Priority |
|---|---|---|
| E1 | A modular architecture: building blocks shared by all scenarios; a new scenario is mostly content | Must |
| E2 | Content as data: items, words, texts, scripts, activities edited without code | Must |
| E3 | Tested: unit tests for all logic, integration tests for flows, content validation, AI and speech evaluations, device performance checks | Must |
| E4 | Continuous integration: tests and builds on every change | Must |
| E5 | Observable: session logs, timings, errors | Must |
| E6 | Secure: no secrets in builds; licences tracked | Must |
| E7 | Private: data on the device by default; consent before recording; export and delete | Should |
| E8 | **One code base for every platform**: the same scenes, content and activities run on PC, phone, tablet, AR and later headsets with minimal per-platform work (`ARCHITECTURE.md` §2c) | Must |

## 6. Project goals

| ID | Goal | Priority |
|---|---|---|
| J1 | Now: a personal prototype that feels meaningful to its author (the only tester) | Must |
| J2 | Then: share with others (people with language difficulties, carers, therapists), after a readiness phase | Later |
| J3 | Later: evaluate with speech-language therapists | Later |
| J4 | Work is planned by the planner (technical product and technology lead), reviewed by the author in conversation, and built by an implementer; documents are edited by the planner on request | Must |
| J5 | **Working under the supervision of a therapist**: a therapist can follow and guide the user's practice. To be discussed in detail later | Later |

## 6b. Social and experimental

| ID | Goal | Priority |
|---|---|---|
| SO1 | A group of friends who see each other's achievements — only what each person chooses to share, celebrations only, never rankings. **Experimental**: the effects on motivation and stress are unknown, so it is tested with care and can be switched off completely | Later |
| SO2 | Team activities where people practise together (for example plan a picnic and each name things) | Later |
| X1 | **Webcam hand gestures on PC (experimental)**: hands seen by the webcam as an extra way to point and select. The PC design stays mouse and keyboard only | Later |

## 7. Not goals for now

Other languages, clinician dashboards, stuttering support, user accounts and cloud sync, multiplayer.

## 8. How the goals fit together

All goals meet in one model, which is the spine of the architecture:

> An **activity** happens in a **place** of a **scenario**, uses **entities** (objects, characters, landmarks) and **words** from the lexicon, asks for **answers** given by text, voice, tap or hand, gives **feedback** with the cue ladder, and produces **evidence** about **skills**. **Lumiere** chooses, explains and follows the activities; the same activity runs in any **view**.

| Goal group | Main building blocks (`ARCHITECTURE.md` §4) |
|---|---|
| Lumiere (L) | Assistant core, AI gateway, speech in/out, learner model, action registry, presence |
| World (W) | Scenario and world model, lexicon, view modes, interaction, AI gateway, vision |
| Practice (A) | Activity engine, dialogue engine, reading engine, pronunciation, answer input, cue ladder |
| Learning (R) | Learner model, evidence store, scheduler, assessment, reports |
| Fit (U) | UI system and design system with layouts per surface, age-group styles, accessibility requirements, language and safety rules in the AI gateway, comfort settings |
| Platform (T) | Provider interfaces, model runtime and scheduler, offline content packs, performance budgets |
| Engineering (E) | Module layout, content pipeline, test suites, CI, logging, secrets handling |
