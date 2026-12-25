# Form B (program evaluation): DRAFT self-assessment for paper review (#84)

> **Status:** draft, updated 2026-12-15. Built from **what is in the scenes and code on `main` (`4f9d7e2`, L2 merged in #171 on 2026-12-13)**, not from the plan. Print it, mark it up, and put decisions back in #84.
> On presentation day we hand in Form B on paper with: group ID, names + student IDs, **each finished item written out explicitly with how many**, a self-score per item and the **total group score**. TAs verify at the source check, and **every claimed item must also appear in the slides and the live demo**.
> Rubric: `docs/references/course/rubric-form-b-program.md`. Per item: **Above average 6**, Average 3–5, Below average 0–2.
> Legend: ✅ claimable now · ⚠️ partial · ❌ not there · **☐** review box. "Henry" = git authors *Henry Wu* + *Pu-Hsuan Wu*.

| Field | Value | ☐ |
|---|---|---|
| Group ID | **4** (E3 zip: `4_HoleInOneForHerHeart.zip` ☐ confirm name format) | ✅ |
| Game | Hole in One for Her Heart | ☐ |
| Members | Henry 吳普軒 314553047 · Bahadir Emre Koksal 柯昊瀚 314540047 · Pongpat Weesommai 余蓬勃 310540028 | ☐ |

---

> **Audio update, 2026-12-25 (#73).** The sound rows below reflect the current Lake implementation. The Dec 15 snapshot and overall score estimates predate the Lake and golem merges (#176, #178).

## 0. Headline (2026-12-15)

**L1 Sunny Garden and L2 Windy Desert are built and merged; L3 Frozen Lake is still the empty skeleton** (29 GameObjects, 1 light, no textures, no FX, no sounds, no NPC) after the Dec 14 feature freeze. L2: 532 GameObjects + 360 prefab instances (Kenney Mini Arena, Pirate Kit, Graveyard Kit), explore mode + camera rig, wind zones, tumbleweeds, hot plate + key + gate, sand golem (5-state FSM), banner bonus, running danger timer (250 s) with sandstorm escalation and the cat, 7 own particle effects, 4 own sounds, 3 lights. The hard rule "one level per member, totally different scenes and monsters" costs **−30 per missing level: −30 today (L3)**. Per-member items (particles, sounds) are now met by Henry and Bahadir, not by Pongpat.

| | Dec 8 (`main`) | Today (L2 merged) | If L3 reaches L1's level by Dec 28 |
|---|---|---|---|
| Core items (12 × 6 = 72) | ~42 | ~60–63 | ~70–72 |
| Missing-level penalty | −60 | **−30** | 0 |

☐ PO: the freeze has passed; decide with Pongpat what L3 can still reach by Dec 28 (Dec 21 is the buffer).

---

## 1. Hard rule: one level per member (−30 each missing)

| Level | Owner | Scene state | Distinct monster | Status |
|---|---|---|---|---|
| L1 Sunny Garden | Henry | Built: 539 GameObjects + 903 prefab instances, textured, lit, FX, sounds, cat NPC | Sir Grumblepaws (cat) | ✅ |
| L2 Windy Desert | Bahadir | Built (#171): 532 GameObjects + 360 prefab instances, Kenney models, wind, key + gate, golem, danger timer + sandstorm, FX, sounds, explore mode | **Sand golem** (Tripo3D + Mixamo, patrols and kicks the ball), replaces the planned scarabs. L2 also reuses the L1 cat as the time-up threat | ✅ |
| L3 Frozen Lake | Pongpat | Empty skeleton (`LakeGreybox` tools/materials merged in #147/#148 but not used in the scene; `LevelManager` slot empty) | Guardian: **not in code** (#26) | ❌ (#11, #118, #25) |

## 2. Core items (6 pts each for above average)

### 2.1 Summary

| # | Item | Above average needs | What we can claim today | Self-score | ☐ |
|---|---|---|---|---|---|
| 1 | Program source (team LOC) | 800+ | ~29,900 code lines of our own C# (§3) | **6** | ☐ |
| 2 | Character leveling | ≥ 5 levels **and** ≥ 5 skills | 5 levels (XP 100/250/450/700); 3 clubs (Lv 1/2/4) + 2 shot skills: Steady Paws (Lv 3, power marker 1.5× slower), Eagle Eye (Lv 5, aim cone half as wide), #158 | **6** (5 levels, 5 skills) | ☐ |
| 3 | Scene design ≥ 100 objects | ≥ 100 | L1 ✅ (541 + 903 prefab instances). L2 ✅ (532 + 360). L3: 29 skeleton objects | **4** (two of three levels) | ☐ |
| 4 | Particle systems | ≥ 5 **per member** | Henry 6 (L1). Bahadir 7 (L2: wind streaks, dust drift, embers, heat smoke, key shine, key burst, button sparks). Pongpat 0 | **4** | ☐ |
| 5 | Sound effects | ≥ 4 **per member** | Henry ~18 shared and Garden cues. Bahadir 4 (wind, door, golem notice and kick). Pongpat 4 (ice fracture, snow catch, lever chime and patrol restart). Music excluded. | **6** | ☐ |
| 6 | Material + texture mapping | All objects, floor, terrain, walls | L1 fully textured (Kenney atlas, 4-layer terrain, skybox). L2: Kenney colormap models, textured golem and tumbleweeds, sand ground ☐ Bahadir: textured or plain colour? L3 white placeholders | **3–4** | ☐ |
| 7 | Misc items | ≥ 5 | Main menu, story intro pages, settings (3 volumes), pause menu, time-up/retry dialog, ending results screen (6). **Not there:** save/load in game, character selection, level select | **6** | ☐ |
| 8 | GUI items on screen | ≥ 5 different | Danger time bar, stage icon, stroke counter, power meter, club cards, XP bar, minimap, dialog bar, danger vignette (9) | **6** | ☐ |
| 9 | FSMs (each ≥ 4 states) | ≥ 5 | Cat (5) ✅, Danger (4) ✅, Player mode (4) ✅ (L1 + L2), Golem (5) ✅, Level flow (4) ✅ (L1 + L2); Shot (2) ❌. See `fsm-draft.md` | **6** (5 FSMs) | ☐ |
| 10 | Monster/NPC skills | ≥ 5 | Cat (L1): ear/tail twitch, suspicious look-around, head tracks the ball, NavMesh search around the trap, wake → level lost. Golem (L2): patrol A ↔ B, detect a resting ball ("huh"), chase on the NavMesh, kick the ball, cooldown | **6** | ☐ |
| 11 | Environment interaction | ≥ 5 different ways | L1: pond / out of bounds (ball returns), splash trap (bonus + level up), XP seed pickups, cup (goal order), gate portal (opens, walk-through). L2: wind on the flying ball, hot plate launches the hamster, key pickup opens the gate, rolling tumbleweeds, banner button bonus, ball sinks into the cup. Lever prefab not placed; surface physics only in a test scene | **6** | ☐ |
| 12 | Game/character control | Mouse + keyboard | Mouse: shoot, orbit, wheel = club. Keyboard: WASD walk, Shift sprint, Space jump, V camera view, Q leave the shot (L1 + L2), 1/2/3 clubs, Esc pause, R retry, `-`/`=` minimap zoom | **6** | ☐ |
| 13 | Others: **golf shot system** (game) | — | Accepted in #84 (PO 2026-12-08): cycling power meter + accuracy cone + club profiles (Standard / Sledgehammer / Mysterious: range, accuracy, swing style) + unlockable shot skills (`ShotController.cs`, `ClubProfile`) | ☐ | ☐ |
| 14 | Others: **quality deliverable: Scrum process + automated tests** (group) | — | Scrum: 10 one-week sprints as GitHub milestones (Sprint 0 → Sprint 9 Final Demo), GitHub Project #2 board (Todo / In Progress / Done), 97 backlog issues (64 closed), 73 merged pull requests with review, 15 ADRs, 75 prompt logs; humans as Product Owner, AI agents as Scrum Master (`docs/scrum/process.md`). Tests: 41 test files with 198 Unity Test Framework tests (127 `[Test]`, 71 `[UnityTest]`; Edit and Play mode) for the shot model, danger timer, level flow, session/XP, save/load, the L2 key/door/wind/sandstorm and the mini-exercises (`Assets/_Project/Tests/`). Gap: sprint records only for Sprints 0–1 (`docs/scrum/sprints/`) | ☐ | ☐ |

### 2.2 Write-out for the paper form (L1 + L2 on `main`)

Copy the items, with counts, into Form B:
- **Leveling:** 5 character levels; unlocks: Standard club (Lv 1), Sledgehammer (Lv 2), Steady Paws skill (Lv 3), Mysterious wand (Lv 4), Eagle Eye skill (Lv 5).
- **Particles (Henry, 6):** impact sparks, water splash, confetti, cat "Zzz", falling leaves, fireflies. **(Bahadir, 7):** wind streaks, dust drift, hot-plate embers, heat smoke, key shine, key burst, button sparks.
- **Sounds (Henry):** swing ×3 styles, ground bounce, hard bounce, out of bounds, footstep, goal reached, gate open, XP pickup, level up, level failed, cat suspicious, cat wake, pond splash, UI click/back/slider, club select; music: menu, L1, L2 desert ambient, ending. **(Bahadir, 4):** storm wind loop, gate opening, golem "huh", golem kick. **(Pongpat, 4)** — first ice fracture, snow catch, rescue switch chime, golem resuming patrol. Frozen Lake also plays Ice Cavern Loop.
- **Misc (6):** main menu, story intro, settings, pause menu, time-up/retry dialog, ending screen.
- **GUI (9):** time bar, stage icon, stroke counter, power meter, club cards, XP bar, minimap, dialog bar, danger vignette.
- **FSMs:** cat alert (5 states), danger timer (4), player mode (4), sand golem (5), level flow (4).
- **NPC skills (cat):** twitch, look around, track the ball, search walk, wake. **(golem):** patrol, detect, chase, kick, cooldown.
- **Environment interaction (5 in L1, +6 in L2):** pond, splash trap, XP seeds, cup, gate portal; L2: wind on the ball, hot-plate launch, key → gate, rolling tumbleweeds, banner bonus button, ball sinks into the cup.
- **Control:** mouse + keyboard.
- **Others (game):** golf shot system: power meter, accuracy cone, 3 club profiles, shot skills.
- **Others (group):** quality deliverable: Scrum process (10 weekly sprints, project board, 97 issues, 73 merged PRs, 15 ADRs) + 198 automated tests (Edit and Play mode).

### 2.3 Per-member gaps (status after the Dec 14 freeze)

| Item | Henry (L1) | Bahadir (L2) | Pongpat (L3) |
|---|---|---|---|
| Merged to `main` | ✅ | ✅ #171 | — |
| Level scene playable | ✅ | ✅ shots, explore mode, danger timer, cup | ❌ #11, #118 |
| ≥ 100 objects, textured | ✅ | ✅ (#75) | ❌ #76 |
| Particles ≥ 5 | ✅ 6 | ✅ 7 | ❌ #41 |
| Sounds ≥ 4 | ✅ | ✅ 4 | ✅ 4 (#73) |
| Monster (different per level) | ✅ cat | ✅ sand golem | ❌ guardian #26 |
| FSM ≥ 4 states | ✅ cat | ✅ golem (5) + player mode (4) | ❌ guardian / puzzle |
| NPC skills | 5 (cat) | ✅ 5 (golem) | ❌ #26 |
| Lighting ≥ 3 / level | ✅ | ✅ 3 (sun, key light, flickering hot-plate light) | ❌ |
| `LevelManager` in the scene | ✅ (#174) | ✅ | ❌ |

Henry: **real skills** done in #158 (leveling → 6). The Lever is already L3's rescue switch (Pongpat's Lake greybox tool), so it counts in L3, not L1.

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
| — | L2 also reuses `FX_Confetti` (cup) and `FX_CatZzz` (cat); the sandstorm is fog + a screen overlay, not particles | L2 | | | |
| — | L3: icy skid, snow puffs, crack decals (#41) | L3 | | Pongpat | ❌ |

### 2.5 Sound inventory (for report §11)

| # | Sound | Level | Trigger | Author |
|---|---|---|---|---|
| 1–3 | Swing (club / hammer / tap) | all* | Shot taken, by swing style | Henry |
| 4–5 | Bounce on ground / hard surface | all* | Ball collision | Henry |
| 6 | Out of bounds | all* | Ball enters invalid zone | Henry |
| 7 | Footstep | all* | Hamster walks | Henry |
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
| 25 | Rescue chime | L3 | First hit on the rescue switch | Pongpat |
| 26 | Patrol restart | L3 | The golem resumes patrol after eight seconds of distraction | Pongpat |
| M5 | Ice Cavern Loop (Sirkoto51) | L3 | Scene start | Pongpat |

\* All three levels use `GameplaySounds`. L3 reuses 21 and 22 without counting them again. Effects 23–26 were generated with OpenAI Sound and edited for this game. See `CREDITS.md` for sources.

## 3. Individual bonus (LOC written by one member)

| LOC per member | Bonus |
|---|---|
| ≥ 3000 | +10 |
| 2000–3000 | +5 to +9 |
| 1500–2000 | +1 to +4 |

From `tools/loc-by-author.sh` (#82) at `4f9d7e2` (`main`, 2026-12-13, after the L2 merge). **Code lines** (no blank or comment-only lines):

| Member | Game + Core | Editor | Mini-ex | Tests | Code lines | Likely bonus |
|---|---|---|---|---|---|---|
| Henry | 5,798 | 8,974 | 759 | 1,913 | 17,444 | +10 |
| Pongpat | 985 | 2,895 | 1,015 | 4,102 | 8,997 | +10 if Editor/tests count; Game + Core alone < 1500 |
| Bahadir | 1,596 | 703 | 971 | 168 | 3,438 | +10 if all count; Game + Core alone 1,596 → +1 to +4 |

☐ Ask the TA which code counts (Editor tools? tests? mini-exercises?).

## 4. Game enhancement (extra points)

| Item | Scoring | Today | Claim ☐ |
|---|---|---|---|
| Extra level | +5 each (≤ +10) | None | — |
| Simulation technique | +2 each own (≤ +10) | Rigidbody ball with rest detection, aim-cone launch math, NavMesh search; L2: own wind/launch/grip zones on the walker and airborne-only wind on the ball. No steering, mass-spring or cloth. Mostly built-in Unity physics, so weak | ☐ maybe +2–4 |
| Network game | ≤ +10 | None | — |
| Artwork made by us | ≥ 3 above average | Hamster, princess, cat: **Tripo3D AI-generated**, then decimated, rigged and animated by Henry in Blender; Sketchfab tools modified by Henry's scripts; Gemini menu art. Sand golem (Bahadir): Tripo3D from Henry's concept art, Mixamo rig and clips. **No fully hand-made model** for any member (#80 closed without one) | ⚠️ ☐ ask TA whether AI base + own rig/animation counts |
| Lighting (≥ 3 different effects per region per level) | | L1: directional sun, pond shimmer spot (`LightShimmer`), exit glow point, firefly particle lights, defeat-stage key light. L2: sun, key light, flickering hot-plate point light (`LightShimmer`) + glowing disc. L3: 1 directional | ⚠️ L1 + L2 |
| Scene effects (≥ 5) | | L1: linear fog, skybox, post-processing (bloom, colour adjustments, tonemapping, vignette), sun lens flare, danger pulse volume, shadows. L2: sandstorm fog + noise/vignette overlay driven by the danger stage | ✅ ≥ 5 (L1) |
| Item composition | ≥ 3 | None (#81 optional) | — |
| Other techniques | | **On hold until L2 and L3 are merged** (PO 2026-12-08); L2 is merged, L3 is not. Candidates: Editor "Magic" tool suite (scene setup without runtime building), ScriptableObject data design, interface-based architecture, L2's procedural sandstorm textures (no image assets). Tests moved to Others row 14; accessibility (#47) not built | ⏸ |

## 5. Mini-exercises (separate grading, listed for completeness)

| Member | Exercise folders | State |
|---|---|---|
| Henry | 4A1 Hierarchical model, 4A3 Game portals, 4C4 Object interaction, 4E3 Game UI | ✅ all 4 (4A1 cube hand in open PR #172) |
| Pongpat | 4C4 Object interaction, 4D3 Character particle effects, 4E1 Save & Load, 4E2 Function selection | ✅ all 4 (with tests) |
| Bahadir | 4D1 Environment effects ✅; 4B1 A* ✅ (own A*: grid, binary heap, octile heuristic, click to move); 4B2 AI characters ✅ (NavMesh chaser); 4A2 Navigation ✅ (demoed; code lives outside this repo) | ✅ all 4 |

## 6. Open questions (mark on paper)

1. ✅ Group ID = 4.
2. ✅ L2 merged (#171) with danger timer, 7 particles and 4 sounds. ☐ Pongpat: L3 is still the skeleton (−30). Minimum per level: playable, ≥ 100 objects, 5 FX, 4 sounds, 1 monster FSM.
3. ☐ What LOC counts for the individual bonus (Editor tools, tests)?
4. ☐ Do AI-generated base models that we rigged and animated count as "artwork made by us"?
5. ✅ Real skills picked and built (#158): Steady Paws, Eagle Eye.
6. ☐ Place `LevelManager` in L3 (#124 human steps) and explore mode in L3 (#125). L1 (#174) and L2 have both.
7. ✅ Core "Others" (PO 2026-12-08): golf shot system; Scrum process + automated tests as one quality-deliverable item. ⏸ Enhancement "Other techniques": decide after L3 is merged (L2 is in).
