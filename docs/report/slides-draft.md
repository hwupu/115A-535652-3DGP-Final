# Slides: DRAFT content plan (#54)

> **Status:** draft, 2026-12-07 (updated 2026-12-08: new story art, sound and particle lists for slides 16–17; 2026-12-15: L2 merged in #171, L2 sounds and particles added; 2026-12-24: L3 merged in #176; 2026-12-26: ice golem #178, L3 sounds #179, and #180–#184: last L3 particles, second switch, twilight art, rescue, scoring; #186 save/load, #187 L3 footsteps and finish), approved by the PO as a starting point. Slide-by-slide content for the instructor's pptx template (only the background may change).
> Rules and speaker split: `form-a-draft.md`. Rubric: `docs/references/course/rubric-form-a-presentation.md`.
> Goal: **every slide has an image or video** (+5 bonus for at most 5 slides without; −20 if more than half have none). One font family, fixed sizes (−20 otherwise).
> **[PLACEHOLDER]** = material still to capture or build; all three levels and the Ending are ready to capture.

## Story art we have (Gemini, `docs/art/`, slide crops in `docs/images/slide1-4.png`)

| File | Shows | Slide |
|---|---|---|
| `Gemini_Generated_Image_eiv34…` | Sir Grumblepaws (armour, paw emblem) carries the princess away from the castle | 5 |
| `Gemini_Generated_Image_cm5zj…` | The hamster inventor: goggles, club bag, glowing ball | 6 |
| `Gemini_Generated_Image_q97n0…` | Journey map: garden → desert → ice | 7 |
| `Gemini_Generated_Image_uv80j…` | Hero tees off, cat sleeps, clock ticks, caged princess | 8 |
| `Gemini_Generated_Image_oq29lpoq29lpoq30` | Frozen lake at sunset: the princess runs out of the tower to the hero, the cat sulks with a tiny club (prompt D) | 26 |
| `Gemini_Generated_Image_wsmgwhwsmgwhwsmg` | Hero and princess on a green, the cat holds a blank sign, confetti (prompt E) | 27 |
| `Gemini_Generated_Image_oq29lpoq29lpoq29` | Snowy golf celebration: hero, princess, the cat and cheering hamsters | spare (e.g. 25 or 26) |

`q97n0` shows a sand golem and an ice golem. L2 now really has a **sand golem**, so the desert part fits; L3 now has an **ice golem** too (#178), so the picture matches the game and prompt C is no longer needed. In `uv80j` the cat has no armour or scarf.

## Slides

**Block A: Henry (~5–6 min)**

| # | Slide | Visual | Content |
|---|---|---|---|
| 1 | Title | `docs/images/cover-no-title.jpeg` + `title.png` | Hole in One for Her Heart · Group 4 · course |
| 2 | Team | 3 member photos ❗ | Names, student IDs, level owned. Henry introduces everyone. |
| 3 | Teaser video | **[PLACEHOLDER]** 1–3 min | All three levels are ready to record |
| 4 | Representative images | `l1-garden-tee`, `l1-garden-portal`, **[L2 screenshot to capture]**, [L3 tee](img/lake-tee.jpg) | 2×2 grid with captions |
| 5 | Story 1: Ordinary World | **NEW A** + `eiv34` | Peaceful kingdom, spring tournament, princess taken |
| 6 | Story 2: The Hero | `cm5zj` | Young inventor, magical ball, home-made clubs, no violence |
| 7 | Story 3: The Journey | `q97n0` (or **NEW C**) | Garden → Desert → Frozen Lake |
| 8 | Story 4: The Challenge | `uv80j` | "Take too long and I wake up" → danger timer |
| 9 | Game design | `l1-garden-critical` + stage icons | Genre, goal, danger bar (Normal / Warning / Critical / Failed) |
| 10 | Hero's Journey | Story thumbnails on a circle + **NEW B**, **NEW D** | Stage → level mapping (report §3) |
| 11 | Controls | Keyboard / mouse diagram + HUD screenshot | Report §4 |
| 12 | Clubs and shot | Video from `SC_Shots` + club icons | Standard / sledgehammer / mysterious: range, accuracy, swing |
| 12b | Technique 1, **with source code**: golf shot | Code snippet + the same shot with a narrow and a wide cone | `ShotController.OnShoot` → `ShotMath.Velocity`: meter = speed, random angle inside the cone = direction. Then the shot costs time on the danger timer |
| 13 | System architecture | Diagram (≥ 10 components) | Report §7 |
| 14 | L1 Sunny Garden | ~30 s video + `l1-garden-tee` + `l1-garden-fail` + top-down layout | Design; subgoal: splash trap → cup → portal |

**Block B: Bahadir (~4–5 min)**

| # | Slide | Visual | Content |
|---|---|---|---|
| 15 | L2 Windy Desert | **[PLACEHOLDER video + 2 images + layout]** (capture from the merged scene) | Wind on the flying ball, tumbleweeds, hot plate → key → gate, sand golem, banner bonus, sandstorm, cup |
| 16 | Sound effects | Video from `SC_Sounds` + gameplay clips + table | Every sound with its trigger: list below ("Slide 16") |
| 17 | Particle systems | Video from `SC_Particles` and the Frozen Lake reel | Required as video: list below ("Slide 17") |
| 18 | Technique 2: environment zones | **[PLACEHOLDER]** clip from L2: wind on the flying ball, hot plate launches the hamster | Zones only know `IEnvironmentTarget`, so each effect is written once and reused |

**Block C: Pongpat (~4–5 min)**

| # | Slide | Visual | Content |
|---|---|---|---|
| 19 | L3 Frozen Lake | **[PLACEHOLDER video]**, [tower and golem](img/lake-rescue.jpg), [east shimmer](img/lake-east.jpg), [open gate](img/lake-finish.jpg), [layout](../images/lake-expanded-course-plan.svg) | 391 active environment meshes. Twilight sky, fog, shadows and bloom. Bank shot past the ice golem → rescue switch (golem turns away) → two doglegs with snow traps → east switch → cup → Ending; ice walking, spreading cracks, slippery patches, time-out plunge. Layout: `docs/images/lake-expanded-course-plan.svg` |
| 20 | Technique 3: crack shader | **[PLACEHOLDER]** clip from L3: F2, then F3 | `LakeCrackSpread` gives each crack a start and end time, side cracks wait for their parent; `Fracture.shader` reveals each one along its length. Mention our meltwater and twilight sky shaders |
| 21 | Danger timer with shared states | L1 / L2 / L3 side by side at Critical | One time budget; all three levels react to the same four states: cat, sandstorm, ice. Needed because Form B claims it |
| 22 | FSMs (≥ 3) | 3 small diagrams | Cat, Danger, Golem or Player mode (`fsm-draft.md`) |
| 23 | FSM in detail | Cat FSM + clip of its states | |
| 24 | Workload | LOC chart + work items | LOC per member (#82) |
| 25 | Milestones | Timeline, one screenshot per sprint | Proposal → Demo 1 → Demo 2 → final |
| 26 | Conclusion + thanks + references | `oq29lpoq29lpoq30` (prompt D) | References: report §23 (Works Cited + Asset Credits) |
| 27 | Thank you / Q&A | `wsmgwhwsmgwhwsmg` (prompt E) | |

## Slide 16 and 17 lists: sounds and particles (copy to the slides)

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

Use the 16-second `Frozen-Lake.mp4` capture from L3 for slide 17 (☐ not in the repo: Pongpat shares the file). The five shots start at 0, 3, 6, 9 and 12 seconds in the order above. Gusts and snow impact play at one-third speed and the skid at half speed. The footage uses close-up cameras and the saved level’s emitters.

## Recording scenes (Magic > Showcase, `Assets/_Project/Scenes/Showcase/`, not in the build)

| Scene | For slide | Keys (Play mode) |
|---|---|---|
| `SC_Shots` | 12 | **P** auto demo (every club), 1-3 + click manual shot, R ball to tee, F camera hamster/ball, right-drag orbit, **H** hide text |
| `SC_Particles` | 17 | Left/Right effect, Space replay, **P** tour, **H** hide text |
| `SC_Sounds` | 16 | Up/Down, Space play, **P** play all, **H** hide text |

Record with OBS (or the Unity Recorder) at 1920×1080 in the Game view. Hide the text (H) for clean takes, or keep it as captions.

## Gemini prompts for new illustrations

Attach `cm5zj` (hero) and `eiv34` (princess + cat) as reference images. Paste this **style suffix** after each prompt:

> Storybook cartoon illustration, hand-drawn ink outlines with soft watercolor shading, warm cheerful palette, light sky-blue background with a soft painted vignette edge, 4:3 landscape, no text, no letters, no logos. Characters: the hero is a chubby brown-and-white hamster with aviator goggles on his head, a leather tool belt with a wrench, and a backpack golf bag holding odd home-made clubs (one with a gear, one with a spring). The princess is a golden-orange hamster in a pink puffy dress with a small silver tiara. Sir Grumblepaws is a large, fluffy, grumpy grey-brown cat with yellow eyes, a steel chest plate with a paw emblem, a blue scarf and a striped tail.

- **A. Ordinary World (slide 5):** A sunny spring golf tournament on the palace lawn of a small hamster kingdom, a fairy-tale castle with red-roofed towers and flags in the background. Hamster spectators cheer from a wooden stand. The princess waves happily from the front row while the young hamster inventor proudly holds up his strange home-made club. Bunting, flowers, a golf flag on the green. Peaceful, joyful mood.
- **B. Crossing the Threshold (slide 10):** In a flower garden, the hamster inventor watches his glowing rainbow golf ball fly into a swirling magical portal framed by a mossy stone arch. Through the portal you can see golden sand dunes. Behind him, Sir Grumblepaws sleeps under a tree. Sense of wonder and a new adventure beginning.
- **C. The Journey, corrected guardians (slide 7, **no longer needed**: `q97n0` already shows the sand golem and the ice golem):** A panoramic storybook map that flows from left to right: a green flower garden golf course with a sleeping cat, then a windy golden desert with stone arches, swirling sand gusts and small cute beetle-like scarab guardians patrolling, then a frozen blue lake with ice shelves, snowy pines, a small tower and a brass clockwork cat robot guarding a switch. A tiny hamster with a golf bag walks the winding path, golf flags along the way.
- **D. Return with the Elixir (slide 26):** At the frozen lake at sunset, the princess runs out of the opened tower into the hamster hero's arms, while Sir Grumblepaws sits sheepishly holding a tiny golf club. Warm golden light on snow; a happy, reconciled mood.
- **E. Thank you / Q&A (slide 27):** The hamster hero and the princess bow together on a golf green with a flag, Sir Grumblepaws behind them giving a reluctant smile and holding a blank wooden sign. Confetti, celebratory mood, space at the top for a title.

New images: add rows to `docs/assets.md` and `CREDITS.md` before committing. Prompts D and E are done (2026-12-07, registered as "Story illustrations for slides"); A and B are still to generate.
