# 0026 — Resume the saved attempt on all three courses

Pongpat requested this change to [#44](https://github.com/hwupu/115A-535652-3DGP-Final/issues/44) on 2026-12-26. It amends [ADR-0025](0025-manual-progress-save.md). Henry and Bahadir need to review the shared and level-specific hooks.

## Context

A session-only save remembers XP and scores but loses the active shot, countdown and puzzle progress. This can also respawn collected pickups on Continue.

## Decision

Keep one manual JSON slot. Include a versioned attempt snapshot alongside the session. Continue checks the file before changing the session, then loads the original authored scene. On the first LateUpdate, after the scene's Start methods, the level restores gameplay values and refreshes dependent visuals. It consumes the snapshot once so Retry and subsequent courses start normally.

- Store the ball's motion, ground history and rest detector separately from shot phase and timer suspension. A guardian kick can move the ball while the player walks and the timer runs.
- Restore collectibles and goals without firing pickup or hit events. Refresh the cup and east switch only after all flags are available.
- Restore the cat's search, guardian navigation and cooldowns, Desert key, door, storm and drifting objects, Lake fracture progress, snow contacts and rescue sequence. Store elapsed or remaining durations so time outside the game does not count.
- Identify goals and pickups by component type and hierarchy path, including the occurrence of same-named siblings. Recheck compatibility if the levels are rearranged.

## Consequences

The existing save store and scene references suffice. Legacy files lack an attempt and load at the tee. New saves resume gameplay immediately after Continue. PhysX contacts and NavMesh paths are recomputed by Unity. Audio samples, live particle buffers and animation transition blends are transient. The file is a gameplay snapshot, so subsequent physics frames may differ slightly between machines.
