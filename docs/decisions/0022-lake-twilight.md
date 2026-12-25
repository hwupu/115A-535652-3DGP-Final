# 0022 — Frozen Lake at blue twilight

Accepted by Pongpat on 2026-12-26 for [#76](https://github.com/hwupu/115A-535652-3DGP-Final/issues/76).

## Context

The expanded Lake already had textured terrain, weather and the [ice golem](0020-lake-ice-golem.md). With the default sky and one directional light, the two switch regions looked similar and several goal props still used solid colours.

## Decision

Pongpat chose blue twilight with a warm tower, a shimmering cyan dogleg and a glowing finish. The scene uses an original procedural sky, linear fog, cool directional light with soft shadows and a URP volume with bloom, colour adjustments and neutral tonemapping. Three local lights mark the route.

- A warm point light shines out of the rescue tower above the first lever.
- A cyan spot with `LightShimmer` lights the east bend. It marks the route throughout the level. The minimap tells the player when the lever accepts a hit.
- A violet point light with `ExitGlow` fades up and pulses when the exit opens.

The course props reuse the project's ice, snow, granite and Kenney textures. The east lever base uses projected granite UVs. The window frame, snow trim and matching diamonds on the flag and gate have no colliders. The original disabled guardian proxy stays hidden. The antlered guardian and [two-hit sequence](0021-lake-chained-switches.md) remain intact.

## Consequences

All overrides belong to L3. No shared prefab, physics setting, runtime contract or third-party file changes. **Magic > Level > Lake: Apply Art Pass** fills missing pieces in an expanded scene. The initial setup uses the stock sky and light as migration checks. Later runs keep tuned settings. One Undo restores scene edits. Generated assets persist. **Lake: Validate Art Pass** checks the open scene without saving it.

The [report views](../report/final-report-draft.md#93-level-3-frozen-lake-pongpat) are real Unity Play Mode renders captured from staged camera positions. The capture advanced the timer and triggered the gate to show those states. A continuous player run and Windows review remain separate checks.
