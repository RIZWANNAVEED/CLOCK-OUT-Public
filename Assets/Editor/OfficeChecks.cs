using System;
using UnityEditor;
using UnityEngine;
using static ClockOut.OfficeEncounter;

namespace ClockOut.Editor
{
    public static class OfficeChecks
    {
        static void Require(bool pass, string message)
        {
            if (!pass) throw new InvalidOperationException(message);
        }

        [MenuItem("CLOCK OUT/Check office rules")]
        public static void Verify()
        {
            // The assertions below use the authored Medium sight and phone durations.
            var previous=Difficulty.Mode;
            try
            {
                Difficulty.ReviewMode(GameDifficulty.Medium);
                foreach (int rate in new[] { 24, 30, 60, 120 }) VerifyAt(rate);
                Debug.Log("Office checks passed at 24, 30, 60 and 120 Hz.");
            }
            finally { Difficulty.ReviewMode(previous); }
        }

        static void VerifyAt(int rate)
        {
            for(int i=0;i<Sofas.Length;i++)
            {
                float centre=Sofas[i];
                Require(BehindSofa(centre-1.26f) && BehindSofa(centre+1.26f),"open seam on a backrest");
                if(i>1)Require(!BehindSofa((centre+Sofas[i-1])*.5f),"missing sofa gap");
            }
            var game = new OfficeEncounter();
            float dt = 1f / rate;
            void Step(int dir = 0, bool run = false, bool use = false, bool call = false)
                => game.Tick(dt, dir, run, use, call);
            void Wait(float seconds)
            {
                for (int i = 0; i < Mathf.RoundToInt(seconds * rate); i++) Step();
            }
            void ApproachDesk()
            {
                for (int i = 0; i < 6 * rate && Mathf.Abs(game.Player - game.Shelter) > .08f; i++)
                    Step(game.Player < game.Shelter ? 1 : -1);
                Require(game.AtDesk, "Could not reach cover");
            }

            Wait(10);
            Require(game.Outcome == Result.Playing && game.State == Guard.Patrol, "Unsafe spawn");
            Step(use:true);
            Require(!game.Busy && !game.Hidden, "Hid away from the desk");
            ApproachDesk();
            Step(use:true);
            Wait(.5f);
            Require(game.Hidden, "Entry failed");
            Step(call:true);
            Wait(2);
            Step(call:true);
            Require(game.Ringing && game.Cooldown < 6.1f, "Repeat call bypassed cooldown");
            Wait(2.85f);
            Require(game.Ringing, "Phone stopped early");
            Wait(.25f);
            Require(!game.Ringing && game.Cooldown > 2.7f, "Wrong ring duration");
            for (int i = 0; i < 4 * rate && game.State != Guard.Search; i++) Step();
            Require(game.State == Guard.Search && Mathf.Abs(game.Walker - Phone) < .01f,
                "Walker did not reach the phone");
            float arrival=game.Walker;
            Wait(.95f);
            Require(game.State==Guard.Search && Mathf.Abs(game.Walker-arrival)>.1f &&
                Mathf.Abs(game.Walker-arrival)<.4f,"search stayed static or left the source");
            Wait(1.95f);
            Require(game.State == Guard.Search && game.Cooldown == 0, "Wrong search or cooldown duration");
            Wait(.22f);
            Require(game.State == Guard.Return, "Walker did not return after searching");
            Wait(11);
            Require(game.Outcome == Result.Playing && game.State == Guard.Patrol, "Safe hiding failed");

            game = new OfficeEncounter();
            Step(-1);
            Require(game.State == Guard.Patrol, "Heard walking");
            Wait(.8f);
            Step(-1, true);
            Require(game.State == Guard.Investigate, "Missed nearby running");

            game = new OfficeEncounter();
            ApproachDesk();
            Step(call:true);
            for (int i = 0; i < 5 * rate && game.State != Guard.Chase; i++) Step();
            Require(game.State == Guard.Chase, "Did not see exposed player");
            Step(use:true);
            Wait(2);
            Require(game.Outcome == Result.Caught, "Entering cover in sight defeated pursuit");
            Require(game.Captor == game.Lead && game.BiteAt > .9f, "No witnessed cover attack");

            // Rushing into a Walker and fleeing on foot give two different grabs.
            foreach (bool flee in new[] { false, true })
            {
                game = new OfficeEncounter();
                float fastest = 0;
                for (int i = 0; i < 6 * rate && game.Outcome == Result.Playing; i++)
                {
                    float x = game.Walker;
                    Step(flee && game.Chase ? -1 : 1);
                    fastest = Mathf.Max(fastest, Mathf.Abs(game.Walker - x) * rate);
                }
                Require(game.Captor == game.Lead && game.AttackDirection == -1 &&
                    (game.Look == game.AttackDirection) == flee && fastest > 3.6f, "Failed rush or grab");
                float hold = game.Player;
                Step(1, true, true, true);
                Require(game.Player == hold && game.Cooldown == 0 && game.Captor == game.Lead, "Attack interrupted");
            }


            void WalkTo(float x)
            {
                for (int i = 0; i < 14 * rate && Mathf.Abs(game.Player - x) > .08f; i++)
                    Step(game.Player < x ? 1 : -1);
                Require(Mathf.Abs(game.Player - x) <= .08f, $"Could not reach {x} in {game.Section}");
            }

            // Walk the entire floor, then deliberately skip each lure in turn.
            // A desk is useful only if the local Walker can both pass and catch Ayaan.
            // -2 takes the Hardware round without a phone. -1 keeps the original all-call test.
            // -3 waits for the extended round at the third desk.
            for (int skip = -3; skip < BayCount; skip++)
            {
                game = new OfficeEncounter();
                Require(game.Patrols.Length == BayCount && game.ExitX > 48, "Incomplete Engineering floor");
                for (int bay = 0; bay < BayCount; bay++)
                {
                    WalkTo(Desk + bay * Span);
                    Require(game.AtDesk && game.Bay == bay && game.Checkpoint == (bay >= 2),
                        $"Wrong cover or checkpoint in Engineering {bay}");
                    if (bay == skip)
                    {
                        for (int i = 0; i < 7 * rate && game.Outcome == Result.Playing; i++) Step(1);
                        Require(game.Outcome == Result.Caught && game.Captor == game.Patrols[bay],
                            $"Incorrect attacker at desk {bay + 1}");
                        break;
                    }
                    Step(use:true);
                    Wait(.6f);
                    if(skip==-3 && bay==2)
                    {
                        for(int i=0;i<18*rate && !game.SafeToLeave;i++)Step();
                        Require(game.Hidden && game.SafeToLeave && game.Outcome==Result.Playing &&
                            game.CallingBay==1,"long round without a call "+rate);
                        Step(use:true);
                        Wait(.6f);
                        continue;
                    }
                    if(skip==-2 && bay==1)
                    {
                        for(int i=0;i<14*rate && !game.SafeToLeave;i++)Step();
                        Require(game.Hidden && game.SafeToLeave && game.Outcome==Result.Playing &&
                            game.CallingBay==0,"Hardware timed crossing "+rate);
                        Step(use:true);
                        Wait(.6f);
                        continue;
                    }
                    Step(call:true);
                    Require(game.Hidden && game.CallingBay == bay && game.Local.InvestigatingPhone,
                        $"Phone or shelter missing at desk {bay + 1}");
                    for (int j = 0; j < BayCount; j++)
                        if (j != bay) Require(!game.Patrols[j].InvestigatingPhone, "Call leaked between bays");
                    for (int i = 0; i < 9 * rate && (!game.SafeToLeave || game.Ringing); i++) Step();
                    Require(game.SafeToLeave && game.Outcome == Result.Playing, "No safe crossing");
                    Step(use:true);
                    Wait(.6f);
                }
                if (skip >= 0) continue;
                WalkTo(game.ExitX-.94f);
                Step(use:true);
                Require(game.BoxInspected && !game.BoxOpen && !game.Timed, "Inspection started wiring");
                Step(use:true);
                AccessReview.Route(game);
                Wait(.65f);
                WalkTo(game.ExitX);
                Step(use:true);
                Require(game.Outcome == Result.Crossing, "East exit failed at " + rate);
            }
            game = new OfficeEncounter(Area.Engineering, true);
            Wait(12);
            Require(game.Outcome == Result.Playing && game.Bay == 2 && !game.Chase, "Unsafe midpoint");

            game=new OfficeEncounter(Area.PrintRoom);
            WalkTo(Station(1));
            Step(use:true);
            Wait(.6f);
            Step(call:true);
            Wait(7);
            Require(game.Hidden && !game.Chase,"Records cover");
            Step(use:true);
            Wait(.6f);
            WalkTo(game.ExitX);
            Step(use:true);
            Require(game.Locked && game.Outcome==Result.Playing && game.Panel==View.Pad,"Keypad bypass");
            AccessReview.Code(game,game.File.access);
            Wait(.65f);
            Step(use:true);
            Require(game.Outcome==Result.Crossing,"Records exit");

            void LurePair()
            {
                game=new OfficeEncounter(Area.MeetingSuite);
                WalkTo(Station(1));
                Step(use:true);Wait(.6f);Step(call:true);
            }
            LurePair();
            for (int i = 0; i < 8 * rate && game.Walker > game.Player - 1; i++) Step();
            Require(game.Second.X > game.Player && !game.Passed(1), "Second Walker did not cover the exit");
            Step(use:true);
            Wait(3);
            Require(game.Outcome == Result.Caught && game.Captor == game.Second && game.Second.State == Guard.Chase,
                "Leaving between Walkers should be unsafe");

            LurePair();
            for (int i = 0; i < 11 * rate && !game.Passed(1.3f); i++) Step();
            Require(game.Passed(1.3f) && game.Hidden, "No clear opening between patrols");
            Step(use:true);
            Wait(.6f);
            WalkTo(game.ExitX);
            Step(use:true);
            Require(game.Panel==View.Gate && game.Locked && game.SearchingKey && !game.Departing,"Gate bypass "+rate);
            int site=game.File.keyDesk;
            Wait(22);
            Require(game.Outcome==Result.Caught,"Unattended gate "+rate);
            game=new OfficeEncounter(Area.MeetingSuite,false,game.File);
            Require(game.File.keyDesk==site && !game.GateSeen && !game.HasKey && game.Locked,"Gate retry "+rate);
            for(int i=1;i<=4;i++)
            {
                game=new OfficeEncounter(Area.MeetingSuite);
                game.File.keyDesk=i;
                WalkTo(Station(1));Step(use:true);Wait(.6f);Step(call:true);
                for(int j=0;j<14*rate && (!game.SafeToLeave || game.Ringing);j++)Step();
                Step(use:true);Wait(.6f);
                WalkTo(game.ExitX);Step(use:true);Wait(.5f);game.Close();
                WalkTo(Station(3));Step(use:true);Wait(.6f);
                for(int j=0;j<16*rate && Mathf.Min(game.Walker,game.Second.X)<game.Player+1.3f;j++)Step();
                Require(game.Hidden && game.Outcome==Result.Playing,"Backtrack "+i);
                Step(use:true);Wait(.6f);
                game.Inspect();game.Examine();Wait(.55f);
                game.TryOpenBox();game.TakeKey();
                Require(game.LockboxSeen && !game.LockboxOpen && !game.HasKey,"Locked box "+i);
                game.Close();
                WalkTo(Station(game.BoxKeyDesk));game.Inspect();game.Examine();Wait(.55f);
                Require(game.BoxKeyVisible && !game.HasKey,"Visual discovery "+i);
                game.TakeKey();
                Step(use:true);Wait(.6f);Step(call:true);
                for(int j=0;j<18*rate && (!game.SafeToLeave || game.Ringing);j++)Step();
                Require(game.SafeToLeave && game.Hidden && game.HasBoxKey && !game.HasKey,"Key route "+i);
                Step(use:true);Wait(.6f);
                WalkTo(Station(Supervisor));game.Inspect();game.Examine();Wait(.55f);
                game.TryOpenBox();
                Require(game.KeyVisible && !game.HasBoxKey && !game.HasKey,"Open box "+i);
                game.TakeKey();
                WalkTo(game.ExitX);Step(use:true);Wait(3.7f);
                Require(game.GateOpen && !game.Departing,"Unlock "+i);
                for(int j=0;j<rate && !game.Departing;j++)Step(1);
                Require(game.Outcome==Result.Crossing,"Exit "+i);
            }
        }
    }
}
