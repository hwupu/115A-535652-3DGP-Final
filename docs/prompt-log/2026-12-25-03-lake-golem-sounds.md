# 2026-12-25 03 — Ice golem sound effects

- **Who** — Pongpat (@empongpat) and Codex
- **Related** — [#26](https://github.com/hwupu/115A-535652-3DGP-Final/issues/26), [sound list](../audio/sound-list.md)

## Prompt (verbatim)

> Can you add the same sound effects as level 2 when the Ice Golem notices the ball and kicks it?

## Changes

- Confirmed both clip GUIDs and 3D playback settings in the Desert scene. Reused Sadiquecat's Huh 5 and jesges's WPTB_KickSnake04 from the existing Freesound folder without importing any new files. Updated the sound list and both credit registers.
- LakeIceGolem plays Notice on a successful chase and Kick only after launching the ball. Both use the session SFX volume. LakeIceGolemMenu supplies missing sources for existing and newly authored guardians, preserving custom assignments.
- Ran Magic > Level > Lake: Set Up Ice Golem and saved L3_Lake in the open Unity Editor. Verified the two scene references, disabled Play On Awake, and matched L2's 15–60 m linear falloff. Level 2 and the patrol and puzzle settings remain unchanged. Kept the work local and uncommitted.
- Both LakePlayableFlowTests passed on the saved scene in a separate Unity 6000.3.26f1 project. The chase test observed Notice playing on chase entry, Kick silent until launch, and Kick playing on the launch frame. The switch, distraction, cup and exit test also passed.
