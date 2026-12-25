using NUnit.Framework;
using Project3DGP.Game.Levels.Lake;

namespace Project3DGP.Game.Tests
{
    public class EndingTests
    {
        [Test]
        public void BallHitsLockBouncesLowerAndStopsBetweenTheHamsters()
        {
            var latch = EndingRescue.BallAt(1.15f);
            Assert.That(latch.x, Is.EqualTo(-0.4f).Within(0.001f));
            Assert.That(latch.y, Is.EqualTo(1.95f).Within(0.001f));
            var first = EndingRescue.BallAt(2.1f);
            var bounce = EndingRescue.BallAt(2.475f);
            Assert.That(bounce.y, Is.GreaterThan(first.y).And.LessThan(latch.y));
            Assert.That(EndingRescue.BallAt(3.075f).y, Is.GreaterThan(first.y).And.LessThan(bounce.y));
            Assert.That(EndingRescue.BallAt(4.8f).x, Is.GreaterThan(bounce.x));
            Assert.That(EndingRescue.BallAt(6.4f).x, Is.InRange(-3f, -2f));
            Assert.That(EndingRescue.BallAt(7.8f), Is.EqualTo(EndingRescue.BallAt(6.4f)));
        }

        [Test]
        public void CreditsSkipTableSyntaxAndKeepSourceAndLicense()
        {
            var text = EndingCredits.Format("# Credits\r\n| Asset | Author | Source | License |\r\n" +
                "|-------|--------|--------|---------|\r\n| Snow | Studio | https://example.org | CC BY 4.0 |\r\n");
            Assert.That(text, Does.Contain("Snow").And.Contain("Studio").And.Contain("https://example.org").And.Contain("CC BY 4.0"));
            Assert.That(text, Does.Not.Contain("Asset").And.Not.Contain("---").And.Not.Contain("|"));
            Assert.That(EndingCredits.Format(""), Does.Contain("CREDITS.md"));
        }
    }
}
