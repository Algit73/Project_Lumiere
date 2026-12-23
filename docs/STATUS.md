# Lumiere — Status: where we are now

> The single place that says which step is in progress. Updated by the planner every time a step starts, finishes or waits. Plan: `plan/README.md`.

## Now

| | |
|---|---|
| **Phase** | 0 — Define (`plan/phase-0-define/README.md`, checklist `plan/phase-0-define/ACTION-PLAN.md`) |
| **Step** | **0D — Feasibility spikes**: first hand-off **0D.1a Spike Recorder** is ready |
| **Owner** | Implementer (hand-offs in `plan/phase-0-define/handoff-0D.md`) |
| **Started** | 2026-12-22 (0D.0 done except the short path) |
| **What is happening** | Tag `prototype-final` and branch `lumiere-v1` are pushed. The spike kit (words, sentences, changed sounds, AI test sets, recording script) and the spike report template are ready |
| **Waiting on** | The author: move the project to a short folder path; USB debugging on the Pixel 10 |
| **Done when** | AT-0-01 to AT-0-11 measured, reports verified, ADRs 0008–0011 accepted, ADR 0005 confirmed |

## Next

| Step | What | Owner |
|---|---|---|
| 0D.1a | Spike Recorder on the Pixel 10 | Implementer |
| Recording | The author records the spike kit (two sessions, about 27 minutes) | Author |
| 0D.3, 0D.5 | AI gateway and UI spikes (while recording happens) | Implementer |
| 0D.1 → 0D.2 → 0D.4 | Recognition, pronunciation, phone budget | Implementer |
| 0B.2, 0B.3, 0B.7, 0B.8 | Leftover drawings and the accessibility check of the designs | Planner |
| 1.1 | Project reset on `lumiere-v1` (after phase 0 exit) | Implementer |

## Waiting on the author

| Item | Where |
|---|---|
| Move the project to a short folder path (end of 0D.0) | `plan/phase-0-define/handoff-0D.md` §2 |
| Record the spike kit once the recorder exists | `plan/phase-0-define/spike-kit/recording-script.md` |
| Choose a design direction | `Design/design-options.html` |
| Open decisions: recognition demo objects, map provider and location, reading sources, first role-plays | `ROADMAP.md` |
| To discuss: therapist supervision, friends (experimental), webcam hands (experimental), pets | `BACKLOG.md` §7 |

## Done (log)

| Date | Step | Result |
|---|---|---|
| 2026-12-16 | 0A.1 Goals review | Priorities confirmed |
| 2026-12-16 | 0A.2 Users and ages | Adults (18–64) first |
| 2026-12-16 | 0A.3 Accessibility | All requirements from phase 1, except headset hand alternatives |
| 2026-12-16 | 0A.4 Skill map | `plan/phase-0-define/skill-map.md` confirmed as the starting assumption |
| 2026-12-16 | 0B.1 Design board | `Design/storyboard.html`, filters by phase and surface |
| 2026-12-17 | 0B.2 Journeys (4 of 5) | Naming session, first day, reading, bank |
| 2026-12-17 | 0B.3 Wireframes (41 screens) | PC, tablet, phone, phone and tablet AR, XR headset |
| 2026-12-17 | 0B.4 Orientation rules | `EXPERIENCE.md` §4 |
| 2026-12-17 | Documents | All documents moved into `docs/`; this status page added |
| 2026-12-17 | 0B.5 Design options page | Palettes, high contrast, orb styles, type, spacing; orb replaced by the author's logo |
| 2026-12-17 | Mocks v2 | Naming round, offer help, Lumiere panel, Lumiere listening × portrait, landscape, tablet, PC; 4 palettes; orb study |
| 2026-12-17 | Decisions | Hold time adjustable (about 1 s); several palettes for personalisation; font not the main concern |
| 2026-12-17 | Mocks v2 revised | Controls page, palette-tinted glass and veil, Lumiere layer, effects levels, section names, dock options |
| 2026-12-17 | Decisions | Phone-landscape dock: option A; the orb's colours follow the palette |
| 2026-12-17 | 0B.5 Design system v0 | Mocks v2 accepted in general; refined per section later |
| 2026-12-17 | 0B.6 Orb 3D prototype | `Design/mocks-v2/orb3d.html` — shader, nine states, palettes, effects levels |
| 2026-12-17 | 0C.1 Content model | `plan/phase-0-define/content-model/`: schemas, two example packs, evidence record, validator (7 of 7 broken copies caught) |
| 2026-12-17 | 0C.2 Architecture review | Accepted with the plans |
| 2026-12-17 | 0C.3 Decision records | `adr/0001`–`0007` (0004 changed: JSON Lines store instead of SQLite) |
| 2026-12-17 | 0C.4 Legacy audit | `plan/phase-0-define/legacy-audit.md`, 134 scripts |
| 2026-12-17 | 0C.5 Test gate | Specification in `plan/01-testing-standard.md` §2 |
| 2026-12-22 | Documents | One folder per phase in `plan/` (README + outputs + reports); phase 0 outputs moved into `plan/phase-0-define/`; content-model page rewritten in plain language; how the parts of phase 0 work together (`plan/phase-0-define/README.md`) |
| 2026-12-22 | Documents | Action plan for every phase (`plan/phase-*/ACTION-PLAN.md`): feature checklist, every step with why, what to do, example, done when, tests and sources |
| 2026-12-22 | Documents | Every action plan starts with section 0 "Before you start": the project in brief (what, goals, architecture, the domain spine, old prototype versus new build with a glossary of confusing names, where the project stands, this phase in context). New step 0D.0: tag and branch before the spikes (1.1 is now only the project reset). Action plans are generated from `plan/tools/action-plans/` |
| 2026-12-22 | 0D.0 (part) | Docs committed (`9608ffa8`) and pushed; prototype work committed (`1c034eb5`) and tagged `prototype-final` (tag not pushed yet) |
| 2026-12-22 | Decisions | Spike phone: Pixel 10. Every capability on-device and online; spikes measure both. OpenAI the only AI provider for now. On-device models on the CPU; the TPU is an optional later spike. A weaker reference phone before sharing |
| 2026-12-22 | 0D.0 | Prototype committed and tagged `prototype-final`; branch `lumiere-v1` created; tag and both branches pushed (short path left to the author) |
| 2026-12-22 | Decision | No tablet yet: phone first; tablet layouts in the Device Simulator until a tablet is available (the tablet will be the device of choice) |
| 2026-12-22 | Spike kit | `plan/phase-0-define/spike-kit/` (50 words with distractors, 20 sentences, 20 changed sounds, AI test sets, recording script), `reports/SPIKE-TEMPLATE.md`, `handoff-0D.md` |
