# Cheat Sheet 7: Dec 14 run sheet (4.A.1 hierarchical model + 4.A.3 game portals)

One printable page per exercise for demo day. It collects what sheets 4–6 say about these two exercises and adds the numbers you'll be asked about. Code is located by **file + method name**.
**Checked against the code on 2026-12-12.** Neither exercise has changed since the Nov 20 sheets, and the scene values match the script defaults below. The sheet 6 snippets for these two exercises (B-A2…B-A5, B-P2…B-P7) were applied together, **compiled in batch mode with 0 errors**, and then reverted. They were not play-tested, so try ★ ones once in Play mode.

The TA will ask you to: **demo it → show the source → explain the method → change something live → say what's new.**

---

## 0. Pre-flight

**The evening before**
| ✔ | Check |
|---|---|
| ☐ | `git checkout main && git pull`, `git status` clean, Unity **6000.3.26f1** opens with no red `error CS` |
| ☐ | Both scenes Play without errors: `Assets/_Project/MiniExercises/Henry/4A1_HierarchicalModel/Scenes/4A1_HierarchicalModel.unity` and `.../4A3_GamePortals/Scenes/4A3_GamePortals.unity` |
| ☐ | **Decide for 4.A.1: show the handout SLIDE version first, or the TURN and explain?** (§1.4. Recommended: open with the turn, then flip to the slide in 30 s to remove any doubt.) |
| ☐ | Try ★ snippets B-A2 and B-P2 once in Play, then `git restore .` |
| ☐ | E3: export each folder + `Assets/_Project/Scripts/Core` as `Henry_4A1.unitypackage` / `Henry_4A3.unitypackage` and upload (sheet 5 §7) |
| ☐ | 1-minute backup screen recording of each scene |

**10 minutes before:** Console → Clear · Game view **not** "Maximize on Play", Console visible · click inside the Game view before pressing keys · Hierarchy: expand `Hamster > A_Shoulder > B_Wrist > C_Club` · IDE open with `SwingAnimator.cs`, `AxisJoint.cs`, `SineMotion.cs`, `PortalTraveler.cs`, `Portal.cs`.

**Opening line (both):** "Each exercise is its own folder and scene. The reusable technique is in our generic Core library, and the folder holds only the demo glue. No third-party code."

---

## 1. 4.A.1 Animation of a hierarchical model

*Spec: ≥ 2 joints and 3 objects A, B, C, plus one model with ≥ 5 components. A rotates about one axis, B about a different axis. C moves periodically (sin/cos) along B's local y-axis. Keys change the joint rotation directions.*

### 1.1 Requirement → proof → code
| Requirement | Show on screen | Code |
|---|---|---|
| A > B > C, ≥ 2 joints | Hierarchy: `Hamster > A_Shoulder > B_Wrist > C_Club > GolfClub / Sledgehammer` + HUD chain | scene parenting |
| ≥ 5 components | hamster: body, 2 ears, 2 eyes, nose, 2 legs, 2 arms, hand, club (10+) | scene |
| A about one axis, B about another | HUD "A: about local Z", "B: about local Y"; select A_Shoulder in Play with the handle on **Local** | `AxisJoint.LateUpdate` |
| C periodic sin | HUD "C: … °" changes at address (±8°, 1.2 Hz) | `SineMotion.Update` |
| Keys change directions | **1** reverses A (HUD "dir −"), **2** reverses B | `AxisJoint.Update` → `Reverse()` |
| Extras (new) | **F** swing state machine, hand-integrated ball, **T** tool swap, **P** pause | `SwingAnimator`, `FlyingBall`, `ToolSwitcher`, `HierarchyDemoHud` |

### 1.2 The 3-minute demo script
1. **Play.** Point at the HUD chain and the Hierarchy. "Shoulder A, wrist B, club C, parented. The model has more than 10 parts."
2. **Watch the wiggle.** "C turns 8° × sin(2π · 1.2 · t) about its own Z: aiming before the shot."
3. **F.** "Slow backswing with SmoothStep, fast downswing with k². Impact is the frame A passes 0°. The ball flies, bounces, rolls and returns to the tee after 5 s."
4. **1, then F.** "Reversing A mirrors the swing, so it's a left-handed swing and the ball flies the other way."
5. **2, then F.** "Reversing B turns the club face the other way, so the ball curves the other way."
6. **T, then F.** "The tool is a child of C, so the swap needs no extra code, and the sledgehammer hits 1.6× harder."
7. **F, then P at the top of the backswing.** Pause, select `B_Wrist`, and show the local gizmo: "The club follows both joints and nobody computes its world position."

### 1.3 The one idea to explain (open `AxisJoint.cs`)
```csharp
transform.localRotation = _restRotation * Quaternion.AngleAxis(Angle * direction, axis);   // LateUpdate
```
- Each joint sets only its **local** rotation. Unity composes world = parent.world × local, so B inherits A, and C inherits A and B.
- `rest * delta` turns about the joint's **own** axis. `delta * rest` would turn about the parent's axis.
- `direction` = ±1: key 1/2 flips it, so the same angle goes the other way.
- `LateUpdate`, because `SwingAnimator.Update` sets `Angle` first in the same frame.
- `SwingAnimator` writes only **two numbers per frame** (`shoulder.Angle`, `wrist.Angle`). The phases are an enum plus a timer (`Enter` resets `_time`, enables C's wiggle only at Address).

### 1.4 The spec deviation: say it before the TA does
Spec: C moves **along B's local y-axis** (a slide). Ours **turns** (PO choice): B's y-axis runs along the arm, so the slide made the club pump up and down, which means nothing in golf. The handout version is in `SineMotion.cs`, commented out. **Flip it live (B-A2 ★, compiled OK):**
1. Stop Play. In `SineMotion.cs` uncomment the 2 fields `slideAxis`, `slideAmplitude` and the 2 SLIDE lines in `Update`, then comment out the 2 TURN lines.
2. Back in Unity: **C_Club → SineMotion → Slide Amplitude = 0.1** (the default 0.02 m is hard to see). Play.
3. Say: "`localPosition` is in the parent's frame, so (0, 1, 0) is B's y-axis wherever B is turned."
4. Expect a yellow **warning CS0414 `amplitude` never used** (harmless, the turn is commented out) and the HUD showing metres with a ° sign. Mention both.
5. Restore: `git restore Assets/_Project/Scripts/Core/Motion/SineMotion.cs`.

### 1.5 Numbers to quote (club, default values)
| What | Value | Where it comes from |
|---|---|---|
| Swing timing | backswing 1.2 s → downswing 0.2 s → hold 0.6 s → return 0.8 s | `SwingAnimator` fields |
| Swing angles | A: 0 → 120° → −110°; B: 0 → 60° → −30° | `backswingAngle`, `finishAngle`, `wristTurn` |
| Impact moment | 120 − 230·k² = 0 → k ≈ 0.72 → **≈ 0.14 s into the downswing** | `Lerp(120, −110, k²)` |
| C period | 1 / 1.2 Hz ≈ 0.83 s, ±8° | C_Club → SineMotion |
| Ball launch | 8 m/s across + 5 m/s up (sledgehammer 12.8 m/s across) | `LaunchBall` |
| Flight | apex 5²/(2·9.81) ≈ 1.3 m after ≈ 0.5 s; first bounce ≈ 1.0 s, ≈ 8 m away (sledgehammer ≈ 13 m) | projectile motion |
| Curve | 3 m/s² sideways → ≈ ½·3·1.0² ≈ 1.5 m drift before the first bounce | `curve` |
| Bounce | keeps 45 % vertical speed, below 0.5 m/s it rolls; horizontal × 0.8 per bounce; rolling friction 1.5/s | `FlyingBall` |

### 1.6 Live changes, fastest first
| TA says | Do | Type |
|---|---|---|
| "A about X" / "B about Z" | A_Shoulder / B_Wrist → AxisJoint → `Axis` | Inspector |
| "Reverse A with Q" | AxisJoint → `Reverse Key` | Inspector |
| "Faster downswing / bigger swing" | Hamster → SwingAnimator → `Downswing Time`, `Backswing Angle` | Inspector |
| "C with cos / bigger / faster" | C_Club → SineMotion → `Use Cosine`, `Amplitude`, `Frequency` | Inspector |
| "Ball further / higher / more curve" | SwingAnimator → `Launch Speed`, `Launch Height`, `Curve` | Inspector |
| "Reset after 3 s / bouncier" | GolfBall → FlyingBall → `Flight Seconds`, `Bounciness` | Inspector |
| "C along B's y-axis" | §1.4 (B-A2 ★) | code, compiled OK |
| "A key to reverse C" | sheet 6 B-A4: `Key reverseKey` + `_direction` in `SineMotion` (add `using UnityEngine.InputSystem;`), set `Digit3` on C_Club. Works at address only. | code, compiled OK |
| "Swing by itself" | sheet 6 B-A5: `autoSwing` bool in `SwingAnimator`'s Address branch | code, compiled OK |
| "Add an elbow joint" | sheet 6 B-A3: empty `D_Elbow` between A and B (re-parent B), AxisJoint axis Z, 2 fields + 2 lines in `SwingAnimator`; drag D into `Elbow` | code + Editor, compiled OK |

### 1.7 Tricky questions
- **"A and B on the same axis?"** Then they rotate in one plane and "different axis" fails. That's why A = Z and B = Y.
- **"Gimbal lock?"** No: each joint is one `AngleAxis` quaternion composed with the rest pose, with no Euler chain.
- **"Why no Animator / Rigidbody?"** The spec asks for the joint math, so every angle is set by code you can read. The ball uses its own Euler integration so each line can be explained (`v += a·dt; p += v·dt`).
- **"What does P do?"** `Time.timeScale = 0`, so `deltaTime` is 0 and everything that uses it freezes. Press P again before you leave the scene.
- **"What's reused in the game?"** Nothing: the game hamster uses Blender clips (#36). `AxisJoint`/`SineMotion` are generic and could drive rotating obstacles.

---

## 2. 4.A.3 Game portals

*Spec: control a character. ≥ 3 portals teleport it to other locations. ≥ 1 particle system at each portal, plus a particle burst around the character after teleporting.*

### 2.1 Requirement → proof → code
| Requirement | Show on screen | Code |
|---|---|---|
| Player-controlled character | WASD (camera-relative), Shift run, Space jump, right-drag orbit | `ThirdPersonWalker` (Core) |
| ≥ 3 portals | Hub: Pond Island, Hedge Maze, High Platform (locked) + 3 return portals = **6**; HUD "Teleports: n" | `Portal.OnTriggerEnter` |
| Particle system at each portal | looping **Swirl** on every open portal | `Portal.ApplyLook` (Play/Stop, colour) |
| Burst around the character after the teleport | **ArrivalParticles**: 40 particles at the hamster | `PortalTraveler.TravelRoutine` |
| Extras (new) | locked portal + red floor switch, fade to black, 1 s cooldown, HUD, commented scene switch | `PortalUnlockSwitch`, `ScreenFader`, `Portal.Unlock` |

### 2.2 The 3-minute demo script
1. **Play.** HUD: "Area: Hub, Teleports: 0, High Platform portal: LOCKED". "Walls are 2 m and the jump is 1.2 m, so portals are the only way out."
2. **Walk into the Pond Island portal.** "Fade out, move, burst around the hamster, fade in. The HUD updates through the `Teleported` event."
3. **Take the return portal.** "Each area has one. The 1 s cooldown stops me bouncing straight back."
4. **Walk to the grey High Platform portal.** Nothing happens: "Locked: grey, swirl stopped and cleared."
5. **Step on the red switch.** It turns green and the portal lights up: "The switch calls `Portal.Unlock()`, the same call the game's garden gate (#38) uses."
6. **Teleport to the High Platform.** "4 m up, unreachable on foot." Then visit the Hedge Maze.

### 2.3 The method (open `PortalTraveler.TravelRoutine`)
"The **Portal** decides who may travel and where to. The **traveler** decides how."
| Time | Step |
|---|---|
| 0.00 s | `Portal.OnTriggerEnter`: open + has a destination + `TryGetComponent(out PortalTraveler)` → `Travel` (ignored while traveling or in cooldown) → `StartCoroutine` |
| 0.00 → 0.25 s | `yield return fader.FadeTo(1f, 0.25f)`: CanvasGroup alpha to black (unscaled time) |
| 0.25 s | controller **off** → `SetPositionAndRotation(destination)` → `Physics.SyncTransforms()` → controller **on** |
| 0.25 s | move the world-space ArrivalParticles to the hamster + 0.4 m, `Emit(40)`; `TeleportCount++`; cooldown until now + 1 s; raise `Teleported` |
| 0.25 → 0.50 s | `FadeTo(0f, 0.25f)`, then `IsTraveling = false` |

- **Why switch the CharacterController off?** It keeps its own position, and the next `Move()` would overwrite a plain transform change.
- **Why `SyncTransforms`?** So physics sees the new position this frame, not at the next step.
- **Why does `OnTriggerEnter` fire?** One side needs a Rigidbody or CharacterController. The portal and switch also have a **kinematic Rigidbody** to make it reliable.
- **Swirl:** looping system, ring emitter, Velocity over Lifetime **Y** = rise, **Orbital Y** = spin. **Burst:** one shared world-space system, so old particles stay where they were born when it moves.
- **Coroutine ≠ thread:** it runs on the main thread, and Unity resumes it after `Update` each frame.

### 2.4 Live changes, fastest first
| TA says | Do | Type |
|---|---|---|
| "Portal 1 goes somewhere else" | Portal → `Destination` (drag another area's **Arrival**) or move the Arrival | Inspector |
| "Add a portal" | Cmd+D a portal, move it, set `Destination` (sheet 6 B-P1) | Editor |
| "Lock / unlock a portal" | Portal → `Locked` (before Play) | Inspector |
| "Other colour" | Portal → `Open Color` / `Locked Color` | Inspector |
| "Instant teleport / slower fade" | Hamster → PortalTraveler → clear `Fader` / `Fade Time` | Inspector |
| "Bigger burst / no cooldown" | PortalTraveler → `Arrival Particle Count` / `Cooldown` | Inspector |
| "Denser / faster swirl" | Portal prefab → Swirl → Emission rate, Velocity over Lifetime | Inspector |
| "Sound on arrival" ★ | sheet 6 B-P2: 2 fields + 2 lines in `PortalTraveler`, AudioSource on Hamster | code, compiled OK |
| "Random destination" | sheet 6 B-P3 (`UnityEngine.Random` explicitly: `Portal.cs` has `using System;`); read `Destination` **once** | code, compiled OK |
| "Press E to enter" | sheet 6 B-P4: `_inside` + `OnTriggerExit` + `Update` in `Portal` | code, compiled OK |
| "Unlock with 3 coins" | sheet 6 B-P5: new `PortalCoin.cs`, 3 copies of the switch with this script | code, compiled OK |
| "Keep facing after teleport" | sheet 6 B-P6: pass `transform.rotation` instead of the destination's | code, 1 line |
| "Load another scene" | sheet 6 B-P7: uncomment field + property (`Portal`), `using` + block (`PortalTraveler`), add the scene to Build Profiles | code, compiled OK |

Editing `Portal`/`PortalTraveler`/`SineMotion` (Core) is safe for the demo: no game code uses them (only the Magic setup menus), but `git restore` afterwards anyway.

### 2.5 Tricky questions
- **"Destination inside a wall?"** The controller would get stuck. Arrivals are placed by hand in open space; a runtime guard would be `Physics.CheckCapsule` before moving.
- **"Why not move with `transform.position` only?"** The CharacterController would snap the hamster back (§2.3).
- **"What happens if you walk into two portals at once?"** `Travel` returns early while `IsTraveling` or during the cooldown, so only one teleport runs.
- **"Why a coroutine and not `Update` with a timer?"** It's a fixed sequence (fade → move → fade), and the coroutine reads like the timeline above.
- **"What's reused in the game?"** `Portal` (locked + `Unlock()`), `PortalTraveler`, `ScreenFader` → the garden gate #38. The scene-switch lines show how it would load the next level.

---

## 3. "Which parts are new?" (always asked)
Neither exercise overlaps PA1 (sheet 4 §5). Only "trigger detection" is a technique PA1 also used.
- **4.A.1, all new:** `AxisJoint`, `SineMotion` (Core), the `SwingAnimator` state machine with easing and impact detection, `FlyingBall` integration with bounce/roll/curve, `ToolSwitcher`, HUD.
- **4.A.3, all new:** `Portal` with lock/unlock and events, the coroutine `PortalTraveler` with a CharacterController-safe move and cooldown, `ScreenFader`, the swirl and burst particles, `PortalUnlockSwitch`, the commented scene switch.
- **Shared, not counted as new for 4.A.3:** `ThirdPersonWalker`, `OrbitFollowCamera` (already shown in 4.C.4 on Nov 16). Say so.
- **AI:** "An assistant wrote a first readable version under my direction. I refined it and can explain and change every line. The prompts are in `docs/prompt-log/`." (Match what you actually did.)

## 4. If something breaks
| Symptom | Fix |
|---|---|
| Red error after a live edit | Cmd+Z or `git restore <file>`, wait for the recompile |
| 4.A.1 frozen | you pressed P: press P again |
| F does nothing | the ball is still flying (wait for "on the tee"), or the Game view isn't focused |
| Portal does nothing | it's locked, you're in the 1 s cooldown, or a live edit cleared `Destination` |
| Missing object | **Magic > Mini-Exercises > Henry 4.A.1 / 4.A.3: Set Up Scene** (creates only what's missing) |
| Unity freezes | play the backup recording, then explain from the code |
