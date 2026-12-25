using Project3DGP.Game.Levels.Lake;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Attach manual emitters to the existing ball contact and fracture controllers.</summary>
    public static class LakeIceParticlesMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Add Ice Particles", priority = MagicMenuUtil.LevelPriority + 55)]
        static void Add()
        {
            var scene = SceneManager.GetActiveScene();
            if (!LakePlayableSetupMenu.CanRun(scene)) return;
            var snow = LakePlayableSetupMenu.InScene<LakeBallSnow>(scene);
            var danger = LakePlayableSetupMenu.InScene<LakeIceDanger>(scene);
            var solid = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/FX/ParticleSolid.mat");
            var ice = LakePlayerIceMotionMenu.CollectIceSurfaces(scene);
            if (snow.Count != 1 || danger.Count != 1 || LakeLandscapeAssets.Cone == null || solid == null || ice.Count == 0)
            {
                MagicMenuUtil.Log("Lake particles need one snow landing controller, one ice danger, solid ice, SnowCap and ParticleSolid. Run Lake: Build Playable Level.");
                return;
            }

            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Add Lake Ice Particles");
            try
            {
                var ball = new SerializedObject(snow[0]);
                var surfaces = ball.FindProperty("iceSurfaces");
                for (var i = 0; i < surfaces.arraySize; i++)
                    ice.Remove(surfaces.GetArrayElementAtIndex(i).objectReferenceValue as Collider);
                foreach (var collider in ice)
                    surfaces.GetArrayElementAtIndex(surfaces.arraySize++).objectReferenceValue = collider;
                ball.ApplyModifiedProperties();
                MagicMenuUtil.Log($"Lake skid: added {ice.Count} missing ice binding(s).");
                var skid = Ensure(snow[0], "skidTrail", "FX_IceSkid", solid, false);
                var chips = Ensure(danger[0], "crackChips", "FX_CrackChips", solid, true);
                if (ice.Count > 0 || skid || chips) EditorSceneManager.MarkSceneDirty(scene);
                MagicMenuUtil.Log("Lake ice particles: existing tuning preserved. Run Lake: Validate Playable Level and save L3_Lake.");
            }
            finally { Undo.CollapseUndoOperations(group); }
        }

        static bool Ensure(Component owner, string field, string name, Material material, bool chips)
        {
            var data = new SerializedObject(owner);
            var reference = data.FindProperty(field);
            if (reference.objectReferenceValue != null)
            {
                MagicMenuUtil.Log("Kept existing " + field + " assignment.");
                return false;
            }
            var child = owner.transform.Find(name);
            var created = child == null;
            if (created)
            {
                child = new GameObject(name).transform;
                child.SetParent(owner.transform, false);
            }
            if (!child.TryGetComponent<ParticleSystem>(out var particles))
            {
                particles = created ? child.gameObject.AddComponent<ParticleSystem>() : Undo.AddComponent<ParticleSystem>(child.gameObject);
                if (!created) Undo.RecordObjects(new Object[] { particles, child.GetComponent<ParticleSystemRenderer>() }, "Configure " + name);
                Configure(particles, material, chips);
            }
            if (created) Undo.RegisterCreatedObjectUndo(child.gameObject, "Create " + name);
            reference.objectReferenceValue = particles;
            data.ApplyModifiedProperties();
            MagicMenuUtil.Log((created ? "Created and wired " : "Wired existing ") + name);
            return true;
        }

        static void Configure(ParticleSystem particles, Material material, bool chips)
        {
            particles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = particles.main;
            main.playOnAwake = false;
            main.loop = false;
            main.useUnscaledTime = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            main.maxParticles = chips ? 144 : 64;
            main.startLifetime = chips ? new ParticleSystem.MinMaxCurve(0.32f, 0.56f) : new ParticleSystem.MinMaxCurve(0.24f, 0.4f);
            main.startSpeed = chips ? new ParticleSystem.MinMaxCurve(1.3f, 2.6f) : 0f;
            main.startSize = chips ? new ParticleSystem.MinMaxCurve(0.04f, 0.095f) : new ParticleSystem.MinMaxCurve(0.008f, 0.023f);
            main.startColor = new ParticleSystem.MinMaxGradient(chips ? new Color(0.18f, 0.58f, 0.86f) : new Color(0.55f, 0.9f, 1f), Color.white);
            var emission = particles.emission;
            emission.enabled = false;
            var shape = particles.shape;
            shape.enabled = chips;
            if (chips)
            {
                shape.shapeType = ParticleSystemShapeType.Cone;
                shape.rotation = new Vector3(-90f, 0f, 0f);
                shape.angle = 45f;
                shape.radius = 0.075f;
                main.gravityModifier = 1f;
                main.startSize3D = true;
                main.startSizeY = new ParticleSystem.MinMaxCurve(0.07f, 0.14f);
                main.startSizeZ = new ParticleSystem.MinMaxCurve(0.02f, 0.06f);
                main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI);
                var spin = particles.rotationOverLifetime;
                spin.enabled = true;
                spin.z = new ParticleSystem.MinMaxCurve(-8f, 8f);
            }
            var size = particles.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));
            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            if (chips)
            {
                renderer.renderMode = ParticleSystemRenderMode.Mesh;
                renderer.mesh = LakeLandscapeAssets.Cone;
            }
            else
            {
                renderer.renderMode = ParticleSystemRenderMode.Stretch;
                renderer.lengthScale = 3f;
                renderer.velocityScale = 0.24f;
            }
        }
    }
}
