# Phase 7 — Ready to Share

> Status: Planned · Index: `plan/README.md` · Can start after phase 4. Re-checked by the planner at its start.
> **Action plan:** [ACTION-PLAN.md](ACTION-PLAN.md) — the feature checklist and every step explained with an example, its tests and its sources. Work from it; this README stays the full specification.

## 1. Purpose

Make Lumiere safe and ready for other people: no secrets in builds, licences settled, privacy and consent in place, reviewed by a speech-language therapist, onboarding for new users. Removes the risk of harm or exposure when sharing.

## 2. Goals served

| Goal | Contribution |
|---|---|
| J2, J3 | Sharing with testers; clinical review |
| E6 | Secure services; licence register |
| E7, U7 | Privacy, consent, children's consent by a parent |
| U3, U4, U8 | Reviewed feedback and safety; onboarding per age group |

## 3. Entry criteria

Phase 4 complete.

## 4. Required modules

| Module | Work |
|---|---|
| Online proxy (outside Unity) | Holds keys for AI and other keyed services; rate limits |
| `Lumiere.AI`, `Lumiere.Maps`, other keyed services | Call through the proxy |
| `Lumiere.App`, `Lumiere.Presenters` | Consent, onboarding for others, tester feedback and log sending |
| `Lumiere.Persistence` | Consent records; export and delete already exist |

## 5. Work packages

| # | Step | Requirements | Acceptance tests |
|---|---|---|---|
| 7.1 | Secure services | Proxy; no key in any build | AT-7-01 |
| 7.2 | Licences | Voice (espeak-ng GPL decision), models, maps, texts; register | AT-7-02 |
| 7.3 | Privacy and consent | Consent text, recording choices, parent consent for children, export and delete | AT-7-03, AT-7-04 |
| 7.4 | Clinical review | Therapist reviews feedback, cues, levels, safety | AT-7-05 |
| 7.5 | Onboarding for others | First run per age group | AT-7-06 |
| 7.6 | Tester guide and logs | Install, what to try, feedback, logs | AT-7-07 |
| 7.7 | Beta | Small tester group; feedback loop | AT-7-08 |

## 6. Acceptance tests

| ID | Given | When | Then |
|---|---|---|---|
| AT-7-01 | Release builds for PC and Android | Searched (strings, assets, config) | No API key or secret is found; all keyed calls go through the proxy |
| AT-7-02 | The licence register | Compared with the packages, models, maps and texts in the build | Every item is listed with its licence and the build meets each licence's terms |
| AT-7-03 | A new user | First run | Consent is asked before any recording is kept; the choice is stored and changeable |
| AT-7-04 | A child profile | Set up | A parent must consent; open chat is off until the parent enables it |
| AT-7-05 | The therapist's findings | Applied | Each finding is resolved or recorded as a decision |
| AT-7-06 | A new adult user and a new parent with a child | First run, no help | Each reaches a first completed activity within 5 minutes (observed) |
| AT-7-07 | A tester | Follows the guide | Installs, plays, and sends a log successfully |
| AT-7-08 | The beta | Two weeks | Feedback collected, triaged into the backlog |

## 7. How we make sure the tests are right

- **AT-7-01** uses an automated scan of the built files plus a manual check by the planner.
- **AT-7-02** is checked against the actual dependency list of the build, not the documentation.
- **AT-7-05** is done by a person outside the project.
- **AT-7-06** is observed with real new users, not simulated.

## 8. Exit criteria and verification

All AT-7-xx pass; the author decides to share.

**Achievement:** a build can be given to another person safely.

## 9. Risks

| Risk | Mitigation |
|---|---|
| espeak-ng GPL | Decide in 7.2: meet the terms, switch the voice build, or online voices for shared builds |
| Health data rules | Data on the device; consent; legal advice before wider sharing |
