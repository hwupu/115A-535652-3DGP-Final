# How we recorded the trailer and slide clips

Nobody played or screen-recorded the game. **The game plays itself from a script, Unity Recorder films it, and ffmpeg cuts the result.** Henry did this with Claude Code on Dec 7 and Dec 26, 2026.

## How it worked

1. **Scenes that play themselves.** They are in `Assets/_Project/Scenes/Showcase/`:

   | Scene | What it plays |
   |---|---|
   | `SC_Autoplay` | The trailer: main menu → L1 → L2 → L3 → Ending, in the real level scenes |
   | `SC_Particles` | 18 particle effects |
   | `SC_Sounds` | 40 sounds, each with its trigger |
   | `SC_Animations` | 30 animation clips of 5 characters |
   | `SC_Shots` | Shots with every club |

   In `SC_Autoplay`, `AutoplayShowcase.cs` walks the hamster, takes the shots, triggers the danger states and moves the camera.
2. **Recording.** We used Unity Recorder 5.1.2 in a temporary copy of the project, so the package is not in our `manifest.json`. A small script opened Unity, pressed Play, and started and stopped the Recorder for each clip. Output: 1920×1080, 30 fps, MP4 for clips and PNG for stills.
3. **Editing.** ffmpeg trimmed and joined the clips and adjusted the volume. The level clips are cut from the trailer recording.
4. **Checking.** Claude looked at sampled frames, black frames and sound levels. It can't hear, so a person still has to listen.

**Why it looks smooth:** the Recorder uses a constant frame rate, so game time waits for each frame to be saved. A slow computer takes longer but doesn't drop frames.

**If the TA asks:** the trailer uses the real levels and systems, but the shots are scripted to land on chosen spots. Some targets and danger states are also triggered by the script.

## Try it yourself

1. In Package Manager, install `com.unity.recorder` by name. Don't commit the change to `Packages/`.
2. Open `Assets/_Project/Scenes/Showcase/SC_Autoplay`.
3. Go to **Window > General > Recorder > Recorder Window** and add a **Movie** recorder: Game View, 1920×1080, constant 30 fps, audio on.
4. Click **Start Recording**. It enters Play mode, and the trailer runs by itself for about 2:16.
5. Stop the recording when the ending is over.

Keys while it plays:

| Key | What it does |
|---|---|
| **0** | Restart from the main menu |
| **1 / 2 / 3** | Jump to that level |
| **4** | Jump to the ending |
| **U** | HUD on/off |
| **H** | Hide the text |

OBS also works: press Play and record the Game view. The golem's kick is random, so takes differ a little. Record two or three and keep the best.

## The prompts

These are verbatim; `[...]` marks a cut.

### Dec 7: scenes to record in

> i need seperate scene where i do to video recording to put on slides for presentation. I need to show shot animation with different clubs. another scene to display particle effects and othe sence for sound effects. [...]

> [...] update the sound effect showcase the character should be animated with club and ball while ball hit? and change to ball land, even, change characters like cat walk. even, change to portal when gate open?

### Dec 26: trailer and recording

> yes, update all the showcase scenes, but this time, sort the effects by most interesting/attracting to least. and add new showcase scene for auto gameplay, so that I can record the gamepaly video for trailer slide. [...]

> other agent is doing slide, and it need some image/video, can you read Logs/slide-clips/capture-prompt.md and check with what you did? try to fulfill. if is similar enough, then use your current version. let me know if any conflicts. can you use Unity Recorder to do the video for me? [...]

> i think we need to move the location of target in L1 b/c it is too close to cat wondering, and it collide with hamster and caused haster to shift upward. that caused us the need to re-take gameplay video. please fix this first.

> please join the clips for slide 12 and 13

> use ffmpeg

> perfect. to enhance our trialer, how to make the one similar to steam store games?

### The shot list

The prompts could stay short because the details were in `capture-prompt.md`, a shot list written by the agent making the slides. Two of its rows:

| File | Length | What it must show |
|---|---|---|
| `hot-plate.mp4` | 6-8 s | L2: the hamster walks onto the hot plate and is launched up to the key. Side view, whole jump visible. |
| `ice-cracks.mp4` | 10-12 s | L3, camera low and close to the ice: cracks spread at Warning (F2), then further at Critical (F3). The crack tips must be seen moving. |

Some of its rules:

- Start on the action, with no menu, loading or black frames.
- Keep the subject in the middle and large, because clips are shown at about a third of a slide.
- Don't change gameplay, levels or balance to get a shot.
- Watch each clip after recording, and redo it if the effect isn't clearly visible.
- If a clip can't be recorded, skip it, carry on, and say why at the end.

## Who decided what

**Henry**
- Separate recording scenes, with sounds acted out by the characters
- A trailer that plays itself
- Using Unity Recorder and ffmpeg
- Moving the L1 target and re-recording
- Keeping the videos out of the repo, because they are too large

**The slides agent's shot list**
- File names, clip lengths and what each clip must show
- 1080p, 30 fps, MP4
- When the HUD and captions are on or off
- Audio only for the trailer and the sound clips

**Claude Code**
- Playing the trailer in the real levels, with planned shots and cameras
- The "most interesting first" order of effects and sounds
- Installing Unity Recorder only in a temporary copy, to leave our packages alone
- A script that starts and stops each clip, instead of clicking
- Slowing three quick effects to 40% speed: impact sparks, water splash and snow impact
- Keeping the trailer longer than the list's 120 s (still under the 3-minute limit), and cutting two shots with a blocked camera from the first version

## Still in progress (as of Dec 26, 2026)

A shorter, Steam-style trailer of about 70 seconds is being made: hard cuts on the beat, the tango from our ending, our own game sounds and an AI narrator voice (Phonon, run locally with Ollama).

## Where things are

- **In the repo:** the showcase scenes, their scripts (`Assets/_Project/Scripts/Game/Showcase/`), the tools that build the scenes (**Magic > Showcase**), and these logs in `docs/prompt-log/`:
  - `2026-12-07-02-slides-plan-and-showcase-scenes.md`
  - `2026-12-26-14-showcase-scenes.md`
  - `2026-12-26-15-slide-footage.md`
- **Only on Henry's Mac:** the finished videos, the full shot list, and the automatic recording scripts (`RecRunner.cs`, `AutoplayRec.cs`). Ask Henry for them.
