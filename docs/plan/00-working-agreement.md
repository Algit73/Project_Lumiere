# Working Agreement — Planner, Author, Implementer

> Read this first. It defines who does what, how a step is handed over, what the implementer must deliver, and how work is verified.

## 1. Roles

| Role | Who | Does | Does not |
|---|---|---|---|
| **Author** | The project owner | Decides goals and priorities; approves specs and designs; tries each phase's result | Edit files (asks the planner) |
| **Planner** | Technical product and technology lead (a model) | Writes goals, architecture, phase documents, acceptance tests, designs; hands off steps; verifies reports; keeps documents current | Write production code |
| **Implementer** | Another model | Builds one step at a time to the spec; writes tests first; runs the test gate; writes a step report | Change goals, architecture or acceptance tests on its own |

## 2. What the implementer reads, in order

0. `docs/STATUS.md` — which step is in progress.
1. This document.
2. `plan/01-testing-standard.md`.
3. `ARCHITECTURE.md` (modules, rules, diagrams).
4. The phase folder's `ACTION-PLAN.md`: **section 0 "Before you start" once per phase** (the project in brief, and how the new build differs from the old prototype), then the step (its why, what to do, example, done-when, tests and sources), then the same step in the phase `README.md` and its acceptance tests.
5. The design cards on `Design/storyboard.html` for any screen in the step.
6. Only if needed: `GOALS.md`, `EXPERIENCE.md`, the legacy prototype for reference (never copied into the new code).

## 3. Handing off a step

The planner hands off **one step at a time** with:
- the step ID (for example `1.14`), its section in the phase `ACTION-PLAN.md`, and its phase document;
- the acceptance tests that must pass (`AT-1-xx`);
- any design cards;
- anything decided since the document was written.

## 4. Rules for the implementer

1. **Tests first.** Write the acceptance tests and the unit tests for the step; run them; they must **fail** for the right reason before any implementation. Record that run in the report.
2. **Build to the spec, nothing more.** Extra features go into `BACKLOG.md` as suggestions.
3. **Respect the architecture.** New code only in `Assets/Lumiere/`; one assembly per module; dependencies downward only; services behind interfaces with fakes; no scene lookups, no static mutable state, no `async void`, cancellation on every async call (`ARCHITECTURE.md` §5).
4. **Never edit an acceptance test to make it pass.** If one seems wrong, stop and report it; the planner decides.
5. **No secrets** in code, assets or logs. Keys only in git-ignored files.
6. **Run the local test gate** before reporting. All suites must pass.
7. **Stop and ask** when a requirement is unclear, contradicts another document, or the step turns out larger than its size. Write the question in a report with status `blocked`.
8. **Log** the step's important events in the session log (`ARCHITECTURE.md` cross-cutting).
9. **Commit** on the `lumiere-v1` branch, one commit per step, message `<step ID>: <summary>`.

## 5. Step report (one file per step)

`plan/<phase folder>/reports/<step-ID>.md`:

```markdown
# Step <ID> — <title>
Status: done | blocked | partial
Date:

## What was built
- Modules and files touched (paths)

## Tests
- Acceptance tests: AT-x-yy … — first run: FAILED (expected) → final run: PASSED
- Unit tests added: <count>, in <test assembly>
- Integration tests added: <count>
- Test gate result: PASSED, <duration>, <total tests>
- Coverage of the module(s): <percent>

## Evidence
- Screenshots / logs / measurements required by the step (paths)

## Deviations from the spec
- None, or each deviation with its reason

## Questions for the planner
- …

## Suggestions (not done)
- …
```

## 6. How the planner verifies

| Check | How |
|---|---|
| Acceptance tests unchanged | Compare the test code with the acceptance tests in the phase document |
| Tests failed first | The report shows a failing first run for each acceptance test |
| Tests are meaningful | Review against `01-testing-standard.md` §5 (test review checklist) |
| Gate passed | Gate output attached |
| Architecture respected | Assembly references, no forbidden patterns (scene lookups, statics, `async void`) |
| Evidence present | Screenshots, logs, measurements as listed in the step |
| Design matched | Screens compared with the approved design cards, on each surface |

If any check fails, the step is reopened with written findings.

## 7. Changing the plan

- Only the planner edits plan documents, after the author agrees.
- A change to a step's requirements or acceptance tests after hand-off is written into the phase document with the date, and the implementer is told.
- Every decision of lasting importance becomes an ADR in `docs/adr/`.
