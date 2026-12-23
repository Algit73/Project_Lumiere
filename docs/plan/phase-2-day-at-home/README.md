# Phase 2 — A Day at Home

> Status: Planned · Index: `plan/README.md`
> **Action plan:** [ACTION-PLAN.md](ACTION-PLAN.md) — the feature checklist and every step explained with an example, its tests and its sources. Work from it; this README stays the full specification.

## 1. Purpose

Prove the core practice loop is **meaningful**, in one place, in depth: Lumiere, naming and understanding by text and voice, cues, "say it", progress. Removes the risk that the core loop does not help. Ends with a week of the author's real use and a go/no-go.

## 2. Goals served

| Goal | Contribution |
|---|---|
| P1 | First real evidence of practice and progress |
| L1, L3, L5 | Lumiere greets, chats by text and voice, starts activities and changes settings |
| A1, A4–A6 | Naming and "show me" activities; say it; all answer types; cue ladder |
| R2, R4, R6 | Words come back; progress per skill; light points |
| W2, W3, W6 | Home pack; selectable objects; 3D view and first person (AR comes in phase 5) |
| T3, T6 | Phone budget; every surface |

## 3. Entry criteria

Phase 1 exit verified; phase 2 mocks approved (0B.8).

## 4. Required modules

| Module | Work in this phase |
|---|---|
| `Lumiere.Activities.Naming`, `Lumiere.Activities.ShowMe` | New activity definitions and presenters |
| `Lumiere.Activities` | Round types for producing and understanding; say-it step |
| `Lumiere.Pronunciation` | Pitch curve output for display |
| `Lumiere.Assistant` | Greeting, today's practice, chat, actions (start activity, text size, speed), stepping in after unsuccessful tries, walkthrough |
| `Lumiere.AI` | Templates: greeting, chat, cue wording; tools for the actions |
| `Lumiere.Learner` | Progress per skill; simple "next day" repeat of missed words |
| `Lumiere.Presenters` | Activity frame, answer area, say-it, chat panel, progress screen, session summary, object card |
| `Scenarios/Home` | Home content pack for this phase |

## 5. Work packages

| # | Step | Size | Requirements | Acceptance tests |
|---|---|---|---|---|
| 2.1 | Home content pack | M | Profiled entities for the objects used, linked to the lexicon, tags | AT-2-01 |
| 2.2 | Naming activity | M | Producing mode; all answer types; **help from Lumiere** (offer after a pause; **comes in by itself after 1 or 2 unsuccessful tries**; cue on tapping the orb; no help button); feedback | AT-2-02, AT-2-03, AT-2-19 |
| 2.3 | "Show me" activity | M | Understanding mode: hear or read a word, pick the object | AT-2-04 |
| 2.4 | Say it | M | Word check and pitch curve; model; **speed Slower / Normal / By sound; slows down by itself after two misses or two "listen again"**; speed remembered | AT-2-05, AT-2-15 |
| 2.5 | Lumiere v1 | L | Greeting; today's practice; chat by text and voice; actions | AT-2-06, AT-2-07, AT-2-08 |
| 2.6 | Selecting objects | S | Object card: name, picture, hear it | AT-2-09 |
| 2.7 | Summary and progress v1 | M | **Summary told by Lumiere** (shown and spoken), a few stats, questions by text or voice; progress analysis per skill against the user's own past; **positive tone, real achievements in bold, no comparison** | AT-2-10, AT-2-16, AT-2-17 |
| 2.8 | Words come back | S | A word missed today is offered first tomorrow | AT-2-11 |
| 2.9 | All 3D surfaces | M | PC (mouse and keyboard), tablet (both orientations), phone (portrait first, landscape with fallbacks); 3D view and first person (look by moving the device or dragging) | AT-2-12 |
| 2.10 | Phone performance run | S | 30 minutes in 3D | AT-2-13 |
| 2.11 | A week of use, go/no-go | — | Author uses it daily for 7 days | AT-2-14 |
| 2.12 | Today's practice | M | Lumiere composes a short daily mix of activities; finishing one is a daily achievement shown on Home | AT-2-18 |
| 2.13 | Walkthrough by Lumiere | M | Four steps on first use (who Lumiere is; how to answer, with one real try; how help works; where today's practice and settings are); spoken and shown; skip; replay from the panel | AT-2-20, AT-2-21 |

## 6. Acceptance tests

| ID | Given | When | Then |
|---|---|---|---|
| AT-2-01 | The Home pack | Validated | Every object used in phase 2 has a full profile linked to a lexicon entry with adult age tags |
| AT-2-02 | A naming round for "kettle" | The user answers by text, voice, tap and picture in four rounds | All four are scored; evidence has the right modality |
| AT-2-03 | The user does not answer for 8 s (fake clock), then taps Lumiere twice | — | Lumiere offers help once; the taps give cue 1 (use) then cue 2 (category); with the AI offline the cue texts come from content |
| AT-2-04 | "Show me the cup" (spoken and written) | The user selects the plate, then the cup | First is gently corrected with a cue; second is correct; evidence skill = understanding |
| AT-2-05 | A correct answer | Say it runs with fake analysis "close" | Shows "close", plays the model, offers slow replay; no score shown for the adult default style |
| AT-2-06 | First open of the day | The app starts | Lumiere greets by name and offers today's practice in ≤ 3 short sentences (recorded AI reply checked by the language rule) |
| AT-2-07 | Chat "let's name some things" (text) and the same by voice | Sent | The naming activity starts both times |
| AT-2-08 | Chat "make the text bigger" | Sent | Text size increases one step; Lumiere confirms in one short sentence |
| AT-2-09 | Any pack object | Selected by each pointer | Its card shows name, picture and a hear button that speaks the name |
| AT-2-10 | Evidence for 3 sessions | Progress screen opens | Per-skill accuracy and cue level match values computed in the test |
| AT-2-11 | "Kettle" missed on day 1 (fake clock) | Day 2 practice starts | "Kettle" is among the first three items |
| AT-2-12 | Each 3D surface | The journey "a naming session" | Completes on PC, tablet (both orientations), phone portrait and phone landscape, in the 3D view and in first person; screenshots match the mocks |
| AT-2-13 | A mid-range phone | 30-minute scripted session in 3D | ≥ 30 fps median, no crash, no thermal warning, memory within budget |
| AT-2-14 | Seven days of use | Review with the author | Author answers: Was it useful? What was annoying? Did progress feel real? Go or no-go recorded |
| AT-2-15 | A "Say it" attempt scored "close" twice in a row | A third attempt starts | The model plays one step slower and Lumiere says so; choosing "Normal" restores it; the choice is remembered next session |
| AT-2-16 | A finished session | The summary appears | Lumiere's text is shown and spoken; it names at least one real achievement in bold; asking "what was hard?" by text and by voice gets an answer |
| AT-2-17 | All summary, progress and Lumiere texts for 20 recorded sessions, including weak ones | Checked by the tone rules | No comparison with other people, no ranking, no negative wording (word list); every summary contains a positive statement |
| AT-2-18 | A new day (fake clock) | Home opens | Today's practice shows 2–4 activities; finishing one marks it as a daily achievement; all done shows a short celebration |
| AT-2-19 | "Step in after" set to 2 (default) | The user gives two wrong answers | Lumiere comes in by itself with the next cue ("Let's do it together…"); tried answers fade; set to 1, it comes after one; set to "only when I ask", it never comes by itself |
| AT-2-20 | First launch | The app opens | The walkthrough starts; each step is spoken and shown; step 2 needs one real answer (any type); "Skip" ends it at any step; it does not start again on the next launch |
| AT-2-21 | After the walkthrough | "Show me around" is chosen in Lumiere's panel, and by voice | The walkthrough replays from step 1 |

## 7. How we make sure the tests are right

- **Recorded AI replies** for AT-2-06 to AT-2-08 are reviewed by the planner before becoming golden files; a live run is done once at phase exit.
- **Break it on purpose:** remove the offline cue texts (AT-2-03 must fail); break the "next day" ordering (AT-2-11 must fail).
- **Progress values** in AT-2-10 are computed by hand in the test, not by calling the code under test.
- **Real use** (AT-2-14) checks what automated tests cannot: whether it helps. The session logs of the week are kept for review.

## 8. Exit criteria and verification

| Exit criterion | Evidence |
|---|---|
| AT-2-01 to AT-2-13 pass | Gate result; screenshots; device measurement file |
| A week of use reviewed | AT-2-14 notes; session logs |
| **Go/no-go** | Decision recorded in this document |

**Achievement:** a meaningful daily practice loop at Home, by text and voice, on every surface, with real progress evidence.

## 9. Risks

| Risk | Mitigation |
|---|---|
| AI replies too long or complex | Language rule in the gateway; AT-2-06 checks it |
| Recognition fails often in real use | Every answer also by text and tap; recognition failures logged for phase 3 tuning |
