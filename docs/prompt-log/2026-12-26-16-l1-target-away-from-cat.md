# 2026-12-26 16 — L1: the splash trap away from the searching cat, no more lifted hamster

- **Who:** Henry + Claude Opus 5.6 (Claude Code)
- **Related:** #31, #160

## Prompt (verbatim)
> i think we need to move the location of target in L1 b/c it is too close to cat wondering, and it collide with hamster and caused haster to shift upward. that caused us the need to re-take gameplay video. please fix this first.

## Causes
1. The cat's search was centred on the splash trap itself, so it walked right where the ball lies after a shot at the trap. Moving only the trap would have moved the search along with it.
2. `GolferAvatar` finds the ground with a ray from 2 m above the stance. The ray hit the top of the cat, and the hamster was put on it.

## What the AI did
- *Magic > Level > Garden: Move Splash Trap Away From the Cat* (new, run once on `L1_Garden`): the trap moved along the pond from (1.1, 1.2, 6) to (1.1, 1.2, 16.5). The cat searches the same area as before, now around its own `Gameplay/Hazards/CatSearchCentre`. Place Splash Trap and Set Up Cat Search use the same positions.
- `GolferAvatar`: characters (NavMeshAgent) and ball targets no longer count as ground.
- Tests: a stance inside a character and a target stays on the ground; the L1 target is clear of the search area; the L1 campaign shots were adapted.
- Docs: architecture and report drafts say where the cat searches.

## Checks
- EditMode 184/184. PlayMode 202/203, including the showcase scenes; the failure is the known order-dependent `CriticalLastMissFailsOnlyAfterRest("L2_Desert")` (see log 14).
- Scene diff: only the trap, its splash point, the new marker and the cat's reference to it. Pictures of the new spot were reviewed.

## Decisions / open questions
- The trap is about 8 m further from the tee. The campaign test now needs 3 shots to hit it (was 2), which is one stroke (300 points) more for the optional bonus. ☐ Henry checks that this feels right.
