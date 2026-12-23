# Lumiere — Plan

> The plan for building Lumiere, phase by phase. **Which step is in progress right now: `../STATUS.md`.**
> Paths in all documents are written from the `docs/` folder (for example `plan/phase-0-define/README.md`).

## 1. How the plan is organised

Planning and building are separate. The **planner** writes what must be built and how it is proven. The **implementer** (another model) builds it and proves it. The **author** reviews and decides.

```
plan/
  README.md                   ← this page
  00-working-agreement.md     ← who does what, how a step is handed over and reported
  01-testing-standard.md      ← how we test, and how we make sure the tests are right
  02-traceability.md          ← every goal → the steps that serve it → the tests that prove it
  tools/action-plans/         ← the data and the script that generate every ACTION-PLAN.md
  phase-0-define/             ← one folder per phase
    README.md                 ←   the phase: goals, modules, steps, tests, exit criteria (the full specification)
    ACTION-PLAN.md            ←   the checklist: features to finish, every step explained with an example, tests, sources
    skill-map.md              ←   what the phase produced (its outputs)
    content-model/            ←
    legacy-audit.md           ←
    spike-kit/ · handoff-0D.md ←   material and instructions for the spikes
    reports/                  ←   the implementer's step reports for this phase
  phase-1-foundation/
    README.md
    ACTION-PLAN.md
    reports/
  … phases 2 to 8, same shape
```

**Rule:** everything a phase plans or produces lives in that phase's folder. Documents used by every phase (vision, goals, experience, architecture, decision records, design board) stay at the top of `docs/`.

## 2. The phases

| Phase | Folder | Action plan | Risk it removes | Status |
|---|---|---|---|---|
| 0 Define | [phase-0-define/](phase-0-define/README.md) | [checklist](phase-0-define/ACTION-PLAN.md) | Building the wrong thing, or the right thing the wrong way | **In progress — only the spikes (0D) left** |
| 1 Foundation | [phase-1-foundation/](phase-1-foundation/README.md) | [checklist](phase-1-foundation/ACTION-PLAN.md) | The building blocks don't hold up | Planned |
| 2 A day at Home | [phase-2-day-at-home/](phase-2-day-at-home/README.md) | [checklist](phase-2-day-at-home/ACTION-PLAN.md) | The core loop isn't meaningful | Planned |
| 3 Practice breadth | [phase-3-practice-breadth/](phase-3-practice-breadth/README.md) | [checklist](phase-3-practice-breadth/ACTION-PLAN.md) | The engines don't generalise | Planned |
| 4 Personal learning | [phase-4-personal-learning/](phase-4-personal-learning/README.md) | [checklist](phase-4-personal-learning/ACTION-PLAN.md) | Progress isn't real or personal | Planned |
| 5 AR and the real world | [phase-5-real-world-xr/](phase-5-real-world-xr/README.md) | [checklist](phase-5-real-world-xr/ACTION-PLAN.md) | AR too heavy, unreliable, or needing separate code | Planned |
| 6 More scenarios | [phase-6-more-scenarios/](phase-6-more-scenarios/README.md) | [checklist](phase-6-more-scenarios/ACTION-PLAN.md) | New places cost too much | Planned |
| 7 Ready to share | [phase-7-ready-to-share/](phase-7-ready-to-share/README.md) | [checklist](phase-7-ready-to-share/ACTION-PLAN.md) | Unsafe or unready for others | Planned |
| 8 XR headsets | [phase-8-xr-headsets/](phase-8-xr-headsets/README.md) | [checklist](phase-8-xr-headsets/ACTION-PLAN.md) | Headsets need a separate app | Planned (last) |

```mermaid
flowchart LR
  P0[0 Define] --> P1[1 Foundation] --> P2[2 A day at Home]
  P2 --> P3[3 Practice breadth] --> P6[6 More scenarios]
  P2 --> P4[4 Personal learning] --> P7[7 Ready to share]
  P2 --> P5[5 AR and the real world] --> P8[8 XR headsets]
  P3 --> P7
```

## 3. How the documents connect

```mermaid
flowchart TB
  subgraph TOP[docs/ — used by every phase]
    V[VISION<br/>why Lumiere exists]
    G[GOALS<br/>every goal, with an ID]
    X[EXPERIENCE<br/>users, accessibility, platforms]
    A[ARCHITECTURE<br/>modules and technology]
    ADR[adr/<br/>decision records]
    D[Design/<br/>storyboard, mocks]
  end
  subgraph PL[plan/]
    W[00 working agreement]
    T[01 testing standard]
    M[02 traceability]
    PH[phase folders<br/>README + outputs + reports]
  end
  S[STATUS<br/>the current step]
  V --> G
  G --> X & A & M
  X --> D
  A --> ADR
  A & X & D --> PH
  T & W --> PH
  PH --> M
  S -. points to .-> PH
```

**Reading order for the implementer:** `STATUS.md` → `plan/00-working-agreement.md` → `plan/01-testing-standard.md` → `ARCHITECTURE.md` → the phase folder's `ACTION-PLAN.md` (the step being built) → the same step in the phase `README.md` → its design cards in `Design/`.

**Every action plan starts with section 0, "Before you start"**: the whole project in brief — what Lumiere is, its goals, how it is built, how one moment of practice flows, how the new build differs from the old prototype (with a glossary of names that mean different things), where the project stands, and how the phase fits in. The implementer reads it once before the first step of a phase.

**README or ACTION-PLAN?** The README is the full specification of a phase (goals, modules, acceptance tests, exit criteria). The ACTION-PLAN is the working checklist made from it: which features must be finished, and each step explained with why, what to do, an example, done-when, tests and the documents it comes from. If the two ever disagree, the README and the main documents win and the planner fixes the action plan.

## 4. Every phase README has the same parts

1. **Purpose** and the risk it removes
2. **Goals served** (IDs from `GOALS.md`) and what this phase contributes to each
3. **Entry criteria** — what must be true before starting
4. **Required modules** — which modules (`ARCHITECTURE.md` §4) are created or extended
5. **Work packages** — steps with owner, requirements and *Done when*
6. **Test plan** — acceptance tests written by the planner (Given / When / Then, IDs `AT-<phase>-<nn>`)
7. **How we make sure the tests are right** for this phase
8. **Exit criteria and verification** — what the implementer submits and how the planner checks it
9. **Risks and open questions**

## 5. The loop for every step

```mermaid
sequenceDiagram
  participant PL as Planner
  participant AU as Author
  participant IM as Implementer
  PL->>AU: step spec + acceptance tests (phase README)
  AU-->>PL: approve or change
  PL->>IM: hand off the step (step ID)
  IM->>IM: write tests first (they must fail), then build until they pass
  IM->>IM: run the local test gate
  IM->>PL: step report (phase folder › reports/)
  PL->>PL: verify against the acceptance tests and the report checklist
  alt verified
    PL->>AU: step done; STATUS updated
  else not verified
    PL->>IM: findings; step reopened
  end
```

## 6. Status rules

- `docs/STATUS.md` and the phase's `ACTION-PLAN.md` are updated by the planner whenever a step starts, finishes or waits.
- A step is **done** only when the planner has verified its report (`00-working-agreement.md` §6).
- A phase is **done** when all its exit criteria are verified and the author has tried its result.
