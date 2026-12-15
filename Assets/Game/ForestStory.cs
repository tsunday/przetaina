using UnityEngine;

namespace Przetaina
{
    // Saved values are part of the local save format.
    public enum StoryStage { Hook = 0, Tablet = 1, Bell = 2, Return = 3, Finale = 4, Complete = 5 }

    public static class ForestStory
    {
        public const float Oak = 14f;
        public const float Hut = 48f;
        public const float Ford = 86f;
        public const float Reach = 4f;

        public static float Destination(StoryStage stage)
        {
            switch (stage)
            {
                case StoryStage.Tablet: return Hut;
                case StoryStage.Bell: return Ford;
                default: return Oak;
            }
        }

        public static StoryStage Next(StoryStage stage, float distance)
        {
            if (stage >= StoryStage.Finale || Mathf.Abs(distance - Destination(stage)) > Reach)
                return stage;
            return stage + 1;
        }
    }
}
