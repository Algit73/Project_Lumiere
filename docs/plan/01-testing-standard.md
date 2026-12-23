# Testing Standard

> How Lumiere is tested, and how we make sure the tests themselves are right. Applies to every phase; each phase document adds its specific checks.

## 1. Test levels

| Level | Tool | What it covers | Speed | Runs |
|---|---|---|---|---|
| **Unit** | Unity Test Framework, EditMode (NUnit) | Plain-C# logic in Core, Services and Engines | Milliseconds each | Test gate |
| **Integration** | Unity Test Framework, PlayMode, with fakes | Flows across modules (prompt → answer → feedback → evidence) | Seconds each | Test gate |
| **Content** | EditMode validators | Every content asset is valid (schemas, references, levels, tags) | Seconds | Test gate |
| **Acceptance** | EditMode or PlayMode, written from the planner's Given/When/Then | The step's required behaviour | Varies | Test gate |
| **AI evaluation** | EditMode suite with recorded replies; live mode on demand | AI replies: schema, language level, safety, staying in role | Recorded: fast; live: minutes | Recorded in gate; live when prompts or models change |
| **Speech benchmark** | Script over recorded audio sets | Recognition and pronunciation accuracy | Minutes | When a speech model or setting changes |
| **Device run** | Scripted session on the phone (and PC) | Frame time, memory, temperature, stability | 20–30 minutes | Per phase exit, and when a heavy feature is added |
| **Exploratory** | Checklist by the author | Real use on each surface and input | 20–60 minutes | Per phase exit |

## 2. The local test gate (specification, step 0C.5)

Decided in ADR 0006. Built by the implementer in step 1.2.

**Scripts.** `tools/test-gate.ps1` (Windows, primary) and `tools/test-gate.sh` (same behaviour), run from the repository root. The Unity editor must be closed (Unity allows one instance per project); the script says so and stops if the project is open.

**What it runs, in order**

| # | Suite | How | Fails the gate when |
|---|---|---|---|
| 1 | EditMode tests: unit, acceptance, **architecture** (assembly references, no device checks in feature code, no legacy references), **content validation** (the rules of `plan/phase-0-define/content-model/validate.py`), **recorded AI evaluations** | `Unity -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -testResults <out>/editmode.xml -logFile <out>/editmode.log -enableCodeCoverage -coverageResultsPath <out>/coverage -coverageOptions "assemblyFilters:+Lumiere.*;generateAdditionalMetrics"` | Any test fails or errors |
| 2 | PlayMode tests: flow and integration tests with fakes | `Unity -batchmode -projectPath . -runTests -testPlatform PlayMode -testResults <out>/playmode.xml -logFile <out>/playmode.log` | Any test fails or errors |
| 3 | Coverage check | Read the coverage summary | Core or an engine assembly below 80% line coverage |
| 4 | Secrets check | Scan changed files for key patterns (`sk-`, private keys) | Any match |

**Output**
- One line on the console: `GATE PASSED <tests> tests in <m:ss>` or `GATE FAILED <n> failing` followed by each failing test and its message.
- A result file `test-results/gate-<date>-<time>.json`:

```json
{ "gate": "PASSED", "commit": "<hash>", "unity": "6000.3.x", "started": "<ISO time>", "durationSec": 412,
  "suites": [ { "name": "EditMode", "total": 512, "passed": 512, "failed": 0, "skipped": 0 },
              { "name": "PlayMode", "total": 38, "passed": 38, "failed": 0, "skipped": 0 } ],
  "coverage": { "Lumiere.Core": 0.91, "Lumiere.Activities": 0.84 },
  "failures": [] }
```

- Exit code 0 when passed, 1 when failed, 2 when the gate could not run (editor open, Unity not found).

**Budget.** Under 10 minutes on the author's PC. If it grows beyond that, slow tests move to a "nightly" category that the gate runs only with `-Full`.

**No network.** The gate uses fakes and recorded data only; it must pass with the network off.

**Reporting.** Every step report attaches the result file and pastes the console line (`00-working-agreement.md` §5).

## 3. Rules for writing tests

1. **Arrange / Act / Assert** with one behaviour per test. Name: `<Unit>_<Situation>_<Expected>`, for example `AnswerMatcher_MisspelledTarget_AcceptedAndSlipRecorded`.
2. **Deterministic.** No real time (inject a clock), no randomness without a fixed seed, no network, no real microphone or speaker.
3. **Fakes, not mocks of everything.** Every service interface has a hand-written fake next to it (`FakeSpeechInput` that returns scripted recognitions, `FakeAiGateway` that returns recorded replies). Fakes are tested too.
4. **Recorded data.** AI replies, recognition results and audio features used in tests are stored as files under `Tests/Data/` with a note of where they came from.
5. **Negative and edge cases** for every rule: empty input, unknown words, cancelled operations, timeouts, offline, boundary values.
6. **Tests for bugs.** Every bug fixed gets a test that fails without the fix.
7. **No test depends on another test's order or leftovers.**

## 4. Acceptance tests

Written by the planner in each phase document, in Given / When / Then form, with an ID (`AT-1-14`). The implementer turns each into an automated test with the ID in its name (`AT_1_14_...`) and **must not change its meaning**. Where a test cannot be automated (for example "looks like the design"), the phase document says what evidence replaces it (screenshot per surface, measurement file).

## 5. How we make sure the tests are right

Tests can pass and still prove nothing. These checks guard against that:

| Check | What it means | Who |
|---|---|---|
| **Specified independently** | Acceptance tests come from the planner, before the code exists, not from the implementer after | Planner |
| **Red before green** | Every new test is run before the implementation and must fail for the expected reason; the failing run is in the report | Implementer, verified by planner |
| **Break it on purpose** | For each acceptance test, the implementer temporarily breaks the behaviour (for example removes the cue step) and shows the test fails; the planner asks for this on a sample of tests each step | Implementer |
| **Known answers** | Logic with numbers (scheduler intervals, mastery, pitch, formants) is tested against values worked out by hand or from a trusted reference, written in the test | Planner gives the values |
| **Golden files** | Outputs that are hard to describe (a prompt as sent, a parsed AI reply) are compared with reviewed golden files; any change to a golden file needs the planner's review | Both |
| **Coverage as a hint, not a goal** | Core and engine assemblies reach 80% line coverage; uncovered lines are reviewed for missing cases | Implementer reports, planner reviews |
| **Test review checklist** | The planner checks each report: tests match the spec; assertions check outcomes not just "no exception"; edge cases present; no sleeps or real time; fakes behave like the real service; no test was weakened | Planner |
| **Real-world check** | What fakes cannot show (real speech, real phone, real AI) is covered by benchmarks, device runs and exploratory checks at phase exit | Implementer runs, author tries |

## 6. Measurement protocols (benchmarks and device runs)

Every measurement states: the device and build, the exact script followed, the number of trials, the raw results file, and the pass threshold. Thresholds are set in the phase document. A result is accepted only with its raw file.

## 7. Test data and privacy

Recordings used for speech tests are the author's own unless someone else has given written consent. They are kept outside the repository if they contain anything personal; the repository keeps only their features or a pointer.
