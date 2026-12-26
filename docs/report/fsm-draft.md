# FSM inventory — DRAFT for paper review (#79)

> **Status:** draft, updated 2026-12-26 from `main` (`63133ea`; L3 ice golem merged in #178, two-switch puzzle in #181). Print it, mark it up, and put corrections back in #79 (closed 2026-12-04: L2/L3 will add their FSMs; owners add diagrams here).
> The final version goes into the report ("Finite State Machines", 5%) and the slides (show >= 3, explain one in detail).

**Course requirements**
- Form B (program): **>= 5 FSMs, each >= 4 states** (3–4 FSMs = partial).
- Form A (presentation, 5 pts): show **>= 3 FSMs**, explain the overall workflow, explain **one in detail**.
- Report: FSM diagrams in the evidence section.

**Where we stand:** **7 FSMs** run on `main`. Danger, Player mode and Level flow run in all three levels, the cat in L1 and L2, the sand golem in L2, and the ice golem and the rescue puzzle in L3 (#178). Shot has 2 states and is not counted. The golems replace the proposal's scarabs and clockwork guardian.

## 1. Inventory

| # | FSM | Owner | States (count) | Source file | Counts? | Review ☐ |
|---|---|---|---|---|---|---|
| 1 | L1 cat alert | Henry | Asleep, Twitching, Suspicious, Searching, Awake (5) | `Scripts/Game/Levels/Garden/CatAlertMachine.cs` (shown by `GardenCat.cs`) | ✅ | ☐ |
| 2 | Danger timer | Henry (interface) / Pongpat (impl.) | Normal, Warning, Critical, Failed (4) | `Scripts/Game/Danger/IDangerTimer.cs`, `DangerManager.cs` | ✅ | ☐ |
| 3 | Player mode (explore) | Bahadir | Walking, Shooting, BallInFlight, Finished (4) | `Scripts/Game/Explore/PlayerModeController.cs` | ✅ in all three levels | ☐ |
| 4 | Level flow | Henry (interface) / Pongpat (LevelManager, #27) | Intro, Playing, Completed, Failed (4) | `Scripts/Game/Flow/ILevelFlow.cs`, `LevelManager.cs` | ✅ in all three levels | ☐ |
| 5 | Shot | Henry | Aiming, InFlight (2) | `Scripts/Game/Golf/ShotController.cs`, `ShotInfo.cs` | ❌ too few states | ☐ |
| 6 | L2 sand golem | Bahadir | Idle, Patrol, Chase, Kick, Recover (5) | `Scripts/Game/Levels/Desert/DesertGolem.cs` | ✅ in L2 | ☐ |
| 7 | L3 ice golem | Pongpat | Idle, Patrol, Chase, Kick, Recover, TurningAway, Distracted (7) | `Scripts/Game/Levels/Lake/LakeIceGolem.cs` | ✅ in L3 (#178) | ☐ |
| 8 | L3 rescue puzzle | Pongpat | Guarded, Turning, EastSwitchReady, CupUnlocked, Rescued (5) | `Scripts/Game/Levels/Lake/LakeRescuePuzzle.cs` | ✅ in L3 (#178, #181) | ☐ |

Not counted, since Form B grades the game, not the mini-exercises: the swing animation in Henry's mini-exercise 4.A.1 (`MiniExercises/Henry/4A1_HierarchicalModel/Scripts/SwingAnimator.cs`: Address, Backswing, Downswing, FollowThrough, Return).

**To reach 5 solid FSMs, we need at least one of these:**
- ✅ L2 merged (#171): Player mode + Golem → 4 running FSMs; Level flow runs in L2.
- ✅ `LevelManager` added to L1 (#174) → **5**, and to L3 (#176).
- ✅ Ice golem (7 states) and rescue puzzle (5 states) in L3 (#178, #35) → **7**.
- Optional: extend Shot to >= 4 states (e.g. Aiming, Charging, InFlight, Resting). This is a design change; PO decision needed.

**For the slides (one per member, as the instructor asks):** Cat (Henry, explained in detail), Sand golem (Bahadir), Ice golem (Pongpat). Slides 25–27.

---

## 2. Diagrams

Mermaid source; GitHub renders it. For the printed report, export each one to an image.

### 2.1 L1 cat alert (Henry) — 5 states

The cat follows the danger timer only; there is no noise input (PO 2026-10-28). `GardenCat` maps `DangerState` to `CatAlert` and calls `SetAlert`; `Tick` only handles the timed Twitching → Suspicious step.

```mermaid
stateDiagram-v2
    [*] --> Asleep
    Asleep --> Twitching : danger Warning
    Twitching --> Suspicious : after 4 s (SuspiciousAfterSeconds)
    Asleep --> Searching : danger Critical
    Twitching --> Searching : danger Critical
    Suspicious --> Searching : danger Critical
    Searching --> Suspicious : back to Warning (time given back)
    Twitching --> Asleep : Normal (retry)
    Suspicious --> Asleep : Normal (retry)
    Searching --> Asleep : Normal (retry)
    Asleep --> Awake : time up
    Twitching --> Awake : time up
    Suspicious --> Awake : time up
    Searching --> Awake : time up
    Awake --> Asleep : Normal (retry)
    Awake --> [*] : level lost
```

| State | What the player sees |
|---|---|
| Asleep | lying, eyes closed, slow breathing |
| Twitching | ears flick, tail swishes |
| Suspicious | eyes half open, looks left and right |
| Searching | sits up and follows the ball with its head; walks around the splash trap (`CatSearchWalker`, #31) |
| Awake | stands, eyes wide, stares at the ball → level lost |

### 2.2 Danger timer (interface Henry, DangerManager Pongpat) — 4 states

The state comes from the remaining time and the level's `DangerConfig` thresholds. A shot's time cost can make the bar jump past a stage (e.g. Normal → Critical). Failed is entered only after the ball comes to rest, so the last shot can still finish.

```mermaid
stateDiagram-v2
    [*] --> Normal : Begin / ResetDanger
    Normal --> Warning : remaining <= WarningBelowSeconds
    Normal --> Critical : shot cost jump
    Warning --> Critical : remaining <= CriticalBelowSeconds
    Critical --> Failed : remaining = 0 (countdown, or ball at rest after the last shot)
    Warning --> Normal : ResetDanger (retry)
    Critical --> Normal : ResetDanger (retry)
    Failed --> Normal : ResetDanger (retry)
```

Listeners: HUD (bar and stage icon), the L1 cat, the danger vignette effect and `LevelManager` (Failed → level lost). In L2 the cat (same `GardenCat`) and the sandstorm (`DesertSandstorm`: fog and overlay strength per stage) listen too. In L3 `LakeIceDanger` listens: fissures grow with the time spent, four side patches turn slippery at Critical, and the rescue walkway falls at Failed. It follows the danger states and is not an FSM of its own. The golem does not listen to the timer.

A shot cost alone never fails the level (`ApplyShot` passes `allowFailure: false`), so the timer reaches 0 in Critical and Failed comes after the ball rests. ☐ Pongpat: check this.

### 2.3 Player mode (Bahadir) — 4 states

```mermaid
stateDiagram-v2
    [*] --> Walking : level start
    Walking --> Shooting : near the resting ball (armed)
    Shooting --> Walking : Q (cancel; walk away to re-arm)
    Shooting --> BallInFlight : click = shot taken
    BallInFlight --> Walking : ball comes to rest
    Walking --> Finished : exit opened (all goals)
    Shooting --> Finished : exit opened
    BallInFlight --> Finished : exit opened
    Finished --> [*]
```

☐ Bahadir: check this.

### 2.4 Level flow (interface Henry, LevelManager Pongpat #27) — 4 states ⚠️

From `LevelManager.cs` (#166). Intro waits until the danger timer runs; Retry reloads the scene, so it goes back to Intro. ☐ Pongpat: check this.

```mermaid
stateDiagram-v2
    [*] --> Intro : scene loaded
    Intro --> Playing : danger timer running (LevelStarted)
    Playing --> Completed : all goals met (LevelCompleted)
    Playing --> Failed : danger Failed or F6 (LevelFailed)
    Failed --> Intro : Retry (scene reload)
    Playing --> Intro : Retry from the pause menu (scene reload)
    Completed --> [*] : next level loads (LoadNext)
```

Pause is a flag (`IsPaused`), not a state. ☐ PO: keep it that way, or make Paused a 5th state?

### 2.5 Shot (Henry) — 2 states ❌ (not counted)

```mermaid
stateDiagram-v2
    [*] --> Aiming
    Aiming --> InFlight : click (ShotTaken)
    InFlight --> Aiming : ball at rest
```

### 2.6 L2 sand golem (Bahadir) — 5 states

From `DesertGolem.cs`. The golem only reacts to a **resting** ball. A kick calls `GolfBall.Hit` in a random direction; it costs no stroke and no time (PO). No kick while the player is shooting, the ball moves, or the exit is open.

```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> Patrol : idle time over (next point A/B)
    Patrol --> Idle : arrived at A or B
    Idle --> Chase : resting ball within 8 m (no cooldown)
    Patrol --> Chase : resting ball within 8 m (no cooldown)
    Chase --> Patrol : ball out of range (12 m) or moving
    Chase --> Kick : within kick range
    Kick --> Recover : kick played (15 s cooldown starts)
    Recover --> Patrol : recover time over
```

☐ Bahadir: check this.

### 2.7 Frozen Lake ice golem and rescue puzzle (Pongpat, #26 and #35)

The ice golem patrols a 26 m route from the bank pocket past the western snow shelves. It notices a reachable resting ball within 12 m, chases at 2.6 m/s and kicks the ball in a random direction at 21–25 m/s. It turns away when the rescue lever flips. That first switch interrupts **any** guard state, including a kick before impact.

```mermaid
stateDiagram-v2
    [*] --> Guarding
    state Guarding {
        [*] --> Idle
        Idle --> Patrol : after 3 s
        Patrol --> Idle : waypoint reached
        Idle --> Chase : resting ball in range
        Patrol --> Chase : resting ball in range
        Chase --> Patrol : target lost
        Chase --> Kick : in reach
        Kick --> Recover : impact or target lost
        Recover --> Patrol : after 2 s
    }
    Guarding --> TurningAway : rescue switch hit
    TurningAway --> Distracted : facing away
    Distracted --> Guarding : after 8 s
```

Kicks require a resting ball and a walking player at impact. The ice golem can chase again 4 seconds after impact, including the 2 seconds it spends recovering. The east lever remains armed when patrol resumes. Repeated hits on the first lever cannot restart the distraction. Only an accepted hit on the second lever opens the cup.

```mermaid
stateDiagram-v2
    [*] --> Guarded
    Guarded --> Turning : ball hits lever
    Turning --> EastSwitchReady : golem finishes turning
    EastSwitchReady --> CupUnlocked : ball hits east lever
    EastSwitchReady --> Guarded : Retry
    CupUnlocked --> Rescued : ball enters cup
    Rescued --> [*] : exit opens
    Turning --> Guarded : Retry
    CupUnlocked --> Guarded : Retry
```

---

## 3. Open questions (mark on paper)

1. ☐ Does Danger count as Pongpat's FSM or Henry's? (Henry wrote the interface and enum, Pongpat wrote `DangerManager`.) This matters for the per-member slide split.
2. ✅ Level flow runs in all three levels.
3. ☐ Extend Shot to >= 4 states, or leave it?
4. ☐ Verify the L3 turn, eight-second distraction and permanent unlock in the live demo.
5. ✅ The cat gets the detailed explanation in the presentation (proposed; ☐ PO confirms).
