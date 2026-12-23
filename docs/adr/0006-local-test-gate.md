# ADR 0006 — Local test gate instead of a CI service

**Status:** Accepted 2026-12-15

## Context

One machine and one tester today; an implementer model writes the code. Tests must run before every merge, objectively.

## Options

| Option | For | Against |
|---|---|---|
| CI service (for example GitHub Actions with GameCI) | Clean machine; history | Unity licence activation; setup and cost; not needed with one machine |
| **Local test gate script** | Fast; no service; same suites | Depends on discipline (the report must show it) |

## Decision

A batch-mode script runs all suites on the author's PC and must pass before any merge; the implementer attaches its result to every step report (`plan/01-testing-standard.md` §2).

## Consequences

Revisit when a second person contributes code or builds must come from a clean machine.
