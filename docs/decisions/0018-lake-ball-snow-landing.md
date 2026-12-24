# 0018 — Ball catches and landing puffs on Frozen Lake snow

- Status: Accepted by L3 PO
- Date: 2026-12-07
- Deciders: Pongpat (L3 PO), Codex

## Context

The PO requested that a ball landing on snow stick instead of continuing to roll, with snow rising from the contact point. Snow appearance alone does not change ball motion. Most of L3's snow caps are decorative meshes without collision; promoting their parent colliders to snow would also affect ice cliff sides and other scenery.

## Decision

The PO approved catching both downward landings and roll-ins, showing a small white puff at contact, and allowing the next shot from that spot.

- A Lake-owned `LakeBallSnow` component uses the ball's public `Collided`, `Launched` and `CameToRest` events. On an upward-facing contact with an explicitly assigned solid snow collider, it clears the Unity Rigidbody's linear and angular velocity and puts the body to sleep. A near-contact support probe also covers persistent contact; accepted contact can be held until the ordinary rest flow completes.
- `GolfBall` keeps authority over its rest state, kinematic state and events. Its existing rest detector finishes the shot after the usual stationary interval, so level flow and the timer receive the normal `CameToRest`. No changes to Henry's ball implementation or contract are required.
- A shot starting on snow ignores its initial snow support until it leaves that collider. This lets lofted and rolling shots escape. Once the ball detaches, landing on that same patch can catch it again. Resting balls and kinematic scripted `FlyTo` flights bypass the snow response.
- One pre-authored world-space particle system emits a white puff at the accepted contact point, oriented along its normal. It emits once per catch, uses scaled time and reuses the existing soft-particle material. No audio, imported art, snow deformation or runtime scene construction is added.
- The default bindings select the six landscape hills, four snow shelves and tower snow cap that have direct solid colliders. Decorative tree, rock and cliff caps remain decorative; their parents are not inferred as snow. Ice and granite retain their existing behavior.
- `Settings/Lake/SnowLanding.asset` holds editable initial values: minimum upward normal **0.65**, **24** puff particles and **0.015 m** contact tolerance. These are starting settings for human playtesting.
- **Lake: Add Ball Snow Landing** authors missing components, references, the effect and empty collider arrays, preserving existing tuning and authored content. It supports scene Undo and leaves saving to the human. The complete Lake builder includes it; **Lake: Validate Ball Snow Landing** checks setup without editing.

## Consequences

The ball visibly settles in physical snow and remains playable on the next shot. The effect does not create new snow collision or bury the ball below the surface. Unity passed 10 EditMode and 28 PlayMode checks, including new authoring/Undo tests and real ball contacts, normal rest flow, slopes, roll-ins, escape/re-landing, cover masking, particles and pause. Natural landings, visual appearance and Retry still need human checks after scene generation/save. The earlier player-ice validation predates this feature; Bahadir's pending review of that separate Core walker extension is unchanged.
