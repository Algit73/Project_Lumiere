# ADR 0007 — One code base for every platform

**Status:** Accepted 2026-12-17

## Context

Lumiere runs on PC, tablets and phones (3D first, then AR) and later XR headsets (goal E8), with the least per-platform work.

## Options

| Option | For | Against |
|---|---|---|
| Separate apps or branches per platform | Freedom per device | Duplicated work; drift |
| Platform checks inside features | Quick | Every feature grows device code; untestable |
| **Platform profiles, swappable rigs, input sources, layouts per surface** | Features never know the device; one test suite | Needs discipline in the presentation layer |

## Decision

Nothing above the presentation layer knows the device. A platform profile asset per target (picked by the build profile, confirmed by capability checks at start-up) lists views, input sources, layout set, quality tier, **default effects level** and on-device models. Rigs (3D, AR, headset) swap over one scene root per place. Input sources plug into the pointer and answer interfaces. The UI system picks the layout per surface. The effects level (full, light, solid) is a runtime setting. One build script per target. The same flow tests run on every rig (`ARCHITECTURE.md` §2c).

## Consequences

A code search in the gate fails if feature code checks the device (AT-1-46). New devices add a profile, a rig or an input source, never feature code.
