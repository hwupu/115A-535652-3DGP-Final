# 0020 — Frozen Lake ice golem and rescue switch

- Accepted by Pongpat for L3 on 2026-12-25
- Related to [#26](https://github.com/hwupu/115A-535652-3DGP-Final/issues/26), [ADR-0011](0011-magic-menu-editor-tools.md) and [ADR-0019](0019-lake-expanded-challenge-course.md)

The [two-switch decision](0021-lake-chained-switches.md) supersedes the original one-hit unlock below.

## Context

The rescue switch is at (8, 8) on the ice and the expanded course ends at (0, 76). A temporary cup unlock would require a player who missed the window to travel back through the entire course. The existing switch is a single-use goal.

## Decision

Pongpat chose the supplied antlered ice golem. It guards the switch, patrols between two waypoints and chases a nearby resting ball to kick it, like the L2 sand golem. The ice golem can be distracted. Ball contact with the switch interrupts even a pending kick. The guardian turns away from the switch, then ignores the ball for eight seconds of game time. The cup stays open for the rest of the attempt.

The existing lever records the hit. A second goal on the same lever records the completed turn. LevelGoals opens the cup once both are met, and LevelManager still owns completion and Retry. The second prerequisite is automatic. The player needs only one switch hit.

The editor tool keeps the guardian root and minimap icon, disables its two proxy shapes with Undo, and adds the visual prefab, collision, navigation and behavior. The imported mesh is the skinned walk FBX. A derived clip removes forward travel so the NavMesh agent controls displacement.

On 2026-12-25 Pongpat widened the original 5 m patrol to 26 m. The switch-side stop stays at (8, 11) and the west stop moves to (−18, 11), past the snow shelves. The navigation surface extends west from the bank pocket and keeps the tee outside the walkable area.

## Consequences

The guardian and puzzle have separate state diagrams in [the FSM inventory](../report/fsm-draft.md). The team should demonstrate the switch reaction and distinct model when reviewing the Form B monster requirement. Both levels use a golem and share the kick mechanic.

Kicks use the existing L2 exception to the documented ShotController-only caller rule for GolfBall.Hit. They do not raise ShotTaken or charge the player. Henry should review that caller exception in the PR. The ball API and the other levels' implementations stay unchanged.
