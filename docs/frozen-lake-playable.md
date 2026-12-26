# Frozen Lake playable level

Owner: Pongpat. Scene: `Assets/_Project/Scenes/L3_Lake.unity`. Related: #11, #25, #27, #33, #41, #76. Decisions: [ADR-0015](decisions/0015-lake-ice-danger.md), [ADR-0016](decisions/0016-lake-playable-landscape.md), [ADR-0017](decisions/0017-lake-player-ice-motion.md), [ADR-0018](decisions/0018-lake-ball-snow-landing.md).

Use **Magic > Level > Lake: Build Playable Level** to assemble the current level. The older temporary-layout, ice-danger and atmosphere commands remain useful for individual repairs. The complete command runs them in the required order and checks the assembled result; it never saves L3 for you.

For the PO-approved larger course, use the separate **Lake: Expand Challenge Course** command after shared setup. See the [expanded-course guide and ticket #118 audit](frozen-lake-expanded-course.md), [course plan](images/lake-expanded-course-plan.svg) and [ADR-0019](decisions/0019-lake-expanded-challenge-course.md). It preserves the opening and adds the north basin; ordinary Build Playable Level does not migrate a small course automatically.

## Course and depth

The original small-course route is tee `(0, 0, 0)` → bank contact near `(11.65, 0, 6.09)` → rescue switch `(8, 0, 8)` → cup `(0, 0, 20)` → exit behind the cup. Expansion retains the opening and moves the cup to z76 after the new doglegs. The golem turns after the rescue hit, arming the [second switch](decisions/0021-lake-chained-switches.md) beyond the east gap at `(10, 0, 60)`. Hit that lever to unlock the cup. Its green minimap marker stays visible until the hit, even after the golem resumes patrol. **Magic > Level > Lake: Add East Switch** adds missing wiring to an expanded scene with the guardian and HUD. Goals open the exit and the hamster walks to it before loading Ending. The bank is the intended route; this pass does not enforce a bank hit as a separate goal.

| New layer | Purpose |
|---|---|
| Six broad snow hills, 2.5–3 m high | Walkable side elevations in the west, south and east; default steepest face about 38°. |
| Varied perimeter ice columns, 2.5–4.9 m high | Enclose the lake with relief and a clear north finish opening. |
| Four exterior bank buttresses | Give the bank wall depth while preserving its playable inner face. |
| Snow-capped pines and rocks | Foreground and hill clusters using existing registered Kenney models with original caps. |
| Eight distant ice peaks | A second, higher silhouette beyond the playable bounds; no collision. |
| Ice/gold route markers | Identify the tee, bank pocket and return lane without blocking the ball. |
| Existing snow/gusts, cracks and side slip patches | Preserve the approved weather and danger escalation. |

The generated landscape uses about 240 visible pieces when the registered pine/rock prefabs are available. This is a composition/count diagnostic, not a grading claim. It reuses a few meshes and materials; it adds no downloaded packs, new bitmap textures or runtime object construction. The original Ground stays intact. Existing Lake greybox, weather, goals, authored transforms and material tuning remain yours.

New assets are created through Unity in `Art/LakeLandscape/` (IceColumn, SnowHill, SnowCap meshes) and `Materials/LakeLandscape/` (Snow, Ice, DeepIce, Trail). They are registered in `docs/assets.md` and `CREDITS.md`. Assets persist through scene Undo; the scene edit is undoable and reruns fill only missing named objects. Deleting a source asset can break existing scene references; do not regenerate metadata.

For the PO's realistic ice appearance pass, see [ice texture assets and application](art/lake-ice-texture.md). **Lake: Apply Ice Textures** adds new lit ice materials and render-only wall UV copies; the complete builder now includes this step after landscape creation. Snow dressing and collision stay unchanged. The new PNGs must be available through Git LFS.

The follow-up [powder-snow appearance pass](art/lake-snow-texture.md) adds **Lake: Apply Snow Textures** after ice in the complete builder. It gives actual snow hills/blocks/caps a matte granular material while preserving ice and other white props. Both source PNG sets use Git LFS; both appearance passes leave collision/gameplay unchanged.

The [gray granite appearance pass](art/lake-granite-texture.md) adds **Lake: Apply Granite Textures** after snow. It textures the structural stone tower/blocker and gate/switch bases with fine mineral grains, preserving the NPC proxy and other gray scenery. The separate **Lake: Validate Granite Textures** command checks material/import/UV setup. All three appearance passes preserve custom replacements and shared prefab assets.

## Twilight and course details (#76)

Open only the expanded L3 scene with both levers. The saved scene already includes the [twilight pass](decisions/0022-lake-twilight.md). Use **Magic > Level > Lake: Validate Art Pass** to check the art, then inspect the view from the tee. The count covers active mesh renderers under Environment. Gameplay props, UI, particles, hidden proxies and empty parents contribute nothing to the count.

**Lake: Apply Art Pass** repairs missing details and recognisable placeholder materials. It leaves existing assets and custom materials in place. Check **Environment/Lighting** for TowerLamp, EastShimmer and Lake Twilight, and **Gameplay/Exit/Gate** for ExitGlow. The game camera uses post-processing. The minimap and character stage keep their own settings. There is no dialog or automatic save. Review the Console and save after inspecting the result.

In Play Mode, check the amber window and bank marker, the red and green lever states against cyan ice, and the exit pulse after completing the cup. At Warning and Critical, make sure cracks and amber edges remain easy to see. Retry should close the gate and switch off its light.

## Walking on ice

**Magic > Level > Lake: Add Player Ice Physics** adds the optional movement component to this scene's walking avatar; the complete builder also runs it. Ice gradually accelerates the hamster and allows a short slide when input stops or reverses. Critical marked patches reduce grip further. Snow/stone contact restores normal movement, while sprint speed and jump height stay with `CharacterWalker`. Departing ice carries horizontal momentum through a jump; entering Shooting/Finished, changing to FreeFly/BallView or resetting clears movement appropriately. Pause freezes it.

The bindings explicitly identify ice colliders rather than infer ice from texture or low friction. This matters because the snow shelves already share the ball's ice PhysicsMaterial. A nearer snow hill/shelf or stone support masks the Ground beneath it. Snow-capped landscape cliffs are not classified as icy tops by appearance.

Tune the generated `Settings/Movement/LakeIce.asset` and `LakeCriticalIce.asset` profiles. Initial acceleration/braking/air acceleration are **8 / 6 / 2 m/s²** and **4 / 3 / 2 m/s²** respectively. These are starting values for playtesting. Reruns preserve existing profile values, references and populated binding arrays; use the avatar's `LakePlayerIceMotion` Inspector to review custom mappings. Ball friction and the weather effects remain separate.

Run **Lake: Validate Player Ice Physics** after setup. The Core walker extension requires Bahadir's affected-owner PR review; the optional component is absent from other levels and Pongpat's 4.D.3 exercise. Unity verification passed **66 EditMode + 31 PlayMode checks**, including the new motion/setup tests, all three texture test groups and the affected mini-exercise regressions. The December13 read-only audit confirmed the component and13 original ice bindings are now saved in L3; visual/playtest acceptance remains human. The earlier70 passing tests below describe the pre-texture scene. The movement response models acceleration, steering and stopping inertia; slope gravity remains the existing walker's behavior.

## Ball landings on snow

**Magic > Level > Lake: Add Ball Snow Landing** adds a Lake-owned snow response and one reusable white puff at `Gameplay/Hazards/SnowLanding/FX_SnowImpact`. A ball landing or rolling onto physical snow loses its linear/spin motion and settles through the usual ball-rest flow. The puff rises at the ground contact once per catch. The ball stays above the surface, ready for the next shot.

The authored bindings cover six snow hills, four snow shelves and the tower's snow cap. Decorative caps without colliders do not become new collision surfaces, and the command does not infer snow from a white colour or a parent ice collider. A shot starting on snow can leave its initial patch; after it detaches, a later landing there catches again. Ice/stone motion and scripted `FlyTo` demos keep their existing behavior.

Tune `Assets/_Project/Settings/Lake/SnowLanding.asset`: initial minimum upward normal **0.65**, **24** particles per puff and **0.015 m** contact tolerance. Existing configuration, effects and populated surface arrays are preserved on rerun. Use **Lake: Validate Ball Snow Landing** after setup, inspect `[Magic]` messages and save L3 before testing Retry. Unity passed **10 EditMode + 28 PlayMode checks** for this pass, including four new setup tests and ten real-ball snow tests using the production ball contact material. The December13 audit confirmed this setup and11 original snow bindings are saved; human visual/playtesting remains pending. The earlier97 checks above describe the player-ice pass.

## What the complete setup wires

The command fills missing skeleton/player content, temporary Lake layout, exit, GameSession, camera/explore mode, scoring/goals/timer/LevelManager, ice danger, landscape, textures, player ice motion, ball snow landings, weather and HUD/menus. It runs Level Systems again after the initial Lake budget is configured, so temporary avatar wiring can be removed. It preserves any existing custom references instead of overwriting them; validation reports problems that need human review.

The human generated and saved this assembled scene on 2026-12-07. Automated verification then passed **54 focused EditMode tests + 1 saved-scene test + 15 PlayMode tests**. The saved-scene test checks real references, slopes, route clearance and missing scripts. The saved-level PlayMode fixture checks startup, HUD/explore binding, switch-before-cup, completion, exit opening and the start of the victory walk; it delivers goals deterministically and suppresses cameras only on a Null-graphics test backend. Natural shots, graphics and the walk into Ending remain human acceptance checks.

**Lake: Validate Playable Level** checks the scene's required components/references, cup-last goal group, temporary-wiring removal, landscape/weather presence, enabled L3/Ending build scenes and direct cup-to-exit walking clearance. It reports partial results as warnings. The approved timer is 216 seconds with a 10-second shot cost, Warning at 60 and Critical at 20.

Run **Magic > Level > Lake: Apply Balance and Finish** on the playable scene and save it. The command upgrades the standard 180-second Lake config once and preserves custom budgets. Check for `LakeFootsteps` on the avatar and `LakeHoleFinish` on the cup. Walk over ice and a snow trap, then jump. Listen for quiet taps, crunches and silence in the air. An early hit on the locked cup must leave the ball in play. A winning putt should sink the ball, burst confetti and play a chime as the hamster heads for the gate.

## In Unity

1. Stop Play Mode, exit Prefab Mode and open **only L3_Lake**. Let scripts compile; use **Assets > Refresh** if new menus have not appeared. Keep the scene's unsaved work open—the command preserves existing content.
2. Run **Magic > Level > Lake: Build Playable Level** once. There are no confirmation dialogs; read Console `[Magic]` messages. A final **structural checks OK** means the required authored setup is present. **PARTIAL** means follow the listed problems before Play; do not treat the successful creation messages alone as a playable result.
3. If an older Gate was already sitting at the tee, its transform is deliberately preserved. Review `Gameplay/Exit/Gate` in the Inspector; the default finish is **Position `(0, 0, 22.3)`, Rotation `(0, 0, 0)`**. Move that unfinished gate if appropriate, then rerun the builder/validator. The direct walk from the final cup to its WalkTarget must stay clear and inside the rim.
4. Inspect `Environment/Course/LakeLandscape`, `Environment/Boundary/LakeLandscape`, `Environment/Props/LakeLandscape`, `Environment/Weather`, `Gameplay/Hazards/SnowLanding`, the bank face, both levers, cup and exit. Check hill slopes, snow caps and open shot lanes from the tee and cup. Run **Lake: Validate Playable Level**, **Lake: Validate Ice Danger**, **Lake: Validate Player Ice Physics**, **Lake: Validate Ball Snow Landing**, and **Lake: Validate Atmosphere**. Resolve warnings. Confirm enabled Build Settings/Build Profiles order: **MainMenu, L1_Garden, L2_Desert, L3_Lake, Ending**; use **Magic > Scenes > Sync Build Settings** if needed.
5. **Save L3_Lake before Play.** Retry reloads the last saved scene; unsaved setup will disappear on Retry. Enter Play: WASD walks, approach the ball to shoot, hold right mouse to orbit, left click shoots, Q leaves a shot and V changes exploration view. Check that HUD/menu/minimap appear and the Console has no startup errors.
6. Play the natural bank → rescue switch → golem turn → east switch → cup → automatic exit walk → Ending sequence. Also try a missed shot, pause/resume, walking up the hills, Warning/Critical, Failed collapse and Retry. Walk/sprint on ice, release input and reverse direction; compare with snow/stone and the stronger Critical side-patch slide. Check jump/landing, wall contact, Q/shooting transitions and V to FreeFly/BallView without unwanted drift. Land and roll the ball onto a snow hill/shelf: it should stop with one puff, then allow a shot away from that patch. Test a return landing, sloped snow, pause and Retry; confirm ice/stone contacts do not make snow puffs. Watch at least 15 seconds of gentle weather from aim and walking views; keep the ball, switch, cup and cracks readable. Existing God Keys, if enabled, can reach danger states for QA but do not replace the natural-shot test.
7. Leave Play Mode, review and save. `LakeLandscapeSetupTests`, `LakePlayableSceneTests` and `LakePlayableFlowTests` provide the automated checks above; run them again after geometry/wiring changes. Report natural-playthrough completion so the latest generated files/log and human acceptance can be verified before commit/draft PR. Capture the natural playthrough and landscape views for #33/#76 and course evidence.
