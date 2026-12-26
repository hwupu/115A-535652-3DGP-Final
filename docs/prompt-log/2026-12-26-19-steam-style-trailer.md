# 2026-12-26 19 — Steam-style trailer, and how we made it

- **Who:** Henry + Claude Opus 5.6 (Claude Code)
- **Related:** #54, #160

## Prompt (verbatim)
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

> it is perfect. can you pull and update the how-we-recorded.md under docs?

## What the AI did
- Made a 1:49 trailer (1080p, 87 MB) outside the repo: about 50 shots cut to the ending tango, 14 lines of AI narration (Phonon with Ollama), game sounds, text cards. A first version was 1:09.
- Recorded the new shots in a temporary project copy. No game code, scene or package changed.
- `docs/how-we-recorded.md`: new section on this trailer, its prompts and who decided what; removed "Still in progress".

## Checks
- Every narration line was found at its planned time in the finished file, and the loudest peak is below 0 dB. Henry watched it and approved it.

## Decisions / open questions
- Not in the trailer: save/load, settings, pause menu. Show them in the live demo or on the slides.
- ☐ The project instruction asks for an uploaded video of at least 3-5 minutes; Form A asks for 1-3 minutes in the slides. This trailer only covers the slides.
