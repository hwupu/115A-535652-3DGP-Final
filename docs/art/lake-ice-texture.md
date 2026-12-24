# Frozen Lake cracked-ice texture

The PO requested more realistic ice on the ground and walls, using an attached blue cracked/frosted ice photograph as an appearance reference. The project uses an **original image generated with the built-in ImageGen tool**. The reference photograph itself is not imported, edited or redistributed.

## Assets and rendering

- `Assets/_Project/Art/Textures/LakeIce/CrackedIce_Albedo.png`: original opaque 1254 × 1254 colour texture, about2.8 MB.
- `CrackedIce_NormalSource.png`: byte-identical source copied for a separate Unity import as a height-derived normal map. Unity performs the conversion during import; the PNG is not a pre-baked purple normal map. Together the source files total about5.6 MB on disk and share the same content hash under Git LFS.
- `Assets/_Project/Materials/LakeIceTexture/`: GroundIce, WallIce, DeepWallIce and MarkedIce. New URP Lit materials use the image, subtle normal relief, zero metallic and editable smoothness. Initial repeats are one tile per5 m on ground and4 m on walls.
- `Assets/_Project/Art/Textures/LakeIce/ProjectedMeshes/`: render-only mesh copies with world-metre, face-projected UVs and recalculated tangents. The original cliff mesh projected only X/Z and would smear a texture on vertical faces. These copies leave vertices, normals, triangle indices and all collider meshes/physics unchanged. Their geometry/transform hash allows reuse on rerun; moving/scaling a renderer and reapplying can create a new matching copy.

The tool textures Ground and its IceVisual skin with aligned world coordinates, the original bank/pocket/rim walls, landscape ice/deep-ice bodies, distant ice bodies, marked side patches and the rescue walkway. Snow hills/caps, trees/rocks, gold markers, goals and timed crack renderers keep their original appearance. Fine white fractures in the base texture are cosmetic; the darker spreading Warning cracks remain the separate danger cue.

Existing flat Lake/default URP materials are replaced only on these scoped targets. Custom replacements, multi-material meshes, unreadable meshes, missing normals and zero-scale geometry are preserved and reported. Existing new texture materials and stamped texture-import settings keep later human tuning. Scene mesh/material changes support one Undo step; new assets and initial imports persist through Undo. No scene is saved by the tool.

## In Unity

1. Stop Play Mode, exit Prefab Mode and open **L3_Lake**. Let the new scripts/images import; use **Assets > Refresh** if needed. Run **Magic > Level > Lake: Apply Ice Textures**. The complete **Lake: Build Playable Level** command also applies them after landscape creation.
2. There are no confirmation dialogs. Read Console `[Magic]` messages for updated renderers or preserved custom content. Inspect the new materials and render-only projected meshes. Existing collider Mesh/Material references must remain unchanged. Source texture imports should Repeat with mipmaps; the normal source should be imported as Normal Map with conversion enabled.
3. Run **Lake: Validate Ice Textures** and **Lake: Validate Playable Level**. Review any custom assignments or missing UV/tangent warnings. In Test Runner EditMode, `LakeIceTextureTests` checks vertical UV area, tangents, adjoining metre alignment, mirrored/nonuniform transforms and immutable source geometry.
4. Preview ground and walls from the walking and aim cameras. Check repeated tile joins, surface relief, gloss, the ball/cup and the darker Warning crack lines. Tune the new materials' Tiling, Smoothness, Base Color and Normal Map strength in the Inspector. Rerunning preserves that material tuning. Check Undo/Redo and rerun without duplicate changes.
5. Confirm L3 and Ending remain enabled in the existing Build Settings order; no scene-list changes are needed. Leave Play Mode, review/save L3_Lake and report completion so the scene/assets/import settings and Editor.log can be verified before commit/PR.

## Generation prompt (verbatim)

```text
Use case: photorealistic-natural. Asset type: original seamless tileable 2D albedo texture for a Unity frozen-lake ground and icy cliff material. Generate one square, edge-to-edge, orthographic top-down material scan of natural pale blue lake ice. Color: light cyan and glacier blue with irregular translucent-looking patches, cloudy white frost grains, thin branching white subsurface fractures, a few broader irregular fracture seams, tiny trapped bubbles and fine scratches. Similar material qualities to real outdoor frozen lake ice photographed close up, but this must be an original surface pattern. Texture only, no landscape, horizon, objects, illustration border, text, logo, signature or watermark. Flat diffuse lighting, no directional shadows, sun glare, specular highlights or environmental reflections baked in: Unity will supply lighting and gloss. Even surface detail across the whole tile, no central focal object, no directional perspective or large white empty regions. All four edges should match seamlessly when repeated in a grid. Fine frost and thin cracks should look believable at a texture coverage of about 5 by 5 metres, with restrained contrast so the golf ball and gameplay crack overlays remain readable. Opaque, high resolution, preferably 2048 by 2048.
```

Generation mode: built-in ImageGen, opaque background, new original image; no CLI or API key. The tool's original output remains under the Codex generated-images folder, and the selected project asset was copied into the workspace. The prompt requested a preferably2048-square tile; the returned image is1254-square. Opposite-edge colour differences were inspected, but the repeated pattern's final visual acceptance belongs in Unity.
