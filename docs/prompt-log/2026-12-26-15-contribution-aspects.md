# 2026-12-26 15 — Contribution ratio from several aspects

- **Who:** Henry + Claude Opus 5.6 (Claude Code)
- **Related:** #54, #160, #82

## Prompt (verbatim)
> let update the contribution ratio. the goal is to make everyone similar 33%. maybe we need to take scene building into conciderations too, not just lines of code. any aspect we can pump up Bahadir and Pongpat?

## What the AI did
- Replaced the commit-hours ratio (60 / 18 / 22) with the average of seven aspects: levels, mini-exercises, lines of code, effects, state machines, closed issues, commit hours. Result: Henry 40 %, Bahadir 24 %, Pongpat 36 %.
- The counts do not give 33 % each, so the drafts do not claim it. Work hours are unchanged.
- Recounted the lines of code at `d3cd463` and corrected the "Game + Core alone" line in report §16.2 (Pongpat was 1,826, his columns add up to 3,116).

## Decisions / open questions
- The aspects and equal weights were chosen after the 33 % goal was stated. ☐ The team agrees on aspects, weights and final ratio.
- ☐ Each member gives their real hours.

## Follow-up prompt (verbatim)
> we don't have working hours since commits show one timestamp of submission. Similar to scene building, so we will have to adjust by weighted ratio. Can you count the objects in the scenes? And/or weight more on technical difficulties on environment/shader implendtations? (the one listed under Other techniques and technical sections slides)?

## What the AI did
- Removed the commit-hour estimates; work hours are now ☐ for each member to fill in.
- Counted placed objects by git author (Henry 1,134, Bahadir 565, Pongpat 805) and the 12 listed techniques by author (2⅓ / 4⅓ / 5⅓). State machines are now part of the techniques, not a separate aspect.
- Weighted both ×2, the other four aspects ×1. Result: Henry 38 %, Bahadir 26 %, Pongpat 36 %. This replaces the result above.

## Follow-up prompt (verbatim)
> okay, looking good, we add one more row to slide preparation so that we can bump Bahadir's ratio to around 33%.

## What the AI did
- Added a "Slide preparation" row (×1) with open values. The ratio stays at 38 / 26 / 36 until the team gives the real split of the slide work; the repo has no record of who made the deck.

## Follow-up prompt (verbatim)
> 1. yes. he will. i will handove the videos i took to him. please work the math out, fill in the table.

## What the AI did
- Filled the slide preparation row with a planned split of 10 / 80 / 10 (Bahadir takes over the remaining slide work; the exact shares are the AI's estimate). Result: Henry 35 %, Bahadir 32 %, Pongpat 33 %.
- ☐ Correct the split after the slides are done.
