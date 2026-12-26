# How we recorded the trailer and slide clips

Nobody played or screen-recorded the game. **The game plays itself from a script, Unity Recorder films it, and ffmpeg cuts the result.** Henry did this with Claude Code on Dec 7 and Dec 26, 2026.

There are two trailers: the **Steam-style trailer** (1:49, for the slides) and the **walkthrough** (2:16, the backup). The first sections are about the walkthrough and the slide clips; the Steam-style trailer has [its own section](#the-steam-style-trailer).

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
4. **Checking.** Claude looked at sampled frames, black frames and sound levels. It can't hear, so a person still has to watch each video once with sound.

**Why it looks smooth:** the Recorder uses a constant frame rate, so game time waits for each frame to be saved. A slow computer takes longer but doesn't drop frames.

**If the TA asks:** the trailer uses the real levels and systems, but the shots are scripted to land on chosen spots. Some targets and danger states are also triggered by the script.

## The Steam-style trailer

The walkthrough shows everything in order, but slowly. This one is a montage cut to music. It keeps the story (princess taken → hamster learns → courses fight back → last putt → rescue) and shows what the rubric asks for on the way.

| Time | Story | What it shows |
|---|---|---|
| 0:00 | A shot, the angry cat, the title, the princess is taken | Game story |
| 0:18 | "Across three worlds" | The three levels |
| 0:31 | Explore | Pickup, walking, free camera |
| 0:35 | "With three very different clubs" | One club per level |
| 0:42 | "He will learn. He will grow." | 5 levels and 5 skills (3 clubs + 2 shot skills), HUD |
| 0:48 | "Every course has its secrets" | Button, hot plate, key, gate, snow, portal, lever |
| 0:59 | "And its guardians" | Both golems chase and kick; the ice golem turns away |
| 1:10 | "Beat the clock" | The danger timer: Normal → Warning → Critical |
| 1:19 | "Don't wake the cat" | The music drops, then the fastest cuts |
| 1:34 | Silence, the last putt, the rescue, the end card | Goal and ending |

How it was made:

1. **New footage.** The same autoplay again with the HUD off and the music muted, so the recording has only game sounds. Then short scripted shots: low close-ups of each club, the ball from behind, both golems from the front, the sleeping cat and a slow-motion putt.
2. **Music.** *Moderate Passion Tango* by Alena Smirnova, from our ending. A script (librosa) found the beats: one every 0.72 s. The licence (CC BY-NC 4.0) allows cutting it for this class, but **the credit on the end card must stay**. We could not use the L1 music, because its licence (CC BY-ND) forbids edited versions.
3. **Narration.** 14 short lines by an AI voice, "Old Mortlake" from the Phonon model, run locally with Ollama (0.40.9 or later, on a Mac with Apple silicon):

   ```bash
   ollama pull phonon
   ollama run phonon --voice "Old Mortlake" "By a very grumpy cat." > line.wav
   ```

4. **Editing.** One Python script (`build2.py`) holds the list of about 50 shots and starts almost every one on a beat. It makes the text in the game's font (Lilita One), lowers the music under the voice and calls ffmpeg to put it together. Mostly hard cuts; one white flash on the golem's kick and one moment of black before the last putt.
5. **Checking.** Claude looked at sampled frames. A speech recognizer (Whisper) checked that the words are understandable, and a second script measured where each line sits in the finished video. That caught a real mistake: the first export had lost 9 seconds of sound, so the voice no longer matched the picture. Henry watched the result and approved it.

**If the TA asks:** the pictures are our game and our story art. The narrator is an AI voice, and the end card says so.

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

### Dec 26: Steam-style trailer

> perfect. to enhance our trialer, how to make the one similar to steam store games?

> how about music, sound effect, narroration, transitions? I have Ollama, if you need generative models.

> 1. Tango
> 2. seems good.
> 3. issue ollama to download model first, then proceed.

> can you change the text "Play the demo today" to "Group 4" or remove? you can make the video longer and feature key points (from rubrics of what instructor is interested in)
>
> still keep the story/flow narrarative.
>
> try again.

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
- A Steam-style trailer, the tango, an AI voice through Ollama, and approving the narration lines
- Making it longer to cover the rubric while keeping the story, and "Group 4" on the end card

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
- For the Steam-style trailer: the first narration script, the choice of voice, the order of the shots, the text on screen and the cameras

## Where things are

- **In the repo:** the showcase scenes, their scripts (`Assets/_Project/Scripts/Game/Showcase/`), the tools that build the scenes (**Magic > Showcase**), and these logs in `docs/prompt-log/`:
  - `2026-12-07-02-slides-plan-and-showcase-scenes.md`
  - `2026-12-26-14-showcase-scenes.md`
  - `2026-12-26-15-slide-footage.md`
  - `2026-12-26-19-steam-style-trailer.md`
- **Only on Henry's Mac:** the finished videos, the full shot list, the automatic recording scripts (`RecRunner.cs`, `AutoplayRec.cs`), and the raw clips, narration and edit script of the Steam-style trailer. Ask Henry for them.
