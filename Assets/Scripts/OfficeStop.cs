using UnityEngine;
using static UnityEngine.Mathf;

namespace ClockOut
{
    // A stop interrupts the gait at any phase. Set the raised heel down first, then
    // let the supporting leg catch up. Remember which foot finished ahead at rest.
    internal struct OfficeStop
    {
        (Vector2 ankle, float pitch) nearOrigin, farOrigin, lastNear, lastFar;
        float elapsed, step;
        bool nearFirst, braking, accelerating;
        int lead;

        public int Lead => lead == 0 ? 1 : lead;
        public bool Braking => braking;
        public bool Settling => braking || accelerating;

        public void Advance(bool stopped, bool started, float speed, OfficePivot pivot, float dt)
        {
            if (dt <= 0 || pivot.Active)
            {
                this = default;
                lead = pivot.Lead;
                return;
            }
            if (stopped)
            {
                nearOrigin = lastNear;
                farOrigin = lastFar;
                nearFirst = nearOrigin.ankle.y > farOrigin.ankle.y;
                lead = nearOrigin.ankle.x >= farOrigin.ankle.x ? 1 : -1;
                step = Lerp(.145f, .182f, speed);
                elapsed = 0;
                braking = true;
                accelerating = false;
            }
            if (started && braking)
            {
                // A new tap may interrupt either half of the stop.
                nearOrigin = lastNear;
                farOrigin = lastFar;
                elapsed = 0;
                accelerating = true;
                braking = false;
            }
            elapsed += dt;
            if (elapsed >= step * 2) braking = false;
            if (elapsed >= .105f) accelerating = false;
        }

        public void Place(ref (Vector2 ankle, float pitch) near, ref (Vector2 ankle, float pitch) far)
        {
            if (braking)
            {
                near = Step(nearOrigin, near, nearFirst);
                far = Step(farOrigin, far, !nearFirst);
            }
            else if (accelerating)
            {
                float blend = SmoothStep(0, 1, elapsed / .105f);
                near = (Vector2.Lerp(nearOrigin.ankle, near.ankle, blend), Lerp(nearOrigin.pitch, near.pitch, blend));
                far = (Vector2.Lerp(farOrigin.ankle, far.ankle, blend), Lerp(farOrigin.pitch, far.pitch, blend));
            }
            lastNear = near;
            lastFar = far;
        }

        (Vector2 ankle, float pitch) Step((Vector2 ankle, float pitch) from,
            (Vector2 ankle, float pitch) to, bool first)
        {
            float t = Clamp01(elapsed / step - (first ? 0 : 1));
            float u = SmoothStep(0, 1, t);
            float plant = first ? u : SmoothStep(0, 1, elapsed / step);
            float distance = Abs(to.ankle.x - from.ankle.x);
            float lift = Min(.104f, .36f * distance) * Sin(PI * t);
            float x = Lerp(from.ankle.x, to.ankle.x, u);
            float y = Lerp(from.ankle.y, to.ankle.y, plant) + lift;
            return (new Vector2(x, y), Lerp(from.pitch, to.pitch, plant));
        }
    }
}
