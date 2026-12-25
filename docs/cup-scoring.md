# Cup, strokes and scoring (#18, #43)

The approved [goal and score contract](architecture.md#46-goal-and-score--pongpat) uses
`LevelGoal.Reached` for one goal and `LevelGoals.AllMet` for the whole hole. These are the ticket's
original “OnHoleComplete” behavior under the agreed generic API. Both fire once per attempt.

`Cup` accepts only colliders attached to a `GolfBall` Rigidbody, including child colliders. It respects
`Accepting` and ignores repeated contacts. The trigger and underlying ground remain authored in the
Editor. `LevelGoals` discovers the authored goals under `Gameplay/Goal` when the scene wakes, including
inactive children. Meet non-cup goals in any order; the cup accepts the ball only when they are all met.
No other targets are added by the setup tool. An empty group never completes.

`ResetGoals` resets each goal and updates cup acceptance and progress. Disabling and re-enabling the
group preserves the attempt and reconciles goals met while it was disabled without replaying completion.
Use `ResetGoals` for a whole-hole retry rather than resetting individual goals independently.

`ScoreKeeper` implements the read-only `IStrokeCounter` contract. Each call to `CountStroke(ShotInfo)`
adds one stroke and raises `StrokesChanged`; `ResetScore` publishes zero. `BuildResult` snapshots the
component's own scene name, stroke count and supplied remaining seconds. Each completed level earns
10,000 points minus 300 per stroke plus one per whole second left, with a minimum of zero.
Separate level instances have independent counts.

## In Unity

1. Leave Play Mode and let scripts compile. Run **Magic > Game > Create Cup Prefab** and
   **Magic > Game > Create Score Keeper Prefab**. The cup command adds only the missing `Cup` component
   to the existing `Prefabs/Course/Cup.prefab`; it preserves its GUID, colliders, art and tuning. If the
   asset is absent it creates a primitive cup/flag. The other command creates only a missing
   `Prefabs/Shared/ScoreKeeper.prefab`. Read the `[Magic]` created/skipped messages. No dialogs are expected.
2. In the Project window, open `Assets/_Project/Scenes` and double-click the existing `L3_Lake.unity`.
   Confirm the Hierarchy's scene header is `L3_Lake` and it contains the `Systems` and `Gameplay` roots.
   An unsaved `Untitled` scene does not have this setup; open the existing level rather than saving a new
   scene over it. If Unity asks to save your current scene, save any work you want to keep before switching.
   Repeat for the existing `L1_Garden.unity` and `L2_Desert.unity` scenes. Coordinate with Henry and Bahadir before
   saving their scene content. Run **Magic > Level > Add Cup, Goals and Score**. It adds `LevelGoals` to
   `Gameplay/Goal`, `Cup` to an existing cup slot (or places the shared prefab if absent), and `ScoreKeeper`
   to its existing systems slot (or instantiates the shared prefab when that slot is absent). It preserves
   existing objects, transforms and collider tuning. Missing skeleton slots or invalid triggers are reported
   in `[Magic]` messages; fix those conditions in the Inspector and rerun. Undo affects scene additions;
   prefab creation/upgrade persists. The tool marks scenes dirty and leaves saving to you.
3. Check the Hierarchy and Inspector: one `LevelGoals` on the goal group, a `Cup` with an enabled trigger
   at the intended hole, and one `ScoreKeeper` under Systems. L1 has only the cup for now. Keep any authored
   Lake switch or Desert goals in the goal group. Rerun the tool and verify no duplicates or moved objects.
4. In **Window > General > Test Runner > PlayMode**, run `ScoringTests`. The tests exercise real ball-trigger
   contacts, repeated entry, child colliders, goal ordering/retry, score boundaries and independent results for the three level
   names. To try ball contact in a greybox with empty player slots, first run **Magic > Level > Add Ball, Shot
   and Avatar**. A closed cup ignores a passing ball; return to it after every other goal is met.
   The EditMode `LevelScoringSetupTests` also verifies setup/reruns/Undo on disposable previews of all
   three real greyboxes while checking that production scene/prefab/meta files remain unchanged.
5. Check the Console for errors, save the scenes you are coordinating, and confirm Build Profiles/Build
   Settings still list `MainMenu`, `L1_Garden`, `L2_Desert`, `L3_Lake`, `Ending` in that order. These tools do
   not change that list. Report that setup is done so the generated files and Editor log can be reviewed
   before commit/PR. Register any additional art in both the asset register and credits before committing it.

## LevelManager handoff (#27)

The components deliberately do not discover or subscribe to gameplay systems themselves. Match the
same pattern as the [danger timer](danger-timer.md): the level manager owns serialized references and
subscribes on enable, then unsubscribes on disable.

```csharp
shot.ShotTaken += score.CountStroke;
goals.AllMet += OnAllGoalsMet;
// ILevelFlow.Strokes => score;
```

On completion, pause danger before a later ball-rest notification, disable shooting, build the result
with `score.BuildResult(danger.RemainingSeconds)`, record it in `GameSession`, publish `LevelCompleted`,
and open the exit. Retry reloads the scene with fresh goals and strokes. The hamster walks through
the gate after L1 and L2. After L3, Ending displays each score and the sum for the run.
Use a real finish or F5 to check scoring. The F7 development shortcut can insert a zero-point
entry for an unfinished level because it bypasses `BuildResult`.
