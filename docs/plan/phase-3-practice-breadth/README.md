# Phase 3 — Practice Breadth

> Status: Planned · Index: `plan/README.md` · Re-checked by the planner at the start of the phase.
> **Action plan:** [ACTION-PLAN.md](ACTION-PLAN.md) — the feature checklist and every step explained with an example, its tests and its sources. Work from it; this README stays the full specification.

## 1. Purpose

Show the engines generalize: six games, a smart Home, Reading Room basics, the first role-plays and the pronunciation coach, all on one activity engine. Removes the risk that each new kind of practice needs its own code.

## 2. Goals served

| Goal | Contribution |
|---|---|
| A1 | Six games, each with producing and understanding modes |
| A2, S3, S6 | Reading Room levels 1–4 |
| A3, S9 | Dialogue engine and first role-plays, with role switch |
| A4, S5 | Vowel chart and one highlighted sound |
| W3, W4 | Every Home object intelligent; characters to talk to |
| S1, S2, S7, S8 | Naming, understanding, describing and categories, sequencing |
| E1, E2 | New activity and role-play added by content alone |

## 3. Entry criteria

Phase 2 go decision; designs for this phase's screens approved on every surface.

## 4. Required modules

| Module | Work |
|---|---|
| `Lumiere.Activities.Find`, `.Match`, `.Sort`, `.Tell`, `.Manipulate` | New activity definitions and presenters |
| `Lumiere.Activities` | Multi-step instructions; sequencing rounds; "tell it back" answers |
| `Lumiere.World` | Affordances for "use it" (open, switch on); place targets for manipulation |
| `Lumiere.Dialogue` | New: dialogue engine (scripted + AI turns, goals, slots, scaffold levels, role switch) |
| `Lumiere.Reading` | New: texts, segmentation, read-along timing, tap-a-word, questions |
| `Lumiere.Pronunciation` | Vowel formants and chart data; phoneme scoring (approach from 0D.2) |
| `Lumiere.Presenters` | Reader, word card, role-play goal card and phrase choices, vowel chart |
| `Scenarios/Home`, `Scenarios/ServiceCounter` | All Home objects profiled; a reusable counter set |

## 5. Work packages

| # | Step | Requirements | Acceptance tests |
|---|---|---|---|
| 3.0 | Practice hub | Practise one skill or activity on its own, grouped by what is practised; new activities appear without code changes | AT-3-16 |
| 3.1 | Find | Producing and understanding modes | AT-3-01 |
| 3.2 | Match attributes | "Something red": pick or name | AT-3-02 |
| 3.3 | Sort categories | 6 objects, two categories, by spoken or written category | AT-3-03 |
| 3.4 | Story telling | Short story, questions, order pictures, tell it back | AT-3-04 |
| 3.5 | Manipulate | Select object then place; 2-step at higher level | AT-3-05 |
| 3.6 | Smart Home | Every object profiled; What is it? / Say its name / Use it | AT-3-06 |
| 3.7 | Talking with characters | Voice or text; in character; aphasia-friendly; know nearby objects | AT-3-07 |
| 3.8 | Reading Room shell | Shelf by level; reader; read-along; tap a word | AT-3-08, AT-3-09 |
| 3.9 | Reading levels 1–4 | Letters, words, sentences, everyday texts with a question each | AT-3-10 |
| 3.10 | Dialogue engine and counter | Goal card, fading help, whisper cue, success, summary | AT-3-11, AT-3-12 |
| 3.11 | First role-plays | Coffee, bread, cash; one with roles switched | AT-3-13 |
| 3.12 | Pronunciation coach | Vowel chart; one highlighted sound; listen again | AT-3-14 |
| 3.13 | Content-only addition | One activity variant and one role-play by content alone | AT-3-15 |
| 3.14 | Inspect up close | Any Home object can be picked up and turned; parts named; on PC and tablet by dragging or turn buttons, in XR by grab or gaze + tap | AT-3-17 |

## 6. Acceptance tests

| ID | Given | When | Then |
|---|---|---|---|
| AT-3-01 | Find in Home, understanding mode "find the kettle" | The user selects it | Correct; evidence skill = understanding; producing mode asks to name it |
| AT-3-02 | Objects with colours in the pack | "Something red" | Only red objects are accepted; naming mode accepts any red object's name |
| AT-3-03 | 6 objects, categories "food" / "not food" | All sorted | Each placement scored; wrong ones get a cue; evidence skill = categories |
| AT-3-04 | A 4-line story | Pictures put in order | Correct order accepted; one swap gets a cue; retelling by voice or text recorded |
| AT-3-05 | "Put the cup on the table" | Cup, then table selected | Done; level 2 "cup on the table, then the plate in the sink" needs both |
| AT-3-06 | Every Home object | Selected | Three actions shown; "Use it" only where the profile has that affordance |
| AT-3-07 | Charles near the kitchen table | Asked "what is on the table?" (recorded AI) | Reply names real nearby objects, in ≤ 12-word sentences, in character |
| AT-3-08 | A level-4 text | Read-along at speed 0.75 | Each word highlights within 150 ms of its spoken start (timing file) |
| AT-3-09 | Tap "receipt" | Word card | Simple meaning, picture, hear, say it, add to practice — added word appears in the schedule |
| AT-3-10 | Levels 1–4 content | Validated | Each text is within its level's limits (sentence length, word frequency) |
| AT-3-11 | The coffee script at scaffold level 1 | The user picks sentences | Goal reached; summary lists two phrases to practise |
| AT-3-12 | Scaffold level 3 (free answers) with fake recognition "a coffee please" | Turn evaluated | Slot "item = coffee" filled; goal progresses |
| AT-3-13 | Cash script with roles switched | The user plays the employee | The character plays the customer; success rules use the employee's slots |
| AT-3-14 | Recorded attempt with a changed vowel | Coach runs | The vowel chart shows the attempt away from the target; one sound is highlighted; model and slow replay offered |
| AT-3-15 | A new role-play file and a new activity variant | Added with no code change | Both validate, appear in the menu and are playable |
| AT-3-16 | Activities defined in content | The practice hub opens | Every activity appears under its skill group; a new activity added by content appears without a code change; daily practice picks from the same list |
| AT-3-17 | The kettle on each surface | Inspected | It can be turned all the way round; looking at or selecting a part names it (shown and spoken); "put it back" returns it to its place |

## 7. How we make sure the tests are right

- **Break it on purpose:** remove a slot rule (AT-3-12 fails), loosen level limits (AT-3-10 fails), drop the affordance check (AT-3-06 fails).
- **Timing measured, not assumed:** AT-3-08 uses a recorded timing file from a real read-along run.
- **Pronunciation known answers:** AT-3-14 uses the recorded set from spike AT-0-05/06 with known changed sounds.
- **Content-only proof:** AT-3-15 is verified by the planner by checking the commit touches only content files.
- **Speech benchmark** re-run if the pronunciation model changes.

## 8. Exit criteria and verification

All AT-3-xx pass; device run 30 minutes within budget; exploratory checklist on every surface; AT-3-15 commit inspected.

**Achievement:** six games, a smart Home, reading up to short everyday texts, the first role-plays and the pronunciation coach on one engine.

## 9. Risks

| Risk | Mitigation |
|---|---|
| Free-answer role-play recognition | Fading help keeps sentence choices available; slots matched tolerantly |
| Read-along sync on the phone | Timing measured in AT-3-08 |
