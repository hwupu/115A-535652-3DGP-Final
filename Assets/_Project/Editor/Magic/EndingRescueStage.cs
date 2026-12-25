using UnityEditor;
using UnityEngine;
using static Project3DGP.EditorTools.LakeArtMaterials;

namespace Project3DGP.EditorTools
{
    /// <summary>Scene-only set for the rescue. No gameplay ball, timer or player controls.</summary>
    internal static class EndingRescueStage
    {
        const string Project = "Assets/_Project/";

        internal static void Build(Transform root, SerializedObject data)
        {
            void Bind(string field, Object value) => data.FindProperty(field).objectReferenceValue = value;
            var camera = Child(root, "Rescue Camera", new Vector3(0, 1.36f, -9)).gameObject.AddComponent<Camera>();
            camera.depth = 1;
            camera.fieldOfView = 32;
            camera.farClipPlane = 60;
            camera.gameObject.AddComponent<Skybox>().material = MaterialAt("LakeArt/Twilight");
            Bind("stageCamera", camera);

            var set = Child(root, "Frozen Lake", Vector3.zero);
            Box(set, "Ice", "LakeIceTexture/GroundIce", new Vector3(0, -0.1f, 0), new Vector3(24, 0.2f, 15));
            for (int i = -4; i <= 4; i++)
            {
                float height = 1.5f + Mathf.Abs(i * 17 % 5) * 0.56f;
                Mesh(set, "Snow bank", LakeLandscapeAssets.Hill, LakeLandscapeAssets.Snow,
                    new Vector3(i * 3f, -0.45f, 7f), new Vector3(4, height, 4));
            }
            foreach (float x in new[] { -6.1f, -4.8f, -3.3f, 2.6f, 4.4f, 5.9f })
            {
                var tree = (GameObject)PrefabUtility.InstantiatePrefab(KenneyPrefabsMenu.Load("Platformer", "tree-pine"), set);
                tree.transform.localPosition = new Vector3(x, 0f, 4.6f);
                tree.transform.localScale = Vector3.one * (0.4f + Mathf.Abs(x) * 0.13f);
                var bounds = KenneyPrefabsMenu.LocalBounds(tree.transform, tree);
                for (int tier = 0; tier < 3; tier++)
                    Mesh(tree.transform, "Snow", LakeLandscapeAssets.Cone, LakeLandscapeAssets.Snow,
                        new Vector3(bounds.center.x, bounds.min.y + bounds.size.y * (0.38f + tier * 0.17f), bounds.center.z),
                        Vector3.Scale(bounds.size, new Vector3(0.95f - tier * 0.24f, 0.29f, 0.95f - tier * 0.24f)));
            }

            var tower = Child(set, "Tower", new Vector3(-0.4f, 0, 0.2f));
            foreach (int side in new[] { -1, 1 })
            {
                Box(tower, "Pillar", "LakeGraniteTexture/GrayGranite", new Vector3(side * 1.04f, 1.2f, 0.45f), new Vector3(0.34f, 2.4f, 1.1f));
                Box(tower, "Lamp", "LakeArt/Lantern", new Vector3(side * 1.04f, 1.68f, -0.14f), new Vector3(0.18f, 0.32f, 0.12f));
            }
            Box(tower, "Lintel", "LakeGraniteTexture/GrayGranite", new Vector3(0, 2.37f, 0.48f), new Vector3(2.68f, 0.55f, 1.3f));
            Box(tower, "Snow", "LakeSnowTexture/PowderSnow", new Vector3(0, 2.72f, 0.48f), new Vector3(2.87f, 0.16f, 1.48f));
            Mesh(tower, "Roof", LakeLandscapeAssets.Cone, LakeLandscapeAssets.DeepIce, new Vector3(0, 2.79f, 0.48f), new Vector3(3, 1.1f, 2));
            var gate = Child(tower, "Gate", Vector3.zero);
            foreach (float x in new[] { -0.68f, -0.4f, 0.4f, 0.68f })
                Box(gate, "Bar", "LakeArt/Steel", new Vector3(x, 1.05f, 0), new Vector3(0.085f, 2.1f, 0.1f));
            Box(gate, "Rail", "LakeArt/Amber", new Vector3(0, 0.24f, 0), new Vector3(1.8f, 0.1f, 0.12f));
            Box(gate, "Lock", "LakeArt/Lantern", new Vector3(0, 1.95f, -0.16f), Vector3.one * 0.32f)
                .localRotation = Quaternion.Euler(0, 0, 45);
            Bind("gate", gate);

            var light = Child(root, "Warm key", new Vector3(-1, 2.45f, -2.1f)).gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.85f, 0.68f);
            light.range = 9f;
            light.intensity = 7f;

            var golf = Require<GameObject>(Project + "Prefabs/Shared/GolfBall.prefab");
            Bind("ball", Mesh(root, "Ball", golf.GetComponent<MeshFilter>().sharedMesh, golf.GetComponent<MeshRenderer>().sharedMaterial,
                new Vector3(-4.9f, 0.2f, -1f), Vector3.one * 0.3f));
            Actor("Hamster", "hero", new Vector3(-3.12f, 0, -0.48f), 132f);
            Actor("Cat", "cat", new Vector3(1.23f, 0, 0), 215f);
            Actor("Princess", "princess", new Vector3(-0.4f, 0, 1.15f), 180f);
            Bind("sparks", Effect(root, "ImpactSparks", new Vector3(-0.4f, 1.95f, -0.24f)));
            Bind("confetti", Effect(root, "Confetti", new Vector3(-2.38f, 1.4f, -0.6f)));
            var chime = root.gameObject.AddComponent<AudioSource>();
            chime.playOnAwake = false;
            chime.clip = Require<AudioClip>(Project + "Audio/RescueChime.wav");
            chime.volume = 0.6f;
            Bind("chime", chime);

            void Actor(string prefab, string role, Vector3 position, float yaw)
            {
                var actor = (GameObject)PrefabUtility.InstantiatePrefab(Require<GameObject>(Project + "Prefabs/Characters/" + prefab + ".prefab"), root);
                actor.transform.SetLocalPositionAndRotation(position, Quaternion.Euler(0, yaw, 0));
                var animator = actor.GetComponentInChildren<Animator>(true);
                animator.updateMode = AnimatorUpdateMode.UnscaledTime;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                Bind(role + "Animator", animator);
                if (role != "hero") Bind(role, actor.transform);
            }
        }

        static ParticleSystem Effect(Transform parent, string name, Vector3 position)
        {
            var fx = (GameObject)PrefabUtility.InstantiatePrefab(Require<GameObject>(Project + "Prefabs/FX/FX_" + name + ".prefab"), parent);
            fx.transform.localPosition = position;
            var system = fx.GetComponent<ParticleSystem>();
            var main = system.main;
            main.useUnscaledTime = true;
            main.playOnAwake = false;
            return system;
        }

        static Material MaterialAt(string path) => Require<Material>(Project + "Materials/" + path + ".mat");

        static Transform Child(Transform parent, string name, Vector3 position)
        {
            var child = new GameObject(name).transform;
            child.SetParent(parent, false);
            child.localPosition = position;
            return child;
        }

        static Transform Box(Transform parent, string name, string material, Vector3 position, Vector3 size) =>
            Mesh(parent, name, Resources.GetBuiltinResource<Mesh>("Cube.fbx"), MaterialAt(material), position, size);

        static Transform Mesh(Transform parent, string name, Mesh mesh, Material material, Vector3 position, Vector3 size)
        {
            var child = Child(parent, name, position);
            child.localScale = size;
            child.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            child.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
            return child;
        }
    }
}
