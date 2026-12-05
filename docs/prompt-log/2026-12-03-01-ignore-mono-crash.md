# 2026-12-03 01 — Remove and ignore Mono crash dump

- **Who:** Henry + Claude Code (Opus 5.5)
- **Related:** follow-up to #147 (dump committed there)

## Prompt (verbatim)
> pull. what are the updates

> remove and ignore crash dump. also, i didn't see the changes in L1 and L3. why?

## What the AI did
- Pulled `main` (20440bb..b44b355); local untracked `.vscode/` files were identical to the newly tracked ones, so removed them to fast-forward.
- Removed `mono_crash.0.0.json` (7k-line Unity/Mono crash dump committed in #147) and added `mono_crash.*.json` to `.gitignore` next to `sysinfo.txt`.
- Explained the scene question: #152 only added `LevelGoals`/`ScoreKeeper` components to existing objects in `L1_Garden` (Inspector-only change); #147 shipped the Lake greybox Magic tool but not a saved `L3_Lake` scene, so the greybox appears only after running **Magic > Level > Lake: Place Temporary Layout**.

## Decisions / open questions
- Ask Pongpat whether to run the Lake layout tool and commit `L3_Lake`.
