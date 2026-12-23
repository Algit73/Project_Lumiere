# Lumiere — Documents

Everything about the new Lumiere lives in this folder. **Start with [STATUS.md](STATUS.md)** to see which step is in progress. Paths in all documents are written from this `docs/` folder.

## What is where

```
docs/
  README.md          ← this page
  STATUS.md          ← where we are now: current step, next steps, what waits on the author, log
  VISION.md          ← why Lumiere exists and what it becomes
  GOALS.md           ← every goal, with an ID and a priority
  EXPERIENCE.md      ← users and ages, accessibility, devices, settings, Lumiere's help, look
  ARCHITECTURE.md    ← how it is built: modules, diagrams, technology, testing
  ROADMAP.md         ← one-page overview of the nine phases
  BACKLOG.md         ← deferred items and things to discuss
  CHANGELOG.md       ← dated history of changes
  adr/               ← decision records (one per lasting technical decision)
  Design/            ← storyboard, wireframes, mocks, design options, the orb
  plan/              ← the plan
    README.md        ←   how the plan is organised; the loop for every step
    00-working-agreement.md · 01-testing-standard.md · 02-traceability.md
    tools/action-plans/ ←   generates every ACTION-PLAN.md
    phase-0-define/  ←   one folder per phase: README (the plan) + ACTION-PLAN (the checklist) + outputs + reports
      skill-map.md · content-model/ · legacy-audit.md · spike-kit/ · handoff-0D.md · reports/
    phase-1-foundation/ … phase-8-xr-headsets/
  legacy/            ← documents of the old prototype (reference only)
```

## How the documents connect

```mermaid
flowchart LR
  S[STATUS<br/>now] -.-> PH
  V[VISION<br/>why] --> G[GOALS<br/>what]
  G --> X[EXPERIENCE<br/>for whom, on which device]
  G --> A[ARCHITECTURE<br/>how it is built]
  A --> ADR[adr/<br/>decisions]
  X --> D[Design/<br/>what it looks like]
  G & X & A & D --> PH[plan/ phase folders<br/>steps, tests, outputs]
  PH --> B[BACKLOG<br/>later]
  PH --> C[CHANGELOG<br/>history]
```

- **Why → what → how → when:** the vision explains the purpose; the goals list what must be achieved; experience and architecture say for whom and how; the phase folders say in which order, with tests.
- **Every goal has an ID** (for example L2, A4, T7); phases, steps and tests refer to those IDs, and `plan/02-traceability.md` lists which test proves which goal.
- **Every screen has a design** on the board (`Design/storyboard.html`) before it is built; sections of the screen have names (`EXPERIENCE.md` §9).
- **Every lasting technical decision** has a record in `adr/`.

## Where to look for…

| I want to… | Open |
|---|---|
| Know what is happening now | [STATUS.md](STATUS.md) |
| Understand the idea | [VISION.md](VISION.md) |
| Check a goal or its priority | [GOALS.md](GOALS.md) |
| See a screen | [Design/storyboard.html](Design/storyboard.html), [Design/mocks-v2/lumiere-v2.html](Design/mocks-v2/lumiere-v2.html), [Design/mocks-v2/orb3d.html](Design/mocks-v2/orb3d.html) |
| Understand the technical approach | [ARCHITECTURE.md](ARCHITECTURE.md), [adr/](adr/README.md) |
| See the plan of a phase | [plan/](plan/README.md) → the phase folder's `README.md` |
| See what is left to do in a phase, step by step | the phase folder's `ACTION-PLAN.md`, for example [phase 0](plan/phase-0-define/ACTION-PLAN.md) or [phase 1](plan/phase-1-foundation/ACTION-PLAN.md) |
| Understand what content looks like | [plan/phase-0-define/content-model/](plan/phase-0-define/content-model/README.md) |
| Know what happens to an old script | [plan/phase-0-define/legacy-audit.md](plan/phase-0-define/legacy-audit.md) |
