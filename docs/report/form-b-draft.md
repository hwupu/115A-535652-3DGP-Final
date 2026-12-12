# Form B (program evaluation): DRAFT self-assessment for paper review (#84)

> **Status:** draft, updated 2026-12-08. Built from **what is in the scenes and code on `main` (`6c0a52c`) plus Bahadir's unmerged branch `feat/75-l2-desert-level`** (marked **L2 branch**; it counts only once merged), not from the plan. Print it, mark it up, and put decisions back in #84.
> On presentation day we hand in Form B on paper with: group ID, names + student IDs, **each finished item written out explicitly with how many**, a self-score per item and the **total group score**. TAs verify at the source check, and **every claimed item must also appear in the slides and the live demo**.
> Rubric: `docs/references/course/rubric-form-b-program.md`. Per item: **Above average 6**, Average 3–5, Below average 0–2.
> Legend: ✅ claimable now · ⚠️ partial · ❌ not there · **☐** review box. "Henry" = git authors *Henry Wu* + *Pu-Hsuan Wu*.

| Field | Value | ☐ |
|---|---|---|
| Group ID | **4** (E3 zip: `4_HoleInOneForHerHeart.zip` ☐ confirm name format) | ✅ |
| Game | Hole in One for Her Heart | ☐ |
| Members | Henry 吳普軒 314553047 · Bahadir Emre Koksal 柯昊瀚 314540047 · Pongpat Weesommai 余蓬勃 310540028 | ☐ |

---

## 0. Headline (2026-12-08)

**L1 Sunny Garden is built; L2 Windy Desert is built on Bahadir's unmerged branch; L3 Frozen Lake is still the empty skeleton** (29 GameObjects, 1 light, no textures, no FX, no sounds, no NPC). L2 on the branch: 507 GameObjects + 339 prefab instances (Kenney Mini Arena, Pirate Kit, Graveyard Kit), explore mode + camera rig, wind zone, rolling bushes, hot plate + key + gate, sand golem (5-state FSM), 2 particle systems, 3 lights; but **no running danger timer** (`DangerManager` object without its script) and no L2-specific sounds. The hard rule "one level per member, totally different scenes and monsters" costs **−30 per missing level**: **−60 on `main` today, −30 once the L2 branch is merged**. Most per-member items (particles, sounds) are still only met by Henry.

| | `main` today | With the L2 branch merged | If L2 + L3 reach L1's level by Dec 14 |
|---|---|---|---|
| Core items (12 × 6 = 72) | ~42 | ~48 | ~66–72 |
| Missing-level penalty | **−60** | **−30** | 0 |

☐ PO: raise this at the next sprint planning; Demo 2 (Dec 14) is the feature freeze.

---

## 1. Hard rule: one level per member (−30 each missing)

| Level | Owner | Scene state | Distinct monster | Status |
|---|---|---|---|---|
| L1 Sunny Garden | Henry | Built: 539 GameObjects + 903 prefab instances, textured, lit, FX, sounds, cat NPC | Sir Grumblepaws (cat) | ✅ |
| L2 Windy Desert | Bahadir | **L2 branch:** built, 507 GameObjects + 339 prefab instances, Kenney models, wind, key + gate, explore mode. `main`: empty skeleton | **Sand golem** (Tripo3D + Mixamo, patrols and kicks the ball), replaces the planned scarabs | ⚠️ merge the branch; add the danger timer (#117) |
| L3 Frozen Lake | Pongpat | Empty skeleton (`LakeGreybox` tools/materials merged in #147/#148 but not used in the scene; `LevelManager` merged in #166 but not placed) | Guardian: **not in code** (#26) | ❌ (#11, #118, #25) |

## 2. Core items (6 pts each for above average)

### 2.1 Summary

| # | Item | Above average needs | What we can claim today | Self-score | ☐ |
|---|---|---|---|---|---|
| 1 | Program source (team LOC) | 800+ | ~24,200 code lines of our own C# (§3) | **6** | ☐ |
| 2 | Character leveling | ≥ 5 levels **and** ≥ 5 skills | 5 levels (XP 100/250/450/700); 3 clubs (Lv 1/2/4) + 2 shot skills: Steady Paws (Lv 3, power marker 1.5× slower), Eagle Eye (Lv 5, aim cone half as wide), #158 | **6** (5 levels, 5 skills) | ☐ |
| 3 | Scene design ≥ 100 objects | ≥ 100 | L1 ✅ (539 + 903 prefab instances). L2 ✅ on the L2 branch (507 + 339). L3: 29 skeleton objects | **2–3** (one level) · **4–5** with L2 | ☐ |
| 4 | Particle systems | ≥ 5 **per member** | Henry 6 (L1). Bahadir 2 (L2 branch: embers, heat smoke). Pongpat 0 | **2** · 3 with L2 | ☐ |
| 5 | Sound effects | ≥ 4 **per member** | Henry ~18 cues + 4 music tracks. Bahadir 0 own (L2 branch plays the shared cues and the desert music through `GameplaySounds`), Pongpat 0 (no `GameplaySounds` in L3) | **2** | ☐ |
| 6 | Material + texture mapping | All objects, floor, terrain, walls | L1 fully textured (Kenney atlas, 4-layer terrain, skybox). L2 (L2 branch): Kenney colormap models, textured golem, plain-colour sand plane. L3 white placeholders | **2–3** | ☐ |
| 7 | Misc items | ≥ 5 | Main menu, story intro pages, settings (3 volumes), pause menu, time-up/retry dialog, ending results screen (6). **Not there:** save/load in game, character selection, level select | **6** | ☐ |
| 8 | GUI items on screen | ≥ 5 different | Danger time bar, stage icon, stroke counter, power meter, club cards, XP bar, minimap, dialog bar, danger vignette (9) | **6** | ☐ |
| 9 | FSMs (each ≥ 4 states) | ≥ 5 | Cat (5) ✅, Danger (4) ✅; with the L2 branch also Player mode (4) ✅ and Golem (5) ✅; Level flow (4): `LevelManager` merged but not placed in the scenes; Shot (2) ❌. See `fsm-draft.md` | **3** · **4–5** with L2 (6 with Level flow placed) | ☐ |
| 10 | Monster/NPC skills | ≥ 5 | Cat (L1): ear/tail twitch, suspicious look-around, head tracks the ball, NavMesh search around the trap, wake → level lost. Golem (L2 branch): patrol A ↔ B, detect a resting ball, chase on the NavMesh, kick the ball, cooldown | **3–4** · **6** with L2 | ☐ |
| 11 | Environment interaction | ≥ 5 different ways | L1: pond / out of bounds (ball returns), splash trap (bonus + level up), XP seed pickups, cup (goal order), gate portal (opens, walk-through). L2 branch: wind on the flying ball, hot plate launches the hamster, key pickup opens the gate, rolling tumble bushes. Lever prefab not placed; surface physics only in a test scene | **6** | ☐ |
| 12 | Game/character control | Mouse + keyboard | Mouse: shoot, orbit, wheel = club. Keyboard: 1/2/3 clubs, Esc pause, R retry, `-`/`=` minimap zoom | **6** | ☐ |
| 13 | Others: **golf shot system** (game) | — | Accepted in #84 (PO 2026-12-08): cycling power meter + accuracy cone + club profiles (Standard / Sledgehammer / Mysterious: range, accuracy, swing style) + unlockable shot skills (`ShotController.cs`, `ClubProfile`) | ☐ | ☐ |
| 14 | Others: **quality deliverable: Scrum process + automated tests** (group) | — | Scrum: 10 one-week sprints as GitHub milestones (Sprint 0 → Sprint 9 Final Demo), GitHub Project #2 board (Todo / In Progress / Done), 97 backlog issues (62 closed), 71 merged pull requests with review, 14 ADRs, 72 prompt logs; humans as Product Owner, AI agents as Scrum Master (`docs/scrum/process.md`). Tests: 39 test files with 192 Unity Test Framework tests (124 `[Test]`, 68 `[UnityTest]`; Edit and Play mode) for the shot model, danger timer, level flow, session/XP, save/load and the mini-exercises (`Assets/_Project/Tests/`). Gap: sprint records only for Sprints 0–1 (`docs/scrum/sprints/`) | ☐ | ☐ |

### 2.2 Write-out for the paper form (L1 on `main` + L2 branch)

Copy the items, with counts, into Form B:
- **Leveling:** 5 character levels; unlocks: Standard club (Lv 1), Sledgehammer (Lv 2), Steady Paws skill (Lv 3), Mysterious wand (Lv 4), Eagle Eye skill (Lv 5).
- **Particles (Henry, 6):** impact sparks, water splash, confetti, cat "Zzz", falling leaves, fireflies. **(Bahadir, 2, L2 branch):** hot-plate embers, heat smoke.
- **Sounds (Henry):** swing ×3 styles, ground bounce, hard bounce, out of bounds, footstep, goal reached, gate open, XP pickup, level up, level failed, cat suspicious, cat wake, pond splash, UI click/back/slider, club select; music: menu, L1, L2 desert ambient, ending.
- **Misc (6):** main menu, story intro, settings, pause menu, time-up/retry dialog, ending screen.
- **GUI (9):** time bar, stage icon, stroke counter, power meter, club cards, XP bar, minimap, dialog bar, danger vignette.
- **FSMs:** cat alert (5 states), danger timer (4); L2 branch: player mode (4), sand golem (5).
- **NPC skills (cat):** twitch, look around, track the ball, search walk, wake. **(golem, L2 branch):** patrol, detect, chase, kick, cooldown.
- **Environment interaction (5 in L1, +4 in L2):** pond, splash trap, XP seeds, cup, gate portal; L2 branch: wind on the ball, hot-plate launch, key → gate, rolling bushes.
- **Control:** mouse + keyboard.
- **Others (game):** golf shot system: power meter, accuracy cone, 3 club profiles, shot skills.
- **Others (group):** quality deliverable: Scrum process (10 weekly sprints, project board, 97 issues, 71 merged PRs, 14 ADRs) + 192 automated tests (Edit and Play mode).

### 2.3 Per-member gaps (what each owner must add by Dec 14)

| Item | Henry (L1) | Bahadir (L2) | Pongpat (L3) |
|---|---|---|---|
| Merged to `main` | ✅ | ❌ open a PR for `feat/75-l2-desert-level` | — |
| Level scene playable | ✅ | ⚠️ L2 branch: shots, explore mode, cup; **no danger timer** (#117) | ❌ #11, #118 |
| ≥ 100 objects, textured | ✅ | ✅ L2 branch (#75) | ❌ #76 |
| Particles ≥ 5 | ✅ 6 | ⚠️ 2 (embers, heat smoke); 3 more (#40) | ❌ #41 |
| Sounds ≥ 4 | ✅ | ❌ shared cues only; 4 L2 sounds (#42) | ❌ #73 |
| Monster (different per level) | ✅ cat | ✅ sand golem (L2 branch) | ❌ guardian #26 |
| FSM ≥ 4 states | ✅ cat | ✅ golem (5) + player mode (4) (L2 branch) | ❌ guardian / puzzle; place `LevelManager` (#124) |
| NPC skills | 5 (cat) | ✅ 5 (golem, L2 branch) | ❌ #26 |
| Lighting ≥ 3 / level | ✅ | ✅ 3 (sun, key light, flickering hot-plate light; L2 branch) | ❌ |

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
| 7 | `FX_Embers` | L2 (L2 branch) | Always on at the hot plate | Bahadir | ☐ |
| 8 | `FX_HeatSmoke` | L2 (L2 branch) | Always on at the hot plate | Bahadir | ☐ |
| — | L2: sand gusts, sandstorm (#40) | L2 | | Bahadir | ❌ |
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
| M1–M3 | Music: menu (Kevin MacLeod), L1 (PulseBox), ending (Alena Smirnova) + fanfare | | Scene start | (third party, wired by Henry) |
| — | L2 golem kick, sand landing, wind, key pickup, gate (#42) | L2 | | Bahadir ❌ |
| — | L3 ice crack, guardian hit, snow landing (#73) | L3 | | Pongpat ❌ |

\* shared cues, wired in L1 and in L2 (L2 branch, `GameplaySounds`); not in L3 yet. All clips are third-party (Kenney, Freesound, FMA), listed in `CREDITS.md`.

## 3. Individual bonus (LOC written by one member)

| LOC per member | Bonus |
|---|---|
| ≥ 3000 | +10 |
| 2000–3000 | +5 to +9 |
| 1500–2000 | +1 to +4 |

From `tools/loc-by-author.sh` (#82) at `6c0a52c` (`main`, 2026-12-07), and for Bahadir also at `afe4b4c` (L2 branch). **Code lines** (no blank or comment-only lines):

| Member | Game + Core | Editor | Mini-ex | Tests | Code lines | Likely bonus |
|---|---|---|---|---|---|---|
| Henry | 5,798 | 8,974 | 759 | 1,913 | 17,444 | +10 |
| Pongpat | 985 | 2,895 | 1,015 | 4,102 | 8,997 | +10 if Editor/tests count; Game + Core alone < 1500 |
| Bahadir | 549 | 193 | 304 | 0 | 1,046 | 0 on `main` |
| Bahadir with the L2 branch | 1,153 | 367 | 971 | 0 | 2,491 | +5 to +9 if mini-exercises/Editor count; Game + Core alone < 1500 |

☐ Ask the TA which code counts (Editor tools? tests? mini-exercises?).

## 4. Game enhancement (extra points)

| Item | Scoring | Today | Claim ☐ |
|---|---|---|---|
| Extra level | +5 each (≤ +10) | None | — |
| Simulation technique | +2 each own (≤ +10) | Rigidbody ball with rest detection, aim-cone launch math, NavMesh search; L2 branch: own wind/launch/grip zones on the walker and airborne-only wind on the ball. No steering, mass-spring or cloth. Mostly built-in Unity physics, so weak | ☐ maybe +2–4 |
| Network game | ≤ +10 | None | — |
| Artwork made by us | ≥ 3 above average | Hamster, princess, cat: **Tripo3D AI-generated**, then decimated, rigged and animated by Henry in Blender; Sketchfab tools modified by Henry's scripts; Gemini menu art. Sand golem (Bahadir, L2 branch): Tripo3D from Henry's concept art, Mixamo rig and clips. **No fully hand-made model** for any member (#80 closed without one) | ⚠️ ☐ ask TA whether AI base + own rig/animation counts |
| Lighting (≥ 3 different effects per region per level) | | L1: directional sun, pond shimmer spot (`LightShimmer`), exit glow point, firefly particle lights, defeat-stage key light. L2 (L2 branch): sun, key light, flickering hot-plate point light (`LightShimmer`) + glowing disc. L3: 1 directional | ⚠️ L1 + L2 |
| Scene effects (≥ 5) | | L1: linear fog, skybox, post-processing (bloom, colour adjustments, tonemapping, vignette), sun lens flare, danger pulse volume, shadows | ✅ ≥ 5 (L1) |
| Item composition | ≥ 3 | None (#81 optional) | — |
| Other techniques | | **On hold until L2 and L3 are merged** (PO 2026-12-08). Candidates: Editor "Magic" tool suite (scene setup without runtime building), ScriptableObject data design, interface-based architecture, plus whatever L2/L3 add. Tests moved to Others row 14; accessibility (#47) not built | ⏸ |

## 5. Mini-exercises (separate grading, listed for completeness)

| Member | Exercise folders | State |
|---|---|---|
| Henry | 4A1 Hierarchical model, 4A3 Game portals, 4C4 Object interaction, 4E3 Game UI | ✅ all 4 |
| Pongpat | 4C4 Object interaction, 4D3 Character particle effects, 4E1 Save & Load, 4E2 Function selection | ✅ all 4 (with tests) |
| Bahadir | 4D1 Environment effects ✅; 4B1 A* ✅ on the L2 branch (own A*: grid, binary heap, octile heuristic, click to move); 4B2 AI characters ⚠️ work in progress on the L2 branch (NavMesh chaser); 4A2 Navigation: **empty scaffold** | ⚠️ #61 (Nov 16, late), #64 (Dec 14) |

## 6. Open questions (mark on paper)

1. ✅ Group ID = 4.
2. ☐ Bahadir: open the PR for `feat/75-l2-desert-level` (−30 until merged) and add the danger timer, 3 particles and 4 sounds to L2. ☐ Pongpat: L3 is still the skeleton (−30). Dec 14 minimum per level: playable, ≥ 100 objects, 5 FX, 4 sounds, 1 monster FSM.
3. ☐ What LOC counts for the individual bonus (Editor tools, tests)?
4. ☐ Do AI-generated base models that we rigged and animated count as "artwork made by us"?
5. ✅ Real skills picked and built (#158): Steady Paws, Eagle Eye.
6. ☐ Place `LevelManager` in all three scenes (#124 human steps) and explore mode in L1/L3 (#125). Player mode already runs in L2 (L2 branch).
7. ✅ Core "Others" (PO 2026-12-08): golf shot system; Scrum process + automated tests as one quality-deliverable item. ⏸ Enhancement "Other techniques": decide after L2 and L3 are merged.
