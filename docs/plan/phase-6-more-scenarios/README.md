# Phase 6 — More Scenarios

> Status: Planned · Index: `plan/README.md` · Re-checked by the planner at the start of the phase, and before each scenario.
> **Action plan:** [ACTION-PLAN.md](ACTION-PLAN.md) — the feature checklist and every step explained with an example, its tests and its sources. Work from it; this README stays the full specification.

## 1. Purpose

Grow the world with new real-life places, mostly as content. Removes the risk that every new place is expensive. This is also the real test of the architecture (`ARCHITECTURE.md` §10).

## 2. Goals served

| Goal | Contribution |
|---|---|
| W1, W2 | City streets, shops and services, school, farm, transport and driving |
| W4 | Characters' problems and missions across places |
| E1, E2 | Scenarios added as content packs; content pipeline |
| A1–A3 | Activities, texts and role-plays per place |

## 3. Entry criteria

Phase 3 complete (activity, reading and dialogue engines proven).

## 4. Required modules

| Module | Work |
|---|---|
| `Lumiere.Content` | Content pipeline: AI-assisted drafts, review step, validation |
| `Lumiere.Assistant`, `Lumiere.Dialogue` | Missions across places |
| `Scenarios/<Name>` | One content pack per scenario |
| Engines and services | **No changes expected.** A needed change becomes a general feature, decided by the planner |

## 5. Work packages

| # | Step | Requirements | Acceptance tests |
|---|---|---|---|
| 6.1 | Content pipeline | Drafts of entities, words, texts, scripts by AI; reviewed by the author before use; validated | AT-6-01 |
| 6.2 | City streets | Signs, directions, places; linked to the map | AT-6-02, AT-6-03 |
| 6.3 | Shops and services | Shop, café, pharmacy, post office, bank, doctor's reception | AT-6-02, AT-6-03 |
| 6.4 | School | Classroom objects, instructions, reading | AT-6-02, AT-6-03 |
| 6.5 | Farm | Animals, food, nature | AT-6-02, AT-6-03 |
| 6.6 | Transport and driving | Tickets, timetables, road signs, asking the way | AT-6-02, AT-6-03 |
| 6.7 | Missions | A character's problem solved across two places | AT-6-04 |

## 6. Acceptance tests (apply to each scenario)

| ID | Given | When | Then |
|---|---|---|---|
| AT-6-01 | An AI draft of 20 entities | Pipeline runs | Drafts are marked "unreviewed" and cannot be used until approved; approved ones validate |
| AT-6-02 | The scenario's commit | Inspected | Only content and art files changed; no engine or service code (or a planner-approved general feature) |
| AT-6-03 | The scenario pack | Validated and played | Every place has at least one activity, one text and one role-play; all age and level tags present; playable on every surface |
| AT-6-04 | A mission "help Sophie get what she needs for breakfast" | Played | Steps in Home and the shop; completed; evidence recorded for each step |

## 7. How we make sure the tests are right

- **The planner inspects** each scenario commit for AT-6-02.
- **Content validators** grow with each scenario (new rules for new content kinds) and are themselves tested with broken examples.
- **The author reviews** a sample of AI-drafted content in every scenario.

## 8. Exit criteria and verification (per scenario)

AT-6-02 and AT-6-03 pass; exploratory session in the new place on every surface; device run within budget.

**Achievement per scenario:** a new real-life place, added as content.

## 9. Risks

| Risk | Mitigation |
|---|---|
| Content volume | Pipeline with review; reuse of activity types |
| Art time per scenario | Shared low-poly kit; service counter set reused |
