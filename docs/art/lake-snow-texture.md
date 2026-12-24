# Frozen Lake powder-snow texture

The PO requested realistic snow on the white blocks that represent snow, using an attached fine-grained white snow photograph as an appearance reference. The project uses an **original built-in ImageGen texture**; the reference itself is not imported, edited or redistributed.

## Assets and appearance

- `Assets/_Project/Art/Textures/LakeSnow/PowderSnow_Albedo.png`: original opaque1254 ×1254 fine granular snow image, about2.3 MB.
- `PowderSnow_NormalSource.png`: byte-identical source for a separate Unity height-derived normal-map import. The PNG itself remains the generated colour image; Unity converts its import for the material's Normal Map slot. The two PNGs total about4.6 MB on disk and share one content hash through Git LFS.
- `Assets/_Project/Materials/LakeSnowTexture/PowderSnow.mat`: new opaque URP Lit material. Initial settings: white tint, Metallic0, Smoothness0.15, Normal Map strength0.25, one texture tile per1.5 m. The normal import uses height scale0.02 for restrained grain relief.
- `Assets/_Project/Art/Textures/LakeSnow/ProjectedMeshes/`: render-only mesh copies with world-metre face-projected UVs and normal-map tangents, using the same mapping implementation as the ice pass. Snow has its own cache folder. Original mesh assets, collider meshes, transforms and physics materials remain unchanged.

The tool targets known snow materials on landscape hills, wall caps, distant peak caps, pine/rock caps, the four greybox snow shelves and the rescue tower's snow cap. It does not classify by white colour alone. In particular, the white cup-flag pin and the rim walls are excluded; rims belong to the ice-wall pass so command order cannot switch them back to snow. Ice, tree/rock source materials, gameplay objects and custom replacements stay intact.

Existing PowderSnow material/import tuning is preserved on rerun. New source imports Repeat with mipmaps, trilinear filtering and anisotropy4; the colour texture is sRGB and the converted normal source is linear. Projected meshes use geometry/transform hashes for reuse. Snow material/render-mesh assignments support one scene Undo step; initial imports and new assets persist. The tool never saves the scene.

## In Unity

1. Stop Play Mode, exit Prefab Mode and open **L3_Lake**. Let scripts/images import; use **Assets > Refresh** if new menu items are missing. Run **Magic > Level > Lake: Apply Snow Textures**. The complete **Lake: Build Playable Level** command now includes this after ice texturing.
2. No confirmation dialogs appear. Read Console `[Magic]` messages and inspect the hills, white snow blocks and caps under the three `Environment/.../LakeLandscape` groups and the original Lake greybox. The new material should look matte and granular beside the glossy blue ice. Custom or unsupported meshes are preserved rather than reset.
3. Run **Lake: Validate Snow Textures**, **Lake: Validate Ice Textures** and **Lake: Validate Playable Level**. In Test Runner EditMode, run `LakeSnowTextureTests` for scoped selection and preservation, and `LakeIceTextureTests` for the shared projection. Compiler checks have passed; these new tests still need execution while the Editor is open.
4. Preview from walking and aim views. Check repeated tile joins, snow grains, cap sides, sunlit/shadowed faces and readable gameplay cues. Tune the new PowderSnow material's Tiling, Normal Map strength, Base Color and Smoothness as desired. Rerun/Undo/Redo should preserve earlier authoring and leave ice unchanged.
5. Confirm L3 and Ending remain enabled in the existing Build Settings order. Leave Play Mode, review/save L3_Lake and report completion so the generated materials, mesh copies, imports and Editor.log can be verified before commit/PR.

## Generation prompt (verbatim)

```text
Use case: photorealistic-natural. Asset type: original seamless tileable 2D albedo texture for a Unity snow material on snow banks, snow hills, snow-covered blocks and tree snow caps. Generate one square edge-to-edge orthographic top-down surface scan of clean fresh compact powder snow. Match the appearance of fine natural snow crystals: densely packed delicate irregular white grains, tiny frosty crystalline specks, soft pale cool-gray/cyan interstitial variation, subtle gentle fine clumping and shallow powder undulation. Predominantly white and off-white, with low contrast and delicate cool shadows intrinsic only to the tiny grains. Neutral even diffuse illumination suitable for albedo, no directional sunlight, cast shadows, baked specular sparkles, glare or surrounding scene. Original surface pattern, not a copy of any photograph. No ice cracks, stones, footprints, tracks, dirt, objects, borders, text, logos, watermark or strong central feature. Uniform detail and brightness across all four edges, which should match seamlessly when repeated. Keep the fine material texture realistic and readable but restrained, so it works on stylized 3D game snow geometry; a tile represents approximately 1.5 by 1.5 metres. Opaque, high resolution, preferably 2048 by 2048.
```

Generation mode: built-in ImageGen, opaque background, new original image; no CLI/API key or bitmap postprocessing. The selected asset was copied into the workspace; its original remains in the Codex generated-images folder. The prompt requested preferably2048-square; the returned image is1254-square. Final tiling/lighting acceptance belongs in Unity.
