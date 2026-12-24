# 2026-12-13 02 — Frozen Lake danger visibility

- **Who** — Pongpat (@empongpat) and Codex
- **Related** — [#33](https://github.com/hwupu/115A-535652-3DGP-Final/issues/33), [ADR-0015](../decisions/0015-lake-ice-danger.md), [ADR-0019](../decisions/0019-lake-expanded-challenge-course.md)

## Prompts (verbatim)

> Recheck whether this level cover this yet, I don't see it yet.

The attached screenshot restated the ice danger acceptance criteria. Asked whether to extend the cracks through both bends and the finish, highlight active patches and frame the collapse without changing the lane or timer.

> Yes, make all three stages visible

Asked for an exception to the manual Magic click and save for this L3 repair.

> Yes, run it and save L3_Lake

## Work and checks

- Verified the saved north basin and cup at z76. All 18 original cracks were near z10–15, Critical changed friction without a visual transition, and the deck dropped instantly at z18.4. Unity mesh baking also exposed downward-facing triangles with back-face culling.
- Updated LakeIceDanger, LakeIceDangerMenu, LakeIceDangerMaterials, LakeDangerVisuals, expansion integration and the Lake danger validator. Added 48 branching lines and four CriticalEdge outlines, a Failed-only close-up and a timed deck drop. Preserved the shared camera and flow code, timer settings and protected lane.
- Backed up L3 before authoring. Ran the Magic setup and saved L3 through Unity 6000.3.26f1 in batch mode with explicit PO authorization. Corrected the line winding in Unity while preserving the world paths. A second setup pass reported zero visual changes. Removed the temporary batch and capture helpers. No runtime scene building or hand-edited Unity data.
- The first compile caught a collider-only append helper. Generalized it for component references and verified Unity had exited before moving its stale temporary lock. The first collapse test used simulated waits against a realtime animation. Updated that portion to realtime waits.
- Reviewed Unity Metal renders from the tee, bend, cup, patch and rescue deck. Added baked winding, setup preservation and inverted-line checks to LakeExpandedScenePreviewTests. Extended LakeTicket118FlowTests with the actual God Keys, camera framing, drop, scene-reload Retry and a physical last-budget cup shot from FinalSetup. The shot uses an already met rescue goal and a controlled centre-line launch.
- Passed 91 EditMode and 44 PlayMode tests. Local reports are `/private/tmp/lake33-edit.xml` and `/private/tmp/lake33-play2.xml`. Updated the danger guide, course status and credits. Human difficulty tuning over an entire round remains open.
