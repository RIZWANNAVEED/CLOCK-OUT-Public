using UnityEngine;
using static UnityEngine.Mathf;

namespace ClockOut
{
    // Facing in the encounter changes immediately. Visual yaw travels through the camera-facing
    // angle. Reversing the input mid-step reverses the turn from that exact angle.
    internal struct OfficePivot
    {
        float yaw, start, duration;
        int goal, nearSide;
        Vector2 nearFoot, farFoot, originNear, originFar;
        float nearAngle, farAngle, pitchNear, pitchFar;
        bool supportNear;

        public int Side => yaw < 0 ? -1 : 1;
        public float Frontal => 1 - SmoothStep(0, 1, Abs(yaw));
        public bool Active => yaw != goal;
        public float Yaw => yaw;
        public int Lead { get; private set; }
        public int HipSide => nearSide * Side;

        public void Advance(int facing, float seconds, float dt, bool moving)
        {
            if (dt <= 0) { yaw = goal = facing; Lead = 1; return; }
            if (goal != facing)
            {
                goal = facing;
                duration = seconds;
                start = yaw;
                originNear = nearFoot;
                originFar = farFoot;
                pitchNear = nearAngle;
                pitchFar = farAngle;
                // Choose the stepping leg once, before the turn. Sorting by x each
                // frame exchanges the lifted and planted feet as the ankles cross.
                float separation = nearFoot.x - farFoot.x;
                supportNear = Abs(nearFoot.y - farFoot.y) > .025f ?
                    nearFoot.y < farFoot.y : separation * goal < 0;
                nearSide = Abs(separation) > .20f ? (separation > 0 ? 1 : -1) :
                    (supportNear ? -goal : goal);
                // For a moving start the original lead shoe supports the push
                // and ends up trailing. In cover both feet stay on the floor.
                Lead = nearSide * (moving ? -goal : goal);
            }
            if (Active) yaw = MoveTowards(yaw, goal, dt * 2 / duration);
        }

        public void Feet(float x, ref (Vector2 ankle, float pitch) near, ref (Vector2 ankle, float pitch) far)
        {
            nearFoot = new Vector2(x + goal * near.ankle.x, near.ankle.y);
            farFoot = new Vector2(x + goal * far.ankle.x, far.ankle.y);
            nearAngle = near.pitch * goal;
            farAngle = far.pitch * goal;
            if (!Active) return;

            float t = InverseLerp(start, goal, yaw);
            float square = Frontal;
            nearFoot = Step(originNear, nearFoot, t, supportNear, x + nearSide * .194f, square);
            farFoot = Step(originFar, farFoot, t, !supportNear, x - nearSide * .194f, square);
            nearAngle = Lerp(pitchNear, nearAngle, SmoothStep(0, 1, t)) * (1 - square);
            farAngle = Lerp(pitchFar, farAngle, SmoothStep(0, 1, t)) * (1 - square);
            near = (new Vector2((nearFoot.x - x) * Side, nearFoot.y), nearAngle * Side);
            far = (new Vector2((farFoot.x - x) * Side, farFoot.y), farAngle * Side);
        }

        static Vector2 Step(Vector2 from, Vector2 to, float t, bool support, float stance, float square)
        {
            float u = support ? InverseLerp(.19f, 1, t) : InverseLerp(0, .91f, t);
            Vector2 foot = Vector2.Lerp(from, to, SmoothStep(0, 1, u));
            foot.x = Lerp(foot.x, stance, square);
            foot.y += Sin(PI * u) * (support ? .022f : .065f);
            return foot;
        }
    }
}
