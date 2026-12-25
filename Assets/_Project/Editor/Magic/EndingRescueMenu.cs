using System.Linq;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Levels.Lake;
using Project3DGP.Game.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Project3DGP.EditorTools
{
    public static class EndingRescueMenu
    {
        const string Command = "Add Ending Rescue and Credits";
        static readonly Color Navy = new(0.045f, 0.09f, 0.2f);
        static readonly Color Gold = new(1f, 0.82f, 0.37f);

        [MenuItem(MagicMenuUtil.Root + "Scenes/" + Command, priority = MagicMenuUtil.ScenesPriority + 6)]
        public static void Add()
        {
            var scene = EditorSceneManager.GetActiveScene();
            var roots = scene.GetRootGameObjects();
            var results = roots.Select(r => r.GetComponent<EndingView>()).FirstOrDefault(v => v != null);
            if (scene.name != GameScenes.Ending || !results || !results.GetComponentInChildren<CharacterStageView>(true))
            {
                MagicMenuUtil.Log("Open Ending with its Ending UI and Ending Victory Stage first.");
                return;
            }

            bool rescue = roots.All(r => !r.GetComponent<EndingRescue>() && r.name != "Rescue");
            bool credits = roots.All(r => !r.GetComponent<EndingCredits>() && r.name != "Credits") &&
                           !results.transform.Find("Credits");
            if (!rescue && !credits)
            {
                MagicMenuUtil.Log("Skipped existing Ending rescue and credits.");
                return;
            }

            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName(Command);
            try
            {
                var style = results.transform.Find("Main menu").GetComponent<Image>();
                var font = results.transform.Find("Title").GetComponent<Text>().font;
                if (rescue)
                {
                    var root = new GameObject("Rescue");
                    Undo.RegisterCreatedObjectUndo(root, Command);
                    var view = root.AddComponent<EndingRescue>();
                    var controls = GameUiBuilder.NewCanvas("Rescue controls", 1);
                    controls.transform.SetParent(root.transform, false);
                    var strip = Rect(controls.transform, "Dialogue", new Vector2(0, 0), Vector2.right, new Vector2(0, 60), new Vector2(0, 120));
                    strip.gameObject.AddComponent<Image>().color = Navy;
                    var line = Label(strip, "Caption", "One last shot at the lock...", font, 44);
                    line.rectTransform.offsetMax = new Vector2(-205, 0);
                    ButtonAt(strip, "Skip", style, new Vector2(1, 0.5f), new Vector2(-128, 0), view.Finish);

                    var data = new SerializedObject(view);
                    data.FindProperty("results").objectReferenceValue = results.gameObject;
                    data.FindProperty("caption").objectReferenceValue = line;
                    EndingRescueStage.Build(root.transform, data);
                    data.ApplyModifiedPropertiesWithoutUndo();
                    MagicMenuUtil.Log("Added Rescue with the gate, chase and Skip control.");
                }
                if (credits) AddCredits(results, font, style);
                Undo.CollapseUndoOperations(group);
                EditorSceneManager.MarkSceneDirty(scene);
                MagicMenuUtil.Log("Save Ending and press Play.");
            }
            catch
            {
                Undo.RevertAllDownToGroup(group);
                throw;
            }
        }

        static void AddCredits(EndingView results, Font font, Image style)
        {
            var panel = GameUiBuilder.NewCanvas("Credits", 1);
            panel.SetActive(false);
            Undo.RegisterCreatedObjectUndo(panel, Command);
            var credits = panel.AddComponent<EndingCredits>();
            var background = Rect(panel.transform, "Backdrop", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            background.gameObject.AddComponent<Image>().color = Navy;
            var title = Rect(background, "Header", Vector2.up, Vector2.one, new Vector2(0, -75), new Vector2(0, 120));
            Label(title, "Title", "Credits", font, 64).color = Gold;
            ButtonAt(background, "Back", style, Vector2.one, new Vector2(-150, -75), credits.Back);

            var viewport = Rect(background, "Register", Vector2.zero, Vector2.one, new Vector2(0, -48), new Vector2(-240, -196));
            viewport.gameObject.AddComponent<RectMask2D>();
            var scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 55f;
            var entries = Label(viewport, "Entries", "", Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"), 30);
            entries.alignment = TextAnchor.UpperLeft;
            entries.lineSpacing = 1.1f;
            var content = entries.rectTransform;
            content.anchorMin = Vector2.up;
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            entries.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.content = content;

            var track = Rect(background, "Track", Vector2.right, Vector2.one, new Vector2(-70, -48), new Vector2(18, -196));
            track.gameObject.AddComponent<Image>().color = new Color(1, 1, 1, 0.15f);
            var handle = Rect(track, "Handle", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var thumb = handle.gameObject.AddComponent<Image>();
            thumb.color = Gold;
            var bar = track.gameObject.AddComponent<Scrollbar>();
            bar.targetGraphic = thumb;
            bar.handleRect = handle;
            bar.direction = Scrollbar.Direction.BottomToTop;
            scroll.verticalScrollbar = bar;

            var data = new SerializedObject(credits);
            data.FindProperty("results").objectReferenceValue = results.gameObject;
            data.FindProperty("scroll").objectReferenceValue = scroll;
            data.FindProperty("entries").objectReferenceValue = entries;
            data.ApplyModifiedPropertiesWithoutUndo();
            var open = ButtonAt(results.transform, "Credits", style, new Vector2(0.5f, 0f), new Vector2(0, 60), credits.Open);
            Undo.RegisterCreatedObjectUndo(open.gameObject, Command);
            MagicMenuUtil.Log("Added Credits button and scrollable CREDITS.md panel.");
        }

        static RectTransform Rect(Transform parent, string name, Vector2 min, Vector2 max, Vector2 position, Vector2 size)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return rect;
        }

        static Text Label(Transform parent, string name, string value, Font font, int size)
        {
            var text = Rect(parent, name, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject.AddComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.text = value;
            text.raycastTarget = false;
            return text;
        }

        static Button ButtonAt(Transform parent, string title, Image style, Vector2 anchor, Vector2 position, UnityAction action)
        {
            var rect = Rect(parent, title, anchor, anchor, position, new Vector2(192, 64));
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = style.sprite;
            image.type = style.type;
            image.pixelsPerUnitMultiplier = style.pixelsPerUnitMultiplier;
            var label = Label(rect, "Label", title, style.GetComponentInChildren<Text>().font, 33);
            label.color = Navy;
            label.rectTransform.anchoredPosition = new Vector2(0, 5);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            UnityEventTools.AddPersistentListener(button.onClick, action);
            return button;
        }
    }
}
