# 2026-12-26 20 — Three-minute trailer

- **Who:** Henry + Claude Opus 5.6 (Claude Code)
- **Related:** #54, #160, follows `2026-12-26-19-steam-style-trailer.md`

## Prompt (verbatim)
> we need to make trailer video three mins long. plan again

> does it include the shader effect shots? maybe you can mix different music when tension shifts? Can you animate the text? more camera movements?

> lets try it out

> 00:17, move title up to where it was in V2 because right now it is overlaping on hamster on background image. Don't shake the title.
> 00:31, L1, golf ball collide the pole/flag. move the pole.
> 00:54, golf ball collide with the cube, cube blocks the camera's view. maybe move the cube.
> 00:58, similar issue, but camera is from high angle, so barely see the ball trojatory.
> 01:00, hamster collide with coin. move coin, or pick up the coin.
> 01:50, cut away where hamster pass the portal, and appear on the platform above.
> 02:10, cat normal to critical (skip warning)
> 02:40, same issue as 00:54.
>
> attempt 2

> it seems good.

## What the AI did
- Made a 3:00 trailer (1080p, 132 MB) outside the repo: 64 shots, three music tracks, 20 narration lines, animated text, new moving-camera shots of all three levels and the three Lake shaders.
- Recorded in a temporary project copy. No game code, scene or package changed.
- Updated `docs/how-we-recorded.md` and the trailer rows in the Form A and slides drafts.

## Checks
- Every narration line was found at its planned time in the finished file, and the loudest peak is below 0 dB. Henry watched it and approved it.

## Decisions / open questions
- One 3:00 video for the slides and for E3. It does not count as anyone's speaking time.
- Coins are collected by the ball only: the hamster walks through them. Roll the ball over one in the live demo.
- ☐ In L1 the flag pole stands on the edge of the cup and has no collider, so the ball rolls through it. It was moved for the video only; fix it in the game?
