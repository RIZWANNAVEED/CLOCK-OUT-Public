using Tuning = ClockOut.Difficulty;
using UnityEngine;

namespace ClockOut
{
    // Each section has its own local lane, patrol and hiding place.
    public sealed partial class OfficeEncounter
    {
        public enum Guard { Patrol, Investigate, Chase, Search, Return }
        public enum Result { Playing, Caught, Crossing, Escaped }
        public enum Area { Engineering, PrintRoom, MeetingSuite, Lobby, Lift }
        public const float Desk = -1.67f, Phone = -6.22f, Door = 6.95f, Release = 4.62f;
        public const int BayCount = 4;
        public const float Span = 13.74f, ExtensionLength = (BayCount - 1) * Span;
        public const float Halfway = 2 * Span - 4.12f;
        static readonly string[] EngineeringTitles =
        {
            "01  /  OVERTIME     1 / 4    SOFTWARE",
            "01  /  OVERTIME     2 / 4    HARDWARE",
            "01  /  OVERTIME     3 / 4    NETWORKS",
            "01  /  OVERTIME     4 / 4    EAST WING"
        };
        const float Reach = .49f;
        public Area Section { get; }
        public bool Engineering => Section == Area.Engineering;
        public float LengthAdded => InLiftArea?0:Engineering ? ExtensionLength : Records ? Extra : Lobby ? 8.36f : PowerExtra;
        public float ExitX => Door + LengthAdded;
        public static int BayAt(float x) => Mathf.Clamp(Mathf.FloorToInt((x + 8.12f) / Span), 0, BayCount - 1);
        public int Bay => Engineering ? BayAt(Player) : 0;
        public int CallingBay { get; private set; }
        public bool Checkpoint { get; private set; }
        public float CheckpointTime { get; private set; }
        public string Title => Section switch
        {
            Area.Engineering => EngineeringTitles[Bay],
            Area.Lift => "05    /    LIFT LANDING",
            Area.Lobby => "05    /    THE LOBBY",
            Area.PrintRoom => "02    /    BLIND SPOT    •    RECORDS",
            _ => "03    /    POWER FAILURE    •    SERVICE GATE"
        };
        public float Shelter => Lobby ? Refuge : !Engineering ? Station(DeskIndex) : Desk + Bay * Span;
        public float Player { get; private set; }
        public int Look { get; private set; }
        public Patrol[] Patrols { get; }
        public Patrol Lead => Patrols[0];
        public Patrol Captor { get; private set; }
        public int AttackDirection => Captor == null ? 0 : Player < Captor.X ? -1 : 1;
        // Pull a witnessed player out of cover before the jaw closes.
        public float BiteAt => .58f + .37f * Cover;
        public float FadeAt => Departing ? 1.36f : BiteAt + 1.06f;
        public Patrol Local => Patrols[Bay];
        public Patrol Second => Section == Area.MeetingSuite ? Patrols[1] : null;
        public float Walker => Lead.X;
        public int Facing => Lead.Facing;
        public Guard State => Lead.State;
        public Patrol Nearest
        {
            get
            {
                var closest = Lead;
                foreach (var p in Patrols)
                    if (Mathf.Abs(p.X - Player) < Mathf.Abs(closest.X - Player)) closest = p;
                return closest;
            }
        }
        public bool Chase
        {
            get
            {
                foreach (var p in Patrols) if (p.State == Guard.Chase) return true;
                return false;
            }
        }
        public bool Luring => Local.State == Guard.Investigate || Second?.State == Guard.Investigate;
        public bool Passed(float distance) => !Chase && Local.X < Player - distance &&
            (Second == null || Second.X < Player - distance);
        public bool SafeToLeave
        {
            get
            {
                if (!Passed(1.16f)) return false;
                foreach (var p in Patrols) if (p.FacingCover(this)) return false;
                return true;
            }
        }
        public float Cooldown { get; private set; }
        public float Cover { get; private set; }
        public Result Outcome { get; private set; }
        public bool Departing => Outcome == Result.Crossing || Outcome == Result.Escaped;
        public bool Ringing => Cooldown > 3f;
        public bool InvestigatingPhone => Lead.InvestigatingPhone;
        public bool Hidden => Cover >= 1f;
        public bool Busy => Cover > 0 && !Hidden;
        public bool AtDesk => Mathf.Abs(Player - Shelter) <= .78f;
        public bool AtDoor => Mathf.Abs(Player - ExitX) <= .72f;
        public bool Locked { get; private set; }
        public bool AtRelease => NearBox;
        public bool Running { get; private set; }
        public float Elapsed { get; private set; }
        bool entering;
        public bool LowMode {get;private set;}
        public void ToggleLow(){if((Lobby || Floor!=null || Parking?.Free==true) && Panel==View.Closed && Outcome==Result.Playing)LowMode=!LowMode;}

        public OfficeEncounter(Area section = Area.Engineering, bool resume = false, ShiftProfile file=null, bool retryBox=false)
        {
            Section = section;
            Checkpoint = Engineering && resume;
            Player = Checkpoint ? Halfway : Engineering ? .32f : -6.96f;
            Look = Engineering && !Checkpoint ? -1 : 1;
            File=file??new ShiftProfile();
            if(File.access<1000 || File.slip<1 || File.slip>3)File.Issue();
            if(File.keyDesk<1 || File.keyDesk>4){File.keyDesk=Random.Range(1,5);File.Save();}
            Locked=true;
            if(retryBox && Engineering){Player=ExitX-.94f;Look=1;PanelRetry=true;}
            Patrols = section switch
            {
                Area.Lift=>new[]{new Patrol(5.4f,4,6),new Patrol(6.1f,5,7),new Patrol(6.8f,6,8),new Patrol(7.5f,7,8),new Patrol(8f,7,9)},
                Area.Lobby => new[]{new Patrol(4.15f,3.72f,4.62f),new Patrol(6.7f,6.43f,7.42f),new Patrol(9.6f,9.18f,10.1f),new Patrol(12,11.9f,12.55f),new Patrol(12.86f,12.7f,12.95f)},
                Area.PrintRoom => new[] { new Patrol(10.1f, .18f, 10.58f, pace:.86f) },
                Area.MeetingSuite => new[] { new Patrol(3.65f, 2.83f, 7.4f), new Patrol(6.61f, 5.12f, 11.6f, true) },
                _ => new[]
                {
                    new Patrol(4.54f, 3.85f, 5.32f),
                    new Patrol(2.91f, 2.69f, 4.86f, bay: 1, pace: .54f),
                    new Patrol(4.93f, 3.26f, 5.22f, bay: 2, pace: .88f),
                    new Patrol(retryBox?-5.8f:4.32f, 2.56f, 5.82f, bay: 3, pace: .73f)
                }
            };
            if(InLiftArea)StartLift(resume);
        }

        public bool FromOpening {get;private set;}
        public const float Realization=8.6f;
        public bool CanCall=>!FromOpening || Elapsed>=Realization;
        internal void StageShelter(float x,float cover,int facing)
        {
            if(!Engineering || Elapsed>0 || Checkpoint)throw new System.InvalidOperationException("Intro requires fresh Software");
            Player=x;
            Cover=Mathf.Clamp01(cover);
            Look=facing;
            entering=Cover>0;
            FromOpening=true;
        }

        public void Tick(float dt, int direction, bool run, bool interact, bool call,bool crouch=false,bool basement=false,bool push=false)
        {
            if (Outcome != Result.Playing) return;
            Elapsed += dt;
            if(Lobby || InLiftArea)Narrate(dt);
            if(Parking!=null){Parking.Tick(dt,direction,run,interact,crouch);return;}
            if(Floor!=null){Floor.Tick(dt,direction,run,interact,crouch);return;}
            if(InLiftArea){LiftTick(dt,direction,run,interact,basement,push);return;}
            if(Lobby)Crouch=Mathf.MoveTowards(Crouch,crouch && !Gripping?1:0,dt*4);
            Walking=false;
            bool modal=Panel!=View.Closed;
            AccessTick(dt);
            if(Lobby && LobbyTick(dt))modal=true;
            if(modal){direction=0;run=call=interact=false;}
            Cooldown = Mathf.Max(0, Cooldown - dt);
            if (!Lobby && call && CanCall && Cooldown <= 0)
            {
                Cooldown = 8;
                CallingBay = Bay;
                Local.HearPhone();
                Second?.HearPhone();
            }

            if (interact && !Busy)
            {
                if (Hidden) entering = false;
                else if(Lobby){LobbyUse();direction=0;}
                else if (NearBox) {Connect();direction=0;}
                else if (AtDoor && Records && Locked){Panel=View.Pad;Searched=true;direction=0;}
                else if (Power && AtDoor && Locked){TryGate();direction=0;}
                else if (!Power && AtDoor && !Locked && Mathf.Abs(Player - Nearest.X) > Reach)
                {
                    Outcome = Section == Area.MeetingSuite ? Result.Escaped : Result.Crossing;
                    return;
                }
                else if (AtDesk) entering = true;
            }

            Running = false;
            if (entering || Cover > 0)
            {
                Look = 1;
                foreach (var p in Patrols) p.Watch(this, entering);
                Cover = Mathf.MoveTowards(Cover, entering ? 1 : 0, dt / .43f);
            }
            else if (direction != 0)
            {
                Look = direction;
                Walking=true;
                Running = run && Crouch<.1f;
                Player = Mathf.Clamp(Player + direction * dt * (Running ? 3.6f : Mathf.Lerp(1.58f,1.06f,Crouch)), -7.38f, (Locked || (Power || Lobby) && UnlockedAge<OfficeDoor.SwingTime)?ExitX:7.4f + LengthAdded);
            }

            foreach (var p in Patrols) p.Advance(this, dt);
            if((GateOpen || Lobby && !Locked) && UnlockedAge>=OfficeDoor.SwingTime && Player>=ExitX+.32f && Outcome==Result.Playing)
                Outcome=Result.Crossing;
            if(Outcome==Result.Caught)Close();
            if (Engineering && !Checkpoint && Player >= Halfway && !Chase && Outcome == Result.Playing)
            {
                Checkpoint = true;
                CheckpointTime = Elapsed;
            }
        }

        public sealed partial class Patrol
        {
            public float X { get; private set; }
            public int Facing { get; private set; } = -1;
            public Guard State { get; private set; }
            public bool InvestigatingPhone => State == Guard.Investigate && target == Extension;
            public float Extension { get; private set; }
            float left, right;
            readonly float pace;
            float exposure;
            internal bool Notices(bool visible,float dt)
            {
                if(Tuning.SightGrace==0)return visible;
                exposure=visible?Mathf.Min(Tuning.SightGrace,exposure+dt):Mathf.Max(0,exposure-dt/Tuning.Search);
                return visible && (State==Guard.Chase || exposure>=Tuning.SightGrace);
            }
            internal void InvestigateGate(float x)
            {
                // Investigate the far side of the telephone table so the west hide has a way out.
                Extension=rear?-6.78f:-7.36f;
                left=rear?2.5f:-3.6f;
                right=x;
                if(State!=Guard.Chase)Alarm(x);
            }
            readonly bool rear;
            float target, searchTime;
            bool witnessed;

            internal Patrol(float x, float start, float end, bool trailing = false, int bay = 0, float pace = .66f)
            {
                float offset = bay * Span;
                X = x + offset;
                left = target = start + offset;
                right = end + offset;
                Extension = Phone + offset + (trailing ? -.65f : 0);
                rear = trailing;
                this.pace = trailing ? .49f : pace;
            }

            bool Sees(OfficeEncounter room)
                => !room.Hidden && FacingCover(room);

            internal bool FacingCover(OfficeEncounter room)
            {
                float ahead = (room.Player - X) * Facing;
                if(room.Lobby)
                {
                    if(room.Occluded(X))return false;
                    return ahead>=0 && ahead<=(room.Crouch>.65f?.91f:room.Running?4.6f:3.3f)*Tuning.Sight;
                }
                return ahead >= 0 && ahead <= 3.3f*Tuning.Sight;
            }

            internal void HearPhone()
            {
                if (State != Guard.Chase) Go(Guard.Investigate, Extension);
            }

            internal void Watch(OfficeEncounter room, bool hiding)
            {
                witnessed = hiding && (witnessed || Sees(room) || Mathf.Abs(room.Player - X) <= Reach && !room.Hidden && room.CanReachAcrossLobby(X));
            }

            internal void Alarm(float x)=>Go(Guard.Investigate,x);
            internal void ResumeLobby()
            {
                if(State==Guard.Chase)return;
                left-=4.1f;
                Go(Guard.Return,left);
            }

            internal void Advance(OfficeEncounter room, float dt)
            {
                if(room.Engineering && this==room.Patrols[BayCount-1] && room.PanelRetry)
                {
                    if(room.Timed && room.TimeLeft>0)
                    {
                        Facing=1;
                        State=Guard.Investigate;
                        target=room.anchor;
                        X=Mathf.Lerp(room.startX,room.anchor-.62f,1-room.TimeLeft/room.Limit);
                        if(room.Player>=room.anchor-.01f || room.Hidden || Mathf.Abs(room.Player-X)>.6f)return;
                    }
                    else if(!room.Locked && room.UnlockedAge<2.1f)
                    {
                        X=Mathf.MoveTowards(X,room.Player-.65f,.33f*dt);
                        return;
                    }
                    if(room.Timed && room.TimeLeft==0 && !room.Hidden)Go(Guard.Chase,room.Player);
                }
                float separation = Mathf.Abs(room.Player - X);
                bool visibleLane=!room.Lobby || !room.Occluded(X);
                if(room.Lobby && visibleLane && !room.Hidden)
                {
                    if(room.Running && separation<4.5f*Tuning.Hearing)Go(Guard.Chase,room.Player);
                    else if(room.Walking && room.Crouch<.6f && separation<(room.LobbyNoise?1.08f:1.92f)*Tuning.Hearing && State!=Guard.Chase)
                        Go(Guard.Investigate,room.Player);
                }
                bool contact = room.CanReachAcrossLobby(X) && !room.Hidden && separation < (room.Lobby && room.Crouch>.65f?.53f:.84f);
                if (Notices(Sees(room),dt) || witnessed || contact || room.Lobby && room.Running && visibleLane && separation<4.5f*Tuning.Hearing) Go(Guard.Chase, room.Player);
                else if (visibleLane && room.Running && Mathf.Abs(room.Player - X) < 3.9f*Tuning.Hearing) Go(Guard.Investigate, room.Player);
                else if (State == Guard.Search)
                {
                    if(room.Lobby && room.LobbyNoise)
                    {
                        // Keep searching locally around the last heard source.
                        float direction=Mathf.Sin(room.Elapsed*1.68f+target);
                        X=Mathf.MoveTowards(X,target+.16f*direction,dt*.29f);
                    }
                    else searchTime -= dt;
                    if (searchTime <= 0) Go(Guard.Return, left);
                }

                // Chest-to-chest, the reaching arms meet before the bodies cross.
                // Against a fleeing player it takes another stride to grab the back.
                float reach = State == Guard.Chase ? ((room.Player - X) * room.Look < 0 ? .88f : .62f) : Reach;
                if (State != Guard.Search)
                {
                    float speed = State switch
                    {
                        Guard.Patrol => pace*Tuning.Patrol,
                        // A sprint can open the gap at first sight. Inside arm's reach the Walker lunges.
                        Guard.Chase => Tuning.Chase*Mathf.Lerp(4.24f, 3.02f, Mathf.InverseLerp(.65f, 1.85f, Mathf.Abs(target - X))),
                        Guard.Investigate => room.Lobby ? (room.HasKey?2.08f:1.62f) : rear ? 1.30f : 1.51f,
                        _ => 1.04f/Tuning.Search
                    };
                    if (Mathf.Abs(target - X) > .001f) Facing = target > X ? 1 : -1;
                    float next = Mathf.MoveTowards(X, target, speed * dt);
                    if (State == Guard.Chase && target == room.Player && separation > reach && room.CanReachAcrossLobby(X) &&
                        Mathf.Abs(next - target) < reach)
                        next = target - Facing * reach;
                    // Queue on the way back from the phone instead of walking through a searching partner.
                    if (State == Guard.Return && !rear && room.Second != null && next > X)
                        next = Mathf.Min(next, Mathf.Max(X, room.Second.X - .9f));
                    X = next;
                    if (X == target)
                    {
                        if (State == Guard.Patrol || State == Guard.Return)
                            Go(Guard.Patrol, target == right ? left : right);
                        else
                        {
                            searchTime = 3*(InvestigatingPhone ? Tuning.PhoneSearch : Tuning.Search);
                            State = Guard.Search;
                        }
                    }
                }
                if (room.CanReachAcrossLobby(X) && room.Captor == null && (!room.Hidden || witnessed) && Mathf.Abs(room.Player - X) <= reach + .00001f)
                {
                    room.Captor = this;
                    room.Outcome = Result.Caught;
                }
            }

            public float Stumble {get;private set;}
            // A longer recoil would stack separation across consecutive pushes.
            internal void Recoil(){Stumble=.22f;}
            internal void LiftMove(OfficeEncounter g,float dt,int i)
            {
                if(g.Outcome!=Result.Playing)return;
                float destination;
                if(g.Phase<LiftPhase.Enter)
                {
                    bool noise=g.Running || g.Panel==View.Relays;
                    destination=(noise?4.92f:5.52f)+i*.68f+.36f*Mathf.Sin(g.Elapsed+i);
                    Facing=destination>X?1:-1;
                    X=Mathf.MoveTowards(X,destination,dt*.71f);
                    State=noise?Guard.Investigate:Guard.Patrol;
                    return;
                }
                Facing=-1;
                State=g.Phase>=LiftPhase.Closing?Guard.Search:Guard.Chase;
                if(Stumble>0){X+=dt*1.58f;Stumble=Mathf.Max(0,Stumble-dt);return;}
                destination=g.Phase>=LiftPhase.Closing?2.48f:g.Phase==LiftPhase.Defend?
                     .82f-Mathf.Max(0,g.PulseAge-1.03f*Tuning.Attack)*1.35f:-2f;
                if(i>0)destination=Mathf.Max(destination,g.Patrols[i-1].X+.79f);
                X=Mathf.MoveTowards(X,destination,dt*(g.Phase==LiftPhase.Defend?1.68f:1.08f));
                if(i==0 && State==Guard.Chase && X<=g.Player+.69f)
                {
                    g.Captor=this;g.Outcome=Result.Caught;g.Close();
                }
            }

            void Go(Guard next, float destination)
            {
                State = next;
                target = destination;
            }
        }
    }
}
