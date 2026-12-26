# 0025 — One manual campaign save

Records the [PO decision on #44](https://github.com/hwupu/115A-535652-3DGP-Final/issues/44) from 2026-10-28. Implementation dated 2026-12-26.

## Context

The campaign advances through three courses in order. The player needs to resume a run after closing the game and see all completed courses in the Ending totals.

## Decision

Save the current course and the full session from the pause menu. Use the existing `SaveGame` and `ISaveStore` contract and share the JSON file helper with mini-exercise 4.E.1. Check the slot when the main menu opens. Apply its contents only when the player chooses Continue.

## Consequences

[ADR-0026](0026-resume-attempt.md) supersedes the tee restart for new saves.

Continue restarts the saved course from the tee. Completed scores, unlocks, XP and settings survive. Starting a new game leaves the slot intact. The player must save again to keep later progress. A damaged file disables Continue and still requires confirmation before replacement.
