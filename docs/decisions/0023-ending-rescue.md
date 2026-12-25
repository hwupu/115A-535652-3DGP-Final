# 0023 — The rescue plays before the run totals

Accepted by Pongpat on 2026-12-26 for [#50](https://github.com/hwupu/115A-535652-3DGP-Final/issues/50).

## Decision

Keep the [two-switch course](0021-lake-chained-switches.md), winning cup, result recording and automatic exit walk. Loading Ending starts the rescue. The ball hits the tower lock and bounces across the ice. Sir Grumblepaws gives chase while the princess escapes, then rolls the ball back to the hamsters.

**Magic > Scenes > Add Ending Rescue and Credits** adds a 3D set, an overlay with captions and Skip, a Credits button and a credits canvas to Ending. A dedicated camera shows the set while the results are hidden. The animation uses unscaled time. Skip, Space or Escape and the natural finish all disable the set and reveal Henry's existing results and [victory stage](0014-character-stages-in-ui.md). Returning from Credits goes straight to the results.

The credits screen reads the four columns of the repository's `CREDITS.md`. Editor play reads it at the project root. The build processor packages the same file in StreamingAssets for desktop players. No second register needs updating.

## Consequences

No scene construction at runtime, new input action, shared code change or save data. Opening Ending directly and using the F7 demo shortcut both play the sequence. The menu command leaves existing objects alone and never saves the scene. Credits support wheel, drag, scrollbar and arrow keys. Back or Escape closes them.
