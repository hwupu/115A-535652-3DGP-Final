# 2026-12-26 11 — Report drafts follow save/load and L3 balance

- **Who:** Henry + Claude Opus 5.6 (Claude Code)
- **Related:** #185, #186, #187; #44, #46, #83, #84, #79, #54

## Prompt (verbatim)
> update drafts

## What the AI did
- Pulled #186 and #187. Pongpat had already updated the save/load text and the 216 s timer; that text is kept.
- Recounted at `63133ea`: LOC (Henry 17,431, Pongpat 22,723, Bahadir 3,432), 302 tests in 67 files, 103 non-merge commits, 90 merged PRs, 97 issues (86 closed), 27 ADRs, 108 prompt logs.
- Added the three new L3 sounds (ice footsteps, snow footsteps, victory chime) to the report, Form B and the slides: Pongpat now has 7.
- Form B: Pongpat's Game + Core code is 3,116 lines, so +10 no longer depends on Editor tools or tests. Added proposed text for the "Other techniques" bonus; the row stays on hold for the PO.
- Unity was not opened and no tests were run.

## Decisions / open questions
- "Other techniques": decided, see the follow-up below.
- #186 changed Henry's and Bahadir's scripts (ball, shot, cat, camera, golem, door). It asked for their review before merging and was merged without one.

## Follow-up: "Other techniques" and technical slides
> i don't think "Magic Editor tools" is good claim, other options for "other techiquues"?

> ok, how about this: 1. golf shoting + danger timer + shared states 2. own shader / 1. golf shoting 2. bahadir's 3. pongpat's crack shader

> then, we remove golf shooting from other techniques, timeout and shared state is large enough. please update

- PO decision, Form B "Other techniques": (1) danger timer with shared states, (2) our own shaders. The Magic tools are not claimed.
- PO decision, technical slides: golf shot with source code (Henry; the AI proposed it as the code slide), environment zones (Bahadir), crack shader (Pongpat). FSMs stay on their own slides.
- To avoid counting twice, the cracks and twilight sky left L3's scene effects. The golf shot is claimed only as core item 13.
