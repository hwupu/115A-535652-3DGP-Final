using Project3DGP.Game.Controls;
using Project3DGP.Game.Showcase;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Showcase > Build Autoplay Scene (#160): Scenes/Showcase/SC_Autoplay.unity, to record the trailer. Press
    /// Play: AutoplayShowcase loads the main menu, plays L1, L2 and L3 by itself and ends on the Ending. The scene
    /// holds only that object: everything you see is the real level scenes. If the scene already has one, nothing is added.
    /// </summary>
    public static class ShowcaseAutoplaySceneMenu
    {
        const string SceneName = "SC_Autoplay";

        [MenuItem(MagicMenuUtil.Root + "Showcase/Build Autoplay Scene (Trailer)", priority = ShowcaseScenes.Priority + 4)]
        static void Build()
        {
            if (GolfInputAssetMenu.Create() == null)
                return;
            if (!ShowcaseScenes.Open(SceneName, out var scene))
                return;
            if (Object.FindAnyObjectByType<AutoplayShowcase>(FindObjectsInactive.Include) != null)
            {
                MagicMenuUtil.Log($"Skipped: {SceneName} already has an AutoplayShowcase. Press Play to record.");
                return;
            }
            var so = new SerializedObject(new GameObject("AutoplayShowcase").AddComponent<AutoplayShowcase>());
            so.FindProperty("input").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GolfInput>(GolfInputAssetMenu.InputPath);
            so.ApplyModifiedPropertiesWithoutUndo();
            ShowcaseScenes.Save(scene, $"Built {SceneName}: press Play and record; the game plays itself. U = HUD, H = text, 1-4 = start at a level. Saved.");
        }
    }
}
