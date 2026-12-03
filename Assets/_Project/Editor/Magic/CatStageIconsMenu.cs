using System.IO;
using System.Linq;
using Project3DGP.Game.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Game > Render Cat Stage Icons (#74, PO 2026-12-03 "reuse the cat model"): the HUD stage icon (HudView,
    /// one sprite per DangerState) as Sir Grumblepaws' face, rendered from the rigged cat in the matching clip:
    ///   Stage_Normal = Asleep   Stage_Warning = Suspicious   Stage_Critical = Searching   Stage_Failed = Awake
    /// Each is the cat's head on a disc in the stage colour (green, yellow, orange, red), 256 px PNG sprites in
    /// UI/StageIcons. Rendered off-screen in a preview scene (nothing is added to the open scene); transparency comes
    /// from rendering on black and on white. PNGs are made once; Re-render Cat Stage Icons overwrites them in place
    /// (keeps their GUIDs, so the HUD slots stay). Then the open
    /// scene's HudView gets them in its empty Stage Sprites slots (run it in each level; Add HUD and Menus does it for
    /// new HUDs). The slot assignment is one Undo step; the scene is marked dirty, not saved.
    /// </summary>
    public static class CatStageIconsMenu
    {
        public const string Folder = "Assets/_Project/UI/StageIcons";
        const string CatPrefab = "Assets/_Project/Prefabs/Characters/Cat.prefab";
        const string CatModel = "Assets/_Project/Art/Characters/Cat/Cat.fbx";
        const int Size = 256;

        static readonly (string Name, string Clip, Color Color)[] Stages =
        {
            ("Normal", "Asleep", new Color(0.45f, 0.8f, 0.45f)),
            ("Warning", "Suspicious", new Color(1f, 0.8f, 0.2f)),
            ("Critical", "Searching", new Color(1f, 0.45f, 0.15f)),
            ("Failed", "Awake", new Color(0.85f, 0.15f, 0.15f)),
        };

        public static string IconPath(int stage) => $"{Folder}/Stage_{Stages[stage].Name}.png";

        [MenuItem(MagicMenuUtil.Root + "Game/Render Cat Stage Icons", priority = MagicMenuUtil.GamePriority + 30)]
        static void RenderAndAssign() => RenderAndAssign(false);

        // Overwrites the PNGs in place (same files, same GUIDs: the HUD slots keep pointing at them).
        [MenuItem(MagicMenuUtil.Root + "Game/Re-render Cat Stage Icons", priority = MagicMenuUtil.GamePriority + 31)]
        static void Rerender() => RenderAndAssign(true);

        static void RenderAndAssign(bool all)
        {
            var rendered = RenderMissing(all);
            var assigned = AssignTo(Object.FindAnyObjectByType<HudView>(FindObjectsInactive.Include));
            MagicMenuUtil.Log($"Cat stage icons: {rendered} rendered into {Folder}, {assigned} HUD slot(s) filled. Check the PNGs, then save the scene.");
        }

        /// <summary>Fills the HUD's empty Stage Sprites slots with the icons (if rendered). Returns how many.</summary>
        public static int AssignTo(HudView hud)
        {
            if (hud == null)
                return 0;
            var so = new SerializedObject(hud);
            var sprites = so.FindProperty("stageSprites");
            if (sprites.arraySize < Stages.Length)
                sprites.arraySize = Stages.Length;
            var count = 0;
            for (var i = 0; i < Stages.Length; i++)
            {
                var slot = sprites.GetArrayElementAtIndex(i);
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(IconPath(i));
                if (slot.objectReferenceValue != null || sprite == null)
                    continue;
                slot.objectReferenceValue = sprite;
                count++;
            }
            if (count > 0)
            {
                so.ApplyModifiedProperties();   // recorded for Undo
                EditorSceneManager.MarkSceneDirty(hud.gameObject.scene);
            }
            return count;
        }

        static int RenderMissing(bool all)
        {
            var missing = Enumerable.Range(0, Stages.Length).Where(i => all || !File.Exists(IconPath(i))).ToList();
            if (missing.Count == 0)
                return 0;
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CatPrefab);
            var clips = AssetDatabase.LoadAllAssetsAtPath(CatModel).OfType<AnimationClip>().ToArray();
            if (prefab == null || clips.Length == 0)
            {
                MagicMenuUtil.Log($"Missing {CatPrefab} or the clips in {CatModel}.");
                return 0;
            }
            MagicMenuUtil.EnsureFolder(Folder);

            var scene = EditorSceneManager.NewPreviewScene();
            var rendered = 0;
            try
            {
                var cat = Object.Instantiate(prefab);
                SceneManager.MoveGameObjectToScene(cat, scene);
                cat.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                var animator = cat.GetComponentInChildren<Animator>();
                if (animator != null)
                    animator.enabled = false;   // the clip is sampled by hand
                var poseRoot = animator != null ? animator.gameObject : cat;
                var head = cat.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Head");

                AddLight(scene, Quaternion.Euler(35f, 160f, 0f), 1.3f, new Color(1f, 0.96f, 0.88f));   // key, from the front
                AddLight(scene, Quaternion.Euler(10f, -60f, 0f), 0.6f, new Color(0.8f, 0.88f, 1f));    // fill
                var camera = NewCamera(scene);

                foreach (var i in missing)
                {
                    var clip = clips.FirstOrDefault(c => c.name == Stages[i].Clip);
                    if (clip != null)
                        clip.SampleAnimation(poseRoot, clip.length * 0.35f);
                    Frame(camera, cat, head);
                    var face = RenderWithAlpha(camera);
                    var png = Badge(face, Stages[i].Color).EncodeToPNG();
                    Object.DestroyImmediate(face);
                    File.WriteAllBytes(IconPath(i), png);
                    ImportAsSprite(IconPath(i));
                    MagicMenuUtil.Log($"Rendered {IconPath(i)} ({Stages[i].Clip})" + (clip == null ? " (clip missing: rest pose)" : ""));
                    rendered++;
                }
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
            return rendered;
        }

        static void AddLight(Scene scene, Quaternion rotation, float intensity, Color color)
        {
            var go = new GameObject("Light");
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.rotation = rotation;
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = intensity;
            light.color = color;
        }

        static Camera NewCamera(Scene scene)
        {
            var go = new GameObject("IconCamera");
            SceneManager.MoveGameObjectToScene(go, scene);
            var camera = go.AddComponent<Camera>();
            camera.scene = scene;
            camera.cameraType = CameraType.Preview;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.fieldOfView = 30f;
            camera.nearClipPlane = 0.01f;
            camera.farClipPlane = 50f;
            camera.allowHDR = false;
            camera.allowMSAA = true;
            camera.enabled = false;
            return camera;
        }

        // In front of the cat (its +Z), a little above, looking at the head. The head is measured in the sampled pose:
        // the skinned vertices driven mostly by the Head bone or a bone under it (ears). The head fills about 70 % of
        // the picture, so the stage colour shows around it. No head bone: the top third of the cat.
        static void Frame(Camera camera, GameObject cat, Transform head)
        {
            var bounds = new Bounds(cat.transform.position, Vector3.zero);
            foreach (var r in cat.GetComponentsInChildren<Renderer>())
                bounds.Encapsulate(r.bounds);
            var height = Mathf.Max(bounds.size.y, 0.1f);
            var headBounds = head != null ? HeadBounds(cat, head) : null;
            var target = headBounds?.center ?? bounds.center + Vector3.up * height * 0.3f;
            var radius = headBounds != null ? headBounds.Value.extents.magnitude * 0.85f : height * 0.3f;
            var distance = radius / Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            var direction = (cat.transform.forward + Vector3.up * 0.25f).normalized;
            camera.transform.position = target + direction * distance;
            camera.transform.LookAt(target);
        }

        static Bounds? HeadBounds(GameObject cat, Transform head)
        {
            Bounds? result = null;
            var baked = new Mesh();
            foreach (var skin in cat.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                if (skin.sharedMesh == null)
                    continue;
                var headBones = skin.bones.Select(b => b != null && b.IsChildOf(head)).ToArray();
                var weights = skin.sharedMesh.boneWeights;
                skin.BakeMesh(baked, true);   // world-scaled, in the renderer's space
                var vertices = baked.vertices;
                var toWorld = Matrix4x4.TRS(skin.transform.position, skin.transform.rotation, Vector3.one);
                for (var i = 0; i < vertices.Length && i < weights.Length; i++)
                {
                    var bone = weights[i].boneIndex0;
                    if (bone < 0 || bone >= headBones.Length || !headBones[bone])
                        continue;
                    var p = toWorld.MultiplyPoint3x4(vertices[i]);
                    if (result == null)
                        result = new Bounds(p, Vector3.zero);
                    else
                    {
                        var copy = result.Value;
                        copy.Encapsulate(p);
                        result = copy;
                    }
                }
            }
            Object.DestroyImmediate(baked);
            return result;
        }

        // Renders on black and on white: where they differ the background shows through, which gives the alpha.
        static Texture2D RenderWithAlpha(Camera camera)
        {
            var onBlack = Render(camera, Color.black);
            var onWhite = Render(camera, Color.white);
            var result = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            var b = onBlack.GetPixels();
            var w = onWhite.GetPixels();
            var pixels = new Color[b.Length];
            for (var i = 0; i < b.Length; i++)
            {
                var alpha = Mathf.Clamp01(1f - ((w[i].r - b[i].r) + (w[i].g - b[i].g) + (w[i].b - b[i].b)) / 3f);
                var color = alpha > 0.001f ? b[i] / alpha : Color.clear;   // un-premultiply (black background)
                color.a = alpha;
                pixels[i] = color;
            }
            result.SetPixels(pixels);
            result.Apply();
            Object.DestroyImmediate(onBlack);
            Object.DestroyImmediate(onWhite);
            return result;
        }

        static Texture2D Render(Camera camera, Color background)
        {
            var target = RenderTexture.GetTemporary(Size, Size, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            camera.backgroundColor = background;
            camera.targetTexture = target;
            camera.Render();
            var previous = RenderTexture.active;
            RenderTexture.active = target;
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            texture.ReadPixels(new Rect(0, 0, Size, Size), 0, 0);
            texture.Apply();
            RenderTexture.active = previous;
            camera.targetTexture = null;
            RenderTexture.ReleaseTemporary(target);
            return texture;
        }

        // A round badge: a disc in the stage colour with a darker rim, the face on top, nothing outside the disc.
        static Texture2D Badge(Texture2D face, Color color)
        {
            var badge = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            var pixels = face.GetPixels();
            var centre = (Size - 1) / 2f;
            var radius = Size / 2f - 2f;
            var rim = color * 0.6f;
            for (var y = 0; y < Size; y++)
            for (var x = 0; x < Size; x++)
            {
                var i = y * Size + x;
                var d = Vector2.Distance(new Vector2(x, y), new Vector2(centre, centre));
                var inside = Mathf.Clamp01(radius - d);   // 1 px soft edge
                var back = d > radius - 8f ? rim : Color.Lerp(color, Color.white, 0.25f * (1f - d / radius));
                var c = Color.Lerp(back, pixels[i], pixels[i].a);
                c.a = inside;
                pixels[i] = c;
            }
            badge.SetPixels(pixels);
            badge.Apply();
            return badge;
        }

        static void ImportAsSprite(string path)
        {
            AssetDatabase.ImportAsset(path);
            if (AssetImporter.GetAtPath(path) is TextureImporter importer)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
        }
    }
}
