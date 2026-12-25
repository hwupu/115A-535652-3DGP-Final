using System;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Project3DGP.Game.Levels.Lake
{
    /// <summary>Read the same four-column register in Editor play and desktop builds.</summary>
    public sealed class EndingCredits : MonoBehaviour
    {
        public const string FileName = "CREDITS.md";
        [SerializeField] GameObject results;
        [SerializeField] ScrollRect scroll;
        [SerializeField] Text entries;

        public void Open()
        {
            results.SetActive(false);
            gameObject.SetActive(true);
        }

        public void Back()
        {
            gameObject.SetActive(false);
            results.SetActive(true);
        }

        void OnEnable()
        {
            string folder = Application.isEditor ? Path.GetDirectoryName(Application.dataPath) : Application.streamingAssetsPath;
            try
            {
                entries.text = Format(File.ReadAllText(Path.Combine(folder, FileName)));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Debug.LogWarning($"Could not read {FileName}: {ex.Message}", this);
                entries.text = "Credits unavailable. Please see CREDITS.md.";
            }
            Canvas.ForceUpdateCanvases();
            scroll.StopMovement();
            scroll.verticalNormalizedPosition = 1f;
        }

        void Update()
        {
            var keys = Keyboard.current;
            if (keys == null) return;
            if (keys.escapeKey.wasPressedThisFrame) Back();
            int direction = (keys.upArrowKey.isPressed ? 1 : 0) - (keys.downArrowKey.isPressed ? 1 : 0);
            if (direction != 0)
            {
                float range = Mathf.Max(1f, scroll.content.rect.height - scroll.viewport.rect.height);
                scroll.verticalNormalizedPosition = Mathf.Clamp01(scroll.verticalNormalizedPosition +
                    direction * 600f * Time.unscaledDeltaTime / range);
            }
        }

        internal static string Format(string markdown)
        {
            var text = new StringBuilder();
            foreach (var line in markdown.Split('\n'))
            {
                var row = line.Trim();
                if (!row.StartsWith("|")) continue;
                var cells = row.Trim('|').Split('|');
                if (cells.Length != 4) continue;
                string asset = cells[0].Trim();
                if (asset == "Asset" || asset.StartsWith("---")) continue;
                text.Append("<color=#FFD679><b>").Append(asset).AppendLine("</b></color>");
                text.Append(cells[1].Trim()).Append("  •  ").AppendLine(cells[3].Trim());
                text.Append("<color=#B4DDF7>").Append(cells[2].Trim()).AppendLine("</color>").AppendLine();
            }
            return text.Length > 0 ? text.ToString() : "Credits unavailable. Please see CREDITS.md.";
        }
    }
}
