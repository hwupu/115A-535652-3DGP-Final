# 2026-12-26 15 — Recording the slide footage with Unity Recorder

- **Who:** Henry + Claude Opus 5.6 (Claude Code)
- **Related:** #54, #160, #190

## Prompt (verbatim)
> other agent is doing slide, and it need some image/video, can you read Logs/slide-clips/capture-prompt.md and check with what you did? try to fulfill. if is similar enough, then use your current version. let me know if any conflicts. can you use Unity Recorder to do the video for me?
>
> yes, you can merge

## What the AI did
- Merged #189 and #190.
- Recorded the clips and stills of the capture list into `Logs/slide-clips/new/` (git-ignored) with Unity Recorder 5.1.2. The package and the recording script were only in a temporary copy of the project, so `Packages/manifest.json` is unchanged.
- Cut the sound clips, the level clips and the trailer with ffmpeg.
- `SC_Autoplay`: the arena shot now lands close to the golem, wherever he patrols (in one take he never noticed the ball: 14 s of waiting); the L1 tutorial hints no longer show in the trailer.

## Checks
- `ShowcaseSceneTests` 5/5 after the change.

## Decisions / open questions
- The trailer is longer than the 120 s on the list; it stays under the 3 min of Form A. ☐ Henry decides.
