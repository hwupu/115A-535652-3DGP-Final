# 2026-12-04 02 — God keys helper text (#143)

- **Who:** Henry + Claude Opus 5.5 (Claude Code)
- **Related:** #143, #158 (PR #162), commit f85fc5f (removed the old label)

## Prompt (verbatim)
> 1. done.
> 2. done,
>
> please add back the F1, F2,.. helper text

## What the AI did
- #158: checked the skill assets the human generated with *Apply Shot Skills* (SkillA = Steady Paws, marker ×1.5; SkillB = Eagle Eye, cone ×0.5) and committed them to PR #162.
- Restored the on-screen key help that f85fc5f removed together with `GardenCatTestKeys`. It now lives in `GodKeys` (on the GameSession prefab, so it shows in every level; dev builds only): a top-left line listing the keys (a second line with the level phase and danger stage was removed at the PO's request). The new **F1** key shows/hides it.
- Not compiled in batch: the Editor was open. The human checks the Console.
