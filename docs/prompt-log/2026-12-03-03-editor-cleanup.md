# 2026-12-03 03 — Editor tools cleanup

- **Who:** Henry + Claude Code (Opus 5.5)
- **Related:** #7, #143, #74

## Prompt (verbatim)
> one last thing before we move on, do you think if possible to cleanup the editor scripts? i'm not sure if any are relevant, or can be merged?

> yes to all

## What the AI did
- Reviewed the 82 files in `Editor/Magic` (authors, references, docs). Merging isn't worth it: ADR-0011 keeps one Magic tool per file. Only Henry's own one-offs and TEMP leftovers were removed; Pongpat's and Bahadir's tools were left alone.
- Removed the TEMP(#7) cat test keys: `GardenCatTestKeys` (F1-F4 and the debug label at the top of the screen) is deleted, *Garden: Set Up Cat* no longer adds it, and *Garden: Turn On Timer* removes `Systems/CatTestKeys_TEMP` from L1. Instead, GodKeys **F2** / **F3** jump the real danger timer to Warning / Critical (`GodKeys.SkipTo`, using DangerManager's internal `Tick`; DangerManager is unchanged).
- The S-shaped fairway is now *Build Kenney Level*'s default bend markers; the one-off *Garden: S-Shaped Fairway* is deleted.
- Deleted *Game: Open Input Test Scene* and its `GolfInputDebugOverlay` (nothing else uses them; the Shot test area covers input), and *Setup: Create Project Folders* (one-time setup, done).
- Kept: *Place Temporary Layout* (L1's gameplay objects for a rebuild), the Ball / Shot / UI test areas, the shared helpers, *Update Club Panel* (L2/L3 HUDs may still need it).

## Decisions / open questions
- #7 can close: L1 runs the real timer and the TEMP keys are gone.

## Part 2: F5 aims at the moved trap

### Prompt (verbatim)
> i moved the target position, update the F5 script. 150s is fine. cat only get partway is fine

### What the AI did
- F5's bonus shot now aims at the target's hit box (its first solid collider's bounds centre) instead of the object's position, so it follows the trap wherever it (or its parts) was moved. PO: the 150 s budget and the cat's partial path to the trap are accepted as they are.

## Part 3: trap reset and the last two snapshots

### Prompts (verbatim)
> which editor script to reset my edits of splashtrap?

> i have added the other 2 screenshots. please check. merge push, close

### What the AI did
- Reset: reload the unsaved scene, or delete the trap and rerun *Place Splash Trap*, *Kenney Course Objects*, *Set Up Cat Search* (the PO re-placed it; checked: Kenney button on, cat search centre on the new trap).
- Checked and committed `docs/images/l1-garden-portal.png` (open gate glow, confetti, Lv3 + Sledgehammer) and `l1-garden-fail.png` (time up: red sky, angry cat icon, defeat animation). L1 now has 4 snapshots.
- Noted: the level-up line reads "Level 3! New: Skill A" (placeholder skill name).
