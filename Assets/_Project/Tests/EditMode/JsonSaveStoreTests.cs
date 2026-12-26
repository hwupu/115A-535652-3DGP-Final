using System.IO;
using NUnit.Framework;
using Project3DGP.Game.Scoring;
using Project3DGP.Game.Session;
using UnityEngine;

namespace Project3DGP.Game.Tests
{
    public class JsonSaveStoreTests
    {
        string _path;
        JsonSaveStore _store;

        [SetUp]
        public void SetUp()
        {
            _path = Path.Combine(Application.temporaryCachePath, Path.GetRandomFileName());
            _store = new GameObject("Test slot").AddComponent<JsonSaveStore>();
            _store.PathForTests = _path;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_store.gameObject);
            File.Delete(_path);
        }

        static SaveGame Progress()
        {
            var save = new SaveGame { LevelScene = "L2_Desert" };
            var data = save.Session;
            data.PlayerLevel = 3;
            data.Xp = 260;
            data.Unlock("Standard");
            data.Unlock("Sledgehammer");
            data.UnlockSkill("Skill A");
            data.Settings.MusicVolume = 0.25f;
            data.RecordResult(new LevelResult("L1_Garden", 3, 45.5f, 9145));
            data.RecordResult(new LevelResult("L1_Garden", 5, 20f, 8520));
            return save;
        }

        [Test]
        public void RoundTrip_KeepsBestAndRunResultsAndDoesNotShareLiveData()
        {
            var save = Progress();
            _store.Save(save);
            save.Session.Xp = 300;
            save.Session.UnlockedClubs.Clear();

            Assert.That(_store.HasSave, Is.True);
            Assert.That(_store.TryLoad(out var loaded), Is.True);
            Assert.That(loaded.LevelScene, Is.EqualTo("L2_Desert"));
            var data = loaded.Session;
            Assert.That(data.PlayerLevel, Is.EqualTo(3));
            Assert.That(data.Xp, Is.EqualTo(260));
            Assert.That(data.UnlockedClubs, Is.EqualTo(new[] { "Standard", "Sledgehammer" }));
            Assert.That(data.HasSkill("Skill A"), Is.True);
            Assert.That(data.Settings.MusicVolume, Is.EqualTo(0.25f));
            Assert.That(data.GetBestResult("L1_Garden").Value.Score, Is.EqualTo(9145));
            Assert.That(data.RunResults, Has.Count.EqualTo(2));
            Assert.That(data.RunResults[0].RemainingSeconds, Is.EqualTo(45.5f));
            Assert.That(data.RunResults[1].Score, Is.EqualTo(8520));
        }

        [Test]
        public void Overwrite_ReplacesSlotAndRejectsInvalidProgressBeforeWriting()
        {
            var save = Progress();
            _store.Save(save);
            save.LevelScene = "L3_Lake";
            _store.Save(save);
            save.Session.Xp = -1;
            Assert.Throws<IOException>(() => _store.Save(save));
            Assert.That(_store.TryLoad(out var loaded), Is.True);
            Assert.That(loaded.LevelScene, Is.EqualTo("L3_Lake"));
            Assert.That(loaded.Session.Xp, Is.EqualTo(260));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("{truncated")]
        [TestCase("{}")]
        [TestCase("{\"LevelScene\":\"L1_Garden\"}")]
        [TestCase("{\"LevelScene\":\"L2_Desert\",\"Session\":{}}")]
        public void MissingOrBrokenFile_CannotContinueAndDoesNotGetRewritten(string json)
        {
            if (json != null) File.WriteAllText(_path, json);
            Assert.That(_store.TryLoad(out var loaded), Is.False);
            Assert.That(loaded, Is.Null);
            Assert.That(_store.HasSave, Is.EqualTo(json != null));
            if (json != null) Assert.That(File.ReadAllText(_path), Is.EqualTo(json));
        }

        [TestCase("Ending")]
        [TestCase("MainMenu")]
        [TestCase("Unknown")]
        public void NonCourseScene_CannotContinue(string scene)
        {
            var save = Progress();
            save.LevelScene = scene;
            File.WriteAllText(_path, JsonUtility.ToJson(save));
            Assert.That(_store.TryLoad(out _), Is.False);
        }

        [Test]
        public void LegacySlot_WithoutAttemptStillLoads()
        {
            File.WriteAllText(_path, "{\"LevelScene\":\"L3_Lake\",\"Session\":" + JsonUtility.ToJson(Progress().Session) + "}");
            Assert.That(_store.TryLoad(out var save), Is.True);
            Assert.That(save.Version, Is.Zero);
            Assert.That(save.LevelScene, Is.EqualTo("L3_Lake"));
        }

        [TestCase(1)]
        [TestCase(99)]
        public void MissingAttemptOrUnknownFormat_CannotOverwriteGoodSlot(int version)
        {
            var save = Progress();
            _store.Save(save);
            save.Version = version;
            Assert.Throws<IOException>(() => _store.Save(save));
            Assert.That(_store.TryLoad(out var previous), Is.True);
            Assert.That(previous.Version, Is.Zero);
            File.WriteAllText(_path, JsonUtility.ToJson(save));
            Assert.That(_store.TryLoad(out _), Is.False);
        }
    }
}
