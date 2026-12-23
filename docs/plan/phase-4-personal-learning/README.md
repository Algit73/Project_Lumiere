# Phase 4 — Personal Learning and Lumiere as Assistant

> Status: Planned · Index: `plan/README.md` · Re-checked by the planner at the start of the phase.
> **Action plan:** [ACTION-PLAN.md](ACTION-PLAN.md) — the feature checklist and every step explained with an example, its tests and its sources. Work from it; this README stays the full specification.

## 1. Purpose

Make progress **real and personal**, and Lumiere a daily assistant. Removes the risk that the user practises without measurable, lasting progress.

## 2. Goals served

| Goal | Contribution |
|---|---|
| P1, R1–R7 | Level check, spaced repetition, personal words, honest measures, adaptivity, light motivation, report |
| L1, L4, L6 | Daily plan and advice; Lumiere's six differences; memory |
| U7, U8 | Age-group styles |
| A2, A3 | Reading levels 5–6; role-play levels 3–5 |

## 3. Entry criteria

Phase 2 go. Phase 3 recommended (more evidence sources), not required.

## 4. Required modules

| Module | Work |
|---|---|
| `Lumiere.Learner` | Level check scoring; mastery per skill and word; spaced-repetition schedule; transfer and retention measures; adaptivity; frustration and fatigue signals; report |
| `Lumiere.Assistant` | Memory (profile, interests, goals, hard items); daily plan; weekly review; the six differences complete |
| `Lumiere.Reading` | Levels 5–6; curated library; level rewriting with checks |
| `Lumiere.Dialogue` | Role-play levels 3–5 |
| `Lumiere.UI` | Age-group style variants |
| `Lumiere.Presenters` | Level check, progress screen v2, daily plan, report |

## 5. Work packages

| # | Step | Requirements | Acceptance tests |
|---|---|---|---|
| 4.1 | Level check | Five friendly minutes; naming, understanding, repeating, reading; monthly repeat | AT-4-01 |
| 4.2 | Word schedule | Spaced repetition from evidence | AT-4-02, AT-4-03 |
| 4.3 | Personal words | Add by voice, text or chat, with photos | AT-4-04 |
| 4.4 | Honest measures | Accuracy, cue level, time, transfer, retention per skill | AT-4-05 |
| 4.5 | Adaptivity and frustration | Level moves after 3 good or bad rounds; misses or pauses lead to an easier step, cue or break | AT-4-06, AT-4-07 |
| 4.6 | Profile and memory | Visible and deletable | AT-4-08 |
| 4.7 | Daily plan and advice | From schedule and progress; weekly review | AT-4-09 |
| 4.8 | Six differences | Pronunciation noticed in chat; 3D objects shown; pointing; progress; aphasia-friendly; talk to practice | AT-4-10 |
| 4.9 | Age-group styles | Session length, rewards, tone, themes | AT-4-11 |
| 4.10 | Reading levels 5–6 | Stories, magazine pieces, easy news; curated; rewritten to level and checked | AT-4-12, AT-4-13 |
| 4.11 | Role-play levels 3–5 | Bank, pharmacy, doctor's reception; problems; switched roles | AT-4-14 |
| 4.12 | Progress report | One page for a carer or therapist | AT-4-15 |

## 6. Acceptance tests

| ID | Given | When | Then |
|---|---|---|---|
| AT-4-01 | Recorded answers for the level check | Scored | Levels per skill equal the values the planner computed for that answer set |
| AT-4-02 | A word answered correctly on days 1, 2, 4 (fake clock) | Schedule computed | Next due dates follow the planner's interval table exactly |
| AT-4-03 | A word missed | Schedule computed | Due again the next session; interval reset |
| AT-4-04 | "Add my daughter's name, Sara" by voice | Processed | A personal entry "Sara" with recorded pronunciation; appears in a naming round |
| AT-4-05 | Evidence: practised words and a set of unpractised words, then a week gap | Measures computed | Accuracy, cue level, transfer and retention equal hand-computed values |
| AT-4-06 | Three correct rounds without cues | Next round | Level goes up one step; three misses bring it down one step |
| AT-4-07 | Three misses in a row, or a 30 s pause | Detected | An easier step, a cue or a break is offered; the session still ends on a success |
| AT-4-08 | Memory with 3 items | The user deletes one | It is gone from storage and from the next AI request (golden request file) |
| AT-4-09 | A schedule with 5 due words and a weak skill | Daily plan made | The plan includes the due words and an activity for the weak skill |
| AT-4-10 | A scripted chat (recorded AI, fake speech) | Each difference is triggered | Each of the six behaviours happens once (checklist in the test) |
| AT-4-11 | Age group switched adult → young child | The app restarts | Session length, rewards, tone and themes change as in `EXPERIENCE.md` §2; adult content never shown to the child and vice versa |
| AT-4-12 | A news item rewritten to level 3 (recorded AI) | Checked | Passes the level limits and safety rules; if not, it is not shown |
| AT-4-13 | A distressing topic | Library filtered | Hidden by default; visible only if the user chooses it |
| AT-4-14 | Lost-card script, level 4 | Played with fake recognition | Goal reached; problem slots filled; switched-role variant playable |
| AT-4-15 | Two weeks of evidence | Report generated | One page with per-skill change, retention, words practised, matching hand-computed values |

## 7. How we make sure the tests are right

- **The planner supplies the numbers:** interval table, level-check scoring and expected measures are written in the test data by the planner, worked out by hand.
- **Break it on purpose:** change the interval formula (AT-4-02 fails); ignore cue level in mastery (AT-4-05 fails); keep a deleted memory (AT-4-08 fails).
- **Real use check:** two weeks of the author's use; the progress screen is compared with the author's own sense of progress.
- **AI safety and level:** AT-4-12 runs live once at phase exit on 20 new texts; the author reviews 5.

## 8. Exit criteria and verification

All AT-4-xx pass; two weeks of use show per-skill change and retention; daily plan reflects what was hard; reading works up to easy news.

**Achievement:** progress that is real, personal and visible; Lumiere plans each day.

## 9. Risks

| Risk | Mitigation |
|---|---|
| Measures that look good but mean little | Transfer and retention measured, not only accuracy |
| Memory and privacy | Visible and deletable; stored on the device |
