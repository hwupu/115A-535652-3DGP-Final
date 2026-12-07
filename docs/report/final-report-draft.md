# Final report: DRAFT for paper review (#83)

> **Status:** draft, 2026-12-03, built from the repo, the proposal and the closed issues on that date. Print it, mark it up, and put corrections back in #83.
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
| 7 | System Architecture | 5% | **≥ 15 components**, diagram | ✅ draft (17) |
| 8 | Component Description | 8% | | ✅ draft |
| 9 | Game Levels | 8% | **≥ 200 words + ≥ 4 snapshots per level** | L1 ✅ text · L2/L3 ❌ (scenes are empty skeletons) |
| 10 | Particle Systems | 5% | snapshots + description of **all** | ⚠️ see Form B draft §2 |
| 11 | Sound Effects | 5% | list **all** + trigger | ⚠️ see Form B draft §2 |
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

The journey begins in the **Sunny Garden**, where Sir Grumblepaws himself naps beside the course. The hero must sink the ball before the cat's nap ends, and a well-aimed shot into a water trap can splash him awake at just the wrong moment for him. Next comes the **Windy Desert**, where gusts push the ball off course and scarab guardians patrol the pass. The journey ends at the **Frozen Lake**, where the ice is slippery, the walls bounce the ball back and a clockwork guardian watches over the switch that frees the princess.

In the finale, the hero makes the decisive shot and sets off a comic distraction that lets the princess escape. Sir Grumblepaws, defeated by a hamster with a golf club, finally agrees that playing together is more fun than kidnapping, and the kingdom gains a very large new golf partner. The story is about courage, creativity, kindness and perseverance, and about solving problems without violence.

☐ word count ≈ 400 · ☐ owners: check that L2/L3 details (scarabs, clockwork guardian) match what is built

## 3. Game Design (Hero's Journey) ✅

Genre: 3D golf adventure with light puzzle and stealth elements, single player. Goal per level: meet all of the level's goals (bonus targets, switches, the cup last) before the danger bar fills. Lose: the bar fills while aiming (the timer is paused while the ball flies).

| Hero's Journey phase | In our game |
|---|---|
| Ordinary World / Call to Adventure | The peaceful Hamster Kingdom; the princess disappears and the first golf puzzle appears (story intro pages, #51). |
| Refusal / Mentor / Aid | The inexperienced hero learns aiming, power timing and safe interactions through the L1 tutorial prompts (#28). |
| Crossing the Threshold | Finishing the Sunny Garden opens the garden portal and commits the hero to the rescue (#38). |
| Tests, Allies and Enemies | The Windy Desert tests adaptation: wind, scarab patrols, a target switch; every second and every shot raises the danger. |
| Ordeal / Reward | The Frozen Lake: planned ricochets and timing around the clockwork guardian to reach the rescue switch. |
| Return with the Elixir | The Ending: the princess is free (victory animation, #141) and Sir Grumblepaws learns to play along. |

Design pillars: (1) the danger bar turns every shot into a risk/reward choice; (2) levels differ in mechanic, not only in skin; (3) no violence: opponents are woken, distracted or avoided.

## 4. Game Control ✅

Mouse + keyboard (Input System, `GolfControls.inputactions`).

| Action | Input |
|---|---|
| Walk / sprint / jump (explore mode) | WASD / Left Shift / Space ⚠️ bound, but explore mode is **not in any scene yet** (#125) |
| Cycle camera view | V (third person → first person → free fly → ball view) ⚠️ same |
| Orbit camera / aim | Hold right mouse button + drag |
| Shoot | Left click (power = marker position on the cycling power meter) |
| Switch club | 1 / 2 / 3 or mouse wheel |
| Leave the shot | Q ⚠️ explore mode only |
| Menu (pause) / retry | Menu button (upper right) or Esc / R |
| Minimap zoom | `-` / `=` |
| Demo god keys (dev only) | F2 Warning, F3 Critical, F5 goal / hole in one, F6 time up, F7 victory |

## 5. Game Play ✅ draft

1. **Explore:** the level starts in third person. The hamster walks to the ball (the timer keeps running). ⚠️ Designed (ADR-0012) but **not placed in a scene yet**; today the hamster teleports to the ball after each shot.
2. **Aim:** near the resting ball the hamster takes its stance. The player orbits the camera; an **aim cone** shows the club's accuracy and a **power meter** marker runs up and down.
3. **Shoot:** left click. Power comes from the marker; the real direction is random inside the cone. The danger bar **jumps** by the level's shot cost.
4. **Flight:** the camera follows the ball; the timer is paused.
5. **Rest:** back to walking. Out of bounds or water → the ball returns to its last valid spot.
6. **Goals:** bonus targets (e.g. the L1 splash trap) give XP and unlock clubs; the cup is always the last goal. All goals met → the timer stops, the exit portal opens and the hamster walks into it.
7. **Danger escalation:** Normal → Warning → Critical → Failed. Each level reacts in its own way (L1: the cat twitches, gets suspicious, searches near the trap, wakes; L2: sandstorm and stronger gusts; L3: ice cracks).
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
    WIND[L2 wind + scarabs]
    ICE[L3 ice + guardian]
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
    CAT[L1 GardenCat + CatAlertMachine] ~~~ WIND[L2 wind + scarabs] ~~~ ICE[L3 ice + guardian]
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
| 7 | `CameraRig` | Bahadir | Aim, follow, third/first person, free fly, ball view; smooth transitions ⚠️ not in a scene yet (today: `OrbitFollowCamera`) |
| 8 | `PlayerModeController` | Bahadir | Explore-mode FSM: Walking, Shooting, BallInFlight, Finished ⚠️ not in a scene yet |
| 9 | `CharacterWalker` (Core) | Bahadir | CharacterController walking, sprint, jump |
| 10 | `DangerManager` + `DangerConfig` | Pongpat | Time budget, shot cost, Normal/Warning/Critical/Failed |
| 11 | `LevelGoals`, `LevelGoal`, `BallHitTarget`, `Cup` | Henry / Pongpat | Goals the ball must hit; the cup is always last |
| 12 | `ScoreKeeper` + `LevelResult` | Pongpat | Strokes, results |
| 13 | `LevelManager` (`ILevelFlow`) | Pongpat (#27) | Level phases, pause, retry, main menu ⚠️ not built; scenes use a temporary stand-in |
| 14 | `LevelExit` | Henry | Gate / portal that opens when all goals are met |
| 15 | `GameSession` | Henry | Cross-scene data: XP, level, unlocked clubs, results, settings |
| 16 | Save & load (`ISaveStore`) | Pongpat | Saves progress ⚠️ `JsonFileStore` exists in Core but is not connected to the game (#44) |
| 17 | HUD + menus (`HudView`, `LevelMenus`, main menu, story pages) | Henry | Danger bar, stage icon, power meter, strokes, XP bar, minimap, club picker, dialogs |
| 18 | Effects (`ShotImpactEffect`, `BallTriggerEffect`, `GameplaySounds`, `MusicPlayer`) | Henry + owners | Particles, SFX and music |
| 19 | `GardenCat` + `CatAlertMachine` | Henry | L1 cat FSM, poses/animations, search walk |
| 20 | L2 wind controller, scarabs | Bahadir | ☐ when built (#23, #24, #34) |
| 21 | L3 ice zones, puzzle, guardian | Pongpat | ☐ when built (#25, #26, #33) |
| 22 | `GodKeys` | Henry | Demo cheats F2–F7 |
| 23 | Magic Editor tools | all | Repeatable scene setup from the menu (ADR-0011) |

## 9. Game Levels (≥ 200 words + ≥ 4 snapshots per level)

### 9.1 Level 1: Sunny Garden (Henry) ✅ text · **[SNAP] ×4**
☐ snapshots: overview, sleeping cat + trap, aiming with cone/power meter, cat searching (F3), portal open

The Sunny Garden is the first course and the tutorial. It is a warm Kenney-style garden with grass, flowers, trees, fences and a small pond. Sir Grumblepaws sleeps beside the course. Tutorial prompts in the dialog bar teach the player to walk to the ball, orbit the camera, time the power meter and switch clubs. The hidden time budget drives the cat through five states: asleep, twitching (Warning), suspicious, searching (Critical) and awake (time up). While it searches, the cat walks around the splash trap; when it wakes, the level is lost and the time-up dialog offers a retry. The subgoal is a water-splash trap near the cat: hitting it is an optional bonus goal that gives XP, levels the hamster up and unlocks the second club. The final goal is the cup. When it is sunk, the timer stops, the garden portal opens and the hamster walks through it to the next level. How to play: walk to the ball, aim through the gaps in the garden, decide whether the bonus trap is worth the time cost, and sink the ball before the cat wakes up. ☐ ≈ 200 words; Henry checks it against the scene

### 9.2 Level 2: Windy Desert (Bahadir) ❌ · **[SNAP] ×4**
☐ Bahadir: ≥ 200 words (dunes, canyon, ruins, wind compass, gusts, sandstorm at Warning, stronger gusts at Critical, scarab patrols, target switch → gate → cup).

### 9.3 Level 3: Frozen Lake (Pongpat) ❌ · **[SNAP] ×4**
☐ Pongpat: ≥ 200 words (ice, ricochet walls, ice cracks at Warning, slippery zones at Critical, guardian + switch chain, princess tower, ending).

## 10. Particle Systems ⚠️
Snapshot + one-line description for **every** effect. Today there are 6 effects, all in L1 (Henry): impact sparks, water splash, confetti, cat "Zzz", falling leaves, fireflies. Table with triggers: `form-b-draft.md` §2.4. L2/L3 have none yet (#40, #41). ☐ **[SNAP]** each one

## 11. Sound Effects ⚠️
Table: sound, level, **when it is triggered**. Today there are ~18 cues + 3 music tracks, all wired in L1 and the menus (Henry). Table: `form-b-draft.md` §2.5 and `docs/audio/sound-list.md`. L2/L3: none wired yet (#42, #73). ☐

## 12. Technical Section (≥ 3 techniques) ✅ draft
1. **Shot model with club profiles** (Henry): cycling power meter, accuracy cone with randomised yaw, per-club Power/Control/Accuracy ScriptableObjects; Rigidbody impulse and rest detection; last-valid-position reset.
2. **Danger-driven FSMs** (Henry + Pongpat): one hidden time budget (`DangerManager`) with event-based stages; each level listens and escalates in its own way (the cat FSM in L1).
3. **Explore mode and camera rig** (Bahadir): CharacterController walking, sprint/jump, six camera views with smooth transitions, an explicit player-mode FSM with re-arm distance. ⚠️ only if placed in the scenes (#125).
4. **Physics materials per surface** (Pongpat, #17): grass, sand, ice presets change friction and bounce. ⚠️ used only in a test scene today.
5. ☐ A* path finding for the scarabs (Bahadir, #34) / NPC search walk (#123), if built.
6. **Editor tooling** ("Magic" menu, ADR-0011): scenes are built by repeatable, idempotent Editor tools instead of runtime code.

## 13. Finite State Machines ✅
Copy from `fsm-draft.md` (table + diagrams).

## 14. GitHub: development history of each member ⚠️
Repo https://github.com/hwupu/115A-535652-3DGP-Final, first commit 2026-10-12, 79 commits and 62 merged PRs on `main` (2026-12-03).

| Member | GitHub | Commits on `main` | Merged PRs | ☐ |
|---|---|---|---|---|
| Henry | @hwupu | 66 (two git names: "Henry Wu", "Pu-Hsuan Wu") | 51 | ☐ |
| Bahadir | @bahadir-koksal | 2 | 2 | ☐ |
| Pongpat | @empongpat | 11 | 9 | ☐ |

☐ Add the GitHub "Insights → Contributors" chart **[SNAP]**. ☐ Squash merges hide the commits inside a PR; mention that.

## 15. Adoption of Scrum (≥ 500 words) ✅ draft

We used a lightweight version of Scrum ("Scrum Lite", ADR-0004) sized for three students with other courses. The three of us shared the **Product Owner** role: we decided the game concept, the requirements and the priorities, and we owned every product decision. An **AI agent** (Claude Code) acted as **Scrum Master**: it groomed the backlog, drafted sprint plans and kept the documentation, the decision records and a prompt log. Later in the project it also worked as a **developer assistant**, always under the human owner of the code.

**Artifacts.** The Product Goal and release plan live in `docs/scrum/roadmap.md`. The **Product Backlog** is the list of GitHub issues, written as user stories ("As a player, I want …, so that …") with acceptance criteria. Each **sprint is a GitHub milestone** with a due date that matches a course week, and the **sprint board** is a GitHub Project with three columns: Todo, In Progress and Done (ADR-0009). Before Sprint 1 we compared our proposal with the course rubrics (`docs/scrum/grading-gap-analysis.md`) and turned every gap into a backlog item, so the grading criteria became acceptance criteria.

**Cadence.** Sprints were one week long, from Sprint 0 (foundation, ending Oct 19) to Sprint 9 (final demo, Dec 28). The plan had ten sprints with two demo milestones: Demo 1 on Nov 16 (a playable loop in three greybox levels) and Demo 2 on Dec 14 (feature freeze). A sprint started with a short planning meeting (at most 20 minutes) in which we chose issues from Todo and assigned them. Instead of a daily stand-up we used asynchronous check-ins in issue comments, because our schedules rarely overlapped. A sprint ended with a short review in the Unity Editor (accept or reject against the acceptance criteria) and a one-line retrospective: one thing to keep, one thing to change.

**Definition of Done.** An issue is done when its acceptance criteria are met, the scene opens and plays in the Editor without console errors on both Windows and macOS, a pull request was reviewed by another person, scenes and prefabs are saved with no unrelated changes, and the prompt log is updated.

**Engineering practices.** Every change goes through a branch (`feat/<issue>-slug`), a pull request linked to its issue and a squash merge into a protected `main`. Shared contracts (ball, shot, camera, danger timer, goals, level flow) were agreed in writing in Sprint 1 (`docs/architecture.md`) and could only change through a PR reviewed by everyone affected. This let the three level owners work in parallel in separate scenes. To avoid merge conflicts in Unity scenes, we never built scenes at runtime and never hand-edited scene files: repeatable setup steps became Editor menu tools ("Magic", ADR-0011) that a human clicks. Major decisions were recorded as Architecture Decision Records (14 ADRs) and every AI-assisted session as a prompt-log entry.

**What worked.** Written contracts and interfaces (e.g. `ILevelFlow`, `IDangerTimer`) let the HUD and the L1 level be built and tested before the shared level manager existed. The gap analysis kept the rubric visible all term. The AI Scrum Master removed most of the clerical work.

**What did not work as planned.** Velocity was uneven between members and some stories slipped across several sprints; with one-week sprints and other deadlines, carry-over became the norm in the middle of the term. ☐ team: add an honest sentence on what you would change, e.g. smaller stories, a mid-sprint check, earlier integration of all three levels.

☐ word count ≈ 560 · ☐ sprint records exist only for sprints 0–1 (`docs/scrum/sprints/`); fill in the rest from the milestones

## 16. Tasks and Contributions of members ⚠️ (−10 if missing)

### 16.1 Work items (closed issues as of 2026-12-03)

| Member | Main work items |
|---|---|
| Henry | Shared contracts (#6), level skeleton + scene tools (#8, #85, #95), L1 greybox + art pass (#9, #74), input (#13), ball (#14), shot sequence (#15), clubs (#16), golfer avatar (#88), GameSession (#89), ball-hit goals (#22), cat FSM + escalation (#21, #31), HUD (#20, #78), main menu (#30), tutorial (#28), story pages (#51), leveling (#70), FX (#39), L1 sounds (#72), portal (#38), hamster animation (#36), tool/ball models + title (#139), ending animations (#141), god keys (#143), accessibility (#47), mini-exercise scaffolding (#69) |
| Bahadir | Camera MVP + explore mode (#19), final build (#53) ☐ add open work when merged (#10, #23, #24, #34, #40, #42, #45, #75, #123, #125) |
| Pongpat | DangerManager (#7), cup + strokes (#18), misc menu items (#77), surface physics (#17, open) ☐ add open work when merged (#11, #25, #26, #27, #33, #41, #43, #44, #50, #73, #76) |

### 16.2 Lines of code per member ✅ (#82)
From `tools/loc-by-author.sh` at commit `c30a545` (2026-12-04): `git blame -w` of our `.cs` under `Assets/_Project/`, by git author (Henry = "Henry Wu" + "Pu-Hsuan Wu"). **Code lines** = not blank and not comment-only; all lines in brackets. Re-run before printing.

| Member | Game | Core | Editor tools | Mini-exercises | Tests | **Code lines (all)** |
|---|---|---|---|---|---|---|
| Henry | 3,953 | 929 | 8,284 | 759 | 1,913 | **15,838** (19,831) |
| Pongpat | 349 | 287 | 2,524 | 1,015 | 3,166 | **7,341** (8,272) |
| Bahadir | 392 | 157 | 193 | 304 | 0 | **1,046** (1,402) |

☐ Which areas count is for the TA to say (#159). Game + Core alone: Henry 4,882 · Pongpat 636 · Bahadir 549.

### 16.3 Artwork per member (with figures) ⚠️ **[SNAP]**
| Member | Artwork | Figure |
|---|---|---|
| Henry | Prince hamster, princess hamster and Sir Grumblepaws models (Tripo3D AI base, decimated, rigged and animated in Blender by Henry); modified club/sledgehammer/wand models; club and stage icon renders; main menu background and title (Gemini). ⚠️ none fully hand-made | ☐ |
| Bahadir | ☐ (#80: ≥ 1 model made by us) | ☐ |
| Pongpat | ☐ (#80) | ☐ |

### 16.4 Overall contribution % ☐ team decides (by agreement, not only by LOC)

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
| 7 Integration & QA | Dec 7 | Art passes, HUD additions, misc menus | in progress |
| 8 **DEMO 2** | **Dec 14** | Feature freeze + mini-exercises 3–4 | |
| 9 Final | Dec 28 | Presentation, report, video | |

☐ Add a burn-up or issues-closed-per-week chart **[SNAP]** (GitHub Insights).

## 18. SWOT ✅ draft (updated from the proposal)

| Strengths | Weaknesses |
|---|---|
| Three levels with distinct mechanics, extendable; written contracts let members work in parallel; repeatable Editor tools; working shot/danger/cat core with tests | Three students with other courses; 3D art and animation are time-consuming; uneven velocity between members; physics puzzles need careful tuning |
| **Opportunities** | **Threats** |
| Reuse mini-exercise techniques in the game; AI assistance for boilerplate and documentation; distinctive levels help grading | Unity merge conflicts; AI-generated defects; late integration of L2/L3 before the Dec 14 freeze; asset licensing; physics instability on stage |

## 19. And more… ☐
Ideas: accessibility work (HUD contrast, non-colour-only hazards, volume; #47); AI-native workflow and prompt log (ADR-0001); automated Edit/Play mode tests; mini-exercise summary per member.

## 20. Discussion, Limitation, and Future Work ✅ draft
- **Discussion:** the hidden time budget made a turn-based sport feel tense; the cat FSM makes the danger visible without extra UI.
- **Limitations:** ☐ state what is unfinished at submission (e.g. L2/L3 depth, NPC skills, packaged build).
- **Future work:** more levels and clubs, a pitch angle for shots, multiplayer, more NPC skills, a level editor.

## 21. Conclusion ✅ draft
We built a three-level 3D golf adventure in Unity 6 in which ball physics, finite state machines, camera control, character animation, particles and spatial audio all serve one idea: finish the course before the cat wakes up. Along the way we learned to design shared contracts before coding, to keep Unity scenes conflict-free with Editor tools, to turn course rubrics into acceptance criteria and to work with AI assistants while keeping humans responsible for every decision. ☐ each member adds one sentence on what they learned

## 22. Acknowledgement ✅ draft (−5 if missing)
We thank Prof. Sai-Keung Wong and the teaching assistants of 3D Game Programming for the course material and feedback; the authors of the free assets we used (Kenney, Yanez Designs, scrampunk, Akiko.Tomiyoshi, connermusician, mmaal, Juan Montoreano, maanetorn; full list in `CREDITS.md`); and Dennis Ku for the agile course that shaped our Scrum process. ☐ check CREDITS.md for new rows before printing

## 23. Reference List ✅ draft (−5 if missing)
MLA 9, alphabetical. Italicize the titles in `*...*` when pasting. Licenses are added after asset entries (not MLA, but CC BY requires them). The same list is used on the slides (Works Cited + Asset Credits).

☐ Before printing: replace the ZHRØ description with the real Freesound title; replace the Gemini/Tripo3D prompt summaries with the real prompts; confirm Tripo3D's publisher (VAST); add any tutorial or paper used for A*, steering or other techniques; check `CREDITS.md` for new rows.

### Works Cited

"About Git Large File Storage." *GitHub Docs*, GitHub, docs.github.com/en/repositories/working-with-files/managing-large-files/about-git-large-file-storage. Accessed 7 Dec. 2026.

"About Projects." *GitHub Docs*, GitHub, docs.github.com/en/issues/planning-and-tracking-with-projects/learning-about-projects/about-projects. Accessed 7 Dec. 2026.

*Blender Manual*. Blender Foundation, docs.blender.org/manual/en/latest/. Accessed 7 Dec. 2026.

Campbell, Joseph. *The Hero with a Thousand Faces*. Pantheon Books, 1949.

CLAMP. *Cardcaptor Sakura*. Kodansha, 1996–2000.

"Character concept art and storybook illustrations of a hamster golfer, a princess hamster and a cat" prompt. *Gemini*, Google, 2026, gemini.google.com.

Ku, Dennis. *Agile Software Engineering*. Course slides, National Yang Ming Chiao Tung University, 2026.

Schwaber, Ken, and Jeff Sutherland. *The Scrum Guide*. Nov. 2020, scrumguides.org/scrum-guide.html.

"3D character models of a hamster prince, a hamster princess and a cat" prompt. *Tripo3D*, VAST, Nov. 2026, www.tripo3d.ai.

*Unity 6.3 User Manual*. Unity Technologies, docs.unity3d.com/6000.3/Documentation/Manual/. Accessed 7 Dec. 2026.

Wong, Sai-Keung. *3D Game Programming*. Course handouts, National Yang Ming Chiao Tung University, 2026.

### Asset Credits

Akiko.Tomiyoshi. "Cardcaptor Sakura Wand." *Sketchfab*, skfb.ly/6YvrV. CC BY 4.0, modified.

colorsCrimsonTears. "Fanfare 2 - Rpg." *Freesound*, freesound.org/s/580310/. CC0.

connermusician. "Egg Shaker - 1 Throw." *Freesound*, freesound.org/s/199823/. CC0.

Kenney. *Impact Sounds*. Version 1.0, kenney.nl/assets/impact-sounds. CC0.

---. *Mini Forest*. Version 1.0, kenney.nl/assets/mini-forest. CC0.

---. *Minigolf Kit*. Version 3.1, kenney.nl/assets/minigolf-kit. CC0.

---. *Platformer Kit*. Version 4.1, kenney.nl/assets/platformer-kit. CC0.

---. *Skyboxes*. Version 1.0, kenney.nl/assets/skyboxes. CC0.

maanetorn. *Farm Game UI - Starter 2D*. Version 1.0, Unity Asset Store, assetstore.unity.com/packages/slug/318607.

MacLeod, Kevin. "Carefree." *Calming*, Free Music Archive, 2014, freemusicarchive.org/music/Kevin_MacLeod/Calming/Carefree/. CC BY 3.0.

mmaal. "invalid1.wav." *Freesound*, freesound.org/s/663859/. CC0.

Montoreano, Juan. *Lilita One*. Google Fonts, fonts.google.com/specimen/Lilita+One. SIL Open Font License 1.1.

PulseBox. "Comedy Background." *Comedy Music*, Free Music Archive, 24 Feb. 2026, freemusicarchive.org/music/pulsebox/comedy-music/comedy-background/. CC BY-ND 4.0.

scrampunk. "Sledgehammer Weapon [Free Download]." *Sketchfab*, skfb.ly/6vQU7. CC BY 4.0, modified.

Sirkoto51. "Ice Cavern Loop." *Freesound*, freesound.org/s/368574/. CC BY 4.0.

Smirnova, Alena. "Moderate Passion Tango." *Musical Menu*, Free Music Archive, 2021, freemusicarchive.org/music/alena-smirnova/musical-menu/moderate-passion-tangomp3/. CC BY-NC 4.0.

Yanez Designs. "Golf Club And Ball." *Sketchfab*, skfb.ly/6ARt8. CC BY 4.0, modified.

ZHRØ. Desert ambient music. *Freesound*, freesound.org/s/686838/. CC0.
