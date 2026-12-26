# Form A (presentation and slides): DRAFT plan for paper review (#54)

> **Status:** draft, updated 2026-12-26 from `main` (`63133ea`; all three levels, Ending rescue, scoring and save/load merged). Print it, mark it up, and put decisions back in #54.
> The TAs fill in Form A itself. We hand it in on paper with the group ID, names and student IDs. This draft is our **plan to score full marks on it**: slide list, speakers, evidence to capture, and the live-demo script.
> Rubric: `docs/references/course/rubric-form-a-presentation.md`. Sibling drafts: `final-report-draft.md`, `form-b-draft.md`, `fsm-draft.md`.

**Header for the paper form**

| Field | Value |
|---|---|
| Group ID | **4** |
| Game title | **Hole in One for Her Heart** (main menu title, `GameUiBuilder.GameTitle`) ☐ confirm |
| Members | Henry 吳普軒 314553047 · Bahadir Emre Koksal 柯昊瀚 314540047 · Pongpat Weesommai 余蓬勃 310540028 |
| Slides | **Instructor's pptx template** (only the background may change) ☐ get from E3 |

---

## 1. Individual score (30%): rules every speaker must follow

| Item | Max | What we do | Check ☐ |
|---|---|---|---|
| Group coherence | 5 | The first speaker introduces **all three by name**. Each speaker **hands over to the next by name** ("Next, Bahadir will show the Windy Desert"). | ☐ |
| Non-verbal | 15 | No reading from notes; eye contact; gestures. Rehearse twice. | ☐ |
| Verbal (English +10%) | 15 | Present in **English**. | ☐ |
| Time control | 65 | Stay inside your time block (table below). | ☐ |
| **Penalty: ≤ 3 min per member** | **−50** | Each block is **≥ 4 min** so we're safe. Time each one at rehearsal. | ☐ |
| **Penalty: Q&A** | −20 | Each member must answer ≥ 1 question **about their own code**. Prepare the "explain in detail" files below. | ☐ |
| Bonus | +2 per item, ≤ +10 | | |

### Proposed speaker split (≈ 15 min total + live demo)

| Block | Speaker | Slides (`slides-draft.md`, template order) | Target time |
|---|---|---|---|
| A | **Henry** | 1–14: title to Level 1, incl. controls · 17 L1 particles · 22 animation · 23 architecture · 24, 25, 28 cat FSM + golf shot · 37–38 conclusion | ~6 min |
| B | **Bahadir** | 15 Level 2 · 18 L2 particles · 20–21 sounds · 26, 29 sand golem FSM + environment zones | ~4–5 min |
| C | **Pongpat** | 16 Level 3 · 19 L3 particles · 27, 30 ice golem FSM + crack shader · 31–35 GitHub, Scrum, contributions, milestones | ~5 min |

☐ PO: agree or reshuffle. Each member must also present their **own level** and **their own technique slide**.

---

## 2. Group score (70%): required slide items

Each missing item costs **−5**. Status: ✅ material exists · ⚠️ partial · ❌ missing.

| # | Required item | Max | Content we have / need | Owner | Status | ☐ |
|---|---|---|---|---|---|---|
| 1 | Title page + introduction | 5 | Title, group ID, 3 members with photos; one-sentence pitch: "a hamster golf adventure to rescue the princess from Sir Grumblepaws" | Henry | ⚠️ group ID | ☐ |
| 2 | Teaser demo video | 5 | **1–3 min**, gameplay highlights, SFX + BGM. Ready: 3:00, one video for the slides and for E3 (which asks for at least 3–5 min), see [how we recorded it](../how-we-recorded.md) | Henry | ✅ | ☐ |
| 3 | ≥ 4 representative images | 5 | Main menu, L1 garden + cat, L2 desert, L3 lake, Ending (princess) | all | ⚠️ all can be captured now | ☐ |
| 4 | Game story (≥ 80 words) | 5 | Use the short story from `final-report-draft.md` §2 | Henry | ✅ text | ☐ |
| 5 | Game design | 5 | Genre (3D golf adventure, single player), goal (finish each course before the cat wakes), **Hero's Journey** table (proposal §4), **controls** (mouse + keyboard table, report §4) | Henry | ✅ | ☐ |
| 6 | System architecture diagram (≥ 10 components) | 5 | Diagram from report §7 (≥ 15 components) | Henry | ✅ draft | ☐ |
| 7 | Game levels (10 pts): **per level** ~30 s video, design explanation, **≥ 2 images**, layout, **subgoal** | 10 | **L1**: subgoal = splash trap (bonus) → cup → garden portal. **L2**: subgoal = banner button (bonus, level up); wind on the flying ball, hot plate → key → gate, sand golem kicks resting balls, sandstorm as time runs out, cup ☐ Bahadir: confirm the subgoal and goal order. **L3**: subgoal = bank shot to the rescue switch (the ice golem turns away), two doglegs with snow traps, east lever to unlock the cup, cracks and slippery patches as time runs out, cup, exit to the Ending. | each owner | L1 ✅ · L2 ✅ · L3 has [four snapshots](final-report-draft.md#93-level-3-frozen-lake-pongpat) and the [layout](../images/lake-expanded-course-plan.svg). The level video is pending. | ☐ |
| 8 | Sound effects | 5 | **Play** the sounds and show the trigger event (clip or image). List in report §11. | each owner | ✅ all levels ready; clips to record | ☐ |
| 9 | Particle systems | 5 | **Video clips required** | each owner | L1 and L2 ready. L3 has five clips and a 16-second reel (#41) ☐ not in the repo: Pongpat shares the files. | ☐ |
| 10 | Technical session (10 pts): ≥ 3 techniques, **one explained with source code** | 10 | Chosen by the PO on 2026-12-26, one per member: **(1) Golf shot** (Henry, **with source code**: `ShotController.OnShoot`, `ShotMath.Velocity`): the power meter sets the speed, a random angle inside the club's cone sets the direction. **(2) Environment zones** (Bahadir, `SandWindZone`, `HotPlateZone`, `IEnvironmentTarget`): each effect is written once and works on any character. **(3) Crack shader** (Pongpat, `Fracture.shader`, `LakeCrackSpread.cs`): each crack grows along its length as time runs out. In the deck these are Techniques 2–4 (slides 28–30); Technique 1 is the FSMs (#11). ☐ Bahadir and Pongpat confirm | all | ⚠️ clips to record | ☐ |
| 11 | FSMs: show ≥ 3, explain the workflow, one in detail | 5 | One per member (the instructor asks for this): **cat** (Henry, in detail), **sand golem** (Bahadir), **ice golem** (Pongpat). Slides 25–27, Technique 1 of the technical section. Diagrams: `fsm-draft.md` | each owner | ✅ draft, ⚠️ clips to record | ☐ |
| 12 | Workload distribution (10 pts) | 10 | Work items per member + **LOC per member** (#82) + contribution % | Pongpat? ☐ | ✅ #82 numbers in report §16.2 (re-run before the talk) | ☐ |
| 13 | Milestones | 5 | Sprint timeline (report §17): proposal → Demo 1 (Nov 16) → Demo 2 (Dec 14) → final (Dec 28) | | ✅ draft | ☐ |
| 14 | Conclusion + acknowledgement + references | 5 | What we built, what we learned; thanks to instructor, TAs, asset authors (CREDITS.md); reference list (report §23) | | ✅ draft | ☐ |

### Group bonus and penalties (slide format)

| Rule | Points | Plan | ☐ |
|---|---|---|---|
| Inconsistent font types or sizes | −20 | One font family; title/body sizes fixed in the template master | ☐ |
| > 50% of slides without image/video | −20 | **Every** slide gets a picture, clip or diagram | ☐ |
| ≤ 5 slides without image/video | **+5** | Aim for 0–2 text-only slides | ☐ |
| Each missing required item | −5 each | Use the table above as the checklist | ☐ |

---

## 3. Live demo (Form A stage 2 + instruction: **finish every level**, show **every** particle, sound and Form B item)

God keys (#143, `Scripts/Game/Flow/GodKeys.cs`, Editor and development builds only):

| Key | Effect |
|---|---|
| F1 | Show / hide the god-keys helper line at the top left (#163) |
| F2 / F3 | Jump the danger timer to Warning / Critical (cat twitches / searches) |
| F5 | 1st press: hit the bonus target (L1 splash trap → level up). Next press: scripted hole in one, all goals met, portal opens |
| F6 | Time up. The cat wakes in L1 and L2. In L3 the ice breaks under the hamster before Retry appears. |
| F7 | Mark the level finished and load the Ending |

Draft script (narrate while playing; ~5 min):
1. Show the story intro and settings. Save from pause after a shot, return to the menu and use *Continue* to show the same positions, timer and stroke count (#44). ☐
2. **L1 Sunny Garden** (Henry): walk to the ball, aim + power, one real shot (sound + impact particles), F2/F3 to show the cat states, F5 for the trap splash + level up + unlocked club, F5 for the hole in one → portal. ☐
3. **L2 Windy Desert** (Bahadir): walk in explore mode and switch camera views (V), a lofted shot through the wind, hot-plate jump to the key → gate opens, hit the banner button, let the golem kick a resting ball, F2/F3 for the sandstorm, sink the cup (ball sinks, confetti, fanfare). ☐ Bahadir: check that F5 also works in L2
4. **L3 Frozen Lake** (Pongpat): show the snowfall and gusts, walk and slide on the ice, roll a shot to show the skid, let the ice golem kick a resting ball, bank shot to the rescue switch (chime, golem turns away), hit the east lever to open the cup, land one ball on snow (puff, ball stops), F2/F3 for the cracks, flying chips and slippery patches, F5 for the hole in one → exit. Use F6 on a second run to show the ice breaking under the hamster and the splash before Retry. ☐ Pongpat: rehearse; check F5 in L3
5. Ending: princess rescue (7.8 s; do **not** press Space or Esc, they skip it), then the scores per level and the total, then *Credits*. ☐
6. Show one time-up (F6) for the defeat animation and the retry dialog. ☐
7. Checklist pass: every Form B item ticked in `form-b-draft.md` must have been **seen** during the demo. ☐

## 4. Q&A and source check (Form A stages 3–4)

Each member prepares a 1-minute walkthrough of **their own** files, because the TAs open the source:

| Member | Files to know cold |
|---|---|
| Henry | `Golf/ShotController.cs`, `Golf/GolfBall.cs`, `Levels/Garden/CatAlertMachine.cs` + `GardenCat.cs`, `UI/HudView.cs`, `Session/GameSession` (XP + unlocks), `Flow/GodKeys.cs` |
| Bahadir | `Cameras/CameraRig.cs`, `Explore/PlayerModeController.cs`, `Core/Environment/*` (zones, `IEnvironmentTarget`, `DriftRespawner`), `Levels/Desert/DesertGolem.cs`, `DesertKey.cs`, `DesertDoor.cs`, `DesertSandstorm.cs`, `DesertHoleFinish.cs`, 4.B.1 `AStarPathfinder.cs` |
| Pongpat | `Danger/DangerManager.cs`, `Flow/LevelManager.cs`, `Scoring/*` (cup, strokes), save/load, `Levels/Lake/LakeIceGolem.cs`, `LakeRescuePuzzle.cs`, `LakeIceDanger.cs`, `LakeCrackSpread.cs`, `LakeBallSnow.cs`, `LakeBreakthrough.cs`, `EndingRescue.cs`, `Session/JsonSaveStore.cs`, `Session/LevelSnapshot.cs`, `Core/Movement/CharacterSurfaceMotion.cs` |

## 5. Open questions (mark on paper)

1. ✅ Group ID = 4. ☐ pptx template (E3).
2. ☐ Speaker split and order (§1).
3. ✅ Teaser: one 3:00 video by Henry (2026-12-26), long enough for E3 too. ⚠️ It does not count as speaking time: each member still needs more than 3 minutes.
4. ✅ Source code: the golf shot (Henry), PO 2026-12-26.
5. ✅ L2 merged and finishable. ✅ L3 merged (#176). ☐ Someone must finish L3 by hand, tee to Ending, before the rehearsal: Pongpat lists the full playthrough and the Windows check as pending. ✅ Five L3 particle effects captured (#41). ✅ Ending shows the level scores and run total (#43). Use the cup or F5 for a scored finish. F7 skips scoring for the unfinished hole.
