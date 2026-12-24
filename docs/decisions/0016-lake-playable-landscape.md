# 0016 — Complete Frozen Lake landscape and setup
- Status: Accepted
- Date: 2026-12-07
- Deciders: Pongpat (L3 PO), Codex

## Context
The PO found that the flat Lake greybox, even with ice danger and weather, did not read as a complete playable level beside Garden. Garden's depth comes from raised borders, plateaus, clustered scenery and readable near/mid/far composition. L3's saved scene also had an unwired LevelManager exit, temporary avatar wiring and only the power-meter HUD; previous setup operations were not all saved into the scene.

## Decision
The PO approved keeping **bank shot → rescue switch → final cup**, surrounded by layered ice cliffs, snowy hills, raised side areas and snow-covered trees, and assembling exit/camera/level wiring in one command.

- **Magic > Level > Lake: Build Playable Level** composes the existing shared setup tools in dependency order, then adds the Lake landscape and weather. It requires one open L3 scene because some older shared tools use global object searches. It checks duplicate systems before using those tools and runs the real level-system wiring after exit/camera creation and after initial danger-budget setup. HUD/menus are added after goals/exit so their minimap references exist.
- A new exit is placed behind the cup at the default `(0, 0, 22.3)`, with its walk target inside the north rim. Existing exit placement is preserved and checked; an old default gate at the tee needs human repositioning. The victory walk stays straight and clear, matching the existing avatar contract.
- Three Lake-owned mesh assets author faceted ice columns, broad sloped snow hills and snow caps in the Editor. Six substantial hills have default maximum face slopes below the walker's 45° limit. Perimeter cliffs, exterior bank buttresses, capped pines/rocks, distant peaks and route markers create depth while keeping the existing course floor, bank collision face, goals and danger zones.
- Existing registered Kenney pines/rocks and the Platformer palette are reused read-only. New scene instances receive original snow-cap geometry. Original Lake materials sample the existing palette's white swatch; no third-party meshes, textures or import settings are changed. The official snow-pack download was unavailable (HTTP 403), so this pass adds no external asset payload.
- Setup is Editor-only, create-only, undoable and does not save the scene. Material/mesh assets persist through scene Undo. A partial setup is explicitly reported; passing structure is not a claim of completed human gameplay QA.

## Consequences
L3 gains visual depth and the shared playable loop through the exit/Ending. Human review must confirm route visibility, natural shot power, collision, hill walking, weather, failure and Retry after saving. The timed guardian/puzzle work (#26), remaining #41 effects and final balance (#46) remain separate; the landscape does not invent those behaviors or claim all art/rubric work complete. No shared runtime contract or other member's code changes.

## Amendment — reference-driven ice surfacing (2026-12-07)
The PO requested realistic blue cracked/frosted ground and walls from an appearance reference. An original ImageGen texture supplies the surface; the stock reference is not included. A separate Magic command creates new URP Lit materials and projected render-only mesh copies. World-metre UVs avoid the original X/Z-only wall UV collapse, align the floor and visual skin, and keep texture scale consistent across differently sized walls. Collider meshes, physics tuning, goals and danger behavior remain unchanged. Snow caps/hills and custom materials are preserved. The original image is also imported separately as a Unity height-derived normal source; no existing material or mesh asset is overwritten.

## Amendment — granular snow surfacing (2026-12-07)
The PO then requested realistic texture for the white blocks that represent snow. A second original ImageGen asset supplies fine white grains and subtle cool variation. A new matte URP Lit material uses shallow height-derived normal relief; the separate Magic command selects known snow material/path combinations, including landscape and tree/rock caps, shelves and the tower cap. It excludes the white cup flag and the ice rim walls, preserving ice/snow appearance independently of command order. The shared texture-import and UV implementation now accepts a separate snow stamp/cache folder while preserving the existing ice defaults. Collider and runtime contracts stay unchanged.

## Amendment — structural granite surfacing (2026-12-07)
The PO requested realistic salt-and-pepper granite on gray granite blocks. A third original ImageGen surface supplies fine gray/black/white mineral grains, used by a new lightly honed URP Lit material and independent projected render-mesh cache. The selector targets the tower, direct-shot blocker and stone gate/switch structures by known material plus scene path. The guardian proxy shares the old Tower material but remains excluded as NPC content; arbitrary gray scenery is not reclassified as granite. Shared prefabs/materials, colliders and runtime contracts remain intact.
