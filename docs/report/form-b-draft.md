# Form B (program evaluation): DRAFT self-assessment for paper review (#84)

> **Status:** draft, 2026-12-03. Built from **what is in the scenes and code on `main` today**, not from the plan. Print it, mark it up, and put decisions back in #84.
> On presentation day we hand in Form B on paper with: group ID, names + student IDs, **each finished item written out explicitly with how many**, a self-score per item and the **total group score**. TAs verify at the source check, and **every claimed item must also appear in the slides and the live demo**.
> Rubric: `docs/references/course/rubric-form-b-program.md`. Per item: **Above average 6**, Average 3–5, Below average 0–2.
> Legend: ✅ claimable now · ⚠️ partial · ❌ not there · **☐** review box. "Henry" = git authors *Henry Wu* + *Pu-Hsuan Wu*.

| Field | Value | ☐ |
|---|---|---|
| Group ID | **4** (E3 zip: `4_HoleInOneForHerHeart.zip` ☐ confirm name format) | ✅ |
| Game | Hole in One for Her Heart | ☐ |
| Members | Henry 吳普軒 314553047 · Bahadir Emre Koksal 柯昊瀚 314540047 · Pongpat Weesommai 余蓬勃 310540028 | ☐ |

---

## 0. Headline (2026-12-03)

**Only L1 Sunny Garden is built.** `L2_Desert` and `L3_Lake` are the empty level skeleton (29 GameObjects, 1 light, no textures, no FX, no sounds, no NPC, a `DangerManager` object without its script, all-zero `DangerConfig`). The hard rule "one level per member, totally different scenes and monsters" costs **−30 per missing level**, so today we would lose up to **−60**. Almost every per-member item (particles, sounds, objects, textures) is also only met by Henry.

| | Today (self-estimate) | If L2 + L3 reach L1's level by Dec 14 |
|---|---|---|
| Core items (12 × 6 = 72) | ~42 | ~66–72 |
| Missing-level penalty | **−60** | 0 |

☐ PO: raise this at the next sprint planning; Demo 2 (Dec 14) is the feature freeze.

---

## 1. Hard rule: one level per member (−30 each missing)

| Level | Owner | Scene state | Distinct monster | Status |
|---|---|---|---|---|
| L1 Sunny Garden | Henry | Built: 539 GameObjects + 903 prefab instances, textured, lit, FX, sounds, cat NPC | Sir Grumblepaws (cat) | ✅ |
| L2 Windy Desert | Bahadir | Empty skeleton | Scarabs: **not in code** (#24, #34) | ❌ (#10, #117, #23) |
| L3 Frozen Lake | Pongpat | Empty skeleton (`LakeGreybox` materials exist but are not used in any scene) | Guardian: **not in code** (#26) | ❌ (#11, #118, #25) |

## 2. Core items (6 pts each for above average)

### 2.1 Summary

| # | Item | Above average needs | What we can claim today | Self-score | ☐ |
|---|---|---|---|---|---|
| 1 | Program source (team LOC) | 800+ | ~24,200 code lines of our own C# (§3) | **6** | ☐ |
| 2 | Character leveling | ≥ 5 levels **and** ≥ 5 skills | 5 levels (XP 100/250/450/700); 3 clubs (Lv 1/2/4) + 2 shot skills: Steady Paws (Lv 3, power marker 1.5× slower), Eagle Eye (Lv 5, aim cone half as wide), #158 | **6** (5 levels, 5 skills) | ☐ |
| 3 | Scene design ≥ 100 objects | ≥ 100 | L1 ✅ (well over 100). L2/L3: ~29 skeleton objects | **2–3** (one level) | ☐ |
| 4 | Particle systems | ≥ 5 **per member** | Henry 6 (L1). Bahadir 0, Pongpat 0 | **2** | ☐ |
| 5 | Sound effects | ≥ 4 **per member** | Henry ~18 cues + 3 music tracks. Bahadir 0, Pongpat 0 (L2/L3 `SoundSet`s exist but no `GameplaySounds` in those scenes) | **2** | ☐ |
| 6 | Material + texture mapping | All objects, floor, terrain, walls | L1 fully textured (Kenney atlas, 4-layer terrain, skybox). L2/L3 white placeholders | **2–3** | ☐ |
| 7 | Misc items | ≥ 5 | Main menu, story intro pages, settings (3 volumes), pause menu, time-up/retry dialog, ending results screen (6). **Not there:** save/load in game, character selection, level select | **6** | ☐ |
| 8 | GUI items on screen | ≥ 5 different | Danger time bar, stage icon, stroke counter, power meter, club cards, XP bar, minimap, dialog bar, danger vignette (9) | **6** | ☐ |
| 9 | FSMs (each ≥ 4 states) | ≥ 5 | Cat (5) ✅, Danger (4) ✅; Level flow (4) and Player mode (4) are in code but **not running in a scene** (no LevelManager; explore mode not placed); Shot (2) ❌. See `fsm-draft.md` | **3** | ☐ |
| 10 | Monster/NPC skills | ≥ 5 | One NPC (cat): ear/tail twitch, suspicious look-around, head tracks the ball, NavMesh search around the trap, wake → level lost | **3–4** | ☐ |
| 11 | Environment interaction | ≥ 5 different ways | Pond / out of bounds (ball returns), splash trap (bonus + level up), XP seed pickups, cup (goal order), gate portal (opens, walk-through). Lever prefab not placed; surface physics only in a test scene | **5–6** | ☐ |
| 12 | Game/character control | Mouse + keyboard | Mouse: shoot, orbit, wheel = club. Keyboard: 1/2/3 clubs, Esc pause, R retry, `-`/`=` minimap zoom | **6** | ☐ |
| 13 | Others (our own, optional) | — | Accepted in #84: **golf shot system** (power meter + accuracy cone + club profiles), **hidden time-budget danger system**. Ideas: Editor "Magic" tool suite, automated tests | ☐ | ☐ |
| 14 | Others: **Scrum process** (group) | — | 10 one-week sprints as GitHub milestones (Sprint 0 → Sprint 9 Final Demo), GitHub Project #2 board (Todo / In Progress / Done), 97 backlog issues (52 closed), 69 pull requests with review, 16 ADRs, 71 prompt logs; humans as Product Owner, AI agents as Scrum Master (`docs/scrum/process.md`). Gap: sprint records only for Sprints 0–1 (`docs/scrum/sprints/`) | ☐ | ☐ |

### 2.2 Write-out for the paper form (L1 only, today)

Copy the items, with counts, into Form B:
- **Leveling:** 5 character levels; unlocks: Standard club (Lv 1), Sledgehammer (Lv 2), Steady Paws skill (Lv 3), Mysterious wand (Lv 4), Eagle Eye skill (Lv 5).
- **Particles (Henry, 6):** impact sparks, water splash, confetti, cat "Zzz", falling leaves, fireflies.
- **Sounds (Henry):** swing ×3 styles, ground bounce, hard bounce, out of bounds, footstep, goal reached, gate open, XP pickup, level up, level failed, cat suspicious, cat wake, pond splash, UI click/back/slider, club select; music: menu, L1, ending.
- **Misc (6):** main menu, story intro, settings, pause menu, time-up/retry dialog, ending screen.
- **GUI (9):** time bar, stage icon, stroke counter, power meter, club cards, XP bar, minimap, dialog bar, danger vignette.
- **FSMs:** cat alert (5 states), danger timer (4).
- **NPC skills (cat):** twitch, look around, track the ball, search walk, wake.
- **Environment interaction (5):** pond, splash trap, XP seeds, cup, gate portal.
- **Control:** mouse + keyboard.
- **Others (group):** Scrum process: 10 weekly sprints (milestones), project board, 97 issues, 69 PRs, 16 ADRs.

### 2.3 Per-member gaps (what each owner must add by Dec 14)

| Item | Henry (L1) | Bahadir (L2) | Pongpat (L3) |
|---|---|---|---|
| Level scene playable | ✅ | ❌ #10, #117 | ❌ #11, #118 |
| ≥ 100 objects, textured | ✅ | ❌ #75 | ❌ #76 |
| Particles ≥ 5 | ✅ 6 | ❌ #40 | ❌ #41 |
| Sounds ≥ 4 | ✅ | ❌ #42 | ❌ #73 |
| Monster (different per level) | ✅ cat | ❌ scarabs #24 | ❌ guardian #26 |
| FSM ≥ 4 states | ✅ cat | ❌ scarab (+ wire Player mode #125) | ❌ guardian / puzzle; LevelManager #27 |
| NPC skills | 5 (cat) | ❌ #24, #34 | ❌ #26 |
| Lighting ≥ 3 / level | ✅ | ❌ | ❌ |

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
| — | L2 scarab hit, sand landing, wind (#42) | L2 | | Bahadir ❌ |
| — | L3 ice crack, guardian hit, snow landing (#73) | L3 | | Pongpat ❌ |

\* shared cues, today only wired in L1. All clips are third-party (Kenney, Freesound, FMA), listed in `CREDITS.md`.

## 3. Individual bonus (LOC written by one member)

| LOC per member | Bonus |
|---|---|
| ≥ 3000 | +10 |
| 2000–3000 | +5 to +9 |
| 1500–2000 | +1 to +4 |

From `tools/loc-by-author.sh` (#82) at `c30a545`, 2026-12-04. **Code lines** (no blank or comment-only lines):

| Member | Game + Core | Editor | Mini-ex | Tests | Code lines | Likely bonus |
|---|---|---|---|---|---|---|
| Henry | 4,882 | 8,284 | 759 | 1,913 | 15,838 | +10 |
| Pongpat | 636 | 2,524 | 1,015 | 3,166 | 7,341 | +10 if Editor/tests count; Game + Core alone < 1500 |
| Bahadir | 549 | 193 | 304 | 0 | 1,046 | 0 today |

☐ Ask the TA which code counts (Editor tools? tests? mini-exercises?).

## 4. Game enhancement (extra points)

| Item | Scoring | Today | Claim ☐ |
|---|---|---|---|
| Extra level | +5 each (≤ +10) | None | — |
| Simulation technique | +2 each own (≤ +10) | Rigidbody ball with rest detection, aim-cone launch math, NavMesh search. No steering, mass-spring or cloth. Mostly built-in Unity physics, so weak | ☐ maybe +1–2 |
| Network game | ≤ +10 | None | — |
| Artwork made by us | ≥ 3 above average | Hamster, princess, cat: **Tripo3D AI-generated**, then decimated, rigged and animated by Henry in Blender; Sketchfab tools modified by Henry's scripts; Gemini menu art. **No fully hand-made model** for any member (#80 closed without one) | ⚠️ ☐ ask TA whether AI base + own rig/animation counts |
| Lighting (≥ 3 different effects per region per level) | | L1: directional sun, pond shimmer spot (`LightShimmer`), exit glow point, firefly particle lights, defeat-stage key light. L2/L3: 1 directional each | ⚠️ L1 only |
| Scene effects (≥ 5) | | L1: linear fog, skybox, post-processing (bloom, colour adjustments, tonemapping, vignette), sun lens flare, danger pulse volume, shadows | ✅ ≥ 5 (L1) |
| Item composition | ≥ 3 | None (#81 optional) | — |
| Other techniques | | Editor "Magic" tool suite (scene setup without runtime building), Edit/Play mode tests, accessibility (#47) | ☐ |

## 5. Mini-exercises (separate grading, listed for completeness)

| Member | Exercise folders | State |
|---|---|---|
| Henry | 4A1 Hierarchical model, 4A3 Game portals, 4C4 Object interaction, 4E3 Game UI | ✅ all 4 |
| Pongpat | 4C4 Object interaction, 4D3 Character particle effects, 4E1 Save & Load, 4E2 Function selection | ✅ all 4 (with tests) |
| Bahadir | 4D1 Environment effects ✅; 4A2 Navigation, 4B1 A*, 4B2 AI characters: **empty scaffolds** | ⚠️ 3 due Nov 16 / Dec 14 (#61, #63, #64) |

## 6. Open questions (mark on paper)

1. ✅ Group ID = 4.
2. ☐ Raise the L2/L3 state with Bahadir and Pongpat now (−60 risk); agree a Dec 14 minimum per level (playable, ≥ 100 objects, 5 FX, 4 sounds, 1 monster FSM).
3. ☐ What LOC counts for the individual bonus (Editor tools, tests)?
4. ☐ Do AI-generated base models that we rigged and animated count as "artwork made by us"?
5. ✅ Real skills picked and built (#158): Steady Paws, Eagle Eye.
6. ☐ Place explore mode (#125) and LevelManager (#27) in the scenes so Player mode and Level flow count as running FSMs.
7. ☐ "Others" items to write on the form.
