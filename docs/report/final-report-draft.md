# Final report: DRAFT for paper review (#83)

> **Status:** draft, updated 2026-12-26 from `main` (`63133ea`). All three levels, the Ending rescue (#183), scoring (#184), save/load (#186) and the L3 timer and finish (#187) are merged. Print it, mark it up, and put corrections back in #83.
> The real report is written in the **instructor's Word template** and submitted as a PDF. This draft collects the content in the template's order and flags what is still missing.
> Legend: ✅ content ready · ⚠️ partial / needs numbers or snapshots · ❌ missing · **[SNAP]** = screenshot to capture · **☐** = review box.
> Requirements: `docs/references/course/report-template.md`. Sibling drafts: `form-a-draft.md`, `form-b-draft.md`, `fsm-draft.md`.

**Penalties to avoid:** missing *Tasks and Contributions* −10, missing *Acknowledgement* −5, missing *Reference List* −5. The template also asks for "all the ppt items + a SWOT analysis".

## Header

| Field | Value | ☐ |
|---|---|---|
| Group ID | **4** (E3 zip: `4_HoleInOneForHerHeart.zip` ☐ confirm name format) | ✅ |
| Game title / name | **Hole in One for Her Heart** | ☐ |
| Members | Henry 吳普軒 (314553047) · Bahadir Emre Koksal 柯昊瀚 (314540047) · Pongpat Weesommai 余蓬勃 (310540028) | ☐ |
| Course | 535652 3D Game Programming, 2026 Fall, instructor Sai-Keung Wong | ☐ |

## Section checklist

| § | Section | Weight | Rule | Status |
|---|---|---|---|---|
| 1 | Introduction | 5% | ≥ 100 words | ✅ draft |
| 2 | Game Story | 5% | **≥ 300 words** | ✅ draft (~330 words) |
| 3 | Game Design | 5% | Hero's Journey | ✅ draft |
| 4 | Game Control | 2% | | ✅ |
| 5 | Game Play | 5% | | ✅ draft |
| 6 | System Configuration | 2% | | ✅ |
| 7 | System Architecture | 5% | **≥ 15 components**, diagram | ✅ draft (27) |
| 8 | Component Description | 8% | | ✅ draft |
| 9 | Game Levels | 8% | **≥ 200 words + ≥ 4 snapshots per level** | L1 ✅ text · L2 ⚠️ AI draft from the merged scene, Bahadir confirms · L3 has four snapshots and draft text for Pongpat to review |
| 10 | Particle Systems | 5% | snapshots + description of **all** | 18 listed. L3 snapshots included, L1 and L2 pending. |
| 11 | Sound Effects | 5% | list **all** + trigger | ✅ all three levels listed (table in `form-b-draft.md` §2.5) |
| 12 | Technical Section | 5% | ≥ 3 techniques | ✅ draft |
| 13 | FSMs | 5% | | ✅ `fsm-draft.md` |
| 14 | GitHub history per member | 5% | | ⚠️ numbers below are raw |
| 15 | Adoption of Scrum | 5% | **≥ 500 words** | ✅ draft (~560 words) |
| 16 | Tasks and Contributions | 1% (−10 if missing) | work items, **LOC per member**, **artwork per member with figures** | ⚠️ |
| 17 | Milestones | 5% | | ✅ draft |
| 18 | SWOT | 5% | | ✅ draft |
| 19 | And more… | 5% | | ☐ ideas |
| 20 | Discussion, Limitation, Future Work | — | | ✅ draft |
| 21 | Conclusion | 5% | | ✅ draft |
| 22 | Acknowledgement | 2% (−5) | | ✅ draft |
| 23 | Reference List | 2% (−5) | | ✅ draft |

---

## 1. Introduction (≥ 100 words) ✅

*Hole in One for Her Heart* is a single-player 3D fantasy golf adventure made in Unity 6 (URP). The player is a brave hamster who must rescue the hamster princess from Sir Grumblepaws, a mischievous cat. Instead of a normal golf tournament, each level is a self-contained course that mixes a golf objective with an environmental puzzle, a non-violent opponent and a distinct 3D setting: a Sunny Garden, a Windy Desert and a Frozen Lake. Every level has a hidden time budget shown as a danger bar: time passes while the player walks and aims, and every shot costs extra time. When the bar fills, the cat wakes up and the level is lost. The project focuses on 3D game programming topics from the course: Rigidbody ball physics and collisions, camera control, hierarchical character animation, environment-dependent physics, finite state machines for game flow and characters, interactive triggers, particle effects and 3D spatial audio. It was built by three students over about ten weekly sprints, with an AI-assisted Scrum workflow.

☐ word count ≈ 170

## 2. Game Story (≥ 300 words) ✅ draft

> ⚠️ **AI-expanded** from the proposal §3 to reach 300 words. New details (sunflower seeds, the note with the paw print, the bag of home-made clubs) are suggestions. **PO: accept, change or cut.**

In the cheerful Hamster Kingdom, life is simple and sweet. The hamsters grow sunflower seeds in the royal garden, race through the tunnels under the castle and, every spring, hold a golf tournament on the palace lawn. The kingdom's curious princess loves the tournament more than anyone, and she cheers the loudest for a young hamster inventor who always arrives with a strange bag of home-made clubs.

One morning the princess is gone. In her place lies a golf ball with a paw print on it, and a note signed by **Sir Grumblepaws**, the large and very lazy cat who lives beyond the garden wall. Sir Grumblepaws is not cruel; he is bored. He has taken the princess to his hideout by the frozen lake and left a trail of golf courses behind him, each one guarded by a puzzle, a hazard or one of his strange friends. "Finish my courses," the note says, "and you may have her back. But if you take too long, I will wake up, and then nobody plays."

The young inventor picks up a magical golf ball and the bag of unusual clubs: a standard golf club, a heavy sledgehammer that sends the ball far but wild, and a few odd tools still waiting to be unlocked. The hero cannot fight a cat ten times their size, so they must win with accuracy, clever angles and harmless tricks.

The journey begins in the **Sunny Garden**, where Sir Grumblepaws himself naps beside the course. The hero must sink the ball before the cat's nap ends, and a well-aimed shot into a water trap can splash him awake at just the wrong moment for him. Next comes the **Windy Desert**, where gusts push the flying ball off course, a hot plate throws the hero up to a hidden key that opens the arena gate, and a grumpy sand golem patrols the sand and kicks away any ball that rests too close. The journey ends at the **Frozen Lake**, where the ice is slippery, the walls bounce the ball back and an ice golem guards the switch that frees the princess.

In the finale, the hero makes the decisive shot and sets off a comic distraction that lets the princess escape. Sir Grumblepaws, defeated by a hamster with a golf club, finally agrees that playing together is more fun than kidnapping, and the kingdom gains a very large new golf partner. The story is about courage, creativity, kindness and perseverance, and about solving problems without violence.

☐ word count ≈ 410 · ☐ Bahadir: check the L2 sentence (sand golem replaced the proposal's scarabs) · ☐ Pongpat: check the L3 sentence (the ice golem replaced the clockwork guardian, #26)

## 3. Game Design (Hero's Journey) ✅

Genre: 3D golf adventure with light puzzle and stealth elements, single player. Goal per level: meet all of the level's goals (bonus targets, switches, the cup last) before the danger bar fills. Lose: the bar fills while aiming (the timer is paused while the ball flies).

| Hero's Journey phase | In our game |
|---|---|
| Ordinary World / Call to Adventure | The peaceful Hamster Kingdom; the princess disappears and the first golf puzzle appears (story intro pages, #51). |
| Refusal / Mentor / Aid | The inexperienced hero learns aiming, power timing and safe interactions through the L1 tutorial prompts (#28). |
| Crossing the Threshold | Finishing the Sunny Garden opens the garden portal and commits the hero to the rescue (#38). |
| Tests, Allies and Enemies | The Windy Desert tests adaptation: wind on the flying ball, a hot plate that launches the hero to a key, a gate that the key opens and a sand golem that kicks resting balls away; every second and every shot raises the danger. |
| Ordeal / Reward | The Frozen Lake: a planned ricochet past the ice golem to the rescue switch, then slippery ice, snow traps and spreading cracks on the way to the last cup. |
| Return with the Elixir | Sir Grumblepaws chases the bouncing ball while the princess escapes, then rolls it back to the hamsters (#50). They celebrate together (#141). |

Design pillars: (1) the danger bar turns every shot into a risk/reward choice; (2) levels differ in mechanic, not only in skin; (3) no violence: opponents are woken, distracted or avoided.

## 4. Game Control ✅

Mouse + keyboard (Input System, `GolfControls.inputactions`).

| Action | Input |
|---|---|
| Walk / sprint / jump (explore mode) | WASD / Left Shift / Space (all levels) |
| Cycle camera view | V (third person → first person → free fly → ball view) (all levels) |
| Orbit camera / aim | Hold right mouse button + drag |
| Shoot | Left click (power = marker position on the cycling power meter) |
| Switch club | 1 / 2 / 3 or mouse wheel |
| Leave the shot | Q (explore mode only) |
| Menu (pause) / retry | Menu button (upper right) or Esc / R |
| Minimap zoom | `-` / `=` |
| Demo god keys (dev only) | F2 Warning, F3 Critical, F5 goal / hole in one, F6 time up, F7 victory |

## 5. Game Play ✅ draft

1. **Explore:** the level starts in third person. The hamster walks to the ball (the timer keeps running). In all three levels (`PlayerModeController` + `CameraRig` + `CharacterWalker`).
2. **Aim:** near the resting ball the hamster takes its stance. The player orbits the camera; an **aim cone** shows the club's accuracy and a **power meter** marker runs up and down.
3. **Shoot:** left click. Power comes from the marker; the real direction is random inside the cone. The danger bar **jumps** by the level's shot cost.
4. **Flight:** the camera follows the ball; the timer is paused.
5. **Rest:** back to walking. Out of bounds or water → the ball returns to its last valid spot.
6. **Goals:** bonus targets (e.g. the L1 splash trap) give XP and unlock clubs; the cup is always the last goal. All goals met → the timer stops, the exit portal opens and the hamster walks into it.
7. **Danger escalation:** Normal → Warning → Critical → Failed. Each level reacts in its own way (L1: the cat twitches, gets suspicious, searches near the trap, wakes; L2: a sandstorm (scene fog + screen overlay) thickens through Warning and Critical, visual only, and the same cat wakes at time up (250 s budget, 10 s per shot); L3: cracks spread across the ice, four patches turn slippery at Critical, and the ice breaks under the hamster as the rescue walkway collapses at time up (216 s budget, 10 s per shot)).
8. **Clubs and leveling:** clubs differ in Power / Control / Accuracy. The hamster gains XP and levels, unlocking clubs and skills (#70).

## 6. System Configuration ✅

| Item | Value |
|---|---|
| Engine | Unity **6000.3.26f1**, Universal Render Pipeline, Input System |
| Language | C# (assemblies `Project3DGP.Core`, `Project3DGP.Game`, `Project3DGP.MiniEx.<Member>`, Editor tools) |
| Dev machines | Windows 11 and macOS ☐ fill in CPU/GPU of the demo laptop |
| Run mode | Played in the Unity Editor (ADR-0009) ☐ or the Windows build (#53) |
| Tools | Git + Git LFS, GitHub (issues, project board, PRs), Blender, Tripo3D, Claude Code / Codex (AI assistants) |
| Minimum (Unity 6.3 docs) | Windows 10 21H1+, x64 SSE2, DX11/Vulkan GPU · macOS 13+, Apple M1+, Metal |

## 7. Game System Architecture (≥ 15 components) ✅ draft

Diagram to export (Mermaid → image) **[SNAP]**:

```mermaid
flowchart LR
  subgraph Session[Cross-scene]
    GS[GameSession<br/>XP, unlocks, settings, results]
    SAVE[Save store ISaveStore]
    GOD[GodKeys]
  end
  subgraph Level[Level scene]
    LM[LevelManager ILevelFlow]
    DM[DangerManager IDangerTimer]
    SK[ScoreKeeper + LevelGoals + Cup]
    EXIT[LevelExit portal]
  end
  subgraph Player
    IN[GolfInput]
    PMC[PlayerModeController]
    AV[GolferAvatar + Animator]
    CAM[CameraRig]
  end
  subgraph Golf
    SC[ShotController + AimCone]
    CP[ClubProfile SO]
    BALL[GolfBall Rigidbody]
  end
  subgraph Feedback
    HUD[HUD + menus]
    FX[Particle effects]
    SFX[Sound + music]
  end
  subgraph LevelSpecific[Level-specific]
    CAT[L1 GardenCat + CatAlertMachine]
    WIND[L2 wind + golem]
    ICE[L3 ice danger + golem]
  end
  IN --> PMC --> SC
  IN --> CAM
  CP --> SC --> BALL
  PMC --> AV
  SC -- ShotTaken --> LM
  BALL -- CameToRest --> LM
  LM --> DM
  DM -- StateChanged --> CAT & WIND & ICE & HUD
  BALL -- hits --> SK --> EXIT --> LM
  LM --> GS --> SAVE
  BALL -- Collided --> FX & SFX
  LM --> HUD
  GOD --> LM
```

Slide version (16:9, links grouped per subsystem): exported as [`img/architecture-slide.png`](img/architecture-slide.png) and [`img/architecture-slide.svg`](img/architecture-slide.svg). Re-export with `npx -y @mermaid-js/mermaid-cli -i <file>.mmd -o img/architecture-slide.png -b white -s 3` (same for `.svg`, without `-s`).

![Architecture, slide version](img/architecture-slide.png)

```mermaid
flowchart TB
  subgraph Shot[Player + Golf]
    direction LR
    IN[GolfInput] --> PMC[PlayerModeController] --> SC[ShotController + AimCone] --> BALL[GolfBall Rigidbody]
    IN --> CAM[CameraRig]
    PMC --> AV[GolferAvatar + Animator]
    CP[ClubProfile SO] --> SC
  end
  subgraph Level[Level scene]
    direction LR
    SK[ScoreKeeper + LevelGoals + Cup] --> EXIT[LevelExit portal] --> LM[LevelManager ILevelFlow] --> DM[DangerManager IDangerTimer]
  end
  subgraph Session[Cross-scene]
    direction LR
    GOD[GodKeys] ~~~ GS[GameSession<br/>XP, unlocks, settings, results] --> SAVE[Save store ISaveStore]
  end
  subgraph LevelSpecific[Level-specific]
    direction LR
    CAT[L1 GardenCat + CatAlertMachine] ~~~ WIND[L2 wind + golem] ~~~ ICE[L3 ice danger + golem]
  end
  subgraph Feedback
    direction LR
    HUD[HUD + menus] ~~~ FX[Particle effects] ~~~ SFX[Sound + music]
  end
  Shot -- "ShotTaken · CameToRest · hits" --> Level
  Shot -- Collided --> Feedback
  Level <-- "results · GodKeys" --> Session
  Level -- StateChanged --> LevelSpecific
  Level -- "StateChanged · UI" --> Feedback
```

How it works (one shot): `GolfInput` → `ShotController` reads the club (`ClubProfile`) and the power meter → `GolfBall.Hit` → `ShotTaken` makes `LevelManager` charge the shot cost on `DangerManager` and pause it → the camera follows → `CameToRest` resumes the timer → `DangerManager.StateChanged` drives the HUD and the level's escalation (cat, sandstorm, ice) → goals hit by the ball are counted by `ScoreKeeper`; the cup is last → `LevelExit` opens → `GameSession` records the result and XP → next scene. Full event flow: `docs/architecture.md` §5.

## 8. Component Description ✅ draft

| # | Component | Owner | What it does |
|---|---|---|---|
| 1 | `GolfBall` | Henry | Rigidbody ball: hit impulse, rest detection, last valid position, out-of-bounds reset, collision events |
| 2 | `GolfInput` | Henry | Wraps the Input System actions (aim, shoot, club, view, walk, pause) |
| 3 | `ShotController` | Henry | Shot sequence: aim yaw, cycling power meter, random direction inside the cone, `ShotTaken` |
| 4 | `AimCone` | Henry | Shows the club's accuracy cone in the world |
| 5 | `ClubProfile` (ScriptableObject) | Henry | Power / Control / Accuracy per club; tunable without code |
| 6 | `GolferAvatar` | Henry | Hamster model, stance next to the ball, swing animation, walk to the exit |
| 7 | `CameraRig` | Bahadir | Aim, follow, third/first person, free fly, ball view; smooth transitions. In all three levels |
| 8 | `PlayerModeController` | Bahadir | Explore-mode FSM: Walking, Shooting, BallInFlight, Finished. In all three levels |
| 9 | `CharacterWalker` (Core) | Bahadir | CharacterController walking, sprint, jump; implements `IEnvironmentTarget` so zones can change speed, grip, wind and launch it |
| 10 | `DangerManager` + `DangerConfig` | Pongpat | Time budget, shot cost, Normal/Warning/Critical/Failed |
| 11 | `LevelGoals`, `LevelGoal`, `BallHitTarget`, `Cup` | Henry / Pongpat | Goals the ball must hit; the cup is always last |
| 12 | `ScoreKeeper` + `LevelResult` | Pongpat | 10,000 points per finish minus 300 per stroke plus one per whole second left, minimum zero (#43) |
| 13 | `LevelManager` (`ILevelFlow`) | Pongpat (#27, #124) | Level phases, pause, retry, main menu; prefab + *Magic > Add Level Systems* + Edit/Play mode tests (merged in #166). Running in all three levels |
| 14 | `LevelExit` | Henry | Gate / portal that opens when all goals are met |
| 15 | `GameSession` | Henry | Cross-scene data: XP, level, unlocked clubs, results, settings |
| 16 | Save & load (`ISaveStore`, `JsonSaveStore`, `LevelSnapshot`) | Pongpat | Pause → Save writes the session and current attempt to JSON. Continue resumes the player, shot, timer, puzzles and hazards on all three courses (#44) |
| 17 | HUD + menus (`HudView`, `LevelMenus`, main menu, story pages) | Henry | Danger bar, stage icon, power meter, strokes, XP bar, minimap, club picker, dialogs |
| 18 | Effects (`ShotImpactEffect`, `BallTriggerEffect`, `GameplaySounds`, `MusicPlayer`) | Henry + owners | Particles, SFX and music |
| 19 | `GardenCat` + `CatAlertMachine` | Henry | L1 cat FSM, poses/animations, search walk |
| 20 | Environment zones (Core): `EnvironmentZone`, `SandWindZone`, `HotPlateZone`, `IceZone`, `AirborneEffectsOnly`, `DriftRespawner` | Bahadir | Wind pushes the airborne ball and the rolling bushes; the hot plate launches the hamster; recycled tumbleweeds (#45, #23) |
| 21 | `DesertKey` + `DesertDoor` | Bahadir | Spinning key reached with a hot-plate jump, collected by the hamster; the arena gate sinks into the ground and frees the path |
| 22 | `DesertGolem` | Bahadir | L2 hazard NPC, 5-state FSM: Idle, Patrol (A ↔ B on the NavMesh), Chase (resting ball within 8 m, "huh" sound), Kick (`GolfBall.Hit`, no stroke or time cost), Recover (15 s) |
| 23 | `DesertSandstorm` + `SandstormTextures`, `DesertBannerBonus`, `DesertHoleFinish`, `DesertAudio` | Bahadir | L2 danger escalation (fog + generated noise/vignette overlay per danger stage, #32); banner button bonus (hamster to level 2); ball sinks into the cup with a fanfare; desert one-shot sounds |
| 24 | `LakeIceDanger` + `LakeCrackSpread`, `LakeBreakthrough`, `LakeBallSnow`, `LakeFootsteps`, `LakeHoleFinish`, `LakePlayerIceMotion` + `CharacterSurfaceMotion` (Core) | Pongpat | L3: growing fractures, slippery patches and a time-out plunge (#33, #41); snow stops the ball with a puff; the hamster slides on ice; separate ice and snow footsteps; ball drop, confetti and chime at the cup (#46) |
| 24b | `LakeIceGolem` + `LakeRescuePuzzle` | Pongpat | L3 guardian NPC, 7-state FSM: patrols a 26 m route on the NavMesh, chases a resting ball within 12 m, kicks it, turns away for 8 s when the switch is hit. The turn arms a second switch beyond the east opening. Hitting it opens the cup (#26, #35, ADR-0021) |
| 25 | `GodKeys` | Henry + Pongpat (F6 via LevelManager) | Demo cheats F1–F7 |
| 26 | `EndingRescue` + `EndingCredits` | Pongpat | 7.8-second skippable rescue before the run totals: the ball opens the tower, the cat chases it and the princess escapes; scrollable credits read from `CREDITS.md` (#50, ADR-0023) |
| 27 | Magic Editor tools | all | Repeatable scene setup from the menu (ADR-0011), e.g. *Add Level Systems* (Pongpat), *Set Up Desert Golem* and *Magic > Level > Desert* (Bahadir), showcase scenes (Henry) |

## 9. Game Levels (≥ 200 words + ≥ 4 snapshots per level)

### 9.1 Level 1: Sunny Garden (Henry) ✅ text · **[SNAP] ×4**
☐ snapshots: overview, sleeping cat + trap, aiming with cone/power meter, cat searching (F3), portal open

The Sunny Garden is the first course and the tutorial. It is a warm Kenney-style garden with grass, flowers, trees, fences and a small pond. Sir Grumblepaws sleeps beside the course. Tutorial prompts in the dialog bar teach the player to walk to the ball, orbit the camera, time the power meter and switch clubs. The hidden time budget drives the cat through five states: asleep, twitching (Warning), suspicious, searching (Critical) and awake (time up). While it searches, the cat walks around by the pond; when it wakes, the level is lost and the time-up dialog offers a retry. The subgoal is a water-splash trap at the edge of the pond: hitting it is an optional bonus goal that gives XP, levels the hamster up and unlocks the second club. The final goal is the cup. When it is sunk, the timer stops, the garden portal opens and the hamster walks through it to the next level. How to play: walk to the ball, aim through the gaps in the garden, decide whether the bonus trap is worth the time cost, and sink the ball before the cat wakes up. ☐ ≈ 200 words; Henry checks it against the scene

### 9.2 Level 2: Windy Desert (Bahadir) ⚠️ AI draft · **[SNAP] ×4**
☐ snapshots: overview of the arena, wind zone with tumbleweeds, hot plate + key, golem kicking the ball, sandstorm at Critical, ball sinking into the cup

> ⚠️ Drafted by the AI from the merged scene and code (`main`, #171) and Bahadir's prompt log of 2026-12-13. **Bahadir: rewrite or confirm**, especially the goal order (is the key required to reach the cup?) and the banner bonus as the subgoal.

The Windy Desert is the second course. It is a sandy arena built from Kenney's Mini Arena, Pirate Kit and Graveyard Kit: stone walls and columns, sand rocks, crates, pirate pennants, graves and fences on one large sand plane. This is the first level where the hamster walks to the ball in explore mode, with the full camera rig (third person, first person, free fly and ball view). A wide **wind zone** crosses the course. The wind pushes the ball only while it is in the air, so a high shot drifts sideways but a ball that lands rolls to a stop normally. Tumbleweeds roll through the wind from five spawn points and can knock the ball; wind streaks, drifting dust and a storm sound show where the wind blows. Next to the course a glowing **hot plate** (embers, heat smoke, a flickering light) launches the hamster into the air to reach a shining, spinning **key**. Collecting the key opens the arena **gate**, which sinks into the ground with a creak. A **sand golem** patrols between two points. When the ball rests within 8 m, it grunts, walks to the ball and kicks it in a random direction, then rests for 15 seconds. The kick costs no stroke and no time, but it can ruin a good position. The subgoal is a red button on a banner: hitting it is an optional bonus that levels the hamster up and unlocks the sledgehammer. Sir Grumblepaws naps here too, and as the time budget runs low a sandstorm darkens the arena; when time is up, the cat wakes. When the ball reaches the cup, it sinks into the hole with confetti and a fanfare, and the hamster walks to the exit. How to play: walk to the ball, read the wind, take the hot-plate detour for the key, keep the ball away from the golem and sink it before the storm peaks. ☐ ≈ 300 words

### 9.3 Level 3: Frozen Lake (Pongpat)

> AI draft for Pongpat to review. Four Unity Play Mode captures show the course from staged viewpoints. See the [course layout](../images/lake-expanded-course-plan.svg).

![The hamster and ball at the tee, with the lit rescue tower across the ice](img/lake-tee.jpg)

**1. Line up the bank shot.** The last course stretches about 80 by 110 metres. In the blue twilight, the amber tower window marks the rescue area. A granite block stands between the tee and the first lever. Aim for the small gold marker on the right-hand ice wall so the ball rebounds into the pocket behind the block.

![Antlered ice golem guarding the red lever below the rescue tower](img/lake-rescue.jpg)

**2. Distract the ice golem.** The guardian patrols the pocket and can chase a resting ball within 12 metres and kick it away. A hit on the rescue lever interrupts even a pending kick. The golem turns away for eight seconds. As soon as it finishes turning, the second lever becomes active and appears on the minimap. It stays active when the golem returns to patrol.

![The east lever in a pool of cyan light with a fracture in the foreground](img/lake-east.jpg)

**3. Cross the two doglegs.** Take short shots through the 12-metre opening in the west and the 8-metre opening in the east. The ball slides across ice, while snow stops it with a white puff. The hamster also slides after the player releases the movement keys. Leave room to slow down. Look for the shimmering cyan light beyond the east opening and hit the lever to unlock the cup.

![The diamond on the flag matches the glowing gate behind the cup](img/lake-finish.jpg)

**4. Finish before the ice breaks.** The player starts with 216 seconds and spends 10 seconds per shot. The first crack appears after 10 seconds. With 60 seconds left, fractures reach the approach. At 20 seconds, amber outlines mark four slippery patches. Aim through the 4-metre gap and sink the ball. The ball drops into the cup as confetti bursts and a chime plays. The gate opens, a violet light pulses across the ice and the hamster walks into the Ending. If time runs out, eleven slabs tip away and the camera follows the hamster into the water.

## 10. Particle Systems

The [particle inventory](form-b-draft.md#24-particle-inventory-for-report-10) lists all 18 effects and their triggers. Sunny Garden contributes six, Windy Desert seven and Frozen Lake five. The two sets of Lake weather emitters cover different parts of the course and count once per effect. The count excludes the Desert fog overlay and the Lake crack ribbons. The plunge reuses the Garden splash.

☐ Add the Garden and Desert snapshots for items 1–13.

### Frozen Lake (Pongpat)

| Play Mode snapshot | What the player sees |
|---|---|
| ![Snowfall above the lake](img/lake-01-Snowfall.jpg) | **Snowfall.** Flakes drift down across both basins throughout the round. |
| ![A gust crosses the ice](img/lake-02-Ice-Gusts.jpg) | **Low ice gusts.** Two waves of pale streaks sweep across the surface every twelve seconds. |
| ![The ball skids on ice](img/lake-03-Ice-Skid.jpg) | **Ball skid.** Two narrow trails follow the ball while it moves quickly along ice. They taper away as the ball slows or lifts off. |
| ![The ball lands in snow](img/lake-04-Snow-Impact.jpg) | **Snow impact.** A single puff marks where the ball settles in a snow trap. The player can take the next shot there. |
| ![Chips lift off the growing crack](img/lake-05-Crack-Chips.jpg) | **Fracture chips.** Blue and white shards jump from the tips of growing cracks as the danger timer runs down. The fissures remain visible after the chips fall. |

## 11. Sound Effects

The [sound inventory](form-b-draft.md#25-sound-inventory-for-report-11) and [event list](../audio/sound-list.md) cover shared gameplay, menus, and level effects. All three levels use `GameplaySounds`. Windy Desert adds wind, a gate creak, and two golem sounds. Frozen Lake reuses the notice and kick and adds four effects of its own (#73).

| Frozen Lake effect | Trigger |
|---|---|
| Ice fracture | The first visible crack spreads by the tee after the player spends ten seconds of the danger budget. |
| Snow crunch | A snow trap stops a rolling or falling ball. The sound plays once where the ball sticks. |
| Rescue chime | Each switch chimes on its first accepted hit. |
| Patrol restart | The golem's eight-second distraction expires and it resumes patrol. |
| Ice and snow footsteps | The hamster walks on ice (light taps) or on snow (soft crunches); silent in the air. |
| Victory chime | The ball drops into the last cup. |

Pongpat selected the events. The team used OpenAI Sound and Codex to generate and mix the clips for the game. The background track, Sirkoto51’s *Ice Cavern Loop*, starts with the scene and follows the Music slider.

## 12. Technical Section (≥ 3 techniques) ✅ draft
1. **Shot model with club profiles** (Henry): cycling power meter, accuracy cone with randomised yaw, per-club Power/Control/Accuracy ScriptableObjects; Rigidbody impulse and rest detection; last-valid-position reset.
2. **Danger-driven FSMs** (Henry + Pongpat): one hidden time budget (`DangerManager`) with event-based stages; each level listens and escalates in its own way (the cat FSM in L1).
3. **Explore mode and camera rig** (Bahadir): CharacterController walking, sprint/jump, six camera views with smooth transitions, an explicit player-mode FSM with re-arm distance. In all three levels.
4. **Environment effects through an interface** (Bahadir, #45): trigger zones (`SandWindZone`, `HotPlateZone`, `IceZone`) talk to `IEnvironmentTarget` (speed, grip, wind, launch), so the same zones act on the walking hamster, on loose Rigidbodies and in the 4.D.1 mini-exercise; `AirborneEffectsOnly` limits the wind to the flying ball without touching `GolfBall`.
5. **Physics materials per surface** (Pongpat, #17): grass, sand, ice presets change friction and bounce. L3 uses ice and bank-wall materials, and `LakeIceDanger` swaps four patches to a zero-friction material at Critical.
6. **NPC path finding**: the L1 cat's search walk and the patrol/chase of both golems (L2, L3) use Unity NavMesh (#123). Bahadir's own **A*** (grid, binary heap, octile heuristic, string pulling) runs in mini-exercise 4.B.1, not in the game.
7. **Level flow with validation** (Pongpat, #27, #124): `LevelManager` drives intro, play, complete, fail and retry; *Add Level Systems* and *Validate Level Scene* check every scene; covered by Edit/Play mode tests. Running in all three levels.
8. **Danger-driven sandstorm** (Bahadir, #32): `DesertSandstorm` maps the remaining time inside each danger stage to a strength 0..1 and drives linear fog on the main camera only (the minimap stays clear) plus two generated overlay textures (tileable noise, edge vignette), so no image assets; covered by Edit and Play mode tests.
9. **Growing ice fractures** (Pongpat, #33): `LakeCrackSpread` gives every authored crack a start and end time from its place in the network (a fork starts only after its parent reaches the junction); a URP shader reveals each ribbon along its length through a per-renderer value, driven by the time spent.
10. **Ice walking** (Pongpat, extending Bahadir's walker): `CharacterSurfaceMotion` finds the surface under the feet and applies its acceleration and braking profile, so the hamster slides on ice but not on snow or stone; without the component the walker behaves as before.
11. **Editor tooling** ("Magic" menu, ADR-0011): scenes are built by repeatable, idempotent Editor tools instead of runtime code.

## 13. Finite State Machines ✅
Copy from `fsm-draft.md` (table + diagrams).

## 14. GitHub: development history of each member ⚠️
Repo https://github.com/hwupu/115A-535652-3DGP-Final, first commit 2026-10-12, 103 non-merge commits and 90 merged PRs on `main` (`63133ea`, 2026-12-26).

| Member | GitHub | Commits on `main` | Merged PRs | ☐ |
|---|---|---|---|---|
| Henry | @hwupu | 80 (two git names: "Henry Wu", "Pu-Hsuan Wu") | 67 | ☐ |
| Bahadir | @bahadir-koksal | 3 (the L2 work arrived as one squash merge, #171) | 3 | ☐ |
| Pongpat | @empongpat | 20 (most of the L3 work arrived as one squash merge, #176) | 20 | ☐ |

Commits without merge commits; merged PRs by author.

☐ Add the GitHub "Insights → Contributors" chart **[SNAP]**. ☐ Squash merges hide the commits inside a PR; mention that.

## 15. Adoption of Scrum (≥ 500 words) ✅ draft

We used a lightweight version of Scrum ("Scrum Lite", ADR-0004) sized for three students with other courses. The three of us shared the **Product Owner** role: we decided the game concept, the requirements and the priorities, and we owned every product decision. An **AI agent** (Claude Code) acted as **Scrum Master**: it groomed the backlog, drafted sprint plans and kept the documentation, the decision records and a prompt log. Later in the project it also worked as a **developer assistant**, always under the human owner of the code.

**Artifacts.** The Product Goal and release plan live in `docs/scrum/roadmap.md`. The **Product Backlog** is the list of GitHub issues, written as user stories ("As a player, I want …, so that …") with acceptance criteria. Each **sprint is a GitHub milestone** with a due date that matches a course week, and the **sprint board** is a GitHub Project with three columns: Todo, In Progress and Done (ADR-0009). Before Sprint 1 we compared our proposal with the course rubrics (`docs/scrum/grading-gap-analysis.md`) and turned every gap into a backlog item, so the grading criteria became acceptance criteria.

**Cadence.** Sprints were one week long, from Sprint 0 (foundation, ending Oct 19) to Sprint 9 (final demo, Dec 28). The plan had ten sprints with two demo milestones: Demo 1 on Nov 16 (a playable loop in three greybox levels) and Demo 2 on Dec 14 (feature freeze). A sprint started with a short planning meeting (at most 20 minutes) in which we chose issues from Todo and assigned them. Instead of a daily stand-up we used asynchronous check-ins in issue comments, because our schedules rarely overlapped. A sprint ended with a short review in the Unity Editor (accept or reject against the acceptance criteria) and a one-line retrospective: one thing to keep, one thing to change.

**Definition of Done.** An issue is done when its acceptance criteria are met, the scene opens and plays in the Editor without console errors on both Windows and macOS, a pull request was reviewed by another person, scenes and prefabs are saved with no unrelated changes, and the prompt log is updated.

**Engineering practices.** Every change goes through a branch (`feat/<issue>-slug`), a pull request linked to its issue and a squash merge into a protected `main`. Shared contracts (ball, shot, camera, danger timer, goals, level flow) were agreed in writing in Sprint 1 (`docs/architecture.md`) and could only change through a PR reviewed by everyone affected. This let the three level owners work in parallel in separate scenes. To avoid merge conflicts in Unity scenes, we never built scenes at runtime and never hand-edited scene files: repeatable setup steps became Editor menu tools ("Magic", ADR-0011) that a human clicks. Major decisions were recorded as Architecture Decision Records (20 ADRs) and every AI-assisted session as a prompt-log entry.

**What worked.** Written contracts and interfaces (e.g. `ILevelFlow`, `IDangerTimer`) let the HUD and the L1 level be built and tested before the shared level manager existed. The gap analysis kept the rubric visible all term. The AI Scrum Master removed most of the clerical work.

**What did not work as planned.** Velocity was uneven between members and some stories slipped across several sprints; with one-week sprints and other deadlines, carry-over became the norm in the middle of the term. ☐ team: add an honest sentence on what you would change, e.g. smaller stories, a mid-sprint check, earlier integration of all three levels.

☐ word count ≈ 560 · ☐ sprint records exist only for sprints 0–1 (`docs/scrum/sprints/`); fill in the rest from the milestones

## 16. Tasks and Contributions of members ⚠️ (−10 if missing)

### 16.1 Work items (as of 2026-12-26)

| Member | Main work items |
|---|---|
| Henry | Shared contracts (#6), level skeleton + scene tools (#8, #85, #95), L1 greybox + art pass (#9, #74), input (#13), ball (#14), shot sequence (#15), clubs (#16), golfer avatar (#88), GameSession (#89), ball-hit goals (#22), cat FSM + escalation (#21, #31), HUD (#20, #78), main menu (#30), tutorial (#28), story pages (#51), leveling (#70), FX (#39), L1 sounds (#72), portal (#38), hamster animation (#36), tool/ball models + title (#139), ending animations (#141), god keys (#143), accessibility (#47), mini-exercise scaffolding (#69) |
| Bahadir | Camera rig + explore mode with procedural walk cycle (#19), explore mode placed in L1 and L2 (#125; in L3 since #176), mini-exercise 4.D.1 environment effects (#62), final build (#53). L2 Windy Desert (#171): level layout and art pass (#10, #75), environment zones in Core + explore mode reacts to them (#45), wind on the airborne ball (#23), tumbleweeds (Sketchfab model), hot plate + key + gate, sand golem model setup and FSM, 4 L2 sounds (#42), 7 L2 particle systems (#40), sandstorm escalation (#32), banner bonus, hole finish, L2 danger config + cat, *Magic > Level > Desert* tools, Edit/Play mode tests; mini-exercises 4.A.2 navigation (#61, code outside this repo), 4.B.1 A* (#63) and 4.B.2 AI characters (#64) |
| Pongpat | DangerManager (#7), cup + strokes (#18), misc menu items (#77), surface physics presets (#17), L3 greybox tools and materials (#11), LevelManager + level systems + scene validation with tests (#27, #124), mini-exercises 4.C.4, 4.E.2, 4.D.3, 4.E.1 (#65–#68). L3 Frozen Lake (#176): expanded course (#118), ice danger escalation (#33), ice walking, snow catches, landscape, ice/snow/granite textures, weather, *Magic > Level > Lake* tools with Edit/Play mode tests; ice golem + rescue puzzle (#26, #178); 4 L3 sounds and level audio (#73, #179), five Lake particle effects and the time-out plunge (#41), twilight lighting, textured props and four report captures (#76), skippable rescue and credits in Ending (#50), level scoring (#43), manual save and Continue (#44). Frozen Lake timer and finish (#46), human clears pending |

### 16.2 Lines of code per member ✅ (#82)
From `tools/loc-by-author.sh` at commit `d3cd463` (`main`, 2026-12-26): `git blame -w` of our `.cs` under `Assets/_Project/`, by git author (Henry = "Henry Wu" + "Pu-Hsuan Wu"). **Code lines** = not blank and not comment-only; all lines in brackets. Re-run before printing.

| Member | Game | Core | Editor tools | Mini-exercises | Tests | **Code lines (all)** |
|---|---|---|---|---|---|---|
| Henry | 5,672 | 929 | 9,542 | 759 | 2,024 | **18,926** (23,467) |
| Pongpat | 2,589 | 527 | 9,040 | 1,015 | 9,552 | **22,723** (25,075) |
| Bahadir | 1,124 | 465 | 703 | 971 | 168 | **3,431** (4,448) |

☐ Which areas count is for the TA to say (#159). Game + Core alone: Henry 6,601 · Pongpat 3,116 · Bahadir 1,589.

### 16.3 Artwork per member (with figures) ⚠️ **[SNAP]**
| Member | Artwork | Figure |
|---|---|---|
| Henry | Prince hamster, princess hamster and Sir Grumblepaws models (Tripo3D AI base, decimated, rigged and animated in Blender by Henry); modified club/sledgehammer/wand models; club and stage icon renders; main menu background and title (Gemini). ⚠️ none fully hand-made | ☐ |
| Bahadir | Sand golem: Tripo3D AI model from Henry's concept art, texture gaps filled, rigged and animated with Adobe Mixamo clips (idle, walk, kick), set up by Bahadir's *Set Up Desert Golem* tool; L2 level layout; TumbleBush prefab and L2 materials (Unity primitives); sandstorm noise and vignette textures generated in code. ⚠️ not fully hand-made | ☐ |
| Pongpat | L3 landscape: ice column, snow hill and snow cap meshes generated by his Magic tools; ice, powder-snow and granite textures (AI-generated with Codex ImageGen); fracture shader; course layout; ice golem (Tripo3D AI model, Mixamo rig and clips, walk adjusted in Unity). ⚠️ not hand-made ☐ Pongpat confirms (#80) | ☐ |

### 16.4 Overall contribution and work hours ⚠️ estimate, ☐ team confirms

| Member | Contribution | Work hours (own estimate) |
|---|---|---|
| Henry | 35 % | ☐ |
| Bahadir | 32 % | ☐ |
| Pongpat | 33 % | ☐ |

The contribution is a weighted average of seven aspects:

| Aspect | Weight | Count (Henry / Bahadir / Pongpat) | Henry | Bahadir | Pongpat |
|---|---|---|---|---|---|
| Technical difficulty (list below) | ×2 | 2⅓ / 4⅓ / 5⅓ of 12 | 19 % | 36 % | 44 % |
| Scene building: objects placed | ×2 | 1,134 / 565 / 805 | 45 % | 23 % | 32 % |
| Lines of code | ×1 | 18,926 / 3,431 / 22,723 | 42 % | 8 % | 50 % |
| Particle and sound effects | ×1 | 24 / 11 / 12 | 51 % | 23 % | 26 % |
| Mini-exercises | ×1 | 4 / 4 / 4 | 33 % | 33 % | 33 % |
| Closed issues with one owner | ×1 | 36 / 18 / 22 | 47 % | 24 % | 29 % |
| Slide preparation (planned split) | ×1 | 10 / 80 / 10 | 10 % | 80 % | 10 % |
| **Weighted average** | | | **35 %** | **32 %** | **33 %** |

- **Technical difficulty:** the 12 techniques on presentation slides 25–30 (with their "More techniques" list) and under "Other techniques" in Form B, one point each. Henry: cat state machine, golf shot physics. Bahadir: sand golem state machine, environment zones, sandstorm, camera rig. Pongpat: ice golem state machine, crack shader, meltwater and twilight shaders, ice walking, resume a saved attempt. The danger timer with shared states belongs to the whole team (⅓ each).
- **Objects placed:** GameObjects plus prefab instances saved in the five game scenes, by git author of the line (`git blame`, `d3cd463`). By scene: L1 1,077 · L2 564 · L3 714 · Ending 95 · MainMenu 54. A prefab counts as one object, and objects placed by our Editor tools count too.
- **Weights:** technical difficulty and scene building count double because lines of code don't show them. This is our choice, not a measurement.
- **Slide preparation:** an estimate of planned work, not a count. Bahadir builds the remaining slides, edits the clips, and does the layout and fonts; Henry hands over his recorded videos and the content plan; Pongpat gives the L3 material. ☐ Correct the split to what each member really did before the slide is final (without this row: 38 / 26 / 36).
- **Work hours:** we kept no record, and a commit only shows when work was submitted, so hours are not part of the ratio. ☐ Each member gives their own estimate.
- ☐ The team agrees on the final percentages.

## 17. Milestones ✅ draft

| Sprint | Ends | Goal | Outcome |
|---|---|---|---|
| 0 Foundation | Oct 19 | Repo, LFS, concept, asset rules | ✅ |
| 1 Contracts & greybox | Oct 26 | Shared contracts, DangerManager, L1 greybox, scene tools | ✅ (L2/L3 greybox carried over) |
| 2 Ball, clubs, camera | Nov 2 | Ball, shot, clubs, input, camera, cup | ✅ |
| 3 Three scenes & prototypes | Nov 9 | HUD, cat FSM, goals, GameSession | ⚠️ L2/L3 prototypes carried over |
| 4 **DEMO 1** | **Nov 16** | Playable loop + mini-exercises 1–2 | ⚠️ |
| 5 Escalation & puzzles | Nov 23 | L1 escalation, leveling, god keys, ending animations | ⚠️ |
| 6 FX, anim, sound | Nov 30 | L1 FX/SFX, portal, hamster animation | ⚠️ |
| 7 Integration & QA | Dec 7 | Art passes, HUD additions, misc menus | ⚠️ LevelManager merged (#166), shot skills, showcase scenes; L3 not merged yet |
| 8 **DEMO 2** | **Dec 14** | Feature freeze + mini-exercises 3–4 | ⚠️ L2 merged Dec 13 (#171) with explore mode in L1 and L2; L3 missed the freeze; mini-exercises: all 4 for every member |
| 9 Final | Dec 28 | Presentation, report, video | L3 merged Dec 24 (#176), its golem and sounds Dec 25 (#178, #179); last particles, second switch, twilight art pass, rescue, scoring, save/load and L3 balance Dec 26 (#180–#187) ☐ complete at submission |

☐ Add a burn-up or issues-closed-per-week chart **[SNAP]** (GitHub Insights).

## 18. SWOT ✅ draft (updated from the proposal)

| Strengths | Weaknesses |
|---|---|
| Three levels with distinct mechanics, extendable; written contracts let members work in parallel; repeatable Editor tools; working shot/danger/cat core with tests | Three students with other courses; 3D art and animation are time-consuming; uneven velocity between members; physics puzzles need careful tuning |
| **Opportunities** | **Threats** |
| Reuse mini-exercise techniques in the game; AI assistance for boilerplate and documentation; distinctive levels help grading | Unity merge conflicts; AI-generated defects; late integration (L2 merged one day before the freeze, L3 ten days after it); asset licensing; physics instability on stage |

## 19. And more… ☐
Ideas: accessibility work (HUD contrast, non-colour-only hazards, volume; #47); AI-native workflow and prompt log (ADR-0001); automated Edit/Play mode tests; mini-exercise summary per member.

## 20. Discussion, Limitation, and Future Work ✅ draft
- **Discussion:** the hidden time budget made a turn-based sport feel tense; the cat FSM makes the danger visible without extra UI.
- **Limitations:** ☐ update at submission. As of 2026-12-26: save/load (#44) still needs a Windows check; no full playthrough by hand is recorded yet, and two testers still need to confirm each budget (#46); no packaged build yet; the minimap icon is stretched under non-uniformly scaled, rotated parents (L2 works around it).
- **Future work:** more levels and clubs, a pitch angle for shots, multiplayer, more NPC skills, a level editor.

## 21. Conclusion ✅ draft
We built a three-level 3D golf adventure in Unity 6 in which ball physics, finite state machines, camera control, character animation, particles and spatial audio all serve one idea: finish the course before the cat wakes up. Along the way we learned to design shared contracts before coding, to keep Unity scenes conflict-free with Editor tools, to turn course rubrics into acceptance criteria and to work with AI assistants while keeping humans responsible for every decision. ☐ each member adds one sentence on what they learned

## 22. Acknowledgement ✅ draft (−5 if missing)
We thank Prof. Sai-Keung Wong and the teaching assistants of 3D Game Programming for the course material and feedback; the authors of the free assets we used (Kenney, Yanez Designs, scrampunk, Akiko.Tomiyoshi, connermusician, mmaal, Juan Montoreano, maanetorn, Kevin MacLeod, PulseBox, Alena Smirnova, ZHRØ, Sirkoto51, colorsCrimsonTears, ThymKruijt, juskiddink, scriotxstudios, Sadiquecat, jesges and Adobe Mixamo; full list in `CREDITS.md`); and Dennis Ku for the agile course that shaped our Scrum process. ☐ check CREDITS.md for new rows before printing

## 23. Reference List ✅ draft (−5 if missing)
MLA 9, alphabetical. Italicize the titles in `*...*` when pasting. Licenses are added after asset entries (not MLA, but CC BY requires them). The same list is used on the slides (Works Cited + Asset Credits).

☐ Before printing: replace the ZHRØ description with the real Freesound title; replace the Gemini/Tripo3D prompt summaries with the real prompts; confirm Tripo3D's publisher (VAST); Hart et al. (A*) is the standard A* paper, added for Bahadir's 4.B.1: keep it only if he agrees; the L2 sound and tumbleweed entries were added 2026-12-15 and the L3 texture entry 2026-12-24 from `CREDITS.md` (☐ Pongpat: give the real prompt and tool name); check `CREDITS.md` for new rows.

### Works Cited

"About Git Large File Storage." *GitHub Docs*, GitHub, docs.github.com/en/repositories/working-with-files/managing-large-files/about-git-large-file-storage. Accessed 7 Dec. 2026.

"About Projects." *GitHub Docs*, GitHub, docs.github.com/en/issues/planning-and-tracking-with-projects/learning-about-projects/about-projects. Accessed 7 Dec. 2026.

*Blender Manual*. Blender Foundation, docs.blender.org/manual/en/latest/. Accessed 7 Dec. 2026.

Campbell, Joseph. *The Hero with a Thousand Faces*. Pantheon Books, 1949.

CLAMP. *Cardcaptor Sakura*. Kodansha, 1996–2000.

"Character concept art and storybook illustrations of a hamster golfer, a princess hamster and a cat" prompt. *Gemini*, Google, 2026, gemini.google.com.

"Cracked blue ice, powder snow and gray granite textures" prompt. *ImageGen* in *Codex*, OpenAI, Dec. 2026.

Hart, Peter E., Nils J. Nilsson, and Bertram Raphael. "A Formal Basis for the Heuristic Determination of Minimum Cost Paths." *IEEE Transactions on Systems Science and Cybernetics*, vol. 4, no. 2, 1968, pp. 100–107.

"Ice fracture, snow crunch, rescue chime and mechanical clunk sound effects" prompt. *OpenAI Sound*, OpenAI, Dec. 2026.

Ku, Dennis. *Agile Software Engineering*. Course slides, National Yang Ming Chiao Tung University, 2026.

Schwaber, Ken, and Jeff Sutherland. *The Scrum Guide*. Nov. 2020, scrumguides.org/scrum-guide.html.

"3D character models of a hamster prince, a hamster princess, a cat, a sand golem and an ice golem" prompt. *Tripo3D*, VAST, Nov.–Dec. 2026, www.tripo3d.ai.

*Unity 6.3 User Manual*. Unity Technologies, docs.unity3d.com/6000.3/Documentation/Manual/. Accessed 7 Dec. 2026.

Wong, Sai-Keung. *3D Game Programming*. Course handouts, National Yang Ming Chiao Tung University, 2026.

### Asset Credits

*Adobe Mixamo*. Adobe, www.mixamo.com. Accessed 7 Dec. 2026. Golem rig and animations "Mutant Idle," "Mutant Walking," "Orc Idle" and "Kick Soccerball." Adobe Mixamo terms (royalty-free).

Akiko.Tomiyoshi. "Cardcaptor Sakura Wand." *Sketchfab*, skfb.ly/6YvrV. CC BY 4.0, modified.

colorsCrimsonTears. "Fanfare 2 - Rpg." *Freesound*, freesound.org/s/580310/. CC0.

connermusician. "Egg Shaker - 1 Throw." *Freesound*, freesound.org/s/199823/. CC0.

jesges. "WPTB_KickSnake04.wav." *Freesound*, freesound.org/s/19081/. Sampling+ 1.0.

juskiddink. "Storm wind.wav." *Freesound*, freesound.org/s/136287/. CC BY 4.0.

Kenney. *Graveyard Kit*. Version 5.0, kenney.nl/assets/graveyard-kit. CC0.

---. *Impact Sounds*. Version 1.0, kenney.nl/assets/impact-sounds. CC0.

---. *Mini Arena*. Version 1.1, kenney.nl/assets/mini-arena. CC0.

---. *Mini Forest*. Version 1.0, kenney.nl/assets/mini-forest. CC0.

---. *Minigolf Kit*. Version 3.1, kenney.nl/assets/minigolf-kit. CC0.

---. *Pirate Kit*. Version 2.1, kenney.nl/assets/pirate-kit. CC0.

---. *Platformer Kit*. Version 4.1, kenney.nl/assets/platformer-kit. CC0.

---. *Skyboxes*. Version 1.0, kenney.nl/assets/skyboxes. CC0.

maanetorn. *Farm Game UI - Starter 2D*. Version 1.0, Unity Asset Store, assetstore.unity.com/packages/slug/318607.

MacLeod, Kevin. "Carefree." *Calming*, Free Music Archive, 2014, freemusicarchive.org/music/Kevin_MacLeod/Calming/Carefree/. CC BY 3.0.

mmaal. "invalid1.wav." *Freesound*, freesound.org/s/663859/. CC0.

Montoreano, Juan. *Lilita One*. Google Fonts, fonts.google.com/specimen/Lilita+One. SIL Open Font License 1.1.

PulseBox. "Comedy Background." *Comedy Music*, Free Music Archive, 24 Feb. 2026, freemusicarchive.org/music/pulsebox/comedy-music/comedy-background/. CC BY-ND 4.0.

Sadiquecat. "Huh 5." *Freesound*, freesound.org/s/812300/. CC0.

scrampunk. "Sledgehammer Weapon [Free Download]." *Sketchfab*, skfb.ly/6vQU7. CC BY 4.0, modified.

scriotxstudios. "Open Gate and Who do you Hate?" *Freesound*, freesound.org/s/348961/. CC BY 4.0.

Sirkoto51. "Ice Cavern Loop." *Freesound*, freesound.org/s/368574/. CC BY 4.0.

Smirnova, Alena. "Moderate Passion Tango." *Musical Menu*, Free Music Archive, 2021, freemusicarchive.org/music/alena-smirnova/musical-menu/moderate-passion-tangomp3/. CC BY-NC 4.0.

ThymKruijt. "Tumbleweed Jumping." *Sketchfab*, sketchfab.com/3d-models/tumbleweed-jumping-00247b1c98ee440dad9a6abbc43a29bf. CC BY 4.0.

Yanez Designs. "Golf Club And Ball." *Sketchfab*, skfb.ly/6ARt8. CC BY 4.0, modified.

ZHRØ. Desert ambient music. *Freesound*, freesound.org/s/686838/. CC0.
