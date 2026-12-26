using System.IO;
using Project3DGP.Core.Persistence;
using Project3DGP.Game.Flow;
using UnityEngine;

namespace Project3DGP.Game.Session
{
    /// <summary>One manual campaign slot on the shared GameSession prefab (#44).</summary>
    [DisallowMultipleComponent]
    public sealed class JsonSaveStore : MonoBehaviour, ISaveStore
    {
        internal string PathForTests { get; set; }
        string SlotPath => PathForTests ?? Path.Combine(Application.persistentDataPath, "progress.json");

        // Even an unreadable slot needs overwrite confirmation. Continue also checks TryLoad.
        public bool HasSave => File.Exists(SlotPath);

        public void Save(SaveGame save)
        {
            if (!IsValid(save))
                throw new IOException("Cannot save an incomplete session or a non-campaign scene.");
            if (!JsonFileStore.TrySave(SlotPath, save, out var error))
                throw new IOException(error);
        }

        public bool TryLoad(out SaveGame save)
        {
            save = null;
            if (!HasSave || !JsonFileStore.TryLoad<SaveGame>(SlotPath, out var loaded, out _) || !IsValid(loaded))
                return false;

            save = loaded;
            return true;
        }

        // JsonUtility also accepts partial objects. Check them before replacing the live session.
        static bool IsValid(SaveGame save)
        {
            var data = save?.Session;
            var settings = data?.Settings;
            if (save == null || (save.Version != 0 && (save.Version != 1 || save.Attempt == null ||
                !save.Attempt.IsValid(save.LevelScene, data))))
                return false;
            return settings != null && IsCourse(save.LevelScene) && data.PlayerLevel >= 1 && data.Xp >= 0
                && data.UnlockedClubs != null && data.UnlockedClubs.Count > 0
                && !data.UnlockedClubs.Exists(string.IsNullOrWhiteSpace)
                && data.UnlockedSkills != null && !data.UnlockedSkills.Exists(string.IsNullOrWhiteSpace)
                && data.BestResults != null && data.BestResults.TrueForAll(IsResult)
                && data.RunResults != null && data.RunResults.TrueForAll(IsResult)
                && IsVolume(settings.MasterVolume) && IsVolume(settings.MusicVolume) && IsVolume(settings.SfxVolume);
        }

        static bool IsCourse(string scene) => scene is GameScenes.FirstLevel or "L2_Desert" or "L3_Lake";
        static bool IsVolume(float volume) => volume >= 0f && volume <= 1f;
        static bool IsResult(BestResult result) => IsCourse(result.LevelId) && result.Strokes >= 0
            && result.Score >= 0 && result.RemainingSeconds >= 0f && float.IsFinite(result.RemainingSeconds);
    }
}
