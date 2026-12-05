using System.Collections.Generic;
using System.IO;
using Project3DGP.Core.Persistence;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project3DGP.MiniEx.Pongpat.SaveLoad
{
    /// <summary>Standalone controls and snapshot validation. No game assembly dependencies.</summary>
    public class SaveLoadDemo : MonoBehaviour
    {
        public const int SaveVersion = 1;
        [SerializeField] SaveLoadActor[] actors = new SaveLoadActor[0];

        SaveLoadState _initial;
        int _selected;
        bool _hasFocus = true;
        GUIStyle _labelStyle;
        Vector2 _scroll;

        // Inspection pause is independent of saved actor actions, so a loaded snapshot can be examined.
        public bool Paused { get; set; }
        public string Status { get; private set; } = "Ready. Save a snapshot, change the actors, then load it.";
        public string SavePath => Path.Combine(Application.persistentDataPath, "Pongpat4E1", "save.json");

        void Awake()
        {
            if (TryCapture(out var snapshot, out var error)) _initial = snapshot;
            else Status = error;
        }

        void OnApplicationFocus(bool focused) => _hasFocus = focused;

        void Update()
        {
            var keyboard = Keyboard.current;
            if (!_hasFocus) return;
            var input = Vector2.zero;
            if (keyboard != null)
            {
                // Returning avoids moving on the same frame as a restore, including a restore while walking.
                if (keyboard.f5Key.wasPressedThisFrame) { SaveGame(); return; }
                if (keyboard.f9Key.wasPressedThisFrame) { LoadGame(); return; }
                if (keyboard.rKey.wasPressedThisFrame) { ResetDemo(); return; }
                if (keyboard.pKey.wasPressedThisFrame) Paused = !Paused;
                if (keyboard.digit1Key.wasPressedThisFrame) _selected = 0;
                if (keyboard.digit2Key.wasPressedThisFrame && actors.Length > 1) _selected = 1;
                if (keyboard.digit3Key.wasPressedThisFrame && actors.Length > 2) _selected = 2;
                if (_selected < actors.Length && actors[_selected] != null)
                {
                    if (keyboard.leftBracketKey.wasPressedThisFrame) actors[_selected].WalkSpeed -= 0.5f;
                    if (keyboard.rightBracketKey.wasPressedThisFrame) actors[_selected].WalkSpeed += 0.5f;
                    if (keyboard.spaceKey.wasPressedThisFrame) actors[_selected].ToggleRest();
                }
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) input.y++;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) input.y--;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input.x++;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input.x--;
            }
            if (Paused) return;
            foreach (var actor in actors)
                if (actor != null) actor.Tick(Time.deltaTime, input);
        }

        public void SaveGame() => SaveTo(SavePath);
        public void LoadGame() => LoadFrom(SavePath);

        public bool SaveTo(string path)
        {
            if (!TryCapture(out var snapshot, out var error) ||
                !JsonFileStore.TrySave(path, snapshot, out error))
            {
                Status = "Save failed: " + error;
                return false;
            }
            Status = "Saved all " + actors.Length + " actors to " + path;
            return true;
        }

        public bool LoadFrom(string path)
        {
            if (!JsonFileStore.TryLoad<SaveLoadState>(path, out var snapshot, out var error) ||
                !TryRestore(snapshot, out error))
            {
                Status = "Load failed: " + error;
                return false;
            }
            Status = "Loaded positions, orientations, speeds and actions for all " + actors.Length + " actors.";
            return true;
        }

        public bool TryCapture(out SaveLoadState snapshot, out string error)
        {
            snapshot = null;
            if (!ValidateActors(out error)) return false;
            var states = new ActorState[actors.Length];
            for (var i = 0; i < actors.Length; i++)
            {
                states[i] = actors[i].CaptureState();
                if (!actors[i].CanRestore(states[i], out error)) return false;
            }
            snapshot = new SaveLoadState { Version = SaveVersion, Actors = states };
            return true;
        }

        public bool TryRestore(SaveLoadState snapshot, out string error)
        {
            error = "Unsupported or incomplete save file.";
            if (snapshot == null || snapshot.Version != SaveVersion || snapshot.Actors == null ||
                actors == null || snapshot.Actors.Length != actors.Length) return false;
            if (!ValidateActors(out error)) return false;

            // Match stable authored IDs, never hierarchy/array order or Unity instance IDs.
            var byId = new Dictionary<string, ActorState>();
            foreach (var state in snapshot.Actors)
            {
                if (state == null || string.IsNullOrWhiteSpace(state.Id) || byId.ContainsKey(state.Id))
                {
                    error = "Missing or duplicate actor ID in save file.";
                    return false;
                }
                byId.Add(state.Id, state);
            }
            foreach (var actor in actors)
            {
                if (!byId.TryGetValue(actor.ActorId, out var state))
                {
                    error = "Save file does not contain actor " + actor.ActorId + ".";
                    return false;
                }
                if (!actor.CanRestore(state, out error)) return false;
            }
            foreach (var actor in actors) actor.RestoreState(byId[actor.ActorId]);
            error = null;
            return true;
        }

        bool ValidateActors(out string error)
        {
            error = "Set up one player and at least two creatures with unique IDs using Magic > Mini-Exercises.";
            if (actors == null || actors.Length < 3) return false;
            var ids = new HashSet<string>();
            var players = 0;
            foreach (var actor in actors)
            {
                if (actor == null || string.IsNullOrWhiteSpace(actor.ActorId) || !ids.Add(actor.ActorId)) return false;
                if (actor.IsPlayer) players++;
            }
            if (players != 1) return false;
            error = null;
            return true;
        }

        public void ResetDemo()
        {
            if (!TryRestore(_initial, out var error)) { Status = "Reset failed: " + error; return; }
            Status = "Reset to the authored start. The save file is preserved.";
        }

        void OnGUI()
        {
            if (_labelStyle == null)
                _labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true };
            var width = Mathf.Max(180f, Mathf.Min(730f, Screen.width - 24f));
            var height = Mathf.Min(310f, Screen.height - 24f);
            GUILayout.BeginArea(new Rect(12f, 12f, width, height), GUI.skin.box);
            _scroll = GUILayout.BeginScrollView(_scroll);
            GUILayout.Label("4.E.1 SAVE & LOAD" + (Paused ? " — PAUSED" : ""), _labelStyle);
            GUILayout.Label("WASD/arrows: player · 1/2/3: select actor · [ / ]: speed · Space: rest/resume\n" +
                "F5: save · F9: load · P: inspection pause · R: reset", _labelStyle);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Save (F5)")) SaveGame();
            if (GUILayout.Button("Load (F9)")) LoadGame();
            if (GUILayout.Button(Paused ? "Resume (P)" : "Pause (P)")) Paused = !Paused;
            if (GUILayout.Button("Reset (R)")) ResetDemo();
            GUILayout.EndHorizontal();
            for (var i = 0; i < actors.Length; i++)
            {
                var actor = actors[i];
                if (actor == null) continue;
                var position = actor.transform.position;
                GUILayout.Label((i == _selected ? "> " : "  ") + actor.ActorId + "  " + actor.Action +
                    "  speed " + actor.WalkSpeed.ToString("F2") + "  pos (" + position.x.ToString("F2") + ", " +
                    position.z.ToString("F2") + ")  yaw " + actor.transform.eulerAngles.y.ToString("F1"), _labelStyle);
            }
            GUILayout.Label(Status, _labelStyle);
            GUILayout.Label("Save file: " + SavePath, _labelStyle);
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
    }
}
