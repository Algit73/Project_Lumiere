# ADR 0005 — UI per surface

**Status:** Accepted 2026-12-17 (world-space part confirmed by spike 0D.5)

## Context

Every screen has its own layout for PC, tablet, phone portrait and landscape (with fallbacks), AR and later XR headsets (`EXPERIENCE.md` §4); palettes, effects levels and accessibility settings change the look live.

## Options

| Option | For | Against |
|---|---|---|
| uGUI everywhere | Mature; world space | Hard to theme; layouts in code or prefabs per surface |
| **UI Toolkit for screen UI; world-space panels via UI Toolkit if spike 0D.5 passes, otherwise uGUI** | Style sheets for palettes and effects; one component set with layout variants | World-space support to confirm |

## Decision

UI Toolkit with one component set (bubble, Question card, answer bar, Say it button, Lumiere panel, tiles…), design tokens as style variables (palette, type, spacing, effects level), and a layout per surface chosen by the platform profile. Section names (`EXPERIENCE.md` §9) are the element names, so tests and designs refer to the same parts.

## Consequences

Screenshot tests per surface (AT-1-33) and contrast checks per palette (AT-1-53). If UI Toolkit world-space is not ready, headset panels use uGUI with the same tokens.
