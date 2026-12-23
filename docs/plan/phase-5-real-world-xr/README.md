# Phase 5 — AR on Phone and Tablet, and the Real World

> Status: Planned · Index: `plan/README.md` · Re-checked by the planner at the start of the phase.
> **Action plan:** [ACTION-PLAN.md](ACTION-PLAN.md) — the feature checklist and every step explained with an example, its tests and its sources. Work from it; this README stays the full specification.
> Rewritten 2026-12-17: **3D comes first** (phases 1–4 are 3D only); AR on phone and tablet starts here, once the 3D experience is right. XR headsets are phase 8.

## 1. Purpose

Bring the same places and activities into **AR on phones and tablets**: put a scene on a table or any surface and investigate it; let characters appear in the user's real surroundings; recognise real objects and their twins; show the 3D map on the table. Removes the risk that AR is too heavy, unreliable, or needs separate code.

## 2. Goals served

| Goal | Contribution |
|---|---|
| W6 | AR view on phone and tablet; switching AR ↔ 3D keeping state |
| W8 | Investigating a placed scene in AR (walk around it, tap, inspect) |
| W5 | The 3D map on the table in AR |
| W7, R3 | Real objects and their twins; own objects as personal words |
| W10 | The mechanism for characters (later pets) appearing in the real surroundings |
| E8 | The same scenes, activities and code run in AR with no feature-specific AR code |
| T3, AX-X | Phone budget and comfort in AR |

## 3. Entry criteria

Phase 2 go, and the 3D experience on PC, tablet and phone accepted by the author ("everything for that part OK").

## 4. Required modules

| Module | Work |
|---|---|
| `Lumiere.Views` | AR view rig on phone and tablet (AR Foundation): surface detection, placing the scene root, resize, rotate, move, re-place; AR ↔ 3D switch keeping state |
| `Lumiere.World` | Environment understanding service: detected floors, tables, free spots; "where can something appear" queries |
| `Lumiere.Interaction` | AR pointer (tap on the screen ray-cast into the placed scene); "no physical movement" in AR = turn and move the scene by touch |
| `Lumiere.Vision` | New: detection in scan mode; label → entity mapping |
| `Lumiere.Maps` | New: map tiles, places, attribution; flat map and 3D map presenters |
| `Lumiere.Models` | Scheduler covers AR tracking and detection |

## 5. Work packages

| # | Step | Requirements | Acceptance tests |
|---|---|---|---|
| 5.1 | AR placement | Find a surface; place the scene on a table or any surface; pinch to resize, twist to turn, drag to move, re-place; tips shown while scanning | AT-5-01, AT-5-02 |
| 5.2 | AR ↔ 3D switch | One button or asking Lumiere switches between AR and 3D (first person) at any time; the activity continues | AT-5-03 |
| 5.3 | Investigate in AR | Walk around the placed scene with the device, look closer by moving nearer; tap objects; every activity of phases 2–4 works in AR; with "no physical movement" the scene turns and moves by touch instead | AT-5-04, AT-5-05 |
| 5.4 | Characters appear in the room | Environment understanding finds the floor and free spots; a character appears at a natural spot (no placing); first used for Lumiere's welcome; **pets later** (details to define) | AT-5-06 |
| 5.5 | Detection spike | On-device detector with a permissive licence | AT-5-07 |
| 5.6 | Real objects and twins | Scan mode; twins placed on real objects; own objects become personal words | AT-5-08, AT-5-09 |
| 5.7 | Real view | The user's room with Lumiere and twins | AT-5-10 |
| 5.8 | Map spike | Google photorealistic 3D tiles via Cesium for Unity, or another provider: speed, memory, cost, terms | AT-5-11 |
| 5.9 | The map in each view | **AR: the 3D map on the table**; **immersive 3D** (first person, or a 3D map view on PC and devices): explore the map in 3D; **otherwise a flat map** | AT-5-12, AT-5-13 |
| 5.10 | Budget check | AR session with voice and recognition, one heavy model at a time | AT-5-14 |

## 6. Acceptance tests

| ID | Given | When | Then |
|---|---|---|---|
| AT-5-01 | A phone and a tablet, a normal table | AR starts | A surface is found within 10 s in normal light (10 trials); tips guide the user while scanning |
| AT-5-02 | The scene placed | Resized, turned, moved, re-placed | Each works with one hand; the scene stays anchored (drift ≤ 2 cm after walking around the table, measured) |
| AT-5-03 | A naming round in AR | Switched to 3D and back, by button and by asking Lumiere | Same round, same prompt, nothing lost |
| AT-5-04 | Each activity of phases 2–4 | Played in AR | Completes with tap, text and voice; evidence identical in shape to 3D |
| AT-5-05 | "No physical movement" on | AR investigate | The scene turns and moves by touch; the user never has to walk |
| AT-5-06 | A room with a floor and a table | A character is asked to appear | It appears on a free spot of the floor or table, not inside furniture (10 trials) |
| AT-5-07 | 10 kitchen objects, 5 photos each | Detection | ≥ 80% correct label; model licence recorded in the register |
| AT-5-08 | A detected cup | Scan completes | Its twin is placed within 5 cm of the real cup (10 trials) |
| AT-5-09 | A detected own object | Confirmed by the user | It becomes a personal word and appears in a naming round |
| AT-5-10 | The real view | Opened | Lumiere and twins appear anchored; drift ≤ 5 cm after walking around |
| AT-5-11 | Chosen map provider | 15-minute map session on the phone | ≥ 30 fps median; memory and data use recorded; cost per session estimated; terms noted |
| AT-5-12 | The map | Opened in AR, in immersive 3D, and in a plain screen view | AR: on the table; immersive 3D: explorable in 3D; plain: flat map — attribution always visible |
| AT-5-13 | A marked place on the map | Selected in each view | Lumiere tells about it; it can be named like any entity |
| AT-5-14 | 30-minute AR session with recognition and voice | Run on the phone | Only one heavy model active at a time (scheduler log); ≥ 30 fps median; no thermal warning |

## 7. How we make sure the tests are right

- **Thresholds written before the spikes** (this table).
- **Same tests, new view:** AT-5-04 re-runs the phase 2–4 flow tests in the AR view; any AR-specific code that a feature needed is a finding (`ARCHITECTURE.md` §2c).
- **Measured distances** with a ruler and raw logs for AT-5-02, AT-5-08, AT-5-10.
- **Break it on purpose:** disable the scheduler (AT-5-14 log must show overlap and the test must fail).

## 8. Exit criteria and verification

All AT-5-xx pass on a phone and a tablet; ADRs for detection and map; licences recorded.

**Achievement:** the same Lumiere, places and activities in AR on phone and tablet; the map on the table; real objects with twins.

## 9. Risks

| Risk | Mitigation |
|---|---|
| Poor light or plain surfaces stop tracking | Scanning tips; easy switch back to 3D |
| AR heat on phones | Budget check; lower quality tier in AR |
| Map cost or terms | Spike first; another provider if needed |
| Detector licences | Permissive licence required (AT-5-07) |
