using static UnityEngine.Mathf;

namespace ClockOut
{
    // A single gradual light swell followed by a delayed rumble at irregular intervals.
    // The same encounter clock drives reflections, sound and Ayaan's response, including on retry.
    static class OfficeStorm
    {
        const float RepeatAfter = 36.2f;
        public const float Delay = 1.36f;

        public static float SinceFlash(float elapsed)
        {
            float t = Repeat(elapsed, RepeatAfter);
            float onset = t >= 26.1f ? 26.1f : t >= 18.7f ? 18.7f :
                t >= 8.38f ? 8.38f : t >= 1.14f ? 1.14f : 26.1f - RepeatAfter;
            return t - onset;
        }

        public static float Light(float elapsed)
        {
            float t = SinceFlash(elapsed);
            float peak = Repeat(elapsed, RepeatAfter) > 8 ? .65f : .88f;
            return peak * SmoothStep(0, 1, t / .33f) * (1 - SmoothStep(0, 1, (t - .35f) / .96f));
        }

        public static float Startle(float elapsed)
        {
            float t = SinceFlash(elapsed) - Delay;
            if (t < 0 || t > .66f) return 0;
            return SmoothStep(0, 1, t / .1f) * (1 - SmoothStep(0, 1, (t - .1f) / .56f));
        }
    }
}
