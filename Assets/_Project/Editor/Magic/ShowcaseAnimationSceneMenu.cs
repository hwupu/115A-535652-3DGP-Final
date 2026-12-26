using System.Collections.Generic;
using System.Linq;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Player;
using Project3DGP.Game.Showcase;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Showcase > Build Character Animations Scene (#54): Scenes/Showcase/SC_Animations.unity, to record every
    /// animation clip of the five characters for the slides (hamster, princess, cat, sand golem, ice golem), sorted from
    /// the most eye-catching to the least (Clips below). The clips come from the states of each character's Animator
    /// Controller; a state that is not in the list is added at the end, so nothing is left out. AnimationShowcase plays them
    /// (Left / Right, P = tour). An existing scene is rebuilt only after a dialog.
    /// </summary>
    public static class ShowcaseAnimationSceneMenu
    {
        const string SceneName = "SC_Animations";
        const string Characters = PlaceholderPrefabsMenu.Folder + "/Characters/";
        const string Hamster = "Hamster", Princess = "Princess", Cat = "Cat", Golem = "Sand golem", IceGolem = "Ice golem";

        // (character, Animator state, title, when the game plays it, club slot in the hand or -1), best first.
        static readonly (string Who, string State, string Title, string When, int Club)[] Clips =
        {
            (Hamster, "Swing_Hammer", "sledgehammer smash", "A shot with the sledgehammer.", 1),
            (Golem, "Kick", "kick", "The ball rests too close: he kicks it away.", -1),
            (Cat, "Awake", "awake", "The danger timer is full: the level is lost.", -1),
            (Hamster, "Celebrate", "celebrate", "The princess is rescued.", 0),
            (Princess, "Cheer", "cheer", "The princess is rescued.", -1),
            (IceGolem, "Kick", "kick", "The ball rests too close to the ice golem.", -1),
            (Hamster, "Swing_Club", "club swing", "A shot with the standard club.", 0),
            (Hamster, "Swing_Mysterious", "wand tap", "A shot with the mysterious tool.", 2),
            (Hamster, "Fail", "scared", "Time is up in a level.", 0),
            (Princess, "Scared", "scared", "She is held in the tower.", -1),
            (Cat, "Searching", "searching", "Danger bar at Critical: he looks for the hamster.", -1),
            (Hamster, "Victory", "victory", "On the results screen of the Ending.", 0),
            (Princess, "Victory", "victory", "On the results screen of the Ending.", -1),
            (Hamster, "Defeat", "defeat", "In the time-up dialog.", 0),
            (Princess, "Wave", "wave", "She slips free in the Ending.", -1),
            (Hamster, "Walk", "walk", "The hamster walks to the ball or to the portal.", 0),
            (Golem, "Walk", "walk", "Patrols his route, or walks to the ball.", -1),
            (IceGolem, "Walk", "walk", "Patrols his route, or walks to the ball.", -1),
            (Cat, "Suspicious", "suspicious", "Danger bar at Warning, a moment later.", -1),
            (Hamster, "Equip", "switch club", "The player picks another club.", 1),
            (Princess, "Walk", "walk", "She runs to the hamster in the Ending.", -1),
            (Cat, "Twitching", "twitching", "Danger bar at Warning.", -1),
            (Hamster, "Flinch", "flinch", "Extra clip: the game does not play it yet.", 0),
            (Hamster, "DefeatLoop", "defeat (loop)", "Stays down in the time-up dialog.", 0),
            (Hamster, "AimIdle", "aiming", "Stands at the ball and aims.", 0),
            (Cat, "Asleep", "asleep", "Most of the level, if the player is quick.", -1),
            (Hamster, "Idle", "idle", "Stands and waits.", 0),
            (Princess, "Idle", "idle", "Stands and waits.", -1),
            (Golem, "Idle", "idle", "Guards the end of his route.", -1),
            (IceGolem, "Idle", "idle", "Guards the first lever.", -1),
        };

        [MenuItem(MagicMenuUtil.Root + "Showcase/Build Character Animations Scene", priority = ShowcaseScenes.Priority + 3)]
        static void Build()
        {
            ClubProfilesMenu.CreateAll();
            PlaceholderPrefabsMenu.CreateAll();
            if (GolferAvatarPrefabMenu.Create() == null)
                return;
            if (!ShowcaseScenes.Open(SceneName, out var scene) ||
                !ShowcaseScenes.ConfirmRebuild(scene, SceneName, "Characters", "AnimationShowcase"))
                return;

            var root = new GameObject("Characters").transform;
            const float spacing = 60f;
            ShowcaseScenes.Ground(root, new Vector3(2f * spacing, 0f, 0f), 340f);
            Vector3 Spot(int index) => new(index * spacing, 0f, 0f);

            var avatar = ShowcaseScenes.Place(GolferAvatarPrefabMenu.AvatarPath, root, Spot(0), 180f).GetComponent<GolferAvatar>();
            var cast = new Dictionary<string, GameObject>
            {
                [Hamster] = avatar.gameObject,
                [Princess] = ShowcaseScenes.Place(Characters + "Princess.prefab", root, Spot(1), 180f),
                [Cat] = ShowcaseScenes.Place(Characters + "Cat.prefab", root, Spot(2), 180f),
            };
            using (var desert = new ShowcaseLevelProps(scene, "L2_Desert"))
                cast[Golem] = desert.Copy("Gameplay/Hazards/Golem", root, Spot(3));
            using (var lake = new ShowcaseLevelProps(scene, "L3_Lake"))
                cast[IceGolem] = lake.Copy("Gameplay/Hazards/GuardianPlaceholder", root, Spot(4));
            foreach (var golem in new[] { cast[Golem], cast[IceGolem] })
                if (golem != null) golem.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            var showcase = new GameObject("AnimationShowcase").AddComponent<AnimationShowcase>();
            var so = new SerializedObject(showcase);
            so.FindProperty("cameraTransform").objectReferenceValue = Camera.main.transform;
            so.FindProperty("golfer").objectReferenceValue = avatar;
            var list = so.FindProperty("entries");
            list.arraySize = 0;

            var stages = cast.Where(c => c.Value != null).ToDictionary(c => c.Key, c => Stage(c.Value));
            foreach (var clip in Clips)
                Add(list, stages, clip);
            // A clip that was added to a controller later.
            foreach (var (who, stage) in stages)
                foreach (var state in stage.States.Keys.Where(s => !Clips.Any(c => c.Who == who && c.State == s)).ToList())
                    Add(list, stages, (who, state, state, "", -1));
            so.ApplyModifiedPropertiesWithoutUndo();

            ShowcaseScenes.Save(scene, $"Built {SceneName}: {list.arraySize} clips. Press Play: Left / Right switch, Space replays, P tours, H hides the text. Saved.");
        }

        readonly struct CharacterStage
        {
            public readonly Animator Animator;
            public readonly Transform Focus;
            public readonly Vector3 View;
            public readonly Dictionary<string, AnimationClip> States;
            public CharacterStage(Animator animator, Transform focus, Vector3 view, Dictionary<string, AnimationClip> states)
            {
                Animator = animator; Focus = focus; View = view; States = states;
            }
        }

        // The character's clips by state name, and a camera view that fits its height (some room for raised arms and clubs).
        static CharacterStage Stage(GameObject character)
        {
            var animator = character.GetComponentInChildren<Animator>();
            var states = new Dictionary<string, AnimationClip>();
            var runtime = animator.runtimeAnimatorController;
            var controller = (runtime is AnimatorOverrideController over ? over.runtimeAnimatorController : runtime) as AnimatorController;
            if (controller != null)
                foreach (var child in controller.layers.SelectMany(layer => layer.stateMachine.states))
                    if (child.state.motion is AnimationClip clip)
                        states[child.state.name] = clip;
                    else
                        MagicMenuUtil.Log($"{character.name}: state {child.state.name} has no single clip (skipped)");

            var height = Mathf.Max(0.5f, ShowcaseScenes.WorldBounds(character).size.y);
            var focus = new GameObject($"Focus_{character.name}").transform;
            focus.SetParent(character.transform.parent, false);
            focus.position = character.transform.position + Vector3.up * (height * 0.55f);
            return new CharacterStage(animator, focus, new Vector3(height * 0.55f, height * 0.2f, -height * 1.35f), states);
        }

        static void Add(SerializedProperty list, Dictionary<string, CharacterStage> stages,
            (string Who, string State, string Title, string When, int Club) row)
        {
            if (!stages.TryGetValue(row.Who, out var stage) || !stage.States.TryGetValue(row.State, out var clip))
            {
                MagicMenuUtil.Log($"No clip {row.Who} / {row.State} (skipped)");
                return;
            }
            list.arraySize++;
            var item = list.GetArrayElementAtIndex(list.arraySize - 1);
            item.FindPropertyRelative("Character").stringValue = row.Who;
            item.FindPropertyRelative("Title").stringValue = row.Title;
            item.FindPropertyRelative("Trigger").stringValue = row.When;
            item.FindPropertyRelative("Animator").objectReferenceValue = stage.Animator;
            item.FindPropertyRelative("Clip").objectReferenceValue = clip;
            item.FindPropertyRelative("Tool").objectReferenceValue =
                row.Club >= 0 ? AssetDatabase.LoadAssetAtPath<ClubProfile>(ClubProfilesMenu.AllPaths[row.Club]) : null;
            item.FindPropertyRelative("Focus").objectReferenceValue = stage.Focus;
            item.FindPropertyRelative("ViewOffset").vector3Value = stage.View;
        }
    }
}
