# ADR 0004 — Persistence of learner data and evidence

**Status:** Accepted 2026-12-17 (replaces the earlier SQLite idea)

## Context

Evidence records (`plan/phase-0-define/content-model/evidence.schema.json`) must be stored on the device, queried per skill, word and day, exported and deleted (E7). Volume is small: a few hundred records a day per user. The store must work on PC, Android and later headsets with no native-library trouble.

## Options

| Option | For | Against |
|---|---|---|
| SQLite (native library) | Real queries; proven | Native plugin per platform; Android and headset packaging risk; more to test |
| LiteDB / managed database | Pure C# | Reflection-heavy; IL2CPP risks |
| **Append-only JSON Lines files + in-memory index, behind `IEvidenceStore`** | No native code; trivially exported; easy to test and inspect | Queries done in memory; fine for this volume |

## Decision

Evidence is written as JSON Lines (one record per line, one file per month), indexed in memory at start-up; learner profile and settings are JSON documents. All behind `IEvidenceStore` / `ILearnerStore`, so SQLite can replace it later without touching callers. Files live in the app's private data folder.

## Consequences

Export = copy the files; delete = remove them (AT-1-08). Start-up indexing is measured in phase 1; if it exceeds 200 ms on the phone, the decision is revisited. `ARCHITECTURE.md` §6 updated.
