using UnityEngine;
using static UnityEngine.Mathf;
using Joint = ClockOut.OfficeRig.Joint;
using Piece = ClockOut.OfficeRig.Piece;

namespace ClockOut
{
    public sealed partial class CharacterMotion
    {
        void SetFloorVisible(bool visible)
        {
            // The soft contact under his feet stays with him inside the corridor.
            reflection.gameObject.SetActive(visible);
            castShadow.gameObject.SetActive(visible);
        }

        // Result animation only. The encounter stays at its recorded exit coordinate.
        void Depart(OfficeEncounter game, float age)
        {
            float pivotAmount = Ease(age / .36f);
            float forward = Ease((age - .045f) / 1.54f);
            float push = game.Lobby ? 0 : Ease((age - .23f) / (OfficeDoor.ReleaseTime - .23f)) * (1 - Ease((age - .81f) / .38f));
            float progress = forward * 4;
            float scale = 1 - .22f * Ease((forward - .52f) / .48f);
            float x = Lerp(game.Player, game.Lobby ? OfficeEncounter.LandingX : game.ExitX - .092f, Ease(age / 1.05f));
            float floor = game.Lobby ? OfficeEncounter.LobbyFloor : -3.115f;
            float landing = game.Lobby ? OfficeEncounter.LandingFloor : -1.645f;
            transform.position = new Vector3(x, Lerp(floor, landing, forward), 0);
            transform.localScale = new Vector3(scale, scale, 1);
            int direction = game.Look;
            rig.Face(direction, false, 0);
            rig.Depart(pivotAmount > .58f);
            SetFloorVisible(forward < .63f);

            float weight = Sin(PI * forward);
            float sway = weight * Cos(PI * progress);
            float lean = (1 - pivotAmount) * 13 + sway * 2;
            Vector2 hip = new(.038f * sway, 1.065f + .024f * weight * Cos(2 * PI * progress) - .054f * push);
            Vector2 belt = hip + new Vector2(0, .119f);
            var shirt = pivotAmount < .2f ? Piece.Chest : pivotAmount < .72f ? Piece.BackAngle : Piece.Back;
            var head = pivotAmount < .06f ? Piece.Fear : pivotAmount < .50f ? Piece.NapeAngle : Piece.Nape;
            rig.Place(Joint.Spine, shirt, belt, -lean);
            rig.Place(Joint.Head, head, belt + Rotate(0,.52f,-lean), -lean * .5f - push * 4);
            Stride(true);
            Stride(false);

            void Stride(bool near)
            {
                float side = near ? 1 : -1;
                // A foot rests at its own depth for half a stride. The first and last
                // swings are half steps so the feet begin and finish together.
                float support = Floor((progress + (near ? 1.5f : .5f)) * .5f) * 2 - (near ? 2 : 1);
                float swing = Ease(InverseLerp(Max(0, support + .5f), Min(4, support + 1.5f), progress));
                float depth = Lerp(Max(0, support), Min(4, support + 2), swing);
                float lift = Sin(swing * PI);
                float ground = (depth - progress) * ((landing - floor) / 4) / scale;
                Vector2 heel = new(side * .152f, .098f + ground + lift * .082f);
                Vector2 socket = hip + Vector2.right * (side * .089f * pivotAmount);
                Vector2 knee = (socket + heel) * .5f + new Vector2(
                    Lerp(.22f, side * (.018f + .027f * lift), pivotAmount), .026f * lift);
                rig.Place(near ? Joint.NearThigh : Joint.FarThigh, Piece.Thigh, socket,
                    DownAngle(knee - socket), (knee - socket).magnitude / .538f);
                rig.Place(near ? Joint.NearShin : Joint.FarShin, Piece.Calf, knee,
                    DownAngle(heel - knee), (heel - knee).magnitude / .538f);
                rig.Place(near ? Joint.NearShoe : Joint.FarShoe,
                    pivotAmount < .19f ? Piece.Shoe : pivotAmount < .70f ? Piece.HeelAngle : Piece.Heel, heel, side * lift * 8);

                // One hand braces against the bar while the other balances the step.
                var shoulder = belt + Rotate(Lerp(-side * .043f, side * .194f, pivotAmount), .398f, -lean);
                float brace = near ? push : 0;
                float upper = Lerp(near ? -18 : 11, side * (10 + 6 * sway), pivotAmount);
                // Foreshorten the reach as he extends his forearm away from camera.
                float reach = Sin(PI * brace);
                upper = Lerp(upper, 82, brace) - 18 * reach;
                float length = Lerp(.415f, .245f, brace);
                var elbow = shoulder + Rotate(0, -length, upper);
                float lower = Lerp(near ? 66 : 78, side * (3 + 14 * sway), pivotAmount);
                lower = Lerp(lower, 163, brace);
                rig.Place(near ? Joint.NearElbow : Joint.FarElbow, Piece.Sleeve, shoulder, upper, length / .415f);
                rig.Place(near ? Joint.NearWrist : Joint.FarWrist, near ? Piece.NearArm : Piece.FarArm,
                    elbow, lower, 1 - .47f * reach);
            }
        }
    }
}
