# 4.B.1 A* path finding — Bahadir

Issue: #63 · Demo: Dec 14
Scene: `Scenes/4B1_AStarPathFinding.unity` · Guide: `docs/mini-exercises.md`

## What's new (developed for this exercise)
- `GridMap`: the floor as a grid of 0.5 m cells, walkable or blocked. Each cell is tested with `Physics.OverlapBox`, grown by the agent radius, so the character keeps clear of walls. Nearest free cell and line-of-sight helpers.
- `AStarPathfinder`: my own A* on the grid. 8 neighbours (cost 1 straight, sqrt 2 diagonal), octile-distance heuristic (admissible, so the path is shortest), binary min-heap open set, no cutting through wall corners.
- `ClickToMove`: left click -> camera ray -> A* -> optional string pulling (shortcut to the farthest point in line of sight) -> path spheres every `sphereSpacing` m (count proportional to the path length) and a target sphere; passed spheres disappear. On-screen line: cells expanded, time, path length, sphere count.
- `PathFollower`: walks the path continuously (no jumps): speed = min(maxSpeed, sqrt(2 a d)) so it stops exactly at the target; turns at most `turnSpeed` deg/s. A new target starts from the current position and speed.
- `PathLegs`: stick-leg walk animation in code (angle = swingAngle * sin(2 pi phase), phase grows with speed / strideLength).
- Reused: the character's look (capsule, nose, stick legs) and `FollowCamera` from my 4.D.1.

## Controls
- **Left click** on the floor: set the target (also while walking) · **Right mouse drag**: turn the camera

## Requirement checklist
- [x] Environment with obstacles (walls, blocks, a U shape)
- [x] Mouse sets the target point on the floor
- [x] Path computed with A* and shown with small spheres; their number depends on the path length
- [x] Character walks continuously to the target, animated (legs)
- [x] A new target can be set at any time while walking
- [x] Orientation changes smoothly; no jumps between positions

## Reusable code in Core
- None. Candidate for the L2 golem / scarab navigation (#34), which currently uses Unity NavMesh.

## TA modification points
- `GridMap`: `cellSize`, `agentRadius`
- `ClickToMove`: `smoothPath` (raw A* vs string pulling), `sphereSpacing`, `sphereSize`
- `PathFollower`: `maxSpeed`, `acceleration`, `turnSpeed`
- `PathLegs`: `swingAngle`, `strideLength`
- Move or add walls (the grid is rebuilt at the start of Play); select `Pathfinding` in Play mode to see the blocked cells

## References
- Course slides (A*), Unity manual (Physics.OverlapBox, Physics.Raycast, Camera.ScreenPointToRay, Input System)
- Third-party code: none
