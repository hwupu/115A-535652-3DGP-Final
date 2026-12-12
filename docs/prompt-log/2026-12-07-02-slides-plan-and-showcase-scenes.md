# 2026-12-07 02 — Slide plan and recording (showcase) scenes (#54)

- **Who:** Henry + Claude Opus 5.5 (Claude Code)
- **Related:** #54 (presentation), `docs/report/form-a-draft.md`, `docs/report/slides-draft.md`

## Prompts (verbatim)
> i need seperate scene where i do to video recording to put on slides for presentation. I need to show shot animation with different clubs. another scene to display particle effects and othe sence for sound effects. can you recall the template slides provided by instructor? what are the slide contents?

> in addition, I have gemini to generate some illustration that we can use for game story slides, such as Gemini_Generated_Image_cm5zjccm5zjccm5z.jpeg under assets. I think I have committed four of there last time. Can you plan for the contents of slides? and if you need me to generate illustrations, please provide me with prompt. for image/video of L2 and L3, just leave placeholder.

> it is good. lets build the seperate scens that i can do recordings.

## What the AI did
- The instructor's .pptx template is not in the repo; listed the required slide items from Form A (`docs/references/course/rubric-form-a-presentation.md`).
- Looked at the 4 storyline images in `docs/art/` and wrote a slide-by-slide plan with Gemini prompts for 5 new illustrations, saved as `docs/report/slides-draft.md`. Flagged two mismatches: the journey image shows golems (the proposal has scarabs and a clockwork cat guardian), and the sleeping cat in `uv80j…` has no armour or scarf.
- Three recording scenes, built by Magic tools under **Magic > Showcase** (`Scenes/Showcase/`, **not** in Build Settings):
  - `SC_Shots` (*Build Shot + Clubs Scene*): range with distance flags, real `ShotController` (all 3 clubs), aim cone, power meter, club cards, golfer avatar, impact sparks, L1 sounds. `ShotShowcase`: **P** auto demo (every club in turn, scripted flight to its typical distance, ball back to the tee), manual shots, R / F / H.
  - `SC_Particles` (*Build Particle Effects Scene*): one station per `Prefabs/FX` effect with its prop (hamster + ball, pond, cup, cat, tree, bushes). `ParticleShowcase`: Left/Right, Space replay, **P** tour, caption with the trigger event.
  - `SC_Sounds` (*Build Sound Effects Scene*): every SoundSet event (shared + per level + extras), GUI sounds, music tracks, each with its trigger event and a level meter. `SoundShowcase`: Up/Down, Space, **P** play all.
  - Captions are drawn with `OnGUI` (`ShowcaseOverlay`); **H** hides them for clean footage.
- Defaults chosen for the 4 open questions (the PO answered "it is good"): scenes in `Scenes/Showcase/`, out of the build; number keys + an auto-demo key; shared + L1 effects (L2/L3 owners add rows in the Inspector, no edits to their code); one key per effect plus a timed auto mode.
- Small editor changes: `AddSoundsMenu` (sound picks, `Clips`, `SetPath`, `EnsureSet` now internal), `AddMusicMenu.Tracks()`, `LevelUiMenu.SelectSoundPath` internal. No change to game behaviour or to the mini-exercises.
- Not compiled in batch: the Editor was open. The human checks the Console.

## Open questions
- Regenerate the journey illustration with scarabs and the clockwork guardian (prompt C in the slide draft)?
- L2 / L3 owners: add your particles and sounds to the showcase scenes when they exist.

## Follow-up: animated sound scene

> push

- Pushed the branch and opened PR #164 (code only; the scenes come after they are built in Unity).

> please pull, then update the sound effect showcase the character should be animated with club and ball while ball hit? and change to ball land, even, change characters like cat walk. even, change to portal when gate open?

- Nothing new to pull. Checked the built `SC_Shots` and `SC_Particles` scenes. The log showed one run started in Play mode (`InvalidOperationException`), so `ShowcaseScenes.Open` now stops with a message during Play mode.
- `SC_Sounds` now acts out every sound's event on a small garden set (`SoundStage` runtime, `SoundStageBuilder` editor). The sound plays at the moment the event happens: the hamster swings the right tool (sound and sparks at impact, ball flies), the ball lands, hits a wall, flies out of bounds, splashes into the pond, drops into the cup (confetti), passes through an XP seed; the hamster walks (footstep sounds), celebrates (level up) and gets scared while the cat wakes (time up); the cat twitches, then turns suspicious, or wakes; the gate's bars go and the portal surface opens with a pulsing glow. The camera glides to each event, and everything resets before the next sound. GUI sounds and music play without an action. Each list row has an `Action` field, so L2/L3 owners can pick one for their sounds.
- The cat has no walk clip (its states are Asleep, Twitching, Suspicious, Searching and Awake), so the cat sounds use its state changes and the hamster does the walking.
- The first-version `SC_Sounds` (not committed) blocked the rebuild ("no change.. overwritten by uinty?"). The tool now offers to replace its SoundShowcase and Stage objects after a confirm dialog.

> perfect. merge. and merge the architecture-slide-diagram too

- Committed the three built scenes, merged PR #164, opened and merged a PR for `docs/architecture-slide-diagram`. Renumbered this log to 02 (that branch already uses 2026-12-07-01).
