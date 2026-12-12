# 2026-12-13 01 — L2 Windy Desert: tumbleweeds, sounds, banner bonus, cat, level systems, finish

- **Who:** Bahadir + Claude Opus 5.5
- **Related:** [#75](https://github.com/hwupu/115A-535652-3DGP-Final/issues/75), [#42](https://github.com/hwupu/115A-535652-3DGP-Final/issues/42), [#40](https://github.com/hwupu/115A-535652-3DGP-Final/issues/40), [#27](https://github.com/hwupu/115A-535652-3DGP-Final/issues/27), [#124](https://github.com/hwupu/115A-535652-3DGP-Final/issues/124)
- **Branch:** `feat/75-l2-desert-level`

## Prompts (verbatim, key steering prompts)
> I will add visuals to the rolling bushes that we did just transparent spheres so far. [...] add the reference/credits of the visual model. Its from Sketchfab named "Tumbleweed Jumping" by ThymKruijt.

> we will do sound effect for the windy areas, gate opening after key collection, golem triggered by the ball in radius "huh" sound I will find, also golem hit sound. 4 sound effect in total.

> I wanna put that new tool acquisition on the banner object I have in my scene.

> I wanna add the same cat in level 1 (the enemy in the gamestory) to the level 2 scene. [...] I will also need the escalation bar

> The ball touches the hole object and its win condition but ball can also roll over it and still we win. Can we despawn the ball somehow [...] After we scored inside the hole, can we play a winning sound while we walking to the gate?

> Please let me know how I can PROPERLY push those things into main without breaking anything.

## What the AI did
- Tumbleweed look (Sketchfab, CC BY 4.0) in `Assets/ThirdParty/Sketchfab/TumbleweedJumping/` with `License.txt`; alpha-clipped material; guided the TumbleBush prefab change.
- Four Freesound sounds renamed and credited (wind loop, gate, golem "huh" and kick); `DesertAudio` one-shots follow the SFX setting with a linear rolloff, plus a 2D variant; sound slots on `DesertGolem`; `docs/audio/sound-list.md` L2 section.
- `DesertBannerBonus`: the banner's Kenney red button (as in L1) levels the hamster to 2 (Sledgehammer), optional bonus.
- Particle settings guided (wind streaks, dust drift, key shine and burst, button sparks): 5+ particle systems for L2.
- Merged main (LevelManager, #27/#124); guided *Add Level Systems*, the L2 DangerConfig (250 s, 10 s/shot, Warning 100, Critical 45, PO values) and the cat (Henry's `GardenCat`, `CatSearchWalker`, `CatSleepEffect`, unchanged).
- `DesertHoleFinish`: on the cup's Reached the ball sinks into the hole and hides, and a 2D win sound plays (reuses `sfx_fanfare_580310`). No change to Cup, GolfBall or LevelManager.
- Found the minimap-icon stretch on the flat Cup (MinimapIcon undoes the parent's scale on unrotated axes); workaround: the cup's icon moved onto the flag.

## Decisions / open questions
- Golem kick, golem calls `GolfBall.Hit` (see 2026-12-07-03); L2 reuses L1's `GardenCat` (tell Henry).
- `MinimapIcon` scale compensation is wrong for non-uniformly scaled, rotated parents: Henry's Core script, left unchanged.
- Not done: sandstorm danger escalation (#32), out-of-bounds zones in L2, a third light, report/slides material for L2.
