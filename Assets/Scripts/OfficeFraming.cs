using UnityEngine;

namespace ClockOut
{
    // Track the long office without shrinking the characters. Reserve the lower edge for touch.
    [ExecuteAlways, RequireComponent(typeof(Camera))]
    public sealed class OfficeFraming : MonoBehaviour
    {
        Camera view;
        float lastAspect, focus, lastFocus;
        float ending, subject, lastEnding;
        float impact, lastImpact, drop, lastDrop;
        bool caught;
        float centre, velocity, travelLimit, lastCentre;

        public void Track(OfficeEncounter game, float dt)
        {
            if(game.Parking!=null)
            {
                travelLimit=101;
                float targetX=game.Parking.CameraX;
                if(dt==0){centre=targetX;velocity=0;}
                else centre=Mathf.SmoothDamp(centre,targetX,ref velocity,game.Parking.Travel>0?.11f:.32f,21f,dt);
                return;
            }
            if(game.Floor!=null){centre=game.Floor.CameraX;travelLimit=54;velocity=0;return;}
            travelLimit = game.LengthAdded;
            float lead = Mathf.SmoothStep(0, 1, (game.Player - .32f) / 4) * 2.02f;
            float target = Mathf.Clamp(game.Player - .32f + lead, 0, travelLimit);
            if(game.Engineering)target = Mathf.Lerp(target, game.Bay * OfficeEncounter.Span, focus);
            if (dt == 0 || travelLimit == 0)
            {
                centre = target;
                velocity = 0;
            }
            else centre = Mathf.SmoothDamp(centre, target, ref velocity, .23f, 7f, dt);
        }

        public void Finish(float x, float amount)
        {
            caught = false;
            ending = amount;
            subject = x;
        }

        public void Capture(OfficeEncounter game, float age)
        {
            caught = true;
            subject = (game.Player + game.Captor.X) * .5f + game.AttackDirection * .12f;
            ending = Mathf.SmoothStep(0, 1, age / (game.BiteAt + .025f));
            float hit = Mathf.Max(0, age - game.BiteAt);
            impact = Mathf.Sin(hit * 41f) * Mathf.Exp(-hit * 15f) * game.AttackDirection;
            drop = Mathf.SmoothStep(0, 1, (hit - .33f) / .73f);
        }

        public void FrameCover(float cover, float dt)
        {
            caught = false;
            ending = impact = drop = 0;
            focus = dt == 0 ? 0 : Mathf.MoveTowards(focus, cover, dt / 1.25f);
        }

        void OnEnable()
        {
            view = GetComponent<Camera>();
            lastAspect = 0f;
            LateUpdate();
        }

        void LateUpdate()
        {
            if (!view || Mathf.Approximately(view.aspect, lastAspect) && Mathf.Approximately(focus, lastFocus)
                && Mathf.Approximately(ending, lastEnding) && Mathf.Approximately(centre, lastCentre)
                && Mathf.Approximately(impact, lastImpact) && Mathf.Approximately(drop, lastDrop)) return;
            lastImpact = impact;
            lastDrop = drop;
            lastCentre = centre;
            lastEnding = ending;
            lastAspect = view.aspect;
            lastFocus = focus;
            float halfHeight = Mathf.Max(3.55f, 8.25f / lastAspect);
            float push = Mathf.SmoothStep(0, 1, focus);
            view.orthographicSize = halfHeight * (1f - .035f * push);
            var position = transform.position;
            position.x = centre - .11f * push;
            // Leave the top of the exit sign clear even on a very wide phone in cover.
            position.y = Mathf.Max(2.19f - .93f * view.orthographicSize,
                Mathf.Min(0f, halfHeight - 4.62f) - .12f * push);
            if (ending > 0)
            {
                view.orthographicSize = caught ? Mathf.Lerp(view.orthographicSize, 1.38f, ending) :
                    view.orthographicSize * (1 - .31f * ending);
                float edge = Mathf.Max(0, 8.33f - view.orthographicSize * lastAspect);
                float follow = caught ? ending : .61f * ending;
                position.x = Mathf.Clamp(Mathf.Lerp(position.x, subject, follow) + .058f * impact, -edge, travelLimit + edge);
                position.y = Mathf.Lerp(position.y, caught ? -1.95f - .21f * drop - .036f * impact : -1.17f, ending);
            }
            transform.position = position;
        }
    }
}
