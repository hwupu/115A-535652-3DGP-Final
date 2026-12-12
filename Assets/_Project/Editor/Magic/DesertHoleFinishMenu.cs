using Project3DGP.Game.Effects;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Desert;
using Project3DGP.Game.Scoring;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Level > Desert: Add Hole Finish (#75). On Gameplay/Goal/Cup:
    ///   DesertHoleFinish   the ball sinks into the hole and the fanfare plays (cup, ball, win sound filled in)
    ///   BallTriggerEffect  + Gameplay/Effects/FX_Confetti at the cup: the shared L1 confetti burst
    /// Only what is missing; an assigned field is never replaced. One Undo step; the scene is marked dirty, not saved.
    /// </summary>
    public static class DesertHoleFinishMenu
    {
        const string WinSoundPath = "Assets/ThirdParty/Freesound/sfx_fanfare_580310.mp3";

        [MenuItem(DesertMenuUtil.MenuPrefix + "Add Hole Finish (sink, fanfare, confetti)", priority = DesertMenuUtil.Priority + 1)]
        static void Add()
        {
            if (DesertMenuUtil.OpenDesertScene() is not { } scene)
                return;
            var cupObject = LevelSkeleton.Find(scene, "Gameplay/Goal/Cup");
            if (cupObject == null || !cupObject.TryGetComponent(out Cup cup))
            {
                MagicMenuUtil.Log("No Gameplay/Goal/Cup with a Cup: run Magic > Level > Add Cup, Goals and Score first.");
                return;
            }

            Undo.SetCurrentGroupName("Add Desert Hole Finish");
            var undoGroup = Undo.GetCurrentGroup();

            // Sink + fanfare.
            if (!cupObject.TryGetComponent(out DesertHoleFinish finish))
            {
                finish = Undo.AddComponent<DesertHoleFinish>(cupObject);
                MagicMenuUtil.Log("Added DesertHoleFinish on Gameplay/Goal/Cup");
            }
            var serialized = new SerializedObject(finish);
            DesertMenuUtil.FillIfEmpty(serialized, "cup", cup);
            DesertMenuUtil.FillIfEmpty(serialized, "ball", Object.FindAnyObjectByType<GolfBall>(FindObjectsInactive.Include));
            DesertMenuUtil.FillIfEmpty(serialized, "winSound", AssetDatabase.LoadAssetAtPath<AudioClip>(WinSoundPath));
            serialized.ApplyModifiedProperties();

            // Confetti, like L1 (GardenParticlesMenu): one burst where the ball enters the cup trigger.
            if (cupObject.GetComponent<BallTriggerEffect>() != null)
                MagicMenuUtil.Log("Gameplay/Goal/Cup already has its confetti (BallTriggerEffect)");
            else if (!cupObject.TryGetComponent(out Collider trigger) || !trigger.isTrigger)
                MagicMenuUtil.Log("Gameplay/Goal/Cup has no trigger collider: confetti skipped.");
            else
            {
                var effects = DesertMenuUtil.Ensure(scene, "Gameplay", "Effects");
                var confetti = (GameObject)PrefabUtility.InstantiatePrefab(ParticlePrefabs.Confetti, scene);
                confetti.transform.SetParent(effects, false);
                confetti.transform.position = cupObject.transform.position;
                Undo.RegisterCreatedObjectUndo(confetti, "Add FX_Confetti");
                var effect = new SerializedObject(Undo.AddComponent<BallTriggerEffect>(cupObject));
                effect.FindProperty("effect").objectReferenceValue = confetti.GetComponent<ParticleSystem>();
                effect.ApplyModifiedProperties();
                MagicMenuUtil.Log("Added the confetti (Gameplay/Effects/FX_Confetti + BallTriggerEffect on the Cup)");
            }

            Undo.CollapseUndoOperations(undoGroup);
            EditorSceneManager.MarkSceneDirty(scene);
            MagicMenuUtil.Log("Hole finish ready. Save the scene.");
        }
    }
}
