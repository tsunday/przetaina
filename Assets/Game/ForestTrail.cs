using UnityEngine;

namespace Przetaina
{
    public static class ForestTrail
    {
        public const float Length = 96f;

        public static Vector3 Position(float distance)
        {
            return new Vector3(3.2f * Mathf.Sin(distance * 0.075f), 1.7f, distance);
        }

        public static float Advance(float distance, float input, float seconds)
        {
            return Mathf.Clamp(distance + Mathf.Clamp(input, -1f, 1f) * 4f * seconds, 0f, Length);
        }
    }
}
