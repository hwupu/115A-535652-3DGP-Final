# Frozen Lake expanded challenge course

Owner: Pongpat. Scene: `Assets/_Project/Scenes/L3_Lake.unity`. Decision: [ADR-0019](decisions/0019-lake-expanded-challenge-course.md). Related: [#118](https://github.com/hwupu/115A-535652-3DGP-Final/issues/118), #11, #33, #41, #46.

The expansion keeps the original opening basin and adds an 80 × 60 m northern basin, giving an approximately 80 × 110 m footprint and 7,300 m² of supported floor. The cup moves from z20 to z76. Existing snow catches, ice walking, weather and danger behavior continue into the extension.

| Section | Intended route and challenge |
|---|---|
| Opening | Original tee → bank → rescue switch. Existing scenery and bank collision face stay intact. |
| Connection | Stage through (0,20), the old northern cliff gateway at (0,26), then (0,31), avoiding the pocket wall and cliff corners. |
| First dogleg | Reach the west opening centred at (−14,38), 12 m wide. Off-line snow catches cost another setup shot. |
| Second dogleg | Cross toward the east opening at (12,54), 8 m wide. Hit EastSwitch at (10, 60) beyond this opening to unlock the cup. From (12, 50), try the Standard club at half power. |
| Final approach | Stage near (−9,64), then aim through the offset 4 m opening at (−6,68) toward the cup at (0,76). Critical side aprons leave this line clear. |
| Finish | Cup → gate at (0,78.3) → WalkTarget near (0,79.8) → Ending. No obstacles are placed on this automatic walk. |

The gates are physical obstacles, not new checkpoint goals. Skilled lofted shortcuts remain possible. Standard Club must suffice; do not assume Sledgehammer unlocks. The [#46 budget](decisions/0027-lake-balance.md) uses 216 start / 10 shot cost / 60 Warning / 20 Critical seconds. The intended shot count and remaining time need human balancing rather than a claim that the larger course is already tuned.

Review the [source-derived course plan](images/lake-expanded-course-plan.svg). It shows floor, route, barriers and snow pads; it is not a rendered Unity screenshot.

## Safe migration and repairs

**Lake: Expand Challenge Course** is the explicit expansion operation. It recognizes the original default cup/gate/north-rim poses and their expanded targets. It aborts before scene changes if these have unrelated custom poses or the connecting floor does not match the expected seam. Read the message and review the authored placement; do not reset custom work blindly.

The tool adds `NorthExpansion` groups beneath the three existing LakeLandscape roots. `LakeCourseExpansion` on the course group stores both floor sections, route waypoints and explicit physics surfaces. Reruns preserve named geometry, material/particle tuning and populated mappings. Missing new surface references are appended to the existing ice, snow and Critical arrays; old entries are not replaced. Scene changes are undoable; generated projected mesh assets persist through scene Undo. No source scene, prefab, asset or metadata is edited as text.

**Lake: Build Playable Level** remains the shared setup/repair command. It does not expand a small course automatically. Once expansion exists, it also reconnects its missing physics references, render UVs and weather without resetting its geometry. The widened old north rim receives new metre-sized UVs to avoid stretched ice.

## Ticket #118 audit

The saved scene audited on 2026-12-13 already contains the required skeleton, shared ball/ShotController/avatar, aim cone, power meter, camera/explore mode, LevelManager, HUD/menus, exit and GameSession. All saved script GUIDs resolve, and the five enabled build scenes include L3 and Ending. Player ice movement and snow catches are also saved, with 13 original walking-ice bindings and 11 original snow colliders before expansion.

The attached ticket's **G / TEMP** instruction was transitional. Current completion uses rescue switch → golem turn → east switch → cup → LevelManager opens the gate → avatar walks through → Ending. Do not re-add `AvatarWiring_TEMP` or `OrbitFollowCamera`. **Lake: Validate Ticket 118** checks this current shared framework independently of the landscape expansion. It reports authoring facts; actual natural shots and visual acceptance remain human checks.

## In Unity

1. Stop Play Mode and open only **L3_Lake**. Let scripts compile. Run **Magic > Level > Lake: Build Playable Level** if repairing missing shared setup.
2. Run **Magic > Level > Lake: Expand Challenge Course**. It moves recognized default finish/rim objects and adds the new basin. There is no confirmation dialog; a custom-pose message means the operation stopped for review, without resetting those edits.
3. Inspect `Environment/{Course,Boundary,Props}/LakeLandscape/NorthExpansion`, `Gameplay/Goal/Cup`, `Gameplay/Exit/Gate` and the two north emitters under `Environment/Weather`. Verify the floor connection at z25, all three gaps, snow/ice textures, weather coverage and clear final walk. One scene Undo restores the previous course; asset files persist.
4. Run **Lake: Validate Expanded Course**, **Lake: Validate Playable Level**, **Lake: Validate Ticket 118**, **Lake: Validate Ice Danger**, **Lake: Validate Player Ice Physics** and **Lake: Validate Ball Snow Landing**. Resolve Console `[Magic]` warnings. Confirm enabled Build Settings order: MainMenu, L1_Garden, L2_Desert, L3_Lake, Ending.
5. Save L3. Play from the tee using Standard Club: bank/rescue → both doglegs → east switch → final approach → cup → full gate walk → Ending. Check that ice permits controlled staging, snow catches once and allows the next shot, and a miss near the cup remains recoverable. Test pause, Warning/Critical, failure and Retry. Reopen the scene to confirm the expansion and bindings were saved.

Unity verification passed **90 EditMode and 42 PlayMode checks**, including the complete expanded state in a disposable production-scene preview, real ball travel across the floor join, and two ordinary shots followed by the actual exit walk into Ending. The tests preserve the saved source scene/assets; NullGfx camera suppression is test-only. Details and result paths are in the [current prompt log](prompt-log/2026-12-13-01-lake-expansion-ticket118.md). A subsequent [#33 verification](prompt-log/2026-12-13-02-lake-danger-visibility.md) confirmed the saved production scene contains the expanded course, including the new danger visuals. Natural route balance and visual acceptance still need the human playthrough.
