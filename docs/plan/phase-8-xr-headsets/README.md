# Phase 8 — XR Headsets

> Status: Planned (last) · Index: `plan/README.md` · Added 2026-12-17. Headsets come **last** because each headset platform differs and that makes planning hard; but they are **included in the designs from the start** (headset frames on the board), so nothing has to be redesigned.
> **Action plan:** [ACTION-PLAN.md](ACTION-PLAN.md) — the feature checklist and every step explained with an example, its tests and its sources. Work from it; this README stays the full specification.

## 1. Purpose

Bring Lumiere to XR headsets: the user is inside the place at life size, explores and inspects everything with hands or controllers, and moves by walking, teleport or turning — with the same code, content and activities as on PC, phone and tablet. Removes the risk that headsets need a separate app.

## 2. Goals served

| Goal | Contribution |
|---|---|
| T1 | XR headsets as a platform |
| W8 | Life-size places; inspect with hands or controllers |
| W9 | Walking (passthrough or cleared space), teleport, turning; "no physical movement" |
| A5 | Hand input (point, pinch, grab) where the headset supports it |
| E8 | One code base: a headset rig and input sources, no feature-specific headset code |

## 3. Entry criteria

Phases 1–5 complete (3D and AR proven). Phase 7 may run before or alongside.

## 4. Required modules

| Module | Work |
|---|---|
| `Lumiere.Views` | Headset rig (OpenXR) over the same scenes: tabletop, life-size fully virtual, life-size over the real room |
| `Lumiere.Interaction` | Controllers and native hand tracking (XR Hands) as pointer sources; grab, turn, open, put down; locomotion (walk, teleport, snap turn) with "no physical movement" and cleared-space checks |
| `Lumiere.UI` | World-space panels from the existing headset designs |
| `Lumiere.Hands` | Gestures on top of native hand tracking |

## 5. Work packages

| # | Step | Requirements | Acceptance tests |
|---|---|---|---|
| 8.1 | Headset platform choice | Which headsets first (for example OpenXR devices), what each supports (passthrough, hands, controllers); ADR | AT-8-01 |
| 8.2 | Headset rig | Same scenes and activities through the headset rig; world-space panels; Lumiere's orb in the space | AT-8-02 |
| 8.3 | Input | Controllers, gaze + select, native hands (point, pinch with hold, grab) | AT-8-03, AT-8-04 |
| 8.4 | Movement modes | Walk in my room (passthrough), walk in a clear space (check, edge warnings), seated (teleport, snap turn); first-time choice; "no physical movement" | AT-8-05, AT-8-06 |
| 8.5 | Life-size places and inspecting | Find by going there and pointing or picking up; inspect objects with named parts; the bank at life size | AT-8-07, AT-8-08 |
| 8.6 | Comfort and budget | 30-minute session; comfort settings | AT-8-09 |

## 6. Acceptance tests

| ID | Given | When | Then |
|---|---|---|---|
| AT-8-01 | Candidate headsets | Compared | ADR records the choice, capabilities and gaps |
| AT-8-02 | The phase 2–4 flow tests | Run with the headset rig | They pass with no feature-specific headset code (planner inspects the diff) |
| AT-8-03 | Normal room light | 50 pinches and 50 points at targets | ≥ 90% pinches detected; ≥ 85% points hit the intended target |
| AT-8-04 | Recorded hand sequences (pinch, no pinch, tremor) | Fed to the gesture logic | Pinch with hold detected; tremor does not trigger |
| AT-8-05 | "No physical movement" on | A life-size place opens | Walking modes not offered; teleport and turning work; setting holds after restart |
| AT-8-06 | "Walk in a clear space" | Space check, then walking near the edge | The check must pass first; Lumiere warns before the edge (measured) |
| AT-8-07 | "Find the kettle" at life size | Pointed at or picked up | Either answers the round; evidence as understanding |
| AT-8-08 | The kettle | Picked up, turned, lid opened, put back | Works with controllers and hands; parts named |
| AT-8-09 | 30-minute session | Run on the headset | Frame rate at the headset's target; no comfort warnings; session reminder works |

## 7. How we make sure the tests are right

Recorded hand data for gesture logic (AT-8-04); the same flow tests as every other platform (AT-8-02); measured distances for walking checks (AT-8-06).

## 8. Exit criteria

All AT-8-xx pass on the chosen headset(s).

**Achievement:** Lumiere on XR headsets with the same code and content as every other platform.
