# Spike <ID> — <title>

> Copy this file to `reports/<ID>.md` (for example `reports/0D.1.md`). Spikes have no test gate (it is built in step 1.2), so this template replaces the normal step report of `plan/00-working-agreement.md` §5.

Status: done | blocked | partial
Date:
Branch / commit:

## 1. The question
One sentence: what this spike had to find out (from `plan/phase-0-define/handoff-0D.md`).

## 2. Set-up
| | |
|---|---|
| Devices | PC (CPU, RAM, OS) · Pixel 10 (Android version, build number) |
| Unity, plugins | Unity version · sherpa-onnx plugin version · other packages with versions |
| Models | Name · file name · size on disk · quantisation · where it came from (URL) · licence |
| Online | OpenAI model IDs and endpoints (never the key) |
| Settings | Threads, provider (CPU), sample rate, timeouts, anything else that changes the result |
| Material | Spike-kit files used, recordings count from the manifest |

## 3. Results against the thresholds
| Test | Measured | Target | Pass? |
|---|---|---|---|
| AT-0-xx | | | |

Raw files: `reports/<ID>/…` (list them). `summary.json` holds the same numbers.

## 4. What we saw
Patterns behind the numbers: which items failed and why, surprises, how it felt to use on the phone.

## 5. Proposed decision (draft ADR)
- **Proposal:** the option to choose, and the fallback.
- **Options compared:** each with its key numbers.
- **Consequences:** what it means for phase 1 (steps, modules, budgets).
- ADR number: <0008–0011>, written as `adr/<number>-<title>.md` with status *Proposed*.

## 6. Deviations from the hand-off
None, or each one with its reason.

## 7. Questions for the planner
- …

## 8. Time spent
About … hours. Spike code location: `Assets/Spikes/<ID>/` (throw-away; deleted in step 1.1).
