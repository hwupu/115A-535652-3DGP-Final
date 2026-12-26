using System.Collections.Generic;
using UnityEngine;

namespace Project3DGP.Game.Showcase
{
    /// <summary>
    /// On-screen text for the recording scenes (slides, #54): a caption box at the bottom left (what you see + what
    /// triggers it in the game), a key help line at the top and an optional list on the left. Immediate-mode GUI, so the
    /// scenes need no canvas; the showcase components hide it with H for clean footage. Sizes follow the screen height
    /// (designed at 1080p).
    /// </summary>
    static class ShowcaseOverlay
    {
        static GUIStyle _title, _body, _help, _item, _header, _card;
        static float _builtForScale = -1f;

        static float Scale => Screen.height / 1080f;

        static void EnsureStyles()
        {
            if (Mathf.Approximately(_builtForScale, Scale))
                return;
            _builtForScale = Scale;
            _title = Style(40, FontStyle.Bold, Color.white);
            _body = Style(26, FontStyle.Normal, new Color(1f, 0.92f, 0.7f));
            _help = Style(20, FontStyle.Normal, new Color(1f, 1f, 1f, 0.85f));
            _item = Style(21, FontStyle.Normal, Color.white);
            _header = Style(21, FontStyle.Bold, new Color(0.6f, 0.9f, 1f));
            _card = Style(64, FontStyle.Bold, Color.white);
            _card.alignment = TextAnchor.MiddleCenter;
        }

        static GUIStyle Style(int size, FontStyle fontStyle, Color color)
        {
            var style = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(size * Scale), fontStyle = fontStyle, wordWrap = true };
            style.normal.textColor = color;
            return style;
        }

        /// <summary>Title + one or two lines of detail in a dark box at the bottom left.</summary>
        public static void Caption(string title, string body)
        {
            EnsureStyles();
            var s = Scale;
            var width = 900f * s;
            var bodyHeight = string.IsNullOrEmpty(body) ? 0f : _body.CalcHeight(new GUIContent(body), width - 40f * s);
            var height = 70f * s + bodyHeight + 20f * s;
            var box = new Rect(30f * s, Screen.height - height - 30f * s, width, height);
            Box(box);
            GUI.Label(new Rect(box.x + 20f * s, box.y + 12f * s, width - 40f * s, 56f * s), title, _title);
            if (bodyHeight > 0f)
                GUI.Label(new Rect(box.x + 20f * s, box.y + 66f * s, width - 40f * s, bodyHeight), body, _body);
        }

        /// <summary>Key help along the top edge.</summary>
        public static void Help(string text)
        {
            EnsureStyles();
            var s = Scale;
            var box = new Rect(30f * s, 20f * s, Screen.width - 60f * s, 40f * s);
            Box(box);
            GUI.Label(new Rect(box.x + 14f * s, box.y + 6f * s, box.width - 28f * s, box.height), text, _help);
        }

        /// <summary>A big centred title in the lower third (the trailer's level names).</summary>
        public static void Card(string text)
        {
            EnsureStyles();
            var box = new Rect(0f, Screen.height * 0.72f, Screen.width, 120f * Scale);
            Box(box);
            GUI.Label(box, text, _card);
        }

        /// <summary>
        /// A list on the left: lines starting with "#" are group headers; the selected line is highlighted. Shows a
        /// window of at most <paramref name="visible"/> lines around the selection.
        /// </summary>
        public static void List(IReadOnlyList<string> lines, int selected, int visible = 18)
        {
            EnsureStyles();
            var s = Scale;
            var first = Mathf.Clamp(selected - visible / 2, 0, Mathf.Max(0, lines.Count - visible));
            var count = Mathf.Min(visible, lines.Count - first);
            var lineHeight = 32f * s;
            var box = new Rect(30f * s, 80f * s, 560f * s, count * lineHeight + 20f * s);
            Box(box);
            for (var i = 0; i < count; i++)
            {
                var index = first + i;
                var line = lines[index];
                var rect = new Rect(box.x + 14f * s, box.y + 10f * s + i * lineHeight, box.width - 28f * s, lineHeight);
                if (index == selected)
                {
                    var previous = GUI.color;
                    GUI.color = new Color(1f, 0.8f, 0.2f, 0.6f);
                    GUI.DrawTexture(rect, Texture2D.whiteTexture);
                    GUI.color = previous;
                }
                if (line.StartsWith("#"))
                    GUI.Label(rect, line.Substring(1).Trim(), _header);
                else
                    GUI.Label(new Rect(rect.x + 16f * s, rect.y, rect.width - 16f * s, rect.height), line, _item);
            }
        }

        /// <summary>A horizontal level bar (0..1) above the caption: shows that a sound is playing.</summary>
        public static void Meter(float value01)
        {
            var s = Scale;
            var back = new Rect(30f * s, Screen.height - 250f * s, 900f * s, 22f * s);
            Box(back);
            var previous = GUI.color;
            GUI.color = Color.Lerp(new Color(0.4f, 0.9f, 0.4f), new Color(1f, 0.5f, 0.2f), value01);
            GUI.DrawTexture(new Rect(back.x + 4f * s, back.y + 4f * s, (back.width - 8f * s) * Mathf.Clamp01(value01), back.height - 8f * s), Texture2D.whiteTexture);
            GUI.color = previous;
        }

        static void Box(Rect rect)
        {
            var previous = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.6f);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}
