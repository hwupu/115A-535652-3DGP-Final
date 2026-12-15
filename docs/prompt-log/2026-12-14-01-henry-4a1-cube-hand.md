# 2026-12-14 01 — 4.A.1: cube hand to show the wrist turn

- **Who:** Henry (@hwupu) + Claude Code (Opus 5.5)
- **Related:** mini-exercise #59 (4.A.1); Dec 14 demo

## Prompts (verbatim)
> can you quicky change wrist from sphere to cube, so that we can see its wristTurn for 4A1?

> lets commit push

## What the AI did
- Gave Inspector steps (Unity was open, so no scene-file edit): `Hamster > A_Shoulder > B_Wrist > Hand` → Mesh Filter → Cube. Henry made the change in the Editor and saved.
- Verified the scene diff: only the Hand's mesh changed (Sphere → Cube); the scale stays a uniform 0.1. Committed on a branch.
- Also answered demo questions in the session (forward vs inverse kinematics, the swing phases, `Mathf.Lerp`, where the portal teleport and wiring live, where C's sine motion is); no repo changes for those.

## Decisions / open questions
- The Magic setup tool (`HenryHierarchicalModelSetupMenu.cs`, Hand part) still creates a sphere. It only creates missing objects, so it doesn't undo this; update it if the cube should be the default on a rebuild.
