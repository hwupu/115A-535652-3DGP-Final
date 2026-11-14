# 2026-11-15 01 — L2 Windy Desert level with Kenney assets, rolling bushes

- **Who:** Bahadir + Claude Opus 5.5
- **Related:** [#75](https://github.com/hwupu/115A-535652-3DGP-Final/issues/75), [#10](https://github.com/hwupu/115A-535652-3DGP-Final/issues/10), [#23](https://github.com/hwupu/115A-535652-3DGP-Final/issues/23), [#45](https://github.com/hwupu/115A-535652-3DGP-Final/issues/45)
- **Branch:** `feat/75-l2-desert-level` (on top of `feat/45-explore-environment-effects`)

## Prompts (verbatim, key steering prompts)
> Ok, now I will start designing the map. Please guide me how to place objects in a standard manner just like how Henry did in level 1. For desert assets, I downloaded the package from kenney shown in the screenshot. [...] what are the difference between their obj formats and fbx formats? How which one and how should I utilize them?

> I added pirate kit and graveyard kit from kenney. Please do the same thing with making folder and a license file for those. Also add them into credits.md properly.

> Now tell me how can I make that autospawn locations for the half transparent wind rolling bushes?. I will set 4-5 different spawn locations.

> Somehow, they are not respawned after their first roll. They just stuck at the end of the wind area. Also, I want to change the code so that the bush can be respawned as soon as it hits the wall at the end of the wind zone (as soon as it enters to a collider zone). Please give me update to do that.

## What the AI did
- Guided Bahadir through the hierarchy layout, ground (one large plane with a sand colour taken from the Mini Arena colormap instead of hundreds of floor tiles), colliders (box / capsule / mesh), snapping and placement. The level itself was designed and placed by Bahadir in the Editor.
- Arranged the Kenney Mini Arena, Pirate Kit and Graveyard Kit folders like Henry's packs (`License.txt`, `Models/`, `Models/Textures/colormap.png`) and registered them in `docs/assets.md` and `CREDITS.md`. Only the models used in L2 are committed.
- Added `Core/Environment/DriftRespawner`: recycles bushes placed in the scene (no runtime spawning): hidden when they touch a despawn zone, leave the area, get stuck or live too long; reappear at a random spawn point after a random delay.
- Checked the saved scene (hot plate, wind zone, bush spawner wiring) and found the causes of the non-respawning bushes (Objects list held the prefab file; bushes stopped against the end wall inside the area).

## Decisions / open questions
- Bushes are recycled, not instantiated, because of the no-runtime-scene-building rule (CLAUDE.md rule 3).
- Wind zone is only 5 m tall: a lofted ball flies over it (proposal: wind on the airborne ball). To raise.
- Bushes are physics objects and can knock the golf ball, also while it rests. Keep as a hazard, or ignore ball-bush collisions.
- Still open: tee and cup placement, InvalidZones, target switch and pass gate, scarab patrol corridor, level exit.
