# ADR 0001 — New code base on a new branch of the same project

**Status:** Accepted 2026-12-15

## Context

The prototype (134 scripts, about 20,800 lines, one assembly, no tests, 41 scene lookups, about 60 static mutable fields) proved the ideas but cannot meet the engineering goals E1–E3 without being rewritten (`ARCHITECTURE.md` §1, `plan/phase-0-define/legacy-audit.md`). Its scenes, art, XR and on-device voice set-up are valuable.

## Options

| Option | For | Against |
|---|---|---|
| Keep improving the prototype | Fastest next week | Every feature carries the old structure; no tests |
| **New code base in the same Unity project, on a new branch** | Clean modules and tests from day one; keeps scenes, art, packages, XR and voice set-up | Two code bases side by side for a while |
| New Unity project | Cleanest start | Re-import and re-set-up all art, XR and native plugins |

## Decision

Tag the prototype `prototype-final`. Create the branch `lumiere-v1`. New code lives only in `Assets/Lumiere/`; old scripts move to `Assets/_Legacy/` and are never referenced by new code; they are deleted as modules replace them (verdicts in `plan/phase-0-define/legacy-audit.md`).

## Consequences

Old and new code coexist until the end of phase 2. An architecture test (AT-1-01) fails if new code references legacy scripts. The project moves to a short path at the same time (Windows 260-character limit).
