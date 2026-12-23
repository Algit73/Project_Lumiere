# Lumiere — Roadmap (overview)

> One-page overview. **The detailed plan is in `plan/`**: start at `plan/README.md`, which connects every document. Each phase has its own document with goals, required modules, steps, acceptance tests and how the tests are checked.

## Phases

```mermaid
flowchart LR
  P0[0 Define] --> P1[1 Foundation] --> P2[2 A day at Home]
  P2 --> P3[3 Practice breadth] --> P6[6 More scenarios]
  P2 --> P4[4 Personal learning] --> P7[7 Ready to share]
  P2 --> P5[5 AR and the real world] --> P8[8 XR headsets]
  P3 --> P7
```

| Phase | Document | Risk it removes | Achievement |
|---|---|---|---|
| 0 Define | `plan/phase-0-define/README.md` | Building the wrong thing, or the right thing the wrong way | Goals, designs for every surface, content model, architecture, spikes — before code |
| 1 Foundation | `plan/phase-1-foundation/README.md` | The building blocks don't hold up | Every building block real, tested, wired, on every surface |
| 2 A day at Home | `plan/phase-2-day-at-home/README.md` | The core loop isn't meaningful | A week of real use; go/no-go |
| 3 Practice breadth | `plan/phase-3-practice-breadth/README.md` | The engines don't generalize | Six games, smart Home, Reading Room basics, role-plays, pronunciation coach |
| 4 Personal learning | `plan/phase-4-personal-learning/README.md` | Progress isn't real or personal | Level check, words over days, memory, daily plan, deeper reading |
| 5 AR and the real world | `plan/phase-5-real-world-xr/README.md` | AR too heavy or needing separate code | AR on phone and tablet (place on a surface, investigate, switch to 3D), twins, the map |
| 6 More scenarios | `plan/phase-6-more-scenarios/README.md` | New places cost too much | City, shops and services, school, farm, transport |
| 7 Ready to share | `plan/phase-7-ready-to-share/README.md` | Unsafe or unready for others | Secure, licensed, private, reviewed |
| 8 XR headsets | `plan/phase-8-xr-headsets/README.md` | Headsets need a separate app | Life-size places, hands and controllers, walking — same code (last; designed from the start) |

**Tracks through every phase:** design (sketch before build, per surface), art (low-poly flat), quality (tests and the local test gate), content.

## How we work

Planner plans and verifies, implementer (another model) builds and proves, author reviews and decides: `plan/00-working-agreement.md`. Testing and how tests are checked: `plan/01-testing-standard.md`. Goal coverage: `plan/02-traceability.md`.

## Decisions (2026-12-15)

- New code base on a new branch (`lumiere-v1`) of the same repository and Unity project.
- No CI service for now; a local test gate before every merge.
- The author reviews in conversation; the planner edits the documents; another model implements.
- Design first: storyboards, wireframes and mocks for PC, tablet, phone (3D and AR) and XR headsets before code.
- **3D first** on PC, tablet and phone; **AR** on phone and tablet once 3D is right (phase 5); **XR headsets last** (phase 8), designed from the start. PC is mouse and keyboard only. One code base for every platform (`ARCHITECTURE.md` §2c).
- The author is the only tester; Lumiere covers real-life scenarios broadly; Home is the starting scene.
- First age group: adults (18–64); goal priorities confirmed; accessibility from phase 1 except hand gestures (2026-12-16).

**Open:** recognition demo objects; map provider and location; reading sources; first role-plays.
