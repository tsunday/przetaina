using NUnit.Framework;

namespace Przetaina.Tests
{
    public class ForestTrailTests
    {
        [TestCase(0f, -1f, 0f)]
        [TestCase(95f, 1f, ForestTrail.Length)]
        [TestCase(10f, 2f, 14f)]
        [TestCase(10f, -1f, 6f)]
        [TestCase(10f, 0f, 10f)]
        public void MovementUsesTimeAndStaysOnTrail(float start, float input, float expected)
        {
            Assert.That(ForestTrail.Advance(start, input, 1f), Is.EqualTo(expected));
        }
    }
}
