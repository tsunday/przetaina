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

        [TestCase(StoryStage.Hook, ForestStory.Ford, StoryStage.Hook)]
        [TestCase(StoryStage.Hook, ForestStory.Hut, StoryStage.Hook)]
        [TestCase(StoryStage.Hook, ForestStory.Oak, StoryStage.Tablet)]
        [TestCase(StoryStage.Tablet, ForestStory.Oak, StoryStage.Tablet)]
        [TestCase(StoryStage.Tablet, ForestStory.Hut, StoryStage.Bell)]
        [TestCase(StoryStage.Bell, ForestStory.Hut, StoryStage.Bell)]
        [TestCase(StoryStage.Bell, ForestStory.Ford, StoryStage.Return)]
        [TestCase(StoryStage.Return, ForestStory.Ford, StoryStage.Return)]
        [TestCase(StoryStage.Return, ForestStory.Oak, StoryStage.Finale)]
        [TestCase(StoryStage.Finale, ForestStory.Oak, StoryStage.Finale)]
        [TestCase(StoryStage.Complete, ForestStory.Oak, StoryStage.Complete)]
        public void InteractionAdvancesOnlyAtTheCurrentLandmark(
            StoryStage stage, float distance, StoryStage expected)
        {
            Assert.That(ForestStory.Next(stage, distance), Is.EqualTo(expected));
        }
    }
}
