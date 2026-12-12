using NUnit.Framework;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Levels.Desert;
using UnityEngine;

namespace Project3DGP.Game.Tests
{
    /// <summary>L2 sandstorm (#32): storm strength per danger stage, the fog distance, and the generated textures.</summary>
    public class DesertSandstormTests
    {
        static readonly Vector2 Warning = new(0.2f, 0.55f);
        static readonly Vector2 Critical = new(0.65f, 1f);
        // Like the L2 timer: Warning below 100 s, Critical below 45 s.
        const float WarningBelow = 100f, CriticalBelow = 45f;

        static float StrengthAt(DangerState state, float remaining)
        {
            var band = state == DangerState.Critical
                ? DesertSandstorm.BandProgress(remaining, CriticalBelow, 0f)
                : DesertSandstorm.BandProgress(remaining, WarningBelow, CriticalBelow);
            return DesertSandstorm.StrengthFor(state, band, Warning, Critical, 1f);
        }

        [Test]
        public void Storm_IsClearWhenNormal_AndThickensSteadilyUntilTimeIsUp()
        {
            Assert.That(StrengthAt(DangerState.Normal, 200f), Is.Zero, "no storm while the timer is calm");

            var samples = new[]
            {
                StrengthAt(DangerState.Warning, 100f), StrengthAt(DangerState.Warning, 70f), StrengthAt(DangerState.Warning, 46f),
                StrengthAt(DangerState.Critical, 45f), StrengthAt(DangerState.Critical, 20f), StrengthAt(DangerState.Critical, 0f),
                StrengthAt(DangerState.Failed, 0f),
            };
            Assert.That(samples[0], Is.EqualTo(Warning.x).Within(1e-4f), "Warning starts light");
            Assert.That(samples[5], Is.EqualTo(Critical.y).Within(1e-4f), "full storm when the time runs out");
            for (var i = 1; i < samples.Length; i++)
                Assert.That(samples[i], Is.GreaterThanOrEqualTo(samples[i - 1]), $"sample {i}: the storm never clears up");
        }

        [Test]
        public void FogEnd_GoesFromTheLightDistanceToTheStormDistance()
        {
            Assert.That(DesertSandstorm.FogEnd(0f, 220f, 20f), Is.EqualTo(220f).Within(1e-3f));
            Assert.That(DesertSandstorm.FogEnd(1f, 220f, 20f), Is.EqualTo(20f).Within(1e-3f));
            Assert.That(DesertSandstorm.FogEnd(0.5f, 220f, 20f), Is.LessThan(220f).And.GreaterThan(20f));
            Assert.That(DesertSandstorm.BandProgress(10f, 45f, 45f), Is.EqualTo(1f), "an empty band counts as finished");
        }

        [Test]
        public void HazeNoise_TilesWithoutASeam_AndTheVignetteIsClearInTheMiddle()
        {
            for (var i = 0; i < 20; i++)
            {
                float x = i * 0.37f, y = i * 0.81f;
                var value = SandstormTextures.PeriodicNoise(x, y, 4, 7);
                Assert.That(SandstormTextures.PeriodicNoise(x + 4f, y, 4, 7), Is.EqualTo(value).Within(1e-4f), "repeats in x");
                Assert.That(SandstormTextures.PeriodicNoise(x, y + 4f, 4, 7), Is.EqualTo(value).Within(1e-4f), "repeats in y");
            }
            Assert.That(SandstormTextures.EdgeAlpha(0.5f, 0.5f, 0.45f, 1.25f), Is.Zero, "the middle stays clear");
            Assert.That(SandstormTextures.EdgeAlpha(0f, 0f, 0.45f, 1.25f), Is.EqualTo(1f).Within(1e-4f), "the corners are solid sand");
        }
    }
}
