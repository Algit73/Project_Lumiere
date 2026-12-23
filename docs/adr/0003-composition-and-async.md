# ADR 0003 — Composition, async and messaging

**Status:** Accepted 2026-12-17 (versions confirmed in step 1.1)

## Context

Services must be swappable for fakes (tests, offline play, other providers), async code must be cancellable and cheap, and modules must signal each other without hard references (Lumiere's orb reacts to events from every activity).

## Options

| Area | Options | Chosen |
|---|---|---|
| Composition | Service locator · Zenject/Extenject · **VContainer** · hand-written | **VContainer** — fast, maintained, MIT, simple scopes |
| Async | Tasks · Unity Awaitable · **UniTask** | **UniTask** — already in the project (sherpa plugin), low allocation, cancellation everywhere |
| Messaging | C# events · **MessagePipe** · own bus | **MessagePipe** — typed, integrates with VContainer, MIT; a thin interface over it so it can be replaced |

## Decision

VContainer for composition (one root scope for the app, child scopes per activity), UniTask for every async API, MessagePipe behind a small `IEventBus` interface.

## Consequences

Fakes are registered by a setting (AT-1-06). Licences are added to the licence register. If a package proves unsuitable on a target, it is replaced behind the same interface.
