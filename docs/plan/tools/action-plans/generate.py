"""Generate docs/plan/<phase>/ACTION-PLAN.md for every phase.

Run:  python docs/plan/tools/action-plans/generate.py
Data: steps_phase*.py (features and steps per phase) and orientation.py (section 0).
It also cross-checks every step ID and acceptance-test ID against the phase READMEs
and exits with code 1 if they disagree.
"""
import importlib.util
import pathlib
import re
import sys

sys.dont_write_bytecode = True   # keep __pycache__ out of docs/
HERE = pathlib.Path(__file__).resolve().parent
PLAN = HERE.parent.parent            # docs/plan
sys.path.insert(0, str(HERE))


def load(name):
    spec = importlib.util.spec_from_file_location(name, HERE / f"{name}.py")
    mod = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(mod)
    return mod


PHASES = {}
for m in ("steps_phase0_2", "steps_phase3_5", "steps_phase6_8"):
    PHASES.update(load(m).PHASES)
OR = load("orientation")

ICON = {"todo": "⬜ To do", "doing": "🟡 In progress", "done": "✅ Done", "blocked": "⛔ Blocked"}
# Tests a phase may point to in another phase on purpose.
CROSS_PHASE_OK = {"phase-0-define": {"AT-1-54", "AT-2-12"}}


def expand(s):
    out = set()
    for part in re.split(r",\s*", s):
        m = re.match(r"(AT-\d-)(\d+) to AT-\d-(\d+)", part.strip())
        if m:
            out |= {f"{m.group(1)}{i:02d}" for i in range(int(m.group(2)), int(m.group(3)) + 1)}
        else:
            out |= set(re.findall(r"AT-\d-\d+", part))
    return out


def steps_of(ph):
    return [s for _, ss in ph["groups"] for s in ss]


def phase_status(ph):
    st = [s["status"] for s in steps_of(ph)]
    n = sum(x == "done" for x in st)
    if n == len(st):
        return "✅ Done"
    if n or "doing" in st:
        return f"🟡 In progress — {n} of {len(st)} steps done"
    return "⬜ Planned"


problems = []
rows = [(f, ph["title"].split(" — ")[0] + " — " + ph["title"].split(" — ", 1)[1], phase_status(ph)) for f, ph in PHASES.items()]

for folder, ph in PHASES.items():
    readme = (PLAN / folder / "README.md").read_text(encoding="utf-8")
    steps = steps_of(ph)
    ids = [s["id"] for s in steps]
    wp = set(re.findall(r"^\| (\d[A-D]?\.\d+) \|", readme, re.M))
    if wp != set(ids):
        problems.append(f"{folder}: steps only in README {sorted(wp - set(ids))}, only in plan {sorted(set(ids) - wp)}")
    at_readme = set(re.findall(r"^\| (AT-\d-\d+) \|", readme, re.M))
    used = set()
    for s in steps:
        used |= expand(s["tests"])
    for f in ph["features"]:
        used |= expand(f[3])
    extra = used - at_readme - CROSS_PHASE_OK.get(folder, set())
    if extra:
        problems.append(f"{folder}: tests not in README {sorted(extra)}")
    if at_readme - used:
        problems.append(f"{folder}: README tests not used {sorted(at_readme - used)}")

    n_done = sum(s["status"] == "done" for s in steps)
    L = []
    w = L.append
    w(f"# {ph['title']} — Action Plan\n")
    w("> **The working checklist for this phase.** It turns the phase plan ([README.md](README.md)) into steps that can be done one at a time and ticked off, and shows which features are really finished. "
      "Every step says why it matters, what to do, an example, when it is done, which tests prove it, and **where it comes from** in the main documents.")
    w("> Paths in the text are written from the `docs/` folder. Current step for the whole project: [`STATUS.md`](../../STATUS.md). "
      "This file is generated from `plan/tools/action-plans/` — the planner edits the data there, not this file.\n")
    w(f"**Progress:** {n_done} of {len(steps)} steps done.\n")
    w("**Contents:** 0. Before you start (the project in brief) · How to use this action plan · 1. Feature checklist · 2. Steps · 3. When the phase is done\n")
    w("| | |\n|---|---|")
    w(f"| **Goal of this phase** | {ph['goal']} |")
    w(f"| **Before starting** | {ph['before']} |")
    w(f"| **When finished** | {ph['after']} |\n")

    w("## 0. Before you start — the project in brief\n")
    w("> **Read this once before the first step of the phase.** The project is being rebuilt from scratch next to an old prototype, so this section gives the whole picture: what Lumiere is, its goals, how it is built, how one moment of practice flows, how the new build differs from the old code, where the project stands, and how this phase fits in. "
      "Sections 0.1–0.5 are the same in every action plan; 0.6 and 0.7 are about this phase. If anything here disagrees with the main documents, the main documents win — tell the planner.\n")
    w(OR.COMMON_WHAT)
    w(OR.COMMON_GOALS)
    w(OR.COMMON_ARCH)
    w(OR.COMMON_SPINE)
    w(OR.COMMON_OLD_NEW.replace("{as_of}", OR.AS_OF))
    w(OR.status_block(rows, folder))
    w(OR.context_block(OR.CONTEXT[folder]))

    w("## How to use this action plan\n")
    w("1. **Features first.** Section 1 lists what this phase must deliver. A feature is finished only when all its steps are done **and** the tests in *Proven by* pass.")
    w("2. **Then the steps.** Section 2 has every step in working order. Read *Why* before *What to do*; use the *Example* to check you understood it the same way.")
    w("3. **Done means verified.** The implementer sends a step report (`reports/`); the planner checks it against *Done when* and the tests, then changes the status here and in `STATUS.md`. Nobody ticks their own step.")
    w("4. **When something is unclear**, the *From* line points to the document the step was taken from — that document wins. If it is still unclear, ask the planner before building.\n")
    w("**Status:** ⬜ To do · 🟡 In progress · ✅ Done (verified) · ⛔ Blocked  ·  **Size:** S = up to a day · M = a few days · L = about a week  ·  "
      "**Tests:** `AT-…` = acceptance tests in the phase README §6; `RC-…` = review checks for planning work (phase 0 README §6).\n")

    w("## 1. Feature checklist\n")
    w("| # | Feature | Goals | Steps | Proven by | Status |\n|---|---|---|---|---|---|")
    for i, (f, g, st, pb, status) in enumerate(ph["features"], 1):
        w(f"| {i} | {f} | {g} | {st} | {pb} | {ICON[status]} |")
    w("\n*Goals* are IDs from [`GOALS.md`](../../GOALS.md); [`plan/02-traceability.md`](../02-traceability.md) shows every goal across all phases.\n")

    w("## 2. Steps\n")
    w("### Overview\n")
    w("| Step | Title | Owner | Size | Status |\n|---|---|---|---|---|")
    for s in steps:
        w(f"| {s['id']} | {s['title']} | {s['owner']} | {s['size']} | {ICON[s['status']]} |")
    w("")
    for gt, ss in ph["groups"]:
        w(f"### {gt}\n")
        for s in ss:
            w(f"#### {s['id']} · {s['title']}\n")
            w(f"`{s['size']}` · {s['owner']} · {ICON[s['status']]}\n")
            w(f"- **Why:** {s['why']}")
            w("- **What to do:**")
            for d in s["do"]:
                w(f"  - {d}")
            w(f"- **Example:** {s['example']}")
            w(f"- **Done when:** {s['done']}")
            w(f"- **Tests:** {s['tests']}")
            w(f"- **From:** {s['refs']}\n")

    w("## 3. When the phase is done\n")
    w("The phase is done when every feature in section 1 is ✅, the exit criteria in [README.md](README.md) §8 are verified by the planner, and the author has tried the result. "
      "The planner then records it in `STATUS.md` and `CHANGELOG.md`, and updates section 0.6 in every action plan.")
    (PLAN / folder / "ACTION-PLAN.md").write_text("\n".join(L) + "\n", encoding="utf-8")
    print(f"{folder}: {len(steps)} steps, {n_done} done, {len(ph['features'])} features")

if problems:
    print("\n".join(problems))
    sys.exit(1)
print("ID cross-check: OK")
