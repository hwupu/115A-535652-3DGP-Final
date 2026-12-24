# Frozen Lake gray granite texture

The PO requested realistic granite on the gray blocks that represent granite, using an attached gray salt-and-pepper stone photograph as an appearance reference. An **original built-in ImageGen texture** supplies the material; the reference itself is not imported, edited or redistributed.

## Assets and finish

- `Assets/_Project/Art/Textures/LakeGranite/GrayGranite_Albedo.png`: original opaque1254 ×1254 gray mineral-grain colour texture, about4.2 MB.
- `GrayGranite_NormalSource.png`: byte-identical source for a separate Unity height-derived normal-map import. The PNG remains the generated colour image; Unity converts its import for the material's Normal Map slot. Together they total about8.4 MB on disk, with one identical content hash under Git LFS.
- `Assets/_Project/Materials/LakeGraniteTexture/GrayGranite.mat`: new opaque URP Lit material. Initial settings: neutral white tint, Metallic0, Smoothness0.32, Normal Map strength0.2, one texture tile per1 m. Normal import height scale0.01 keeps lightly honed granite grain shallow.
- `Assets/_Project/Art/Textures/LakeGranite/ProjectedMeshes/`: render-only copies using the existing world-metre face-projection/tangent helper. The granite cache is independent. Source meshes, collider meshes, transforms, friction/bounce and runtime gameplay remain unchanged.

The scope is structural stone: `Environment/Boundary/LakeGreybox/DirectShotBlocker`, `Environment/Props/LakeGreybox/RescueTower/Body`, the gate's stone pillars/beam under `Gameplay/Exit`, and the rescue switch's stone base under `Gameplay/Goal/RescueSwitch`. Only known `LakeGreybox/Tower.mat`, `Placeholder/Stone.mat` or the new granite material are eligible. Shared prefab/material assets are not edited; gate/switch changes are scene overrides.

The guardian proxy shares Tower.mat but represents an NPC, so it is excluded by path. Gray scenery rocks/palette meshes, arbitrary gray objects, snow, ice, wooden bars, portal surfaces, switch handles/indicators and custom material replacements are also excluded. Colour alone does not define granite.

Existing new material/import tuning is kept on rerun. Source textures Repeat with mipmaps/trilinear filtering and anisotropy4; colour is sRGB and converted normal is linear. UV copies are hash-reused; material/mesh assignments have one scene Undo step while generated assets and initial imports persist. The tool never saves the scene.

## In Unity

1. Stop Play Mode, exit Prefab Mode and open **L3_Lake**. Let scripts/images import; use **Assets > Refresh** if needed. Run **Magic > Level > Lake: Apply Granite Textures**. The complete **Lake: Build Playable Level** command includes it after ice/snow texturing.
2. No confirmation dialogs appear. Read Console `[Magic]` messages. Inspect the tower body, direct-shot blocker, gate's stone pillars/beam and rescue-switch base. The new material should show fine black/white/gray mineral grains and a restrained honed finish. Custom/unsupported content is preserved rather than reset.
3. Run **Lake: Validate Granite Textures** and **Lake: Validate Playable Level**. In Test Runner EditMode, `LakeGraniteTextureTests` checks structural selection, exclusions and source/physics preservation; `LakeIceTextureTests` checks the shared mapping. Compiler checks passed; these appearance-pass tests still need execution in Unity.
4. Preview from walking and aim views, checking repeated joins, grain scale, lighting and normal strength on vertical faces. Tune the new GrayGranite material's Tiling, Base Color, Smoothness or Normal Map strength in the Inspector. Verify rerun/Undo/Redo and that gameplay cues remain visible.
5. Confirm L3 and Ending remain enabled in the existing Build Settings order. Leave Play Mode, review/save L3_Lake and report completion so generated assets, scene overrides, imports and Editor.log can be verified before commit/PR.

## Generation prompt (verbatim)

```text
Use case: photorealistic-natural. Asset type: original seamless tileable 2D albedo texture for a Unity gray granite material on structural stone blocks and a small rescue tower. Create one square, edge-to-edge orthographic top-down scan of fine-to-medium-grained gray salt-and-pepper granite. Dense naturally irregular interlocking mineral grains: light gray feldspar, off-white quartz, charcoal and black biotite speckles, subtle mid-gray translucent-looking grains and a very small amount of restrained warm-gray mineral variation. Neutral medium-light gray overall, balanced black/white distribution, realistic stone detail similar in character to real speckled gray granite but an original pattern. Lightly honed natural stone surface, flat diffuse lighting appropriate for albedo, no directional shadows, no baked reflections, no glare or strong specular sparkles. No large marble veins, cracks, tile grout, seams, dirt, snow, ice, objects, borders, lettering, logos or watermark. Uniform scale, brightness and detail across the entire image, no central feature; all four edges should match seamlessly when repeated in a grid. A texture tile represents roughly one square metre; mineral grains are fine enough to be believable on large gray stone blocks. Opaque high resolution, preferably 2048 by 2048.
```

Generation mode: built-in ImageGen, opaque background, new original image; no CLI/API key or bitmap postprocessing. The selected asset was copied into the workspace; the original remains under Codex generated-images. The prompt requested preferably2048-square; the returned image is1254-square. Final repeated-pattern and lighting acceptance belongs in Unity.
