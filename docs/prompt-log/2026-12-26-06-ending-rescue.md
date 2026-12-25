# 2026-12-26 06 — Ending rescue and credits

- **Who** — Pongpat (@empongpat) and Codex
- **Related** — [#50](https://github.com/hwupu/115A-535652-3DGP-Final/issues/50), [ADR-0011](../decisions/0011-magic-menu-editor-tools.md), [ADR-0023](../decisions/0023-ending-rescue.md)

## Prompt (verbatim)

> Implement this ticket [https://github.com/hwupu/115A-535652-3DGP-Final/issues/50](https://github.com/hwupu/115A-535652-3DGP-Final/issues/50).

> Sir Grumblepaws chases the bouncing golf ball, the princess slips out, and he rolls it back to the heroes.

> Show a short skippable animation first, then the unchanged totals with a Credits button.

> Run it in an isolated Unity copy, verify it, then transfer the generated files if the checkout scene is unchanged.

> Use the isolated verification as sign-off, commit and push, and leave the PR for me.

## Changes

- Read the ticket and Henry's October 28 comment. Preserved the winning shot, automatic walk, recorded results, victory stage and existing controls. Added a 7.8-second 3D rescue, Skip and a Credits button. The credits panel reads the root table in Editor play. The desktop build includes that file through Unity's build processor.
- Added *Magic > Scenes > Add Ending Rescue and Credits*, scene authoring helpers, tests, the decision record, architecture notes, asset credits and report corrections. Only Ending changes among the five scenes. No new third-party assets.
- Kept the checkout Editor open. Generated the scene in a separate Unity 6000.3.26f1 project on macOS. Verified Undo, Redo, saving and a clean repeat run. Inspected Metal renders and corrected the caption anchor. Checked the last credit after scrolling at the capture resolution.

## Verification and review

- All 84 original scene records remain. The only edits to existing records append the Credits button and the two new scene roots. Unity's serialized output includes trailing spaces on empty fields.
- Pongpat will open the PR. Please flag the timing change for Henry. The rescue now plays before the existing run totals.
- The initial Play Mode run exposed a GameSession left alive by the new scene test. Fixed teardown and updated the campaign test to check the rescue before the run totals. The final isolated runs passed **170 Edit Mode and 176 Play Mode tests**. The three-course test uses physical putts with repositioning between challenges. The Lake test checks Skip and the Ending test checks all four columns of every credit, Back and reopening at the top.
- Confirmed the checkout scene still matched the branch base, then compared all 17 transferred Unity files byte for byte with the test copy. Build Settings and L3 remain unchanged. Left the pre-existing `Assets/_Recovery` files alone. Windows and an uninterrupted playthrough are still unverified.
- Built a local macOS player in the isolated project and verified all five scene files and a byte-identical `StreamingAssets/CREDITS.md`. The player was packaged for this check only. It was not launched or committed.
