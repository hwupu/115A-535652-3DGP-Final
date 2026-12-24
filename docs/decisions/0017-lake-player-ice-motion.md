# 0017 — Player movement on Frozen Lake ice

- Status: Gameplay accepted by L3 PO; shared Core extension pending affected-owner PR review
- Date: 2026-12-07
- Deciders: Pongpat (L3 PO), Codex

## Context

The PO requested ice physics for walking as well as the ball. The avatar uses `CharacterWalker` and a CharacterController, so the ball's low-friction PhysicsMaterial does not provide walking inertia. Snow shelves also reuse that physics material; friction or renderer colour alone cannot identify ice. Bahadir owns the shared walker, and its existing API and other scenes/exercises must keep working.

## Decision

The PO approved gradual acceleration and a short slide when stopping or turning on ice, stronger slipping on Critical patches, normal control on snow/granite, and available sprint/jump.

- An optional, generic Core `CharacterSurfaceMotion` supplies horizontal momentum to `CharacterWalker`. `CharacterSurfaceProfile` ScriptableObjects hold editable acceleration, braking and air-control values. The shared walker owns the velocity, including impulses and collision response. Surface profiles replace its default acceleration on bound ice. Zone grip applies once to either path. Unbound surfaces and levels without the component use the shared walker's normal acceleration.
- L3's `LakePlayerIceMotion` uses the public player-mode and camera-view APIs. It stops movement in FreeFly/BallView and relies on the walker's normal disable/re-enable lifecycle for shooting and the finished walk. It reads no input itself and never creates scene objects at runtime.
- Editor-authored collider bindings identify the main ice, marked patches, rescue walkway and greybox ice boundaries. The nearest solid walkable support near the feet determines the response; an intervening snow/stone collider prevents the Ground underneath from applying ice motion. The Critical response is selected only when the bound collider uses its assigned Critical physics material.
- Initial normal acceleration/braking/air acceleration are **8 / 6 / 2 m/s²**; Critical uses **4 / 3 / 2 m/s²**. Walk/sprint speed and jump height remain the walker's settings. These are editable starting values for human balancing, not accepted final tuning.
- Momentum follows the actual collision-limited movement, carries into a jump departing ice, freezes during pause, and clears on walker disable/re-enable or teleport. Actual snow/stone contact restores normal control.
- **Lake: Add Player Ice Physics** authors only missing configuration, references and empty binding arrays, preserves existing tuning, supports scene Undo and leaves saving to the human. The complete Lake builder includes it. **Lake: Validate Player Ice Physics** reports setup problems without editing.

## Consequences

This is a reviewable optional extension to Bahadir's Core walker; the PR must request his affected-owner review under `docs/architecture.md`. No shared ownership transfers to Pongpat, and the local Rigidbody controller in Bahadir's 4.D.1 exercise remains separate. Pongpat's 4.D.3 exercise does not opt into surface motion and must pass its existing movement/jump/reset regression tests. Ball tuning, texture assets and ambient wind remain separate from player motion. Human Unity generation, saved-scene verification and walking/shot/Retry playtesting remain required before acceptance.
