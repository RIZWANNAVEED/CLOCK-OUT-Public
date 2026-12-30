using static UnityEngine.Mathf;

namespace ClockOut
{
    // Visual response to the encounter. This never changes the guard's target or patrol.
    internal struct WalkerAttention
    {
        float searchAge;
        public float Listen { get; private set; }
        public float Reach { get; private set; }
        public float Scan { get; private set; }
        public float Tilt { get; private set; }

        static float Ramp(float start, float end, float t) => SmoothStep(0, 1, InverseLerp(start, end, t));

        public void Advance(OfficeEncounter game, OfficeEncounter.Patrol actor, float dt)
        {
            if (dt <= 0) { this = default; return; }
            bool heard = actor.State==OfficeEncounter.Guard.Investigate;
            bool searching = actor.State == OfficeEncounter.Guard.Search;
            searchAge = searching ? searchAge + dt : 0;
            float sinceCall = 8 - game.Cooldown;
            float sound = actor.InvestigatingPhone && game.Ringing ? Ramp(0, .13f, sinceCall) * (1 - Ramp(.31f, 1.06f, sinceCall)) : 0;
            Listen = MoveTowards(Listen, sound, dt * 6);
            float reach = 0;
            if (game.Floor==null && game.Parking==null && !game.InLiftArea && actor.TargetDistance<1.4f)
            {
                // Raise one hand on approach. Let the other hang behind the leading shoulder.
                if (heard) reach = Ramp(1.4f, .51f, actor.TargetDistance);
                if (searching) reach = 1 - Ramp(.23f, 1.31f, searchAge);
            }
            Reach = MoveTowards(Reach, reach, 3.1f * dt);
            float phase=Repeat(searchAge,3.15f);
            float scan = Ramp(.46f, 1.57f, phase) * (1 - Ramp(2.01f, 2.94f, phase));
            Scan = MoveTowards(Scan, scan, 2.7f * dt);
            Tilt = Scan * Sin((searchAge - 1.04f) * 4.1f);
        }
    }
}
