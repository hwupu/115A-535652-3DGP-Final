# Slides: DRAFT content plan (#54)

> **Status:** draft, 2026-12-07, approved by the PO as a starting point. Slide-by-slide content for the instructor's pptx template (only the background may change).
> Rules and speaker split: `form-a-draft.md`. Rubric: `docs/references/course/rubric-form-a-presentation.md`.
> Goal: **every slide has an image or video** (+5 bonus for at most 5 slides without; −20 if more than half have none). One font family, fixed sizes (−20 otherwise).
> **[PLACEHOLDER]** = L2 / L3 material, filled in by their owners.

## Story art we have (Gemini, `docs/art/`, slide crops in `docs/images/slide1-4.png`)

| File | Shows | Slide |
|---|---|---|
| `Gemini_Generated_Image_eiv34…` | Sir Grumblepaws (armour, paw emblem) carries the princess away from the castle | 5 |
| `Gemini_Generated_Image_cm5zj…` | The hamster inventor: goggles, club bag, glowing ball | 6 |
| `Gemini_Generated_Image_q97n0…` | Journey map: garden → desert → ice | 7 |
| `Gemini_Generated_Image_uv80j…` | Hero tees off, cat sleeps, clock ticks, caged princess | 8 |

⚠️ `q97n0` shows a sand golem and an ice golem; the proposal has **scarabs** (L2) and a **clockwork cat guardian** (L3). Keep it as mood art or regenerate it (prompt C). In `uv80j` the cat has no armour or scarf.

## Slides

**Block A: Henry (~5–6 min)**

| # | Slide | Visual | Content |
|---|---|---|---|
| 1 | Title | `docs/images/cover-no-title.jpeg` + `title.png` | Hole in One for Her Heart · Group 4 · course |
| 2 | Team | 3 member photos ❗ | Names, student IDs, level owned. Henry introduces everyone. |
| 3 | Teaser video | **[PLACEHOLDER]** 1–3 min | After L2/L3 are playable |
| 4 | Representative images | `l1-garden-tee`, `l1-garden-portal`, **[L2]**, **[L3]** | 2×2 grid with captions |
| 5 | Story 1: Ordinary World | **NEW A** + `eiv34` | Peaceful kingdom, spring tournament, princess taken |
| 6 | Story 2: The Hero | `cm5zj` | Young inventor, magical ball, home-made clubs, no violence |
| 7 | Story 3: The Journey | `q97n0` (or **NEW C**) | Garden → Desert → Frozen Lake |
| 8 | Story 4: The Challenge | `uv80j` | "Take too long and I wake up" → danger timer |
| 9 | Game design | `l1-garden-critical` + stage icons | Genre, goal, danger bar (Normal / Warning / Critical / Failed) |
| 10 | Hero's Journey | Story thumbnails on a circle + **NEW B**, **NEW D** | Stage → level mapping (report §3) |
| 11 | Controls | Keyboard / mouse diagram + HUD screenshot | Report §4 |
| 12 | Clubs and shot | Video from `SC_Shots` + club icons | Standard / sledgehammer / mysterious: range, accuracy, swing |
| 13 | System architecture | Diagram (≥ 10 components) | Report §7 |
| 14 | L1 Sunny Garden | ~30 s video + `l1-garden-tee` + `l1-garden-fail` + top-down layout | Design; subgoal: splash trap → cup → portal |

**Block B: Bahadir (~4–5 min)**

| # | Slide | Visual | Content |
|---|---|---|---|
| 15 | L2 Windy Desert | **[PLACEHOLDER video + 2 images + layout]** | Wind, scarabs, switch → gate → cup |
| 16 | Sound effects | Video from `SC_Sounds` + gameplay clips + table | Every sound with its trigger (`docs/audio/sound-list.md`) |
| 17 | Particle systems | Video from `SC_Particles` | Required as video |
| 18 | Technique: camera rig / explore mode | **[PLACEHOLDER]** | |

**Block C: Pongpat (~4–5 min)**

| # | Slide | Visual | Content |
|---|---|---|---|
| 19 | L3 Frozen Lake | **[PLACEHOLDER video + 2 images + layout]** | Ice, ricochets, guardian, final cup |
| 20 | Techniques overview (≥ 3) | One screenshot each | Shot model, danger timer, explore camera, ice physics |
| 21 | One technique with source code | Code snippet + GIF | ☐ pick one (e.g. `ShotController`) |
| 22 | FSMs (≥ 3) | 3 small diagrams | Cat, Danger, Player mode (`fsm-draft.md`) |
| 23 | FSM in detail | Cat FSM + clip of its states | |
| 24 | Workload | LOC chart + work items | LOC per member (#82) |
| 25 | Milestones | Timeline, one screenshot per sprint | Proposal → Demo 1 → Demo 2 → final |
| 26 | Conclusion + thanks + references | **NEW D** | |
| 27 | Thank you / Q&A | **NEW E** | |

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
- **C. The Journey, corrected guardians (slide 7, optional):** A panoramic storybook map that flows from left to right: a green flower garden golf course with a sleeping cat, then a windy golden desert with stone arches, swirling sand gusts and small cute beetle-like scarab guardians patrolling, then a frozen blue lake with ice shelves, snowy pines, a small tower and a brass clockwork cat robot guarding a switch. A tiny hamster with a golf bag walks the winding path, golf flags along the way.
- **D. Return with the Elixir (slide 26):** At the frozen lake at sunset, the princess runs out of the opened tower into the hamster hero's arms, while Sir Grumblepaws sits sheepishly holding a tiny golf club. Warm golden light on snow; a happy, reconciled mood.
- **E. Thank you / Q&A (slide 27):** The hamster hero and the princess bow together on a golf green with a flag, Sir Grumblepaws behind them giving a reluctant smile and holding a blank wooden sign. Confetti, celebratory mood, space at the top for a title.

New images: add rows to `docs/assets.md` and `CREDITS.md` before committing (the "Storyline art" row says 4 images).
