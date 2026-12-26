# Form B (program evaluation): DRAFT self-assessment for paper review (#84)

> **Status:** draft, updated 2026-12-26. Built from **what is in the scenes and code on `main` (`63133ea`)**, not from the plan. L3 facts are read from the scene file, code and Pongpat's docs; nobody has recorded a full playthrough by hand yet. Print it, mark it up, and put decisions back in #84.
> On presentation day we hand in Form B on paper with: group ID, names + student IDs, **each finished item written out explicitly with how many**, a self-score per item and the **total group score**. TAs verify at the source check, and **every claimed item must also appear in the slides and the live demo**.
> Rubric: `docs/references/course/rubric-form-b-program.md`. Per item: **Above average 6**, Average 3–5, Below average 0–2.
> Legend: ✅ claimable now · ⚠️ partial · ❌ not there · **☐** review box. "Henry" = git authors *Henry Wu* + *Pu-Hsuan Wu*.

| Field | Value | ☐ |
|---|---|---|
| Group ID | **4** (E3 zip: `4_HoleInOneForHerHeart.zip` ☐ confirm name format) | ✅ |
| Game | Hole in One for Her Heart | ☐ |
| Members | Henry 吳普軒 314553047 · Bahadir Emre Koksal 柯昊瀚 314540047 · Pongpat Weesommai 余蓬勃 310540028 | ☐ |

---

## 0. Headline (2026-12-26)

**All three levels are built and merged.** L3 Frozen Lake (#176) launched with ice / snow / granite textures, a rescue switch → cup → exit goal chain, a running danger timer (216 s since #187) with spreading cracks, slippery patches and a collapsing walkway, explore mode + camera rig, `LevelManager`, HUD and three initial particle effects.

Since then Pongpat added the **ice golem + rescue puzzle** (#178) and **four L3 sounds + music** (#179). The ball skid and fracture chips (#41) bring L3 to five distinct effects. The Ending now plays the rescue before the totals and offers scrollable credits (#50).

Ending shows the score for each completed level and the total for the run (#43). Saving one stroke is worth more than the full time bonus on any current course.

**Save/load** (#44) uses one manual slot. For the demo, collect the Desert key and take a shot. Pause, save, return to the main menu and click Continue. Check the open door, stroke count, remaining time, hamster and ball positions.

Risk: L2 and L3 both use a golem that kicks the ball, and the rule asks for "totally different" monsters. In the demo, show what only the ice golem does: it guards the switch and turns away when the switch is hit.

| | Dec 15 (L2 merged) | Before #41 (golem and sounds) | With all five L3 effects (#41) |
|---|---|---|---|
| Core items (12 × 6 = 72) | ~60–63 | ~68–69 | ~70–71 (72 if L2's textures give item 6 full marks) |
| Missing-level penalty | −30 | **0** | 0 |

---

## 1. Hard rule: one level per member (−30 each missing)

| Level | Owner | Scene state | Distinct monster | Status |
|---|---|---|---|---|
| L1 Sunny Garden | Henry | Built: 540 GameObjects + 903 prefab instances, textured, lit, FX, sounds, cat NPC | Sir Grumblepaws (cat) | ✅ |
| L2 Windy Desert | Bahadir | Built (#171): 532 GameObjects + 360 prefab instances, Kenney models, wind, key + gate, golem, danger timer + sandstorm, FX, sounds, explore mode | **Sand golem** (Tripo3D + Mixamo, patrols and kicks the ball), replaces the planned scarabs. L2 also reuses the L1 cat as the time-up threat | ✅ |
| L3 Frozen Lake | Pongpat | Built (#176, #178, #179, #41, #35): 391 active environment meshes (#76), ~80 × 110 m course with two doglegs, textured ice / snow / granite, rescue switch → golem turns → east switch → cup → exit, danger timer + ice escalation, weather, sounds + music, explore mode, `LevelManager`. Full playthrough and Windows check pending | **Ice golem** (Tripo3D + Mixamo, own model): guards the switch, chases and kicks the ball, turns away when the switch is hit. ⚠️ Same creature type and kick as L2 | ✅ |

## 2. Core items (6 pts each for above average)

### 2.1 Summary

| # | Item | Above average needs | What we can claim today | Self-score | ☐ |
|---|---|---|---|---|---|
| 1 | Program source (team LOC) | 800+ | ~43,600 code lines of our own C# (§3) | **6** | ☐ |
| 2 | Character leveling | ≥ 5 levels **and** ≥ 5 skills | 5 levels (XP 100/250/450/700); 3 clubs (Lv 1/2/4) + 2 shot skills: Steady Paws (Lv 3, power marker 1.5× slower), Eagle Eye (Lv 5, aim cone half as wide), #158 | **6** (5 levels, 5 skills) | ☐ |
| 3 | Scene design ≥ 100 objects | ≥ 100 | L1 ✅ (540 + 903 prefab instances). L2 ✅ (532 + 360). L3 ✅ 391 active environment meshes, excluding gameplay objects, UI and particles | **6** | ☐ |
| 4 | Particle systems | ≥ 5 **per member** | Henry 6 (L1). Bahadir 7 (L2: wind streaks, dust drift, embers, heat smoke, key shine, key burst, button sparks). Pongpat 5 (L3). | **6** | ☐ |
| 5 | Sound effects | ≥ 4 **per member** | Henry ~18 shared and Garden cues. Bahadir 4 (wind, door, golem notice and kick). Pongpat 7 (ice fracture, snow catch, lever chime, patrol restart, ice footsteps, snow footsteps, victory chime). Music excluded. | **6** | ☐ |
| 6 | Material + texture mapping | All objects, floor, terrain, walls | L1 fully textured (Kenney atlas, 4-layer terrain, skybox). L2: Kenney colormap models, textured golem and tumbleweeds, sand ground ☐ Bahadir: textured or plain colour? L3: ice, powder-snow and granite textures with normal maps on floor, walls, hills and tower; mapped cup, flag, bank marker, tower window, both levers and exit (#76) | **4–5** | ☐ |
| 7 | Misc items | ≥ 5 | Main menu, story intro pages, settings (3 volumes), pause menu, time-up/retry dialog, ending results screen, credits screen, manual save/load (#44) (8). Character selection and level select remain absent. | **6** | ☐ |
| 8 | GUI items on screen | ≥ 5 different | Danger time bar, stage icon, stroke counter, power meter, club cards, XP bar, minimap, dialog bar, danger vignette (9) | **6** | ☐ |
| 9 | FSMs (each ≥ 4 states) | ≥ 5 | Cat (5) ✅, Danger (4) ✅, Player mode (4) ✅, Golem (5) ✅, Level flow (4) ✅ (Danger, Player mode and Level flow run in all three levels), Ice golem (7) ✅ and Rescue puzzle (5) ✅ in L3; Shot (2) ❌. See `fsm-draft.md` | **6** (7 FSMs) | ☐ |
| 10 | Monster/NPC skills | ≥ 5 | Cat (L1): ear/tail twitch, suspicious look-around, head tracks the ball, NavMesh search around the trap, wake → level lost. Golem (L2): patrol A ↔ B, detect a resting ball ("huh"), chase on the NavMesh, kick the ball, cooldown. Ice golem (L3): patrol, notice, chase, kick, turn away when the switch is hit, 8 s distraction | **6** | ☐ |
| 11 | Environment interaction | ≥ 5 different ways | L1: pond / out of bounds (ball returns), splash trap (bonus + level up), XP seed pickups, cup (goal order), gate portal (opens, walk-through). L2: wind on the flying ball, hot plate launches the hamster, key pickup opens the gate, rolling tumbleweeds, banner button bonus, ball sinks into the cup. L3: slippery ice walking (slide and slow braking), snow catches the ball, paired switches turn the golem away then unlock the cup, Critical ice patches lose their grip, ice breaks beneath the hamster at time up | **6** | ☐ |
| 12 | Game/character control | Mouse + keyboard | Mouse: shoot, orbit, wheel = club. Keyboard: WASD walk, Shift sprint, Space jump, V camera view, Q leave the shot (all levels), 1/2/3 clubs, Esc pause, R retry, `-`/`=` minimap zoom | **6** | ☐ |
| 13 | Others: **golf shot system** (game) | — | Accepted in #84 (PO 2026-12-08): cycling power meter + accuracy cone + club profiles (Standard / Sledgehammer / Mysterious: range, accuracy, swing style) + unlockable shot skills (`ShotController.cs`, `ClubProfile`) | ☐ | ☐ |
| 14 | Others: **quality deliverable: Scrum process + automated tests** (group) | — | Scrum: 10 one-week sprints as GitHub milestones (Sprint 0 → Sprint 9 Final Demo), GitHub Project #2 board (Todo / In Progress / Done), 97 backlog issues (86 closed), 90 merged pull requests (☐ not all were reviewed, e.g. #176, #178–#184, #186 and #187; word this carefully), 27 ADRs, 108 prompt logs; humans as Product Owner, AI agents as Scrum Master (`docs/scrum/process.md`). Tests: 67 test files with 302 Unity Test Framework tests (184 `[Test]`, 118 `[UnityTest]`; Edit and Play mode) for the shot model, danger timer, level flow, session/XP, save/load, the L2 key/door/wind/sandstorm, the L3 course/ice/snow/golem/audio, scoring, the Ending rescue and credits, a three-level campaign run and the mini-exercises (`Assets/_Project/Tests/`). Gap: sprint records only for Sprints 0–1 (`docs/scrum/sprints/`) | ☐ | ☐ |

### 2.2 Write-out for the paper form (L1 + L2 + L3 on `main`)

Copy the items, with counts, into Form B:
- **Leveling:** 5 character levels; unlocks: Standard club (Lv 1), Sledgehammer (Lv 2), Steady Paws skill (Lv 3), Mysterious wand (Lv 4), Eagle Eye skill (Lv 5).
- **Particles (Henry, 6):** impact sparks, water splash, confetti, cat "Zzz", falling leaves, fireflies. **(Bahadir, 7):** wind streaks, dust drift, hot-plate embers, heat smoke, key shine, key burst, button sparks. **Pongpat (5)** — snowfall, ice gusts, ball skid, snow impact and fracture chips.
- **Sounds (Henry):** swing ×3 styles, ground bounce, hard bounce, out of bounds, footstep, goal reached, gate open, XP pickup, level up, level failed, cat suspicious, cat wake, pond splash, UI click/back/slider, club select; music: menu, L1, L2 desert ambient, ending. **(Bahadir, 4):** storm wind loop, gate opening, golem "huh", golem kick. **(Pongpat, 7):** first ice fracture, snow catch, rescue switch chime, golem resuming patrol, ice footsteps, snow footsteps, victory chime. Frozen Lake also plays Ice Cavern Loop.
- **Misc (8)** — main menu, story intro, settings, pause menu, time-up/retry dialog, ending results screen, credits screen, manual save/load.
- **GUI (9):** time bar, stage icon, stroke counter, power meter, club cards, XP bar, minimap, dialog bar, danger vignette.
- **FSMs:** cat alert (5 states), danger timer (4), player mode (4), sand golem (5), level flow (4), ice golem (7), rescue puzzle (5).
- **NPC skills (cat):** twitch, look around, track the ball, search walk, wake. **(golem):** patrol, detect, chase, kick, cooldown. **(ice golem):** patrol, notice, chase, kick, turn away, stay distracted.
- **Environment interaction (5 in L1, +6 in L2, +5 in L3):** pond, splash trap, XP seeds, cup, gate portal; L2: wind on the ball, hot-plate launch, key → gate, rolling tumbleweeds, banner bonus button, ball sinks into the cup; L3: slippery ice walking, snow catches the ball, chained switches unlock the cup, Critical ice patches, time-out plunge.
- **Control:** mouse + keyboard.
- **Others (game):** golf shot system: power meter, accuracy cone, 3 club profiles, shot skills.
- **Others (group):** quality deliverable: Scrum process (10 weekly sprints, project board, 97 issues, 90 merged PRs, 27 ADRs) + 302 automated tests (Edit and Play mode).

### 2.3 Per-member gaps (status 2026-12-26)

| Item | Henry (L1) | Bahadir (L2) | Pongpat (L3) |
|---|---|---|---|
| Merged to `main` | ✅ | ✅ #171 | ✅ #176 |
| Level scene playable | ✅ | ✅ shots, explore mode, danger timer, cup | ⚠️ yes by automated tests; full human playthrough pending |
| ≥ 100 objects, textured | ✅ | ✅ (#75) | ✅ 391 active environment meshes (#76) |
| Particles ≥ 5 | ✅ 6 | ✅ 7 | ✅ 5 (#41) |
| Sounds ≥ 4 | ✅ | ✅ 4 | ✅ 7 (#73, #46) |
| Monster (different per level) | ✅ cat | ✅ sand golem | ✅ ice golem (#26) ⚠️ also a golem that kicks the ball |
| FSM ≥ 4 states | ✅ cat | ✅ golem (5) + player mode (4) | ✅ ice golem (7) + rescue puzzle (5) + danger timer (4) + level flow (4) |
| NPC skills | 5 (cat) | ✅ 5 (golem) | ✅ 6 (ice golem) |
| Lighting ≥ 3 / level | ✅ | ✅ 3 (sun, key light, flickering hot-plate light) | ✅ moonlight, tower lamp, east shimmer and exit glow |
| `LevelManager` in the scene | ✅ (#174) | ✅ | ✅ (#176) |

Henry: **real skills** done in #158 (leveling → 6). The Lever is L3's rescue switch (placed in #176), so it counts in L3, not L1.

### 2.4 Particle inventory (for report §10)

| # | Effect | Level | Trigger | Author | Snap ☐ |
|---|---|---|---|---|---|
| 1 | `FX_ImpactSparks` | L1 | Every shot (`ShotImpactEffect`) | Henry | ☐ |
| 2 | `FX_WaterSplash` | L1 | Ball in the pond; splash trap hit (`BallTriggerEffect`) | Henry | ☐ |
| 3 | `FX_Confetti` | L1 | Ball in the cup | Henry | ☐ |
| 4 | `FX_CatZzz` | L1 | While the cat sleeps (`CatSleepEffect`) | Henry | ☐ |
| 5 | `FX_FallingLeaves` (×8) | L1 | Ambient under trees | Henry | ☐ |
| 6 | `FX_Fireflies` (+ particle lights) | L1 | Ambient near the cat | Henry | ☐ |
| 7 | `FX_WindStreaks` (×2) | L2 | Always on in each wind zone | Bahadir | ☐ |
| 8 | `FX_DustDrift` (×2) | L2 | Always on in each wind zone | Bahadir | ☐ |
| 9 | `FX_Embers` | L2 | Always on at the hot plate | Bahadir | ☐ |
| 10 | `FX_HeatSmoke` | L2 | Always on at the hot plate | Bahadir | ☐ |
| 11 | `FX_Shine` | L2 | Around the key until it is collected | Bahadir | ☐ |
| 12 | `FX_KeyBurst` | L2 | The hamster collects the key | Bahadir | ☐ |
| 13 | `FX_ButtonHit` (+ `Puff`) | L2 | The ball hits the banner's bonus button | Bahadir | ☐ |
| — | L2 also reuses `FX_Confetti` (cup) and `FX_CatZzz` (cat), and the L3 cup reuses the confetti burst; the sandstorm is fog + a screen overlay, not particles | L2, L3 | | | |
| 14 | `FX_LakeSnowfall` (×2) | L3 | Continuous flakes over the two basins | Pongpat | ✅ |
| 15 | `FX_LakeIceGusts` (×2) | L3 | Two low bursts per 12-second cycle | Pongpat | ✅ |
| 16 | `FX_IceSkid` | L3 | Fast ball moving along solid ice | Pongpat | ✅ |
| 17 | `FX_SnowImpact` | L3 | Once per catch on solid snow | Pongpat | ✅ |
| 18 | `FX_CrackChips` | L3 | Advancing tips of the danger-driven fractures | Pongpat | ✅ |

The two basins share the same weather effects. Only the chips count toward the total for the cracks. The crack lines use a reveal shader. The plunge reuses the Garden splash from item 2.

### 2.5 Sound inventory (for report §11)

| # | Sound | Level | Trigger | Author |
|---|---|---|---|---|
| 1–3 | Swing (club / hammer / tap) | all* | Shot taken, by swing style | Henry |
| 4–5 | Bounce on ground / hard surface | all* | Ball collision | Henry |
| 6 | Out of bounds | all* | Ball enters invalid zone | Henry |
| 7 | Footstep | L1, L2 | Hamster walks (L3 has its own, 27–28) | Henry |
| 8 | Goal reached | all* | A goal (trap, cup) is met | Henry |
| 9 | Gate open | all* | All goals met, exit opens | Henry |
| 10 | XP pickup | all* | Seed collected | Henry |
| 11 | Level up | all* | XP crosses a threshold | Henry |
| 12 | Level failed | all* | Time up | Henry |
| 13–15 | Cat suspicious, cat wake, pond splash | L1 | Cat state change; ball in pond | Henry |
| 16–18 | UI click, back, slider tick; club select | menus | UI | Henry |
| M1–M4 | Music: menu (Kevin MacLeod), L1 (PulseBox), L2 desert ambient (ZHRØ), ending (Alena Smirnova) + fanfare | | Scene start | (third party, wired by Henry; L2 track by Bahadir) |
| 19 | Storm wind (loop, 3D) | L2 | Always, near each wind zone | Bahadir |
| 20 | Gate opening | L2 | The key is collected and the door opens | Bahadir |
| 21 | Golem "huh" | L2 | The golem notices the resting ball (enters Chase) | Bahadir |
| 22 | Golem kick | L2 | The golem's foot hits the ball | Bahadir |
| — | Fanfare (reused) | L2 | The ball sinks into the cup (`DesertHoleFinish`) | Bahadir |
| 23 | Ice fracture | L3 | First fissure starts spreading near the tee | Pongpat |
| 24 | Snow catch | L3 | Snow arrests a landing or roll-in | Pongpat |
| 25 | Rescue chime | L3 | First accepted hit on each lever | Pongpat |
| 26 | Patrol restart | L3 | The golem resumes patrol after eight seconds of distraction | Pongpat |
| 27 | Ice footsteps (2 variants) | L3 | Hamster walks on ice | Pongpat |
| 28 | Snow footsteps (2 variants) | L3 | Hamster walks on snow | Pongpat |
| 29 | Victory chime | L3 | The ball drops into the cup (`LakeHoleFinish`) | Pongpat |
| M5 | Ice Cavern Loop (Sirkoto51) | L3 | Scene start | Pongpat |

\* All three levels use `GameplaySounds`. L3 reuses 21 and 22 without counting them again. Effects 23–29 were generated with OpenAI Sound and edited for this game. See `CREDITS.md` for sources.

## 3. Individual bonus (LOC written by one member)

| LOC per member | Bonus |
|---|---|
| ≥ 3000 | +10 |
| 2000–3000 | +5 to +9 |
| 1500–2000 | +1 to +4 |

From `tools/loc-by-author.sh` (#82) at `63133ea` (`main`, 2026-12-26). **Code lines** (no blank or comment-only lines):

| Member | Game + Core | Editor | Mini-ex | Tests | Code lines | Likely bonus |
|---|---|---|---|---|---|---|
| Henry | 5,786 | 8,973 | 759 | 1,913 | 17,431 | +10 |
| Pongpat | 3,116 | 9,040 | 1,015 | 9,552 | 22,723 | +10 (Game + Core alone is already ≥ 3,000) |
| Bahadir | 1,590 | 703 | 971 | 168 | 3,432 | +10 if all count; Game + Core alone 1,590 → +1 to +4 |

☐ Ask the TA which code counts (Editor tools? tests? mini-exercises?).

## 4. Game enhancement (extra points)

| Item | Scoring | Today | Claim ☐ |
|---|---|---|---|
| Extra level | +5 each (≤ +10) | None | — |
| Simulation technique | +2 each own (≤ +10) | Rigidbody ball with rest detection, aim-cone launch math, NavMesh search; L2: own wind/launch/grip zones on the walker and airborne-only wind on the ball; L3: ice inertia for the walking hamster (acceleration, braking, slide) and snow catches. No steering, mass-spring or cloth. Mostly built-in Unity physics, so weak | ☐ maybe +2–4 |
| Network game | ≤ +10 | None | — |
| Artwork made by us | ≥ 3 above average | Hamster, princess, cat: **Tripo3D AI-generated**, then decimated, rigged and animated by Henry in Blender; Sketchfab tools modified by Henry's scripts; Gemini menu art. Sand golem (Bahadir): Tripo3D from Henry's concept art, Mixamo rig and clips. **No fully hand-made model** for any member (#80 closed without one) | ⚠️ ☐ ask TA whether AI base + own rig/animation counts |
| Lighting (≥ 3 different effects per region per level) | | L1: directional sun, pond shimmer spot (`LightShimmer`), exit glow point, firefly particle lights, defeat-stage key light. L2: sun, key light, flickering hot-plate point light (`LightShimmer`) + glowing disc. L3 uses moonlight, a warm tower lamp, a cyan shimmer at the east dogleg and a pulsing gate light when the exit opens. | ✅ L1 + L2 + L3 |
| Scene effects (≥ 5) | | L1: linear fog, skybox, post-processing (bloom, colour adjustments, tonemapping, vignette), sun lens flare, danger pulse volume, shadows. L2: sandstorm fog + noise/vignette overlay driven by the danger stage. L3: linear fog, soft shadows, blue ambient tint, bloom, colour adjustments, tonemapping (the cracks and the twilight sky are claimed under Other techniques instead) | ✅ ≥ 5 (L1, L3) |
| Item composition | ≥ 3 | None (#81 optional) | — |
| Other techniques | Our own items | Chosen by the PO on 2026-12-26. **(1) Shot, danger timer and shared states as one system** (whole team): every shot costs time from one hidden budget (`LevelManager` → `DangerManager`); all three levels react to the same four states (Normal, Warning, Critical, Failed): cat in L1, sandstorm in L2, ice in L3. **(2) Our own shaders** (Pongpat, L3): growing cracks (`Fracture.shader`, revealed along each crack by the danger timer), meltwater (`Meltwater.shader`), twilight sky (`Twilight.shader`). ⚠️ The golf shot is also core item 13 and the timer is also an FSM: here, describe the **connection** between them, not the power meter or clubs again. Demo: one real shot (the bar drops), F2, F3, F6 | ☐ ask the TA how many points |

## 5. Mini-exercises (separate grading, listed for completeness)

| Member | Exercise folders | State |
|---|---|---|
| Henry | 4A1 Hierarchical model, 4A3 Game portals, 4C4 Object interaction, 4E3 Game UI | ✅ all 4 (4A1 cube hand merged in #172) |
| Pongpat | 4C4 Object interaction, 4D3 Character particle effects, 4E1 Save & Load, 4E2 Function selection | ✅ all 4 (with tests) |
| Bahadir | 4D1 Environment effects ✅; 4B1 A* ✅ (own A*: grid, binary heap, octile heuristic, click to move); 4B2 AI characters ✅ (NavMesh chaser); 4A2 Navigation ✅ (demoed; code lives outside this repo) | ✅ all 4 |

## 6. Open questions (mark on paper)

1. ✅ Group ID = 4.
2. ✅ L2 merged (#171) with danger timer, 7 particles and 4 sounds. ✅ L3 merged (#176). ✅ Ice golem (#178) and 4 sounds (#179). ✅ Pongpat has five Lake effects (#41).
3. ☐ What LOC counts for the individual bonus (Editor tools, tests)?
4. ☐ Do AI-generated base models that we rigged and animated count as "artwork made by us"?
5. ✅ Real skills picked and built (#158): Steady Paws, Eagle Eye.
6. ✅ `LevelManager` and explore mode are in all three levels (L3 in #176).
7. ✅ Core "Others" (PO 2026-12-08): golf shot system; Scrum process + automated tests as one quality-deliverable item. ✅ Enhancement "Other techniques" (PO 2026-12-26): shot + danger timer + shared states as one system; our own shaders.
