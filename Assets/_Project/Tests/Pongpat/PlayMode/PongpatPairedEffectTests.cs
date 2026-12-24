using System.Reflection;
using NUnit.Framework;
using Project3DGP.Core.Effects;
using UnityEngine;

namespace Project3DGP.MiniEx.Pongpat.Tests
{
    public class PongpatPairedEffectTests
    {
        GameObject _root;
        ParticleSystem _particles;
        AudioSource _audio;
        AudioClip _clip;
        PairedEffect _effect;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Paired effect test");
            _particles = _root.AddComponent<ParticleSystem>();
            _particles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = _particles.main;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = 10f;
            main.startSpeed = 0f;
            main.maxParticles = 100;
            var shape = _particles.shape;
            shape.enabled = false;
            var emission = _particles.emission;
            emission.enabled = false;

            _audio = _root.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _audio.Stop(); // AddComponent on an active host has already run its initial OnEnable.
            _clip = AudioClip.Create("Test cue", 22050, 1, 44100, false);
            _effect = _root.AddComponent<PairedEffect>();
            SetField("particles", _particles);
            SetField("audioSource", _audio);
            SetField("clip", _clip);
            SetField("particleCount", 8);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
            Object.DestroyImmediate(_clip);
        }

        void SetField(string name, object value)
        {
            typeof(PairedEffect).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(_effect, value);
        }

        [Test]
        public void RepeatedBurstsKeepEarlierWorldPositions()
        {
            var first = new Vector3(100f, 2f, 100f);
            var second = first + Vector3.right * 5f;
            Assert.That(_effect.PlayAt(first), Is.True);
            Assert.That(_effect.PlayAt(second), Is.True);

            var emitted = new ParticleSystem.Particle[100];
            var count = _particles.GetParticles(emitted);
            Assert.That(count, Is.EqualTo(16));
            Assert.That(_effect.PlayCount, Is.EqualTo(2));
            var atFirst = 0;
            var atSecond = 0;
            for (var i = 0; i < count; i++)
            {
                if (Vector3.Distance(emitted[i].position, first) < 0.001f) atFirst++;
                if (Vector3.Distance(emitted[i].position, second) < 0.001f) atSecond++;
            }
            Assert.That(atFirst, Is.EqualTo(8), "Moving the emitter must not move its earlier burst.");
            Assert.That(atSecond, Is.EqualTo(8));
            Assert.That(_particles.isPlaying, Is.True, "Manually emitted particles must keep simulating.");
        }

        [Test]
        public void MissingClipDoesNotEmitPartialEffect()
        {
            SetField("clip", null);

            Assert.That(_effect.PlayAt(Vector3.zero), Is.False);
            Assert.That(_particles.particleCount, Is.Zero);
            Assert.That(_effect.PlayCount, Is.Zero);
            Assert.That(_audio.isPlaying, Is.False);
        }

        [Test]
        public void DisabledAudioDoesNotEmitPartialEffect()
        {
            _audio.enabled = false;

            Assert.That(_effect.PlayAt(Vector3.zero), Is.False);
            Assert.That(_particles.particleCount, Is.Zero);
            Assert.That(_effect.PlayCount, Is.Zero);
        }

        [Test]
        public void LocalSimulationIsRejectedBeforePlayback()
        {
            var main = _particles.main;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;

            Assert.That(_effect.PlayAt(Vector3.zero), Is.False);
            Assert.That(_particles.particleCount, Is.Zero);
            Assert.That(_effect.PlayCount, Is.Zero);
            Assert.That(_audio.isPlaying, Is.False);
        }

        [Test]
        public void StopAndClearRemovesParticlesAndResetsEvidence()
        {
            Assert.That(_effect.PlayAt(Vector3.zero), Is.True);
            Assert.That(_particles.particleCount, Is.EqualTo(8));

            _effect.StopAndClear();

            Assert.That(_particles.particleCount, Is.Zero);
            Assert.That(_particles.isStopped, Is.True);
            Assert.That(_audio.isPlaying, Is.False);
            Assert.That(_effect.PlayCount, Is.Zero);
            Assert.That(_effect.PlayAt(Vector3.one), Is.True, "A reset effect must be reusable.");
            Assert.That(_particles.particleCount, Is.EqualTo(8));
            Assert.That(_effect.PlayCount, Is.EqualTo(1));
        }
    }
}
