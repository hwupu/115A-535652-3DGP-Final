# Slides: DRAFT content plan (#54)

> **Status:** draft, 2026-12-07 (updated 2026-12-08: new story art, sound and particle lists; 2026-12-15: L2 merged in #171, L2 sounds and particles added; 2026-12-24: L3 merged in #176; 2026-12-26: ice golem #178, L3 sounds #179, and #180–#184: last L3 particles, second switch, twilight art, rescue, scoring; #186 save/load, #187 L3 footsteps and finish), approved by the PO as a starting point. **Reordered 2026-12-26 to follow the instructor's template**, with text for the slides still missing after progress report 3. Slide-by-slide content for the instructor's pptx template (only the background may change).
> Rules and speaker split: `form-a-draft.md`. Rubric: `docs/references/course/rubric-form-a-presentation.md`.
> Goal: **every slide has an image or video** (+5 bonus for at most 5 slides without; −20 if more than half have none). One font family, fixed sizes (−20 otherwise).
> **[PLACEHOLDER]** = material still to capture or build; all three levels and the Ending are ready to capture.

## Story art we have (Gemini, `docs/art/`, slide crops in `docs/images/slide1-4.png`)

| File | Shows | Slide |
|---|---|---|
| `Gemini_Generated_Image_eiv34…` | Sir Grumblepaws (armour, paw emblem) carries the princess away from the castle | 7 |
| `Gemini_Generated_Image_cm5zj…` | The hamster inventor: goggles, club bag, glowing ball | 8 |
| `Gemini_Generated_Image_q97n0…` | Journey map: garden → desert → ice | 9 |
| `Gemini_Generated_Image_uv80j…` | Hero tees off, cat sleeps, clock ticks, caged princess | 10 |
| `Gemini_Generated_Image_oq29lpoq29lpoq30` | Frozen lake at sunset: the princess runs out of the tower to the hero, the cat sulks with a tiny club (prompt D) | 37 |
| `Gemini_Generated_Image_wsmgwhwsmgwhwsmg` | Hero and princess on a green, the cat holds a blank sign, confetti (prompt E) | 38 |
| `Gemini_Generated_Image_oq29lpoq29lpoq29` | Snowy golf celebration: hero, princess, the cat and cheering hamsters | spare (e.g. 36) |

`q97n0` shows a sand golem and an ice golem. L2 now really has a **sand golem**, so the desert part fits; L3 now has an **ice golem** too (#178), so the picture matches the game and prompt C is no longer needed. In `uv80j` the cat has no armour or scarf.

## Slides, in the order of the instructor's template

"T" = slide number in `3DPG_presentation_GameName_template.pptx`. Status: 🆕 content still missing in our deck (PO list, 2026-12-26) · 🎬 image or video to capture · ✔️ assumed to be in the deck since progress report 3 (☐ check; the deck is not in the repo).

| # | T | Slide | Speaker ☐ | Visual | Status |
|---|---|---|---|---|---|
| 1 | 1 | Title + members + game logo | Henry | `docs/images/cover-no-title.jpeg` + `title.png` | ✔️ |
| 2 | 2 | Representative images (≥ 4) | Henry | `l1-garden-tee`, L2 screenshot, [L3 tee](img/lake-tee.jpg), Ending rescue | 🎬 L2, Ending |
| 3 | 3 | Demo movie (1–3 min) | Henry | Teaser (#160): `slide05_trailer-3min.mp4` (3:00), from Henry | ✅ |
| 4 | 4 | Content | Henry | Text (small key art in the corner) | ✔️ |
| 5 | 5 | Game design overview | Henry | Main menu screenshot | ✔️ |
| 6 | 6 | Game features | Henry | 3 short clips, one per level | ✔️ 🎬 refresh |
| 7–10 | 7 | Game story (4 slides) | Henry | Story art (table above) | ✔️ |
| 11 | 8 | Hero's Journey | Henry | Story thumbnails on a circle (report §3) | ✔️ |
| 12 | 9 | Game goal + danger timer with shared states | Henry | L1 / L2 / L3 side by side at Critical | 🎬 |
| **13** | 10 | **Game controls** | Henry | Keyboard + mouse picture, HUD screenshot | 🆕 🎬 |
| 14 | 11 | Level 1 Sunny Garden | Henry | ~30 s video, 2 images, layout | ✔️ |
| 15 | 11 | Level 2 Windy Desert | Bahadir | ~30 s video, 2 images, layout | 🎬 |
| 16 | 11 | Level 3 Frozen Lake | Pongpat | ~30 s video, [golem](img/lake-rescue.jpg), [gate](img/lake-finish.jpg), [layout](../images/lake-expanded-course-plan.svg) | 🎬 |
| **17–19** | 12 | **Particle systems** (one slide per level) | each owner | 18 clips from the updated `SC_Particles` | 🆕 🎬 |
| **20–21** | 13 | **Sound effects** (shared + L1, then L2 + L3) | Bahadir | Clips from the updated `SC_Sounds` | 🆕 🎬 |
| **22** | (13) | **Character animation** (not in the template; still part of Game Design) | Henry | Clips from `SC_Animations` | 🆕 🎬 |
| 23 | 14 | System architecture (≥ 15 components) | Henry | [`architecture-slide.png`](img/architecture-slide.png) | ✔️ use the newest export |
| 24 | 15 | Technical section: overview | Henry | 4 thumbnails, one per technique | 🆕 |
| **25–27** | 16 | **Technique 1: finite state machines**, one per member | each owner | Diagram + code + clip | 🆕 🎬 |
| **28** | 18 | **Technique 2: golf shot physics** | Henry | Code + clip from `SC_Shots` | 🆕 🎬 |
| **29** | 18 | **Technique 3: environment zones** | Bahadir | Code + L2 clip | 🆕 🎬 |
| **30** | 18 | **Technique 4: crack shader** | Pongpat | Code + L3 clip | 🆕 🎬 |
| 31 | 20 | GitHub progress | Pongpat | Insights → Contributors screenshot | 🎬 |
| 32 | 21 | Adoption of Scrum | Pongpat | Project board screenshot | 🎬 |
| **33–34** | 22, 23 | **Contributions**: items + LOC, then ratio + hours | Pongpat | LOC bar chart; one screenshot per member's level | 🆕 |
| 35 | 24 | Milestones & schedule | Pongpat | Timeline with a picture per demo | 🎬 |
| 36 | 25 | Online demo | all | Key art, god-key list small | ✔️ |
| **37** | 26 | **Conclusion** | Henry | Ending rescue clip (7.8 s) or `…oq29lpoq30` | 🆕 🎬 |
| **38** | 27 | **Acknowledgement** | Henry | `…wsmgwhwsmg` (hero, princess and the cat with a sign) | 🆕 |
| 39–40 | 27 | References: works cited, asset credits | (not presented) | Text only | copy from report §23 |

**Text-only slides:** 4, 39, 40 (at most 5 allowed for the +5 bonus). **T17 (path finding) and T19 (networking)** are only examples ("e.g.") in the template, so we leave them out: our path finding in the game is Unity's NavMesh, not our own, and the own A\* is in a mini-exercise.

**Speaking time:** each member must speak for more than 3 minutes. Template order means several handovers; name the next speaker each time.

---

## Text for the missing slides

Keep each slide to about this much text. "Say" lines are for the speaker, not for the slide.

### 13. Game control 🆕

| Walk | | Shoot | |
|---|---|---|---|
| **W A S D** | Walk | **Hold right mouse + drag** | Look / aim |
| **Left Shift** | Sprint | **Left click** | Stop the power meter = shoot |
| **Space** | Jump | **1 2 3** or **mouse wheel** | Change club |
| **V** | Change camera view | **Q** | Leave the shot, walk again |

Small line: **Esc** pause · **R** retry · **- / =** minimap zoom

- Visual: keyboard and mouse picture with the keys coloured (walk = one colour, shoot = another), next to a HUD screenshot with the power meter marked.
- Say: "You walk to the ball, and near the ball the controls switch to golf. There is one button for the shot: timing sets the power."

### 17–19. Particle systems 🆕 (must be video; all 18)

| Slide | Effects and trigger |
|---|---|
| 17 · Sunny Garden (Henry, 6) | Impact sparks (every shot) · Water splash (pond, splash trap) · Confetti (cup) · Cat "Zzz" (cat asleep) · Falling leaves (trees) · Fireflies (near the cat) |
| 18 · Windy Desert (Bahadir, 7) | Wind streaks · Dust drift (wind zones) · Embers · Heat smoke (hot plate) · Key shine · Key burst (key collected) · Button sparks (banner button hit) |
| 19 · Frozen Lake (Pongpat, 5) | Snowfall · Ice gusts (always) · Ball skid (fast ball on ice) · Snow impact (ball caught by snow) · Crack chips (cracks grow) |

- Visual: a grid of small looping clips with the name under each one.
- Say: don't read the list. Explain **one** per level, e.g. "the cracks throw chips exactly where the crack tip is".

### 20–21. Sound effects 🆕

| Slide | Sounds and trigger |
|---|---|
| 20 · Shared + Sunny Garden (Henry) | 3 swings (one per club) · bounce soft / hard · footsteps · goal · gate · seed · level up · time up · cat suspicious / awake · pond splash · menu clicks |
| 21 · Desert (Bahadir) + Lake (Pongpat) | **Desert:** storm wind · gate opening · golem "huh" · golem kick. **Lake:** ice fracture · snow catch · switch chime · golem back on patrol · steps on ice / snow · victory chime |

- Small line: music in the menu, each level and the Ending; volume sliders for music and effects.
- Visual: one video per slide in which the trigger is **visible** while the sound plays (rubric). Full list below.
- Say: play 4–5 sounds only; the rest stays on the slide.

### 22. Character animation 🆕

| Character | Clips | Driven by |
|---|---|---|
| Hamster (13) | idle, walk, aim, 3 swings, change club, celebrate, fail, flinch, victory, defeat, defeat loop | walking speed, club, level result |
| Princess (6) | idle, walk, scared, wave, cheer, victory | Ending rescue |
| Sir Grumblepaws (5) | asleep, twitching, suspicious, searching, awake | cat state machine |
| Sand golem, ice golem (3 each) | idle, walk, kick | golem state machines |

- Bullets: Hamsters and cat: AI-generated models (Tripo3D), rigged and animated by us in Blender · Golems: AI-generated models with Mixamo rig and clips · Unity Animator blends the clips.
- Visual: the three swings side by side, then the cat's five states in a row.
- Say: be open about what is AI-generated and what is our work.

### 24. Technical section: overview 🆕

1. **Finite state machines:** three characters, one per member
2. **Golf shot physics:** power meter + accuracy cone (Henry)
3. **Environment zones:** wind and hot plate (Bahadir)
4. **Crack shader:** ice that breaks as time runs out (Pongpat)

### 25–27. Technique 1: finite state machines 🆕 (one per member)

Each slide: diagram left (export from `fsm-draft.md`), code right, clip below.

**25 · Sir Grumblepaws, 5 states (Henry), explained in detail** · `CatAlertMachine.cs`
- Asleep → Twitching → Suspicious → Searching → Awake = level lost
- Follows the danger timer: Warning, Critical, time up
- Plain C# class without a scene, so it has its own tests

```csharp
case CatAlert.Warning:  Enter(wasCritical ? CatState.Suspicious : CatState.Twitching); break;
case CatAlert.Critical: Enter(CatState.Searching); break;
case CatAlert.TimeUp:   Enter(CatState.Awake);     break;
```
- Clip: F2, F3, F6 in L1.

**26 · Sand golem, 5 states (Bahadir)** · `DesertGolem.cs`
- Idle ↔ Patrol → Chase → Kick → Recover
- Notices only a **resting** ball within 8 m; gives up beyond 12 m, so it doesn't switch back and forth
- Kick costs no stroke and no time, then a 15 s cooldown

```csharp
case GolemState.Chase:
    if (!BallIsTarget(detectRadius * 1.5f))                Enter(GolemState.Patrol);
    else if (FlatDistance(ball.Position) <= kickRange)     Enter(GolemState.Kick);
    else                                                   _agent.SetDestination(ball.Position);
    break;
```
- Clip: the golem finds a resting ball and kicks it.

**27 · Ice golem, 7 states (Pongpat)** · `LakeIceGolem.cs`
- Same guard loop, plus **TurningAway → Distracted**: the player can outsmart it
- The rescue switch interrupts **any** state, even a kick
- When it has turned away, the second switch becomes active

```csharp
if (State == IceGolemState.TurningAway) {
    if (Face(transform.position - puzzle.transform.position)) {
        Enter(IceGolemState.Distracted);
        puzzle.GuardianTurned();
    }
}
```
- Clip: bank shot hits the switch, the golem turns its back.
- Say: "L2's golem is a hazard you avoid. L3's golem is a guard you have to trick." (Answers the "two golems" question.)

### 28. Technique 2: golf shot physics 🆕 (Henry) · `ShotController.cs`, `ShotMath.cs`

- Power: the moving meter picks a speed between the club's minimum and maximum
- Direction: a random angle inside the club's accuracy cone
- Each club is a data asset: speed range, cone, launch angle

```csharp
var spread    = Random.Range(-1f, 1f);                       // somewhere inside the cone
var yaw       = aimYaw + spread * coneDegrees * 0.5f;
var direction = Quaternion.Euler(-club.LaunchPitch, yaw, 0f) * Vector3.forward;
ball.Hit(direction * Mathf.Lerp(club.MinSpeed, club.MaxSpeed, power));
```
(Shortened from two files; show the real files at the source check.)
- Clip: the same aim with the standard club (10° cone, 4–16 m/s) and the sledgehammer (30° cone, 8–26 m/s).

### 29. Technique 3: environment zones 🆕 (Bahadir) · `Core/Environment/`

- A zone only knows the interface `IEnvironmentTarget`, not our hamster
- One small class per effect: wind, hot plate, ice
- Wind moves the ball only **in the air**

```csharp
public class HotPlateZone : EnvironmentZone {
    [SerializeField] float launchSpeed = 7.5f;              // about 2.9 m high
    protected override void ApplyEffect(IEnvironmentTarget player) {
        if (player.IsGrounded) player.Launch(launchSpeed);
    }
}
```
- Clip: wind pushes a high shot, then the hot plate launches the hamster to the key.

### 30. Technique 4: crack shader 🆕 (Pongpat) · `Fracture.shader`, `LakeCrackSpread.cs`

- Every crack has a start and end time; a side crack waits until its parent reaches it
- The danger timer gives the progress; the shader hides everything beyond the tip
- Also ours: meltwater and twilight sky shaders

```csharp
var amount = Mathf.InverseLerp(stroke.start, stroke.end, progress);   // C#: how far this crack is
_block.SetFloat(Reveal, amount);
```
```hlsl
float tip = _Reveal - i.uv.x;                                         // shader: distance to the tip
```
- Clip: F2, then F3 in L3, camera close to the ice.

**More techniques, only if we need them (all our own code):** ice walking (`CharacterSurfaceMotion.cs`, Pongpat) · danger-driven sandstorm (`DesertSandstorm.cs`, Bahadir) · resume a saved attempt (`LevelSnapshot.cs`, Pongpat) · camera rig with six views (`CameraRig.cs`, Bahadir). Four is enough: more slides mean less time for each.

### 33–34. Contributions 🆕

**33 · What each member built**

| | Henry | Bahadir | Pongpat |
|---|---|---|---|
| Level | L1 Sunny Garden | L2 Windy Desert | L3 Frozen Lake |
| Systems | Ball, shot, clubs, HUD, menus, leveling, session | Camera rig, explore mode, environment zones | Danger timer, level flow, scoring, save/load |
| Character | Cat FSM; hamster, princess, cat animation | Sand golem | Ice golem, rescue puzzle |
| Effects | 6 particles, shared + L1 sounds | 7 particles, 4 sounds | 5 particles, 7 sounds |
| Also | Tutorial, story, god keys | Sandstorm, key + gate puzzle | Ending rescue, credits, shaders |
| Scene building | L1 layout and art pass, main menu, Ending base | L2 layout and art pass | L3 layout and art pass, Ending rescue |
| Mini-exercises | 4 | 4 | 4 |
| **Lines of code** | **18,926** | **3,431** | **22,723** |

- Small line: C# code lines without blanks and comments, by git author, incl. Editor tools, tests and mini-exercises (`d3cd463`; ☐ recount before printing).
- Visual: bar chart of the lines, split into game / tools / tests, so the numbers are fair to compare.

**34 · Contribution ratio and work hours** (the template asks for both)

| | Henry | Bahadir | Pongpat | Total |
|---|---|---|---|---|
| Contribution (weighted average, ☐ team confirms) | **35 %** | **32 %** | **33 %** | 100 % |
| Work hours (own estimate) | ☐ | ☐ | ☐ | ☐ |

**How we got the ratio** (small table on the slide, or in the speaker notes):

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

- **Technical difficulty:** the 12 techniques on slides 25–30 (with their "More techniques" list) and under "Other techniques" in Form B, one point each. Henry: cat state machine, golf shot physics. Bahadir: sand golem state machine, environment zones, sandstorm, camera rig. Pongpat: ice golem state machine, crack shader, meltwater and twilight shaders, ice walking, resume a saved attempt. The danger timer with shared states belongs to the whole team (⅓ each).
- **Objects placed:** GameObjects plus prefab instances saved in the five game scenes, by git author of the line (`git blame`, `d3cd463`). By scene: L1 1,077 · L2 564 · L3 714 · Ending 95 · MainMenu 54. A prefab counts as one object, and objects placed by our Editor tools count too.
- **Weights:** technical difficulty and scene building count double because lines of code don't show them. This is our choice, not a measurement.
- **Slide preparation:** an estimate of planned work, not a count. Bahadir builds the remaining slides, edits the clips, and does the layout and fonts; Henry hands over his recorded videos and the content plan; Pongpat gives the L3 material. ☐ Correct the split to what each member really did before the slide is final (without this row: 38 / 26 / 36).
- **Work hours:** we kept no record, and a commit only shows when work was submitted, so hours are not part of the ratio. ☐ Each member gives their own estimate.
- ☐ **All three decide together** before the slide is final. If the team agrees on another split, call it "agreed by the team", not "measured".

### 37. Conclusion 🆕

- **What we made:** a complete 3D golf adventure: three levels, one danger timer, one rescue
- **What we learned:**
  - Agree on shared interfaces first, then work in parallel
  - Connect the levels earlier: ours came together late
  - Test with real players: L3 was too hard, so it got 36 more seconds
- ☐ Each member adds one personal sentence
- Visual: the Ending rescue clip, playing silently.

### 38. Acknowledgement 🆕

- Prof. Sai-Keung Wong and the TAs of 3D Game Programming
- Dennis Ku, for the agile course behind our Scrum process
- The authors of the free assets: Kenney, Kevin MacLeod, Sirkoto51 and others (full list on the next slides)
- AI tools: Claude Code, Codex and OpenAI Sound, Gemini, Tripo3D
- Visual: `Gemini_Generated_Image_wsmgwhwsmgwhwsmg.jpeg`. **Yes, use a picture here:** we already have it, and it saves one of the five text-only slides.

---

## To capture (done separately)

| Material | For slide | What to change first |
|---|---|---|
| `SC_Autoplay` | 3 | Ready. Plays the trailer by itself: main menu → L1 → L2 → L3 → Ending. |
| `SC_Particles` | 17–19 | Ready: all 18 effects, most eye-catching first. |
| `SC_Sounds` | 20–21 | Ready: all 40 sounds with what triggers them, most interesting first, music last. |
| `SC_Animations` | 22 | Ready: 30 clips of 5 characters. `Flinch` is not used by the game (its caption says so): leave it out. |
| `SC_Shots` | 28 | Ready (unchanged). |
| L1, L2, L3 with god keys | 12, 14–16, 25–27, 29, 30 | F2 / F3 / F6 for the danger states. |
| Ending | 2, 37 | Record without pressing Space or Esc (they skip the rescue). |
| GitHub | 31, 32 | Contributors chart, project board. |

## Full lists for slides 17–21: sounds and particles

Rubric: play each sound and show its trigger (clip or image); particles must be shown as video clips. Each member needs ≥ 4 sounds and ≥ 5 particles. L2 items are from Bahadir's merged level (#171, ☐ Bahadir: check the wording); L3 particles are from #176 and #41; L3 sounds are from #179.

**Sound Effects**
- Club swing: shot with the standard club
- Hammer swing: shot with the sledgehammer
- Magic tap: shot with the mysterious wand
- Soft bounce: ball lands on grass, sand or ice
- Hard bounce: ball hits a fence, rock or wall
- Out of bounds: ball leaves the course
- Footsteps: hamster walks to the ball (grass or sand)
- Goal chime: ball in the cup or bonus trap hit
- Gate open: all goals met, portal opens
- XP pickup: seed collected
- Level up: enough XP gained
- Time up: danger bar full
- Cat suspicious: cat starts looking around
- Cat wake: cat wakes up, level lost
- Pond splash: ball falls into the pond
- UI click / back / slider: menu buttons and volume
- Club select: switch club (1/2/3 or mouse wheel)
- Music: menu, Sunny Garden, Windy Desert, Frozen Lake, ending + fanfare
- Storm wind: blowing near the wind zones (Windy Desert)
- Gate opening: key collected, the arena gate sinks
- Golem "huh": the golem notices the resting ball
- Golem kick: the golem kicks the ball away
- Win fanfare: ball sinks into the desert cup
- **Frozen Lake** — Ice cracks as the first fissure spreads by the tee.
- **Frozen Lake** — Snow crunches when it stops the ball.
- **Frozen Lake** — Each switch chimes on its first accepted hit.
- **Frozen Lake** — The golem clicks back into patrol after eight seconds of distraction.
- **Frozen Lake** — Light taps on ice and soft crunches on snow as the hamster walks.
- **Frozen Lake** — A victory chime rings as the ball drops into the last cup.

Record these cues in L3. Keep the switch and golem in view for the switch chime and the patrol click. The notice and kick also play in L3 and count once under L2.

**Particle Systems**
- Impact sparks: every shot
- Water splash: ball in the pond or splash trap
- Confetti: ball in the cup
- Cat "Zzz": while the cat sleeps
- Falling leaves: under the trees
- Fireflies: glowing lights near the cat
- Wind streaks: inside the wind zones (Windy Desert)
- Dust drift: sand blowing through the wind zones
- Embers: hot plate (Windy Desert)
- Heat smoke: hot plate (Windy Desert)
- Key shine: glitter around the floating key
- Key burst: the hamster collects the key
- Button sparks: ball hits the banner's bonus button
- **Frozen Lake** — Snowfall drifts across the course.
- **Frozen Lake** — Low ice gusts sweep across the surface.
- **Frozen Lake** — The moving ball leaves twin skid marks on ice.
- **Frozen Lake** — Snow sprays up once as the ball stops.
- **Frozen Lake** — Blue and white chips break away as each fissure opens.

Use the 16-second `Frozen-Lake.mp4` capture from L3 as a backup for slide 19 (☐ not in the repo: Pongpat shares the file). The five shots start at 0, 3, 6, 9 and 12 seconds in the order above. Gusts and snow impact play at one-third speed and the skid at half speed. The footage uses close-up cameras and the saved level’s emitters.

## Recording scenes (Magic > Showcase, `Assets/_Project/Scenes/Showcase/`, not in the build)

| Scene | For slide | Keys (Play mode) |
|---|---|---|
| `SC_Shots` | 28 | **P** auto demo (every club), 1-3 + click manual shot, R ball to tee, F camera hamster/ball, right-drag orbit, **H** hide text |
| `SC_Autoplay` | 3 | Starts by itself. **0** from the menu, **1 / 2 / 3** from that level, **4** Ending, **U** HUD on/off, **H** hide text |
| `SC_Particles` | 17–19 | Left/Right effect, Space replay, **P** tour, **H** hide text |
| `SC_Sounds` | 20–21 | Up/Down, Space play, **P** play all, **H** hide text |
| `SC_Animations` | 22 | Left/Right clip, Space replay, **P** tour, **H** hide text |

Record with OBS (or the Unity Recorder) at 1920×1080 in the Game view. Hide the text (H) for clean takes, or keep it as captions.

`SC_Autoplay` plays the real level scenes, but the shots are scripted and the switches and the trap are triggered when the ball lands. The golem's kick is random, so takes differ a little: record two or three and keep the best. The L2 and L3 effects in `SC_Particles` are copies: build the scene again after changing them in the level.

## Gemini prompts for new illustrations

Attach `cm5zj` (hero) and `eiv34` (princess + cat) as reference images. Paste this **style suffix** after each prompt:

> Storybook cartoon illustration, hand-drawn ink outlines with soft watercolor shading, warm cheerful palette, light sky-blue background with a soft painted vignette edge, 4:3 landscape, no text, no letters, no logos. Characters: the hero is a chubby brown-and-white hamster with aviator goggles on his head, a leather tool belt with a wrench, and a backpack golf bag holding odd home-made clubs (one with a gear, one with a spring). The princess is a golden-orange hamster in a pink puffy dress with a small silver tiara. Sir Grumblepaws is a large, fluffy, grumpy grey-brown cat with yellow eyes, a steel chest plate with a paw emblem, a blue scarf and a striped tail.

- **A. Ordinary World (slide 7):** A sunny spring golf tournament on the palace lawn of a small hamster kingdom, a fairy-tale castle with red-roofed towers and flags in the background. Hamster spectators cheer from a wooden stand. The princess waves happily from the front row while the young hamster inventor proudly holds up his strange home-made club. Bunting, flowers, a golf flag on the green. Peaceful, joyful mood.
- **B. Crossing the Threshold (slide 11):** In a flower garden, the hamster inventor watches his glowing rainbow golf ball fly into a swirling magical portal framed by a mossy stone arch. Through the portal you can see golden sand dunes. Behind him, Sir Grumblepaws sleeps under a tree. Sense of wonder and a new adventure beginning.
- **C. The Journey, corrected guardians (slide 9, **no longer needed**: `q97n0` already shows the sand golem and the ice golem):** A panoramic storybook map that flows from left to right: a green flower garden golf course with a sleeping cat, then a windy golden desert with stone arches, swirling sand gusts and small cute beetle-like scarab guardians patrolling, then a frozen blue lake with ice shelves, snowy pines, a small tower and a brass clockwork cat robot guarding a switch. A tiny hamster with a golf bag walks the winding path, golf flags along the way.
- **D. Return with the Elixir (slide 37):** At the frozen lake at sunset, the princess runs out of the opened tower into the hamster hero's arms, while Sir Grumblepaws sits sheepishly holding a tiny golf club. Warm golden light on snow; a happy, reconciled mood.
- **E. Thank you / acknowledgement (slide 38):** The hamster hero and the princess bow together on a golf green with a flag, Sir Grumblepaws behind them giving a reluctant smile and holding a blank wooden sign. Confetti, celebratory mood, space at the top for a title.

New images: add rows to `docs/assets.md` and `CREDITS.md` before committing. Prompts D and E are done (2026-12-07, registered as "Story illustrations for slides"); A and B are still to generate.
