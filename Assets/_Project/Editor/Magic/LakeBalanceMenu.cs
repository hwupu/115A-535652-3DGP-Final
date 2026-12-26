using System.Linq;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Levels.Lake;
using Project3DGP.Game.Scoring;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    public static class LakeBalanceMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Apply Balance and Finish", priority = MagicMenuUtil.LevelPriority + 56)]
        public static void Apply()
        {
            var scene = SceneManager.GetActiveScene();
            if (!LakePlayableSetupMenu.CanRun(scene))
            {
                if (!Application.isBatchMode)
                    EditorUtility.DisplayDialog("Lake setup did not run",
                        "No changes were made. Stop Play mode, exit Prefab Mode and open only L3_Lake. " +
                        "Run Lake: Apply Balance and Finish again, then save the scene before playing.", "OK");
                return;
            }
            var levels = LakePlayableSetupMenu.InScene<LevelManager>(scene);
            var cups = LakePlayableSetupMenu.InScene<Cup>(scene);
            var surfaces = LakePlayableSetupMenu.InScene<LakeBallSnow>(scene);
            if (levels.Count != 1 || cups.Count != 1 || surfaces.Count != 1 || levels[0].Ball == null ||
                levels[0].DangerManager == null || levels[0].Avatar == null ||
                !levels[0].Avatar.TryGetComponent<CharacterController>(out _))
            {
                Debug.LogWarning("[Magic] Check Lake level systems, avatar, cup and snow landing first.");
                return;
            }

            AudioClip Clip(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Project/Audio/Lake" + name + ".wav");
            var ice = new[] { Clip("IceStep1"), Clip("IceStep2") };
            var snow = new[] { Clip("SnowStep1"), Clip("SnowStep2") };
            var win = Clip("Victory");
            if (win == null || ice.Concat(snow).Any(c => c == null))
            {
                Debug.LogWarning("[Magic] Missing Lake step or victory clips. Check the Audio folder and Git LFS.");
                return;
            }

            Undo.IncrementCurrentGroup();
            var group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Apply Frozen Lake balance and finish");
            var level = levels[0];
            var config = new SerializedObject(level.DangerManager).FindProperty("config").objectReferenceValue as DangerConfig;
            if (config != null && AssetDatabase.GetAssetPath(config) == DangerConfigsMenu.Folder + "/L3_Lake.asset" &&
                config.StartSeconds == 180f)
            {
                Undo.RecordObject(config, "Increase Frozen Lake budget");
                config.StartSeconds = 216f;
                EditorUtility.SetDirty(config);
                AssetDatabase.SaveAssetIfDirty(config);
                MagicMenuUtil.Log("Lake start time increased from 180 to 216 seconds. Shot cost and thresholds kept.");
            }
            else
                MagicMenuUtil.Log("Kept existing Lake timer. Check Start Seconds is 216 on the intended config.");

            var avatar = level.Avatar.gameObject;
            if (!avatar.TryGetComponent<LakeFootsteps>(out var steps))
                steps = Undo.AddComponent<LakeFootsteps>(avatar);
            var stepFields = new SerializedObject(steps);
            Fill(stepFields, "surfaces", surfaces[0]);
            FillClips(stepFields, "ice", ice);
            FillClips(stepFields, "snow", snow);
            stepFields.ApplyModifiedProperties();

            var cup = cups[0].gameObject;
            if (!cup.TryGetComponent<LakeHoleFinish>(out var finish))
                finish = Undo.AddComponent<LakeHoleFinish>(cup);
            var fields = new SerializedObject(finish);
            Fill(fields, "level", level);
            if (fields.FindProperty("confetti").objectReferenceValue == null)
            {
                // The cup is a flattened cylinder. Keep the burst under its unscaled parent.
                var burst = (GameObject)PrefabUtility.InstantiatePrefab(ParticlePrefabs.Confetti, scene);
                burst.transform.SetParent(cup.transform.parent, false);
                burst.transform.position = cup.transform.position;
                Undo.RegisterCreatedObjectUndo(burst, "Add Lake confetti");
                Fill(fields, "confetti", burst.GetComponent<ParticleSystem>());
            }
            if (fields.FindProperty("victory").objectReferenceValue == null)
            {
                var source = Undo.AddComponent<AudioSource>(cup);
                source.playOnAwake = false;
                source.spatialBlend = 0f;
                source.volume = 0.65f;
                source.clip = win;
                Fill(fields, "victory", source);
            }
            fields.ApplyModifiedProperties();
            Undo.CollapseUndoOperations(group);
            EditorSceneManager.MarkSceneDirty(scene);
            MagicMenuUtil.Log("Lake footsteps and cup finish ready. Review and save L3_Lake.");
        }

        static void Fill(SerializedObject fields, string name, Object value)
        {
            var field = fields.FindProperty(name);
            if (field.objectReferenceValue == null) field.objectReferenceValue = value;
        }

        static void FillClips(SerializedObject fields, string name, AudioClip[] clips)
        {
            var list = fields.FindProperty(name).FindPropertyRelative("Clips");
            if (list.arraySize != 0) return;
            list.arraySize = clips.Length;
            for (int i = 0; i < clips.Length; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = clips[i];
        }
    }
}
