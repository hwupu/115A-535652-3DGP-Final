# 2026-12-25 01 — Ice golem and rescue puzzle

- **Who** — Pongpat (@empongpat) and Codex
- **Related** — [#26](https://github.com/hwupu/115A-535652-3DGP-Final/issues/26), [ADR-0020](../decisions/0020-lake-ice-golem.md), [FSM inventory](../report/fsm-draft.md#27-frozen-lake-ice-golem-and-rescue-puzzle-pongpat-26)

## Prompts (verbatim)

> Implement this ticket [https://github.com/users/hwupu/projects/2/views/1?sliceBy%5Bvalue%5D=Sprint+3+-+Three+scenes+%26+prototypes&pane=issue&itemId=272905990&issue=hwupu%7C115A-535652-3DGP-Final%7C26](https://github.com/users/hwupu/projects/2/views/1?sliceBy%5Bvalue%5D=Sprint+3+-+Three+scenes+%26+prototypes\&pane=issue\&itemId=272905990\&issue=hwupu%7C115A-535652-3DGP-Final%7C26) with attached assets to be similar with level 2.

> Patrol and kick like L2, then turn away for 8 seconds on switch hit. Unlock the cup after the turn and keep it unlocked.

> Pongpat’s Tripo free-plan model and texture (CC BY 4.0), Adobe Mixamo rig and clips

> Apply and save it for me through the open Unity Editor if the scene is clean.

> Keep everything local and uncommitted for my review.

## Changes and verification

- Read the issue, its grading audit and the existing Desert golem. Implemented LakeIceGolem and LakeRescuePuzzle in Pongpat's Lake folder. The lever and turn are prerequisites for the cup. The kick uses the existing ball API, with no new shot charge.
- Added Magic > Level > Lake: Set Up Ice Golem and a visual asset builder. Verified a clean L3_Lake in Unity 6000.3.26f1, ran the command and saved through the Editor with PO authorization. Verified the Editor log, the existing minimap hierarchy, the disabled blockout, the scene references and the enabled build scene.
- Used the skin embedded in Mutant Walking, both companion clips and the supplied base color. Excluded the duplicate unrigged FBX and reference JPEG. Sampled the posed mesh for ground alignment and removed forward travel in the derived walk clip. Registered the assets in docs/assets.md and CREDITS.md, with a specific LFS rule for the binary navigation bake.
- Updated the greybox validator, proposal, architecture, FSM diagrams and decision record. Added puzzle transition tests and saved-scene patrol, kick, physical switch, distraction, cup and exit checks.
- Verified setup twice in a separate Unity project. Fixed the Edit Mode harness to invoke the goal lifecycle directly. All 164 Edit Mode and 167 Play Mode tests passed in the isolated setup.

- Compared the isolated test setup with the saved production files. Verified all four imported source files byte-for-byte. Checked all new metadata pairs and the GUID chain from the scene to the visual, clips, texture and NavMesh.
- Rendered idle, walk and kick in a disposable Unity preview. The initial renderer bounds held the feet about 22 cm above ground. Recalculated the posed vertex bounds in the builder and used Unity to correct only the new visual prefab. Verified the sampled feet within 7 mm of the ground and added a regression check. Removed the one-time correction action.
- The final saved-project copy matched all 2,751 compared project files. All 165 Edit Mode and 167 Play Mode tests passed with no skips. Magic > Level > Lake: Validate Playable Level also passed in the live Editor. Unity-generated YAML keeps the Editor’s trailing spaces on empty fields.
- Kept the branch local and uncommitted at Pongpat's request. No GitHub issue change, push or PR.

## Issue note for later review

Pongpat chose an antlered ice golem for Frozen Lake. It patrols between two points, chases resting balls, and kicks them without adding a stroke or a shot-time charge. Striking the rescue lever interrupts the golem and turns it away. Completing the turn unlocks the cup for the attempt. The guardian resumes patrol after eight seconds. See the guardian and rescue diagrams in section 2.7 of the FSM inventory.

## Review

- Review the exception for NPC calls to GolfBall.Hit with Henry. Both guardians are golems, so show their distinct models and the switch response for Form B. Natural-shot difficulty and Windows playback need human review.
