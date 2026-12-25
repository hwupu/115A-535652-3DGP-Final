# Level systems setup (#124, #27)

Pongpat owns `LevelManager`, `DangerManager`, Cup/goals and scoring. The scene owner saves each authored
level: Henry for L1, Bahadir for L2, Pongpat for L3. The tools edit only the active scene; additive scenes
are never used as reference sources. Contracts remain in [architecture §4.7](architecture.md#47-level-flow--pongpat).

## In Unity

1. Exit Play mode and Prefab Mode. In the Project window, double-click
   `Assets/_Project/Scenes/L1_Garden.unity`, `L2_Desert.unity` or `L3_Lake.unity`.
   Keep any unrelated unsaved work. Existing level scenes already have skeleton slots.
2. If prerequisites are missing, run **Magic > Level > Add Ball, Shot and Avatar** and
   **Magic > Level > Add Level Exit**. Check the tee, avatar and exit placement. The exit's WalkTarget
   must be reachable by the avatar's automatic walk. Run **Add HUD and Menus** if that scene lacks them.
   **Add Camera Rig and Explore Mode** remains the owner's optional existing setup.
3. Run **Magic > Level > Add Level Systems**. This creates missing shared LevelManager/DangerManager
   prefabs and level DangerConfig assets, then adds the missing scene components, Cup/goals and score.
   Existing slot objects keep their transform and authored content; new system components receive the
   prefab defaults. Missing system objects are instantiated from the shared prefabs. Existing non-null
   references and configs are preserved. Only empty LevelManager references are connected.
4. Select this level's config under `Assets/_Project/Settings/Danger/`. Set **Start Seconds** to a
   positive finite value, **Shot Cost Seconds** to a nonnegative value, and thresholds satisfying
   `0 <= Critical Below Seconds <= Warning Below Seconds <= Start Seconds`.
   These are owner balancing decisions: the tool never invents or overwrites them. Main already
   supplies L1's approved values: 150 s start, 10 s per shot, Warning at 75 s and Critical at 35 s.
   Preserve that tuning. L2 and L3 still have zero start times and must be tuned before playing.
5. Run **Add Level Systems** again after fixing prerequisites or tuning. When references and config
   and the Cup trigger are ready, it removes `Systems/AvatarWiring_TEMP` with Undo. Inputs must match
   between LevelManager and ShotController. It preserves an unexpected TEMP object
   containing extra authored components/children and asks the owner to inspect/remove it by hand.
   Do not Play with both flows present. Re-running **Add Ball, Shot and Avatar** will not recreate TEMP
   once a LevelManager is present.
   L1's older **Garden: Turn On Timer** command still expects TEMP and is unnecessary after this
   handoff; use **Add Level Systems** for the shared setup. Its guidance needs an owner follow-up.
6. Run **Magic > Level > Validate Level Scene**. Read the Console's `[Magic]` messages. Check that
   `Systems/LevelManager`, `Systems/DangerManager`, `Systems/ScoreKeeper` and `Gameplay/Goal/Cup` have
   their actual components, that `Gameplay/Goal` has LevelGoals, that references stay in this scene,
   and that no temporary flow remains. The Cup object needs an enabled trigger collider.
   Confirm **File > Build Profiles > Scene List** contains enabled scenes in the approved order:
   MainMenu, L1_Garden, L2_Desert, L3_Lake, Ending. Use **Magic > Scenes > Sync Build Settings** if needed.
7. Inspect the Hierarchy and Inspector before saving. All scene edits from one **Add Level Systems**
   invocation are one Undo step. Generated prefab/config files are separate project assets; the
   command never saves an open scene. Repeat for all three levels with each owner's coordination.

## Runtime checks

- A shot counts once, deducts the configured shot cost and pauses the countdown until the ball rests.
  A final shot that consumes the remaining budget can still win; at rest, its landing gets one
  completed physics step to deliver the Cup trigger before a miss fails. Gameplay stays locked
  during that resolution, including when the menu is opened and closed.
- In classic mode, the avatar takes its stance at the ball after rest. Explore mode keeps the existing
  walking/shooting behavior; the timer runs while walking, and pause/resume keeps the current mode.
- Use the menu button and Esc to pause/resume. Physics, danger and shots pause together. Esc belongs
  to the existing LevelMenus dialog so one press changes pause once. R and the Retry button reload
  the current level with a fresh timer, goals and strokes. Main menu restores normal time.
- Meet all goals (Cup last), or use the existing F5 demo fallback in an Editor/development build.
  The timer stops, the result is recorded once, the exit opens, and the avatar walks to its WalkTarget.
  Arrival advances L1 → L2 → L3 → Ending. F6 follows the normal failure path and time-up dialog.
- Run the focused LevelManager PlayMode tests and LevelSystemSlotsSetup/LevelSceneValidation EditMode
  tests in **Window > General > Test Runner**. Keep their result alongside the scene smoke checks.

After the human reports setup/testing done, inspect the generated scene/prefab/meta diffs and
`~/Library/Logs/Unity/Editor.log` for compile/runtime errors before committing. Include the prompt log
and registered prefab assets in the linked #124/#27 PR, and tell Henry and Bahadir about their shared
framework additions. See [architecture §4.6](architecture.md#46-goal-and-score--pongpat) for scoring.
