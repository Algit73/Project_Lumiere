# Action-plan generator

The nine `plan/phase-*/ACTION-PLAN.md` files are **generated** from the data in this folder, so that the shared orientation (section 0) is identical in all of them and every step and test ID matches its phase README.

| File | What it holds |
|---|---|
| `orientation.py` | Section 0 of every action plan: 0.1–0.5 shared (what Lumiere is, goals, architecture, the domain spine, old prototype versus new build); 0.6 where the project stands (date in `AS_OF`); 0.7 per-phase context |
| `steps_phase0_2.py`, `steps_phase3_5.py`, `steps_phase6_8.py` | Per phase: goal, before, after, the feature checklist, and every step (why, what to do, example, done when, tests, sources, status) |
| `generate.py` | Writes the files and checks the IDs against the phase READMEs; exits with code 1 on a mismatch |

**Run:** `python docs/plan/tools/action-plans/generate.py` (from the repository root; plain Python 3, no packages).

**Who edits:** the planner. When a step's status changes, change `status` in the step data (and `AS_OF` and the "now" lines in `orientation.py`), run the generator, and update `STATUS.md` the same way.
