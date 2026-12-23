# ADR 0002 — Module layout and dependency rules

**Status:** Accepted 2026-12-17

## Context

Goal E1 (modular) and E3 (tested) need hard boundaries the compiler enforces.

## Options

| Option | For | Against |
|---|---|---|
| One assembly with folders | Simple | Boundaries not enforced; slow compiles |
| **One assembly definition per module, five layers** | Enforced dependencies; fast tests; clear ownership | More assemblies to manage |

## Decision

Five layers — Core, Services, Engines, Presentation, Features and content — with one assembly definition per module (`ARCHITECTURE.md` §4–§5). Dependencies point downward only; engines use services through interfaces; modules talk sideways through interfaces or the event bus; Core and engine assemblies avoid `UnityEngine` where possible; no static mutable state; no `async void`; every async call takes a cancellation token.

## Consequences

An architecture test in the gate checks assembly references (AT-1-01). Each module has its own EditMode test assembly.
