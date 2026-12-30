using UnityEngine;
using static UnityEngine.Mathf;
using Joint = ClockOut.OfficeRig.Joint;
using Piece = ClockOut.OfficeRig.Piece;

namespace ClockOut
{
    public sealed partial class CharacterMotion
    {
        [SerializeField] Sprite openJaw, clenched;
        Vector2 startHip;
        (Vector2 ankle, float pitch) startNear, startFar;
        float startLean, startGaze, nearUpper, nearLower, farUpper, farLower;
        int startSide;

        // Keep the interrupted stride and stance. An attack can start from a sprint,
        // halfway through a reversal, or while getting under the desk in plain sight.
        void RememberImpact(Vector2 hip, (Vector2, float) near, (Vector2, float) far)
        {
            startHip = hip;
            startNear = near;
            startFar = far;
            startSide = pivot.Side;
            startLean = rig.Angle(Joint.Spine);
            startGaze = rig.Angle(Joint.Head);
            nearUpper = rig.Angle(Joint.NearElbow) - 3;
            farUpper = rig.Angle(Joint.FarElbow) - 3;
            nearLower = rig.Angle(Joint.NearWrist) + (walker ? 10 : 19);
            farLower = rig.Angle(Joint.FarWrist) + (walker ? 9 : 8);
        }

        // Solve both figures in a common space with the Walker facing right.
        // The roots remain at the actual capture coordinates for camera, shadow and retry.
        void Grapple(OfficeEncounter game, float dt, float age)
        {
            int direction = game.AttackDirection;
            int facing = walker ? direction : game.Look;
            bool behind = game.Look == direction;
            pivot.Advance(facing, .21f, dt, false);
            float square = pivot.Frontal;
            int side = pivot.Side * direction;
            float distance = Abs(game.Player - game.Captor.X);
            float root = walker ? 0 : distance;
            Vector2 Local(Vector2 p) => new((p.x - root) * side, p.y);
            float t = age - game.BiteAt;
            float blend = Ease(age / .215f);
            float brace = Ease((t + .46f) / .29f);
            float snap = Ease((t + .19f) / .19f);
            float pull = Ease((t - .19f) / .27f);
            float buckle = Ease((t - .46f) / .86f);
            float release = Ease((t - .68f) / .36f);
            float kick = Ease(t / .055f) * (1 - Ease((t - .055f) / .19f));
            float strain = Sin(46 * t) * snap * (1 - buckle);
            float down = Ease(game.Cover) * (1 - Ease((t + .72f) / .49f));

            // A hand on the sleeve checks his momentum. He arches at contact,
            // jerks back against the grip and starts to lose his footing.
            var hips = new Vector2((behind ? .65f : .765f) + .038f * brace + .042f * kick - .122f * pull,
                1.027f - .065f * brace - .075f * snap + .052f * kick - .059f * pull - .29f * buckle - .61f * down);
            float tilt = (behind ? 23 : 13) - 10 * brace + 17 * snap + 7 * kick - 13 * pull +
                (behind ? 16 : -19) * buckle + strain - 6 * down;
            var waist = hips + Rotate(0, .119f, -tilt * .52f);
            var neck = waist + Rotate(0, .522f, -tilt);
            var shoulder = waist + Rotate(0, .408f, -tilt);
            var collar = neck + (behind ? new Vector2(-.079f, -.104f) : new Vector2(-.147f, -.133f));

            // Rear up, then drive the open mouth down. From jaw closure until the
            // release the mouth follows the moving shoulder, including the first tug.
            float bend = 31 - 18 * brace + 33 * snap + 8 * pull - 33 * release + 19 * down + strain;
            float pitch = -14 + 20 * brace - 41 * snap + 12 * pull + 32 * release - 14 * buckle - strain * 2;
            var jaw = Rotate(.185f, .061f, pitch);
            var spine = Rotate(0, .065f, -bend * .52f);
            var throat = spine + Rotate(0, .55f, -bend);
            var pelvis = Vector2.Lerp(new Vector2(.084f - .039f * brace, 1.008f + .041f * brace - .25f * down),
                collar - jaw - throat, snap);
            pelvis = Vector2.Lerp(pelvis, new Vector2(.032f, 1.018f), release);
            var socket = pelvis + spine + Rotate(0, .431f, -bend);

            float settle = 1 - blend;
            var hip = Vector2.Lerp(Local(walker ? pelvis : hips), new Vector2(startHip.x * startSide * pivot.Side, startHip.y), settle);
            rig.Face(pivot.Side, false, square);
            if (!walker) rig.Resist(!behind && age > .13f);
            rig.FoldKnee(!walker && down * settle > .65f);
            NearPlanted = FarPlanted = false;
            float sole = walker ? .106f : .097f;
            bool nearLeads = (startNear.ankle.x - startFar.ankle.x) * startSide * direction > 0;
            Step(true, nearLeads, startNear);
            Step(false, !nearLeads, startFar);
            void Step(bool near, bool leads, (Vector2 ankle, float pitch) from)
            {
                float land = Ease((age - (leads ? 0 : .055f)) / (leads ? .19f : .25f));
                float anchor = walker ? (leads ? .24f : -.29f) : (leads ? .32f : -.095f);
                float x = Lerp(from.ankle.x * startSide * direction, anchor, land);
                float y = Lerp(from.ankle.y, sole, land) + .045f * Sin(PI * land);
                var foot = new Vector2(x * side, y);
                float angle = from.pitch * (1 - land);
                Leg(hip, foot, angle, walker ? .555f : .538f, near, walker ? 0 : down * settle);
                (near ? nearTread : farTread)?.Place(dt, transform.position.x, pivot.Yaw, (foot, angle), sole,
                    false, 0, game.Engineering);
            }

            float lean = LerpAngle(startLean, -(walker ? bend : tilt) * side, blend) * (1 - square);
            var pivotPoint = hip + Rotate(0, walker ? .065f : .119f, lean * .52f);
            var head = pivotPoint + Rotate(0, walker ? .55f : .522f, lean);
            var chest = square > .7f ? Piece.Front : square > .17f ? Piece.Quarter : Piece.Chest;
            rig.Place(Joint.Spine, chest, pivotPoint, lean);
            float recoil = (behind ? -7 : -13) - 9 * brace - 16 * kick + (behind ? -31 : 51) * buckle;
            float gaze = LerpAngle(startGaze, (walker ? pitch : recoil) * side, blend) * (1 - square);
            Piece face = walker ? square > .7f ? Piece.HeadFront : Piece.Turn :
                square > .7f ? Piece.FearCentre : Piece.FearQuarter;
            bool open = t < 0 || walker && t > .59f;
            rig.Place(Joint.Head, face, head, gaze, expression: square > .17f ? null : open ? openJaw : clenched);
            Arm(false);
            Arm(true);
            void Arm(bool near)
            {
                float offset = near ? -.046f : .047f;
                var origin = pivotPoint + Rotate(offset, walker ? .431f : .408f, lean);
                Vector2 grip;
                if (walker)
                {
                    // Wrap the far hand around the back. Keep the near hand below the teeth.
                    grip = shoulder + (near ? new Vector2(.018f, -.158f - .048f * pull) : new Vector2(-.061f, -.39f));
                    grip += new Vector2(-.134f, .112f) * release;
                }
                else if (!behind)
                {
                    // Push at the jacket with one arm and fend off the reaching wrist with the other.
                    grip = socket + (near ? new Vector2(-.089f + .031f * strain, -.104f) : new Vector2(.034f, .042f));
                    grip += new Vector2(.065f, -.52f) * buckle;
                }
                else
                {
                    grip = shoulder + (near ? new Vector2(.47f - .25f * brace + .24f * buckle, -.065f + .106f * kick - .51f * buckle)
                        : new Vector2(.66f - .22f * snap, .12f - .26f * pull - .38f * buckle));
                }
                var delta = Local(grip) - origin;
                float length = walker ? .435f : .419f;
                float reach = Min(length * 1.995f, delta.magnitude);
                float flex = Acos(reach / (2 * length)) * Rad2Deg;
                float aim = DownAngle(delta);
                float upper = LerpAngle(near ? nearUpper : farUpper, aim - flex, blend);
                float lower = LerpAngle(near ? nearLower : farLower, aim + flex, blend);
                var elbow = origin + Rotate(0, -length, upper);
                rig.Place(near ? Joint.NearElbow : Joint.FarElbow, Piece.Sleeve, origin, upper);
                var hand = near ? walker && t > -.37f && t < .67f ? Piece.Action : Piece.NearArm : Piece.FarArm;
                rig.Place(near ? Joint.NearWrist : Joint.FarWrist, hand, elbow, lower);
            }
        }
    }
}
