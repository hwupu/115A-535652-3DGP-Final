# 2026-12-03 02 — L1: timer on, splash trap bonus, cat search at Critical

- **Who:** Henry + Claude Code (Opus 5.5)
- **Related:** #31, #74 (audit), #123 (stand-in), #27 / #124 (TEMP wiring), #7, #18

## Prompt (verbatim)
> merge and closs #153. then, lets finish up L1.

Answers to the agent's questions (verbatim picks):
> Which L1 work do you want to do now? — Art pass #74, Audit L1 vs rubric, Cat Critical #31, Danger timer values

> For the L1 danger timer, what values should it use? — Suggest values

> Water-splash trap: what should hitting it do? — Optional bonus (notes: level up and gain second club)

> #31 cat search at Critical — L1 stand-in now (Recommended)

> Turning the timer on in L1 — Extend my TEMP wiring (Recommended)

> Suggested L1 timer … 150 s, shot cost 10 s, Warning below 75 s, Critical below 35 s. OK? — Use these

## What the AI did
- Merged #153. Audited L1 against Form B (subagent, read-only). L1 already has: >= 100 objects (~1,400), 5 particle effects, sounds, a distinct monster, fog + skybox + shadows. Gaps: only 1 level light (needs >= 3 lighting effects), no Volume / lens flare, placeholder materials on Pond / Gate / Cup / XpSeed, no splash trap, timer not running in L1, no snapshots.
- Timer (TEMP(#27)): `GolferAvatarTestWiring` gets optional Danger / Score / Goals fields and does the LevelManager wiring from `docs/danger-timer.md` and `docs/cup-scoring.md` (L2/L3 leave them empty: unchanged). `ForceFail` sets the failed flag before unpausing so the timer cannot re-enter it. *Magic > Level > Garden: Turn On Timer* fills `Settings/Danger/L1_Garden` (only while all 0), adds `DangerManager` to the slot and sets the wiring fields.
- Splash trap: `GardenSplashTrap` (optional bonus on a `BallHitTarget` outside `Gameplay/Goal`): pond splash at its SplashPoint, XP topped up to player level 2 (Sledgehammer) once; nothing at level >= 2, so Retry can't farm XP. *Magic > Level > Garden: Place Splash Trap* (BranchTarget instance at the pond edge nearest the cat, facing the tee). GodKeys F5 now meets only goals under `LevelGoals` (else all, as before).
- Cat search: `CatSearchWalker` (TEMP(#123), NavMeshAgent, #123's suggested API). `GardenCat`: Searching = search around the trap, back home when the stage drops, stop at time up; also wakes on `LevelFailed` (F6 without the test keys). *Magic > Level > Garden: Set Up Cat Search* bakes a NavMeshSurface on `Environment` (physics colliders, pond Not Walkable) into `Scenes/L1_Garden/NavMesh-Environment.asset`, adds the agent (off) + walker, and checks the cat can reach the trap.
- Tests: `GardenSplashTrapTests` (level-up to the second club, no XP at level 2, F5 skips the bonus).
- Docs: `architecture.md` §5/§6 (TEMP wiring fields, L1 config, trap back as an optional bonus, search walk).

## Decisions / open questions
- PO 2026-12-03 (Henry): splash trap returns as an optional bonus (was dropped 2026-10-28); L1 timer 150 / 10 / 75 / 35.
- Tell Pongpat: TEMP wiring now does #27's timer/score/goal wiring in L1 (keep `ILevelCheats` and this order when LevelManager replaces it). Tell Bahadir: the L1 stand-in uses #123's suggested API.
- Next: #74 lighting (>= 3 effects), Volume + lens flare, textures for Pond / Gate / Cup / XpSeed, 4 snapshots.

## Part 2: #74 lighting and scene effects

### Prompt (verbatim)
> lets do 74

Answers to the agent's questions (verbatim):
> Lighting … Which set should I build? — "when portal open, add glow"

> … What should the rest be? — Glow + pond + fireflies (Recommended)

> Post-processing for L1 … — Sunny storybook (Recommended)

> Textures for the plain-looking Pond, Gate, Cup and XpSeed … — Download Kenney models (notes: i beleve Kenney has a target model we can use it too.)

### What the AI did
- Same branch as part 1 (the scene was not saved yet, so both land in one L1 PR).
- Lighting (3 regions besides the sun): `Core/Effects/LightShimmer` (Perlin intensity/colour drift) on a blue spot over the pond; `FX_Fireflies` (ParticlePrefabs, Lights module with `FX_FireflyLight`, about a third of the dots are point lights) at the cat's corner; `Game/Effects/ExitGlow` (any LevelExit: off until Opened, fades up and pulses) under the gate. *Magic > Level > Garden: Add Lighting Effects*.
- Scene effects: `Settings/Volumes/L1_Garden` (bloom, warm colour grading, vignette, ACES), `DangerPulse` (red vignette) on a second volume driven by `Game/Effects/DangerVignette` (off until Critical, heartbeat pulse, holds at time up), procedural `SunFlare` (LensFlareDataSRP, occluded by trees) on the sun, post-processing on the Main Camera. *Magic > Level > Garden: Add Post-Processing*. `Project3DGP.Game` now references `Unity.RenderPipelines.Core.Runtime` (Volume).
- Tests: `LightingEffectsTests` (exit glow, danger vignette).
- Textures for Pond / Gate / Cup / XpSeed: waiting for the Kenney models the PO downloads.

## Part 3: #74 Kenney looks for the course objects

### Prompt (verbatim)
> they are outside of root folder

Answers (verbatim picks): XP seed — coin-gold (Recommended); Trap — button-round (Recommended); Scope — L1 only (Recommended); Water — Kenney blue swatch.

### What the AI did
- Found the downloads in `D:\Unity Projects\kenney_platformer-kit` and `kenney_minigolf-kit` (no target model in either). Copied only the used files (~0.2 MB, LFS): Platformer `door-large-open`, `door-rotate`, `coin-gold`, `button-round` (colormap identical to the committed one); Minigolf `flag-red` + colormap + License into `Assets/ThirdParty/Kenney/MinigolfKit/`. Rows in `docs/assets.md` and `CREDITS.md`.
- `KenneyPrefabsMenu`: Minigolf kit, new `Kind.Prop` (no colliders, shadows on) for the five props.
- *Magic > Level > Garden: Kenney Course Objects* (L1 only, shared prefabs untouched): placeholder renderers off, Kenney props fitted into their space (gate arch + door under Bars, cup flag, coin in every XpSeed, button on the trap); colormap swatch materials for the pond water (blue gradient), cup hole (dark grey) and portal surface (purple, emissive).

## Part 4: risky coins and an S-shaped fairway

### Prompt (verbatim)
> lets place more coins

Answer (verbatim pick + note): A few, risky only — "also, change L-shape path to S-shape"

### What the AI did
- *Magic > Level > Garden: Place Risky Coins*: 3 XpSeeds under `Gameplay/Bonus` (pond shore nearest the cup, in front of the cat, on the plateau nearest the cup). With the tee seed: 80 XP, so Lv2 still needs the splash trap or finishing the level.
- *Magic > Level > Garden: S-Shaped Fairway*: bend markers to (-18,14), (-7,16), (-6,-14), (18,-15) (adds Bend_4): up the west side, down past the sleeping cat, up the east side to the cup, clear of the pond and the trees. The trail and plateaus follow after deleting `Environment/Kenney` and rerunning *Build Kenney Level*; the NavMesh needs a rebake.

### Open questions
- The S roughly doubles the trail (~115 m vs ~60 m). The trail is visual (the ball can cut across where plateaus allow), but the 150 s budget may need retuning after a playtest (#46).

## Part 5: HUD stage icons from the cat model

### Prompt (verbatim)
> please update the stageicon. can we reuse the cat model?

### What the AI did
- The HUD stage icon had no sprites (coloured squares). *Magic > Game > Render Cat Stage Icons* renders the rigged cat's head in a preview scene (Normal = Asleep, Warning = Suspicious, Critical = Searching, Failed = Awake clip), alpha from a black/white double render, onto a disc in the stage colour; 256 px sprites in `UI/StageIcons/`. Fills the open scene's empty `HudView` slots; `GameUiBuilder.BuildHud` does it for new HUDs. Row in `docs/assets.md`.
- L2/L3 HUDs: the owners run the menu in their scene (or the PO asks the agent to).

## Part 6: icon framing and F5 in two steps

### Prompts (verbatim)
> it ran, all done, except 4 screenshots

> it is perfect. i'm still taking screenshot, i realized it is a bit difficult, can you change F5 to, first click, score the target and get the second club, then second click, score the hole?

### What the AI did
- Verified the run: the first stage icons were framed far too close (the Head bone sits at the neck). The framing now measures the head's skinned vertices (Head, ears) in each pose; *Re-render Cat Stage Icons* overwrites the PNGs in place (GUIDs kept). Noted: the 3 risky coins needed *Kenney Course Objects* again, and after the S rebuild the cat's path to the trap is partial.
- GodKeys F5: the first press meets the optional bonus targets not met yet (`MeetBonusTargets`: goals outside `LevelGoals`; L1: the splash trap, so Lv2 and the Sledgehammer); the next press is the hole in one as before. Follow-up prompt (verbatim): "yes, but requires the hit ball animation": the first press is now a scripted swing too (`DemoShot`, shared with the hole in one): the ball lands on solid ground at the trap's foot on the ball's side (stepping out past the water), then the trap is met; no ground or no ball at rest = met directly. Test `GodKeysFirstPress_MeetsTheBonusTrap_NotTheLevelGoals`.

## Part 7: ship it

### Prompt (verbatim)
> great. i have took the screenshots. lets merge push, close tickets.

### What the AI did
- Checked Editor.log (0 `error CS`; the risky coins got their Kenney looks; icons re-rendered). Added the two Game-view snapshots as `docs/images/l1-garden-tee.png` and `l1-garden-critical.png` (a full-desktop capture was left out: personal windows). Committed, pushed, opened the PR (closes #31, #74) and merged it at the PO's request.
- Not played yet: the animated first F5 press (the PO's test ran the earlier, non-animated build).
