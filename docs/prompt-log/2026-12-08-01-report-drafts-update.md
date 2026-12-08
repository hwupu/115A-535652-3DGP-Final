# 2026-12-08 01 — Report drafts follow main and Bahadir's L2 branch

- **Who:** Henry + Claude Opus 5.5 (Claude Code)
- **Related:** #83, #84, #79, #54; Bahadir's unmerged branch `feat/75-l2-desert-level` (`afe4b4c`), #166 (LevelManager)

## Prompt (verbatim)
> cleanup the branches on github. and close/move the tickest that are completed to done too.
>
> please update our report drafts, you may include the contributions from 4 unmerged branches into the drafts before hands.

## What the AI did
- GitHub cleanup: deleted 6 merged remote branches. Closed #11, #17, #65–#68 and #123 (merged PRs, board already Done). Set the board to Done for closed #79, #82–#84 and added #139, #141, #143 as Done. Kept Bahadir's 4 branches.
- Checked the 4 unmerged branches: `feat/19-…` and `feat/62-…` were squash-merged (#130, #138), so their content is already on `main`. `feat/45-…` is contained in `feat/75-l2-desert-level`. Only `feat/75` has new work.
- Read the L2 branch (prompt logs, scene, scripts, credits) and counted scene objects, particle systems, lights and audio per level. Re-ran `tools/loc-by-author.sh` on `main` (`6c0a52c`) and on the L2 branch.
- Updated `final-report-draft.md`, `form-b-draft.md`, `form-a-draft.md`, `fsm-draft.md` and `slides-draft.md`. Everything that exists only on the L2 branch is marked "(L2 branch)". Re-exported `docs/report/img/architecture-slide.{png,svg}` (L2 label: wind + golem).

## Decisions / open questions
- The L2 level text (report §9.2) was drafted by the AI from the scene and the code; Bahadir must rewrite or confirm it (goal order, subgoal).
- The L2 enemy is a sand golem, not the proposal's scarabs. The story, Hero's Journey and slides now say so; Bahadir checks.
- On the L2 branch, L2 has no running danger timer (`DangerManager` object without its script) and no L2-specific sounds.
- `LevelManager` (#166) is merged but not yet added to any scene; Level flow is not counted as a running FSM until it is.
- Added Hart, Nilsson and Raphael (1968) as the A* reference for Bahadir's 4.B.1; keep it only if he agrees.
