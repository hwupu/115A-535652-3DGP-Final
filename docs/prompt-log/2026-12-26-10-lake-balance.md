# 2026-12-26 10 — Frozen Lake balance, finish and footsteps

- **Who** — Pongpat (@empongpat) and Codex
- **Related** — [#46](https://github.com/hwupu/115A-535652-3DGP-Final/issues/46), [ADR-0027](../decisions/0027-lake-balance.md)

## Prompts and replies (verbatim)

> Implement this ticket [https://github.com/hwupu/115A-535652-3DGP-Final/issues/46](https://github.com/hwupu/115A-535652-3DGP-Final/issues/46), from what I've played for dozen times. I think it's a bit too hard right now we can increase the time limit to 20% more, while improve satisfying finish for level 3 to be something similar to level 2. We can improve on the hamster walking sound in this level to be more quieter and giving the sound of walking on Ice or Snow depends on where the player is.

> Only Frozen Lake (180→216 seconds)

> Yes, use an icy victory cue with the ball drop

> Yes, add the optional selector for review

## Changes

- Added **Magic > Level > Lake: Apply Balance and Finish** to update the 180-second Lake config once, attach the avatar's step selector and wire the cup celebration. Preserved the other level budgets, all shot costs and thresholds. Updated the initial Lake setup, validation messages and course docs.
- Kept the shared sound player's step distance and voices. The optional avatar selector uses the Lake ball's ice and snow collider lists. Generated and edited two ice taps, two snow crunches and a victory chime with OpenAI Sound. Updated the sound list, asset register and credits. Henry should review the shared selector.
- Added the ball drop and shared confetti burst on LevelCompleted. Updated countdown, Retry and saved Critical checks. Added tests for ice, snow, jumping, the finish and last-shot wins and misses in each course. Recorded the human verification checklist in [danger-timer.md](../danger-timer.md#balance-checks-for-46).

## Verification

- Used Unity 6000.3.26f1 in an isolated macOS project because the checkout was open. The second Magic run produced an identical scene. The first test run exposed missing CREDITS.md in the copy and UI callbacks surviving the test mouse. Copied the credits register and disabled the test scene's UI input module before the controlled shot tests. The eight focused tests passed.
- Two human clears per course remain unconfirmed. The automated tests position the ball and control inputs. No Windows or packaged build checks.
- Final macOS run in the isolated copy passed 184 Edit Mode and 143 game Play Mode tests, including six Critical last-shot cases across the three courses. Verified all five generated audio references, Lake components and 150 / 250 / 216 budgets. The checkout still needs the human setup and verification before commit.

## Walking sound follow-up (verbatim)

> I've tested the walking sound, but it still the same one from level 1 & 2.

> Yes, apply both. I have no unsaved Lake edits

- The checkout's Editor.log showed that the Magic command stopped at its scene safety check. The saved scene had no LakeFootsteps or LakeHoleFinish and still used 180 seconds. Added an explicit dialog when the check blocks setup.
- With Pongpat's authorization, copied the checkout including Unity's new metadata into a separate Mac Unity 6000.3.26f1 project. Ran the Magic tool twice, confirmed identical saves, rechecked original file hashes and copied only the Unity-generated scene and timer back. Verified all five clip IDs, script references, 216 seconds and unchanged costs and thresholds. No manual Unity YAML changes.
- Strengthened the walking test to move the controller on ice and snow and check the shared voices. Removing each surface's clips in the disposable test scene silences the next stride even while the generic footstep is populated. All eight focused cases passed. A subjective mix check remains with the PO.

> Continue

- All 143 game Play Mode tests passed again using the checkout's Unity-generated asset IDs and the stronger audio test. Confirmed that the saved scene and config match the tested files, and checked the checkout Editor.log for compiler errors and exceptions. Unity's serializer leaves a trailing space on two blank m_Name fields in L3_Lake.unity. Kept the generated YAML intact. The pre-existing Assets/_Recovery files are excluded.
