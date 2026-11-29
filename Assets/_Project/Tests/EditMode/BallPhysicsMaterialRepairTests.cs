using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.Game.Tests
{
    /// <summary>Exercises the legacy importer repair on scratch copies; the shared ball asset is read only.</summary>
    public class BallPhysicsMaterialRepairTests
    {
        const string LegacySource = "Assets/_Project/Prefabs/Shared/Ball.physicsMaterial";
        const string CorrectedSource = "Assets/_Project/Prefabs/Shared/Ball.physicMaterial";
        string _folder;
        string _source;
        string _legacy;
        string _corrected;
        byte[] _sourceBytes;
        string _sourceGuid;
        MethodInfo _repair;

        [SetUp]
        public void SetUp()
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var type = assembly.GetType("Project3DGP.EditorTools.RepairBallPhysicsMaterialMenu");
                if (type == null)
                    continue;
                _repair = type.GetMethod("RepairAtPaths", BindingFlags.Public | BindingFlags.Static,
                    null, new[] { typeof(string), typeof(string) }, null);
                break;
            }
            Assert.That(_repair, Is.Not.Null, "The repair Magic tool must be compiled before this test runs.");
            _source = File.Exists(LegacySource) ? LegacySource : CorrectedSource;
            Assert.That(File.Exists(_source), Is.True, "Copy the real shared ball material; do not synthesize its YAML.");
            _sourceBytes = File.ReadAllBytes(_source);
            _sourceGuid = AssetDatabase.AssetPathToGUID(_source);
            Assert.That(_sourceGuid, Is.Not.Empty);

            _folder = "Assets/__BallMaterialRepairTests_" + Guid.NewGuid().ToString("N");
            Assert.That(AssetDatabase.CreateFolder("Assets", _folder.Substring("Assets/".Length)), Is.Not.Empty);
            _legacy = _folder + "/Legacy.physicsMaterial";
            _corrected = _folder + "/Legacy.physicMaterial";
            Assert.That(AssetDatabase.CopyAsset(_source, _legacy), Is.True);
            AssetDatabase.ImportAsset(_legacy, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
        }

        [TearDown]
        public void TearDown()
        {
            if (!string.IsNullOrEmpty(_folder) && AssetDatabase.IsValidFolder(_folder))
                AssetDatabase.DeleteAsset(_folder);
            _folder = null;
        }

        [Test]
        public void Repair_MovesOriginalBytesAndGuid_ImportsTuning_AndRerunKeepsThem()
        {
            var originalBytes = File.ReadAllBytes(_legacy);
            var originalContents = File.ReadAllText(_legacy);
            var guid = AssetDatabase.AssetPathToGUID(_legacy);
            Assert.That(guid, Is.Not.Empty);
            Assert.That(guid, Is.Not.EqualTo(_sourceGuid), "The test must operate on its own copied asset.");

            var material = Repair();

            Assert.That(material, Is.Not.Null);
            Assert.That(AssetDatabase.LoadMainAssetAtPath(_corrected), Is.TypeOf<PhysicsMaterial>());
            Assert.That(File.Exists(_legacy), Is.False);
            Assert.That(AssetDatabase.AssetPathToGUID(_corrected), Is.EqualTo(guid));
            CollectionAssert.AreEqual(originalBytes, File.ReadAllBytes(_corrected), "Repair must not rewrite the serialized asset.");
            Assert.That(material.dynamicFriction, Is.EqualTo(SerializedValue(originalContents, "m_DynamicFriction")).Within(0.0001f));
            Assert.That(material.staticFriction, Is.EqualTo(SerializedValue(originalContents, "m_StaticFriction")).Within(0.0001f));
            Assert.That(material.bounciness, Is.EqualTo(SerializedValue(originalContents, "m_Bounciness")).Within(0.0001f));
            Assert.That((int)material.frictionCombine, Is.EqualTo((int)SerializedValue(originalContents, "m_FrictionCombine")));
            Assert.That((int)material.bounceCombine, Is.EqualTo((int)SerializedValue(originalContents, "m_BounceCombine")));

            var again = Repair();

            Assert.That(again, Is.SameAs(material));
            Assert.That(AssetDatabase.AssetPathToGUID(_corrected), Is.EqualTo(guid));
            CollectionAssert.AreEqual(originalBytes, File.ReadAllBytes(_corrected));
            AssertProductionUntouched();
        }

        [Test]
        public void Repair_DestinationConflictPreservesBothAssetsAndGuids()
        {
            var legacyBytes = File.ReadAllBytes(_legacy);
            var legacyGuid = AssetDatabase.AssetPathToGUID(_legacy);
            var existing = new PhysicsMaterial("Existing destination")
            {
                dynamicFriction = 0.31f,
                staticFriction = 0.47f,
                bounciness = 0.23f,
            };
            AssetDatabase.CreateAsset(existing, _corrected);
            var correctedBytes = File.ReadAllBytes(_corrected);
            var correctedGuid = AssetDatabase.AssetPathToGUID(_corrected);

            var error = Assert.Throws<TargetInvocationException>(() => Repair());

            Assert.That(error.InnerException, Is.TypeOf<InvalidOperationException>());
            Assert.That(AssetDatabase.AssetPathToGUID(_legacy), Is.EqualTo(legacyGuid));
            Assert.That(AssetDatabase.AssetPathToGUID(_corrected), Is.EqualTo(correctedGuid));
            CollectionAssert.AreEqual(legacyBytes, File.ReadAllBytes(_legacy));
            CollectionAssert.AreEqual(correctedBytes, File.ReadAllBytes(_corrected));
            Assert.That(AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(_corrected), Is.SameAs(existing));
            AssertProductionUntouched();
        }

        PhysicsMaterial Repair() => (PhysicsMaterial)_repair.Invoke(null, new object[] { _legacy, _corrected });

        void AssertProductionUntouched()
        {
            Assert.That(AssetDatabase.AssetPathToGUID(_source), Is.EqualTo(_sourceGuid));
            CollectionAssert.AreEqual(_sourceBytes, File.ReadAllBytes(_source), "The production ball asset must remain unchanged.");
        }

        static float SerializedValue(string contents, string property)
        {
            var match = Regex.Match(contents, @"(?m)^\s*" + Regex.Escape(property) + @":\s*([^\r\n]+)");
            Assert.That(match.Success, Is.True, "The copied material must contain " + property);
            return float.Parse(match.Groups[1].Value.Trim(), CultureInfo.InvariantCulture);
        }
    }
}
