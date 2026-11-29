using System;
using System.IO;
using NUnit.Framework;
using Project3DGP.Core.Persistence;
using UnityEngine;

namespace Project3DGP.MiniEx.Pongpat.Tests
{
    public class PongpatJsonFileStoreTests
    {
        [Serializable]
        public class TestSave
        {
            public string Name;
            public Vector3 Position;
            public float Speed;
            public int Action;
        }

        string _directory;
        string _path;

        [SetUp]
        public void SetUp()
        {
            // Never read or overwrite the person's actual demo save.
            _directory = Path.Combine(Path.GetTempPath(), "3DGP-save-test-" + Guid.NewGuid().ToString("N"));
            _path = Path.Combine(_directory, "slot.json");
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory))
                Directory.Delete(_directory, true);
        }

        [Test]
        public void RoundTripReadsAnIndependentObjectFromTheFile()
        {
            var original = new TestSave
            {
                Name = "Creature",
                Position = new Vector3(3f, 0f, -5f),
                Speed = 2.75f,
                Action = 2
            };
            Assert.That(JsonFileStore.TrySave(_path, original, out var error), Is.True, error);
            Assert.That(File.Exists(_path), Is.True);
            Assert.That(File.ReadAllText(_path), Does.Contain("Creature"));
            original.Name = "Changed after saving";
            original.Position = Vector3.zero;
            original.Speed = 0f;
            original.Action = 0;

            Assert.That(JsonFileStore.TryLoad<TestSave>(_path, out var loaded, out error), Is.True, error);
            Assert.That(loaded, Is.Not.SameAs(original));
            Assert.That(loaded.Name, Is.EqualTo("Creature"));
            Assert.That(loaded.Position, Is.EqualTo(new Vector3(3f, 0f, -5f)));
            Assert.That(loaded.Speed, Is.EqualTo(2.75f));
            Assert.That(loaded.Action, Is.EqualTo(2));
            Assert.That(Directory.GetFiles(_directory), Has.Length.EqualTo(1), "No temporary file should remain.");
        }

        [Test]
        public void OverwriteReplacesTheWholeExistingSave()
        {
            Assert.That(JsonFileStore.TrySave(_path,
                new TestSave { Name = "Old longer value", Speed = 1f }, out var error), Is.True, error);
            Assert.That(JsonFileStore.TrySave(_path,
                new TestSave { Name = "New", Speed = 5f }, out error), Is.True, error);

            Assert.That(JsonFileStore.TryLoad<TestSave>(_path, out var loaded, out error), Is.True, error);
            Assert.That(loaded.Name, Is.EqualTo("New"));
            Assert.That(loaded.Speed, Is.EqualTo(5f));
            Assert.That(File.ReadAllText(_path), Does.Not.Contain("Old longer value"));
            Assert.That(Directory.GetFiles(_directory), Has.Length.EqualTo(1));
        }

        [Test]
        public void MissingFileReturnsFailureWithoutCreatingAnything()
        {
            Assert.That(JsonFileStore.TryLoad<TestSave>(_path, out var loaded, out var error), Is.False);
            Assert.That(loaded, Is.Null);
            Assert.That(error, Is.Not.Empty);
            Assert.That(Directory.Exists(_directory), Is.False);
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase("null")]
        [TestCase("{ broken JSON")]
        public void InvalidFileReturnsFailureAndNoData(string contents)
        {
            Directory.CreateDirectory(_directory);
            File.WriteAllText(_path, contents);
            Assert.That(JsonFileStore.TryLoad<TestSave>(_path, out var loaded, out var error), Is.False);
            Assert.That(loaded, Is.Null);
            Assert.That(error, Is.Not.Empty);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void InvalidPathReturnsFailure(string path)
        {
            Assert.That(JsonFileStore.TrySave(path, new TestSave(), out var saveError), Is.False);
            Assert.That(saveError, Is.Not.Empty);
            Assert.That(JsonFileStore.TryLoad<TestSave>(path, out var loaded, out var loadError), Is.False);
            Assert.That(loaded, Is.Null);
            Assert.That(loadError, Is.Not.Empty);
        }

        [Test]
        public void RejectedNullWritePreservesThePreviousSave()
        {
            Assert.That(JsonFileStore.TrySave(_path, new TestSave { Name = "Keep me" }, out var error),
                Is.True, error);
            var previousContents = File.ReadAllText(_path);
            Assert.That(JsonFileStore.TrySave<TestSave>(_path, null, out error), Is.False);
            Assert.That(error, Is.Not.Empty);
            Assert.That(File.ReadAllText(_path), Is.EqualTo(previousContents));
            Assert.That(Directory.GetFiles(_directory), Has.Length.EqualTo(1));
        }

        [Test]
        public void FailedMoveCleansTemporaryFileAndPreservesExistingDirectory()
        {
            Directory.CreateDirectory(_path);
            var marker = Path.Combine(_path, "keep.txt");
            File.WriteAllText(marker, "Existing directory content");

            Assert.That(JsonFileStore.TrySave(_path, new TestSave { Name = "Cannot replace a directory" },
                out var error), Is.False);
            Assert.That(error, Is.Not.Empty);
            Assert.That(File.ReadAllText(marker), Is.EqualTo("Existing directory content"));
            Assert.That(Directory.GetFiles(_directory), Is.Empty, "The sibling temporary file must be cleaned up.");
        }
    }
}
